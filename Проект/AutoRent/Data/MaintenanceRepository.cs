using AutoRent.Models;
using Microsoft.Data.Sqlite;

namespace AutoRent.Data
{
    /// <summary>
    /// Периоды обслуживания автомобилей (таблица Maintenance).
    /// В эти дни автомобиль не показывается в каталоге и не бронируется.
    /// </summary>
    public class MaintenanceRepository
    {
        private readonly Db _db;

        public MaintenanceRepository(Db db)
        {
            _db = db;
        }

        /// <summary>Текущие и будущие работы, затем прошедшие (последние сверху).</summary>
        public List<MaintenanceRecord> GetAll()
        {
            var list = new List<MaintenanceRecord>();
            using SqliteConnection connection = _db.Open();
            using var cmd = Db.Command(connection, @"
                SELECT m.*, br.Name || ' ' || c.Model AS CarTitle, c.Color AS CarColor, c.BodyType AS CarBodyType,
                       IFNULL(e.FullName, '') AS EmployeeName
                FROM Maintenance m
                JOIN Cars c ON c.Id = m.CarId
                JOIN Brands br ON br.Id = c.BrandId
                LEFT JOIN Employees e ON e.Id = m.EmployeeId
                ORDER BY (m.EndDate < $today), CASE WHEN m.EndDate < $today THEN m.StartDate END DESC, m.StartDate;",
                ("$today", Db.Iso(DateTime.Today)));
            using SqliteDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new MaintenanceRecord
                {
                    Id = Db.Int(r, "Id"),
                    CarId = Db.Int(r, "CarId"),
                    StartDate = Db.Date(r, "StartDate"),
                    EndDate = Db.Date(r, "EndDate"),
                    Kind = Db.Str(r, "Kind"),
                    Comment = Db.Str(r, "Comment"),
                    EmployeeId = r["EmployeeId"] is DBNull ? null : Db.Int(r, "EmployeeId"),
                    CarTitle = Db.Str(r, "CarTitle"),
                    CarColor = Db.Str(r, "CarColor"),
                    CarBodyType = Db.Str(r, "CarBodyType"),
                    EmployeeName = Db.Str(r, "EmployeeName")
                });
            }
            return list;
        }

        /// <summary>
        /// Постановка автомобиля на обслуживание. Возвращает null при успехе
        /// или коды броней, которые пересекаются с периодом (тогда запись не создаётся).
        /// </summary>
        public List<string>? Insert(MaintenanceRecord m)
        {
            using SqliteConnection connection = _db.Open();
            using SqliteTransaction tx = connection.BeginTransaction();

            var conflicts = new List<string>();
            using (var check = Db.Command(connection, @"
                SELECT Code FROM Bookings
                WHERE CarId = $car AND Status IN ('Новая', 'Подтверждена', 'Выдана')
                  AND StartDate < $end AND EndDate > $start
                ORDER BY StartDate;",
                ("$car", m.CarId), ("$start", Db.Iso(m.StartDate)), ("$end", Db.Iso(m.EndDate))))
            {
                check.Transaction = tx;
                using SqliteDataReader r = check.ExecuteReader();
                while (r.Read()) conflicts.Add(Db.Str(r, "Code"));
            }
            if (conflicts.Count > 0)
            {
                tx.Rollback();
                return conflicts;
            }

            using var cmd = Db.Command(connection, @"
                INSERT INTO Maintenance (CarId, StartDate, EndDate, Kind, Comment, EmployeeId)
                VALUES ($car, $s, $e, $k, $c, $emp);",
                ("$car", m.CarId), ("$s", Db.Iso(m.StartDate)), ("$e", Db.Iso(m.EndDate)),
                ("$k", m.Kind), ("$c", m.Comment ?? ""), ("$emp", m.EmployeeId));
            cmd.Transaction = tx;
            cmd.ExecuteNonQuery();
            tx.Commit();
            return null;
        }

        public void Delete(int id)
        {
            using SqliteConnection connection = _db.Open();
            using var cmd = Db.Command(connection, "DELETE FROM Maintenance WHERE Id = $id;", ("$id", id));
            cmd.ExecuteNonQuery();
        }
    }
}
