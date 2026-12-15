using System.Security.Cryptography;
using AutoRent.Models;
using AutoRent.Services;
using Microsoft.Data.Sqlite;

namespace AutoRent.Data
{
    /// <summary>Сводные показатели для панели администратора.</summary>
    public class DashboardStats
    {
        public int CarsTotal { get; set; }
        public int CarsBusyToday { get; set; }
        public int CarsInService { get; set; }
        public int BookingsNew { get; set; }
        public int BookingsActive { get; set; }
        public int ClientsTotal { get; set; }
        public decimal RevenueMonth { get; set; }
        public List<(string Category, int Count)> ByCategory { get; set; } = new();
    }

    /// <summary>
    /// Бронирования, журнал статусов, клиенты и дополнительные услуги (ADO.NET).
    /// Создание брони выполняется в транзакции: проверка занятости автомобиля,
    /// поиск/создание клиента, запись брони, выбранных услуг и первой записи журнала.
    /// </summary>
    public class BookingRepository
    {
        private readonly Db _db;

        public BookingRepository(Db db)
        {
            _db = db;
        }

        private const string SelectBooking = @"
            SELECT b.*, br.Name || ' ' || c.Model AS CarTitle, c.Color AS CarColor, c.BodyType AS CarBodyType,
                   cl.FullName AS ClientName, cl.Phone AS ClientPhone, cl.Email AS ClientEmail,
                   pb.Name AS PickupBranch, pb.Address AS PickupAddress,
                   rb.Name AS ReturnBranch, rb.Address AS ReturnAddress
            FROM Bookings b
            JOIN Cars c ON c.Id = b.CarId
            JOIN Brands br ON br.Id = c.BrandId
            JOIN Clients cl ON cl.Id = b.ClientId
            JOIN Branches pb ON pb.Id = b.PickupBranchId
            JOIN Branches rb ON rb.Id = b.ReturnBranchId";

        private static Booking Map(SqliteDataReader r) => new Booking
        {
            Id = Db.Int(r, "Id"),
            Code = Db.Str(r, "Code"),
            CarId = Db.Int(r, "CarId"),
            ClientId = Db.Int(r, "ClientId"),
            PickupBranchId = Db.Int(r, "PickupBranchId"),
            ReturnBranchId = Db.Int(r, "ReturnBranchId"),
            StartDate = Db.Date(r, "StartDate"),
            EndDate = Db.Date(r, "EndDate"),
            Days = Db.Int(r, "Days"),
            BasePrice = Db.Dec(r, "BasePrice"),
            DiscountPercent = Db.Dec(r, "DiscountPercent"),
            ServicesPrice = Db.Dec(r, "ServicesPrice"),
            TotalPrice = Db.Dec(r, "TotalPrice"),
            Status = Db.Str(r, "Status"),
            Comment = Db.Str(r, "Comment"),
            CreatedAt = Db.Date(r, "CreatedAt"),
            CarTitle = Db.Str(r, "CarTitle"),
            CarColor = Db.Str(r, "CarColor"),
            CarBodyType = Db.Str(r, "CarBodyType"),
            ClientName = Db.Str(r, "ClientName"),
            ClientPhone = Db.Str(r, "ClientPhone"),
            ClientEmail = Db.Str(r, "ClientEmail"),
            PickupBranch = Db.Str(r, "PickupBranch"),
            PickupAddress = Db.Str(r, "PickupAddress"),
            ReturnBranch = Db.Str(r, "ReturnBranch"),
            ReturnAddress = Db.Str(r, "ReturnAddress")
        };

        // ---------------- Услуги ----------------

        public List<ExtraService> GetServices()
        {
            var list = new List<ExtraService>();
            using SqliteConnection connection = _db.Open();
            using var cmd = Db.Command(connection, "SELECT * FROM ExtraServices ORDER BY Id;");
            using SqliteDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new ExtraService
                {
                    Id = Db.Int(r, "Id"),
                    Name = Db.Str(r, "Name"),
                    Description = Db.Str(r, "Description"),
                    Price = Db.Dec(r, "Price"),
                    IsDaily = Db.Bool(r, "IsDaily")
                });
            }
            return list;
        }

        // ---------------- Занятость ----------------

        /// <summary>
        /// Свободен ли автомобиль на даты [start; end): нет пересекающихся активных броней
        /// и автомобиль не стоит на обслуживании.
        /// </summary>
        public bool IsAvailable(int carId, DateTime start, DateTime end, SqliteConnection? connection = null,
            SqliteTransaction? tx = null)
        {
            bool own = connection == null;
            SqliteConnection conn = connection ?? _db.Open();
            try
            {
                using var cmd = Db.Command(conn, @"
                    SELECT (SELECT COUNT(*) FROM Bookings
                            WHERE CarId = $car AND Status IN ('Новая', 'Подтверждена', 'Выдана')
                              AND StartDate < $end AND EndDate > $start)
                         + (SELECT COUNT(*) FROM Maintenance
                            WHERE CarId = $car AND StartDate < $end AND EndDate > $start);",
                    ("$car", carId), ("$start", Db.Iso(start)), ("$end", Db.Iso(end)));
                cmd.Transaction = tx;
                return (long)(cmd.ExecuteScalar() ?? 0L) == 0;
            }
            finally
            {
                if (own) conn.Dispose();
            }
        }

        /// <summary>Периоды, когда автомобиль занят бронями или обслуживанием (для подсказки клиенту).</summary>
        public List<(DateTime Start, DateTime End)> GetBusyPeriods(int carId)
        {
            var list = new List<(DateTime, DateTime)>();
            using SqliteConnection connection = _db.Open();
            using var cmd = Db.Command(connection, @"
                SELECT StartDate, EndDate FROM Bookings
                WHERE CarId = $car AND Status IN ('Новая', 'Подтверждена', 'Выдана') AND EndDate >= $today
                UNION ALL
                SELECT StartDate, EndDate FROM Maintenance
                WHERE CarId = $car AND EndDate >= $today
                ORDER BY StartDate;", ("$car", carId), ("$today", Db.Iso(DateTime.Today)));
            using SqliteDataReader r = cmd.ExecuteReader();
            while (r.Read()) list.Add((Db.Date(r, "StartDate"), Db.Date(r, "EndDate")));
            return list;
        }

        // ---------------- Создание брони ----------------

        /// <summary>
        /// Создание бронирования в одной транзакции. Возвращает код брони
        /// или null, если автомобиль за это время успели занять.
        /// </summary>
        public string? Create(Car car, Client client, DateTime start, DateTime end, int pickupBranchId, int returnBranchId,
            List<ExtraService> services, string comment)
        {
            using SqliteConnection connection = _db.Open();
            using SqliteTransaction tx = connection.BeginTransaction();

            // цена считается по действующим правилам скидок и фиксируется в брони
            PriceQuote quote = PriceCalculator.Calculate(car, start, end, services,
                DirectoryRepository.LoadRules(connection, tx));

            if (!IsAvailable(car.Id, start, end, connection, tx))
            {
                tx.Rollback();
                return null;
            }

            // клиент определяется по номеру телефона
            int clientId;
            using (var find = Db.Command(connection, "SELECT Id FROM Clients WHERE Phone = $p;", ("$p", client.Phone)))
            {
                find.Transaction = tx;
                object? existing = find.ExecuteScalar();
                if (existing != null)
                {
                    clientId = Convert.ToInt32(existing);
                    using var upd = Db.Command(connection,
                        "UPDATE Clients SET FullName = $n, Email = $e, DriverLicense = $d WHERE Id = $id;",
                        ("$n", client.FullName), ("$e", client.Email), ("$d", client.DriverLicense), ("$id", clientId));
                    upd.Transaction = tx;
                    upd.ExecuteNonQuery();
                }
                else
                {
                    using var ins = Db.Command(connection, @"
                        INSERT INTO Clients (FullName, Phone, Email, DriverLicense, CreatedAt)
                        VALUES ($n, $p, $e, $d, $t); SELECT last_insert_rowid();",
                        ("$n", client.FullName), ("$p", client.Phone), ("$e", client.Email),
                        ("$d", client.DriverLicense), ("$t", Db.IsoTime(DateTime.Now)));
                    ins.Transaction = tx;
                    clientId = Convert.ToInt32(ins.ExecuteScalar());
                }
            }

            string code = NewCode();
            long bookingId;
            using (var insert = Db.Command(connection, @"
                INSERT INTO Bookings (Code, CarId, ClientId, PickupBranchId, ReturnBranchId, StartDate, EndDate, Days,
                                      BasePrice, DiscountPercent, ServicesPrice, TotalPrice, Status, Comment, CreatedAt)
                VALUES ($code, $car, $client, $pick, $ret, $start, $end, $days, $base, $disc, $serv, $total, 'Новая',
                        $comment, $created);
                SELECT last_insert_rowid();",
                ("$code", code), ("$car", car.Id), ("$client", clientId), ("$pick", pickupBranchId), ("$ret", returnBranchId),
                ("$start", Db.Iso(start)), ("$end", Db.Iso(end)),
                ("$days", quote.Days), ("$base", (double)quote.BasePrice), ("$disc", (double)quote.DiscountPercent),
                ("$serv", (double)quote.ServicesPrice), ("$total", (double)quote.TotalPrice),
                ("$comment", comment ?? ""), ("$created", Db.IsoTime(DateTime.Now))))
            {
                insert.Transaction = tx;
                bookingId = Convert.ToInt64(insert.ExecuteScalar());
            }

            foreach (ExtraService s in services)
            {
                decimal price = s.IsDaily ? s.Price * quote.Days : s.Price;
                using var link = Db.Command(connection,
                    "INSERT INTO BookingServices (BookingId, ServiceId, Price) VALUES ($b, $s, $p);",
                    ("$b", bookingId), ("$s", s.Id), ("$p", (double)price));
                link.Transaction = tx;
                link.ExecuteNonQuery();
            }

            AddHistory(connection, tx, bookingId, null, BookingStatus.New, null, "Оформлено на сайте");
            tx.Commit();
            return code;
        }

        /// <summary>Код брони вида AR-7K3F9Q (без похожих символов 0/O, 1/I).</summary>
        private static string NewCode()
        {
            const string alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            char[] chars = new char[6];
            for (int i = 0; i < chars.Length; i++)
            {
                chars[i] = alphabet[RandomNumberGenerator.GetInt32(alphabet.Length)];
            }
            return "AR-" + new string(chars);
        }

        // ---------------- Чтение ----------------

        public Booking? GetByCode(string code)
        {
            using SqliteConnection connection = _db.Open();
            using var cmd = Db.Command(connection, SelectBooking + " WHERE b.Code = $code;",
                ("$code", code.Trim().ToUpperInvariant()));
            Booking? booking = null;
            using (SqliteDataReader r = cmd.ExecuteReader())
            {
                if (r.Read()) booking = Map(r);
            }
            if (booking != null)
            {
                booking.Services = GetBookingServices(connection, booking.Id);
                booking.History = GetHistory(connection, booking.Id);
            }
            return booking;
        }

        public Booking? GetById(int id)
        {
            using SqliteConnection connection = _db.Open();
            using var cmd = Db.Command(connection, SelectBooking + " WHERE b.Id = $id;", ("$id", id));
            Booking? booking = null;
            using (SqliteDataReader r = cmd.ExecuteReader())
            {
                if (r.Read()) booking = Map(r);
            }
            if (booking != null)
            {
                booking.Services = GetBookingServices(connection, booking.Id);
                booking.History = GetHistory(connection, booking.Id);
            }
            return booking;
        }

        /// <summary>Журнал статусов брони: кто и когда изменил статус (пустое имя — клиент на сайте).</summary>
        private static List<StatusChange> GetHistory(SqliteConnection connection, int bookingId)
        {
            var list = new List<StatusChange>();
            using var cmd = Db.Command(connection, @"
                SELECT h.*, IFNULL(e.FullName, '') AS EmployeeName
                FROM BookingStatusHistory h LEFT JOIN Employees e ON e.Id = h.EmployeeId
                WHERE h.BookingId = $id ORDER BY h.ChangedAt, h.Id;", ("$id", bookingId));
            using SqliteDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new StatusChange
                {
                    Id = Db.Int(r, "Id"),
                    BookingId = Db.Int(r, "BookingId"),
                    OldStatus = r["OldStatus"] is DBNull ? null : Db.Str(r, "OldStatus"),
                    NewStatus = Db.Str(r, "NewStatus"),
                    ChangedAt = Db.Date(r, "ChangedAt"),
                    EmployeeId = r["EmployeeId"] is DBNull ? null : Db.Int(r, "EmployeeId"),
                    EmployeeName = Db.Str(r, "EmployeeName"),
                    Comment = Db.Str(r, "Comment")
                });
            }
            return list;
        }

        private static void AddHistory(SqliteConnection connection, SqliteTransaction tx, long bookingId,
            string? oldStatus, string newStatus, int? employeeId, string comment)
        {
            using var cmd = Db.Command(connection, @"
                INSERT INTO BookingStatusHistory (BookingId, OldStatus, NewStatus, ChangedAt, EmployeeId, Comment)
                VALUES ($b, $old, $new, $at, $emp, $c);",
                ("$b", bookingId), ("$old", oldStatus), ("$new", newStatus), ("$at", Db.IsoTime(DateTime.Now)),
                ("$emp", employeeId), ("$c", comment ?? ""));
            cmd.Transaction = tx;
            cmd.ExecuteNonQuery();
        }

        private static List<ExtraService> GetBookingServices(SqliteConnection connection, int bookingId)
        {
            var list = new List<ExtraService>();
            using var cmd = Db.Command(connection, @"
                SELECT s.Id, s.Name, s.Description, bs.Price, s.IsDaily
                FROM BookingServices bs JOIN ExtraServices s ON s.Id = bs.ServiceId
                WHERE bs.BookingId = $id;", ("$id", bookingId));
            using SqliteDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new ExtraService
                {
                    Id = Db.Int(r, "Id"),
                    Name = Db.Str(r, "Name"),
                    Description = Db.Str(r, "Description"),
                    Price = Db.Dec(r, "Price"),
                    IsDaily = Db.Bool(r, "IsDaily")
                });
            }
            return list;
        }

        /// <summary>Поиск брони клиентом: по коду и телефону (обе части должны совпасть).</summary>
        public Booking? Find(string code, string phone)
        {
            Booking? b = GetByCode(code);
            return b != null && PhoneNormalizer.Normalize(b.ClientPhone) == PhoneNormalizer.Normalize(phone) ? b : null;
        }

        public List<Booking> GetAll(string? status = null, string? search = null)
        {
            string sql = SelectBooking + " WHERE 1 = 1";
            var p = new List<(string, object?)>();
            if (!string.IsNullOrEmpty(status)) { sql += " AND b.Status = $status"; p.Add(("$status", status)); }
            if (!string.IsNullOrWhiteSpace(search))
            {
                sql += " AND (b.Code LIKE $q OR cl.FullName LIKE $q OR cl.Phone LIKE $q OR (br.Name || ' ' || c.Model) LIKE $q)";
                p.Add(("$q", "%" + search.Trim() + "%"));
            }
            sql += " ORDER BY b.StartDate DESC, b.Id DESC;";

            var list = new List<Booking>();
            using SqliteConnection connection = _db.Open();
            using var cmd = Db.Command(connection, sql, p.ToArray());
            using SqliteDataReader r = cmd.ExecuteReader();
            while (r.Read()) list.Add(Map(r));
            return list;
        }

        public List<Booking> GetUpcoming(int days)
        {
            var list = new List<Booking>();
            using SqliteConnection connection = _db.Open();
            using var cmd = Db.Command(connection, SelectBooking + @"
                WHERE b.Status IN ('Новая', 'Подтверждена', 'Выдана') AND b.StartDate <= $to AND b.EndDate >= $today
                ORDER BY b.StartDate LIMIT 10;",
                ("$today", Db.Iso(DateTime.Today)), ("$to", Db.Iso(DateTime.Today.AddDays(days))));
            using SqliteDataReader r = cmd.ExecuteReader();
            while (r.Read()) list.Add(Map(r));
            return list;
        }

        /// <summary>
        /// Смена статуса с записью в журнал (в одной транзакции).
        /// employeeId = null — действие клиента на сайте. Возвращает false, если переход недопустим.
        /// </summary>
        public bool SetStatus(int id, string status, int? employeeId, string? comment = null)
        {
            if (!BookingStatus.All.Contains(status)) throw new ArgumentException("Неизвестный статус");
            using SqliteConnection connection = _db.Open();
            using SqliteTransaction tx = connection.BeginTransaction();

            string? current;
            using (var read = Db.Command(connection, "SELECT Status FROM Bookings WHERE Id = $id;", ("$id", id)))
            {
                read.Transaction = tx;
                current = read.ExecuteScalar() as string;
            }
            if (current == null || !BookingStatus.CanChange(current, status))
            {
                tx.Rollback();
                return false;
            }

            using (var cmd = Db.Command(connection, "UPDATE Bookings SET Status = $s WHERE Id = $id;",
                       ("$s", status), ("$id", id)))
            {
                cmd.Transaction = tx;
                cmd.ExecuteNonQuery();
            }
            AddHistory(connection, tx, id, current, status, employeeId, comment ?? "");
            tx.Commit();
            return true;
        }

        // ---------------- Клиенты и статистика ----------------

        public List<Client> GetClients()
        {
            var list = new List<Client>();
            using SqliteConnection connection = _db.Open();
            using var cmd = Db.Command(connection, @"
                SELECT cl.*, COUNT(b.Id) AS BookingsCount
                FROM Clients cl LEFT JOIN Bookings b ON b.ClientId = cl.Id
                GROUP BY cl.Id ORDER BY cl.FullName;");
            using SqliteDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Client
                {
                    Id = Db.Int(r, "Id"),
                    FullName = Db.Str(r, "FullName"),
                    Phone = Db.Str(r, "Phone"),
                    Email = Db.Str(r, "Email"),
                    DriverLicense = Db.Str(r, "DriverLicense"),
                    CreatedAt = Db.Date(r, "CreatedAt"),
                    BookingsCount = Db.Int(r, "BookingsCount")
                });
            }
            return list;
        }

        public DashboardStats GetStats()
        {
            var stats = new DashboardStats();
            string today = Db.Iso(DateTime.Today);
            string monthStart = Db.Iso(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1));
            using SqliteConnection connection = _db.Open();

            long Scalar(string sql, params (string, object?)[] p)
            {
                using var cmd = Db.Command(connection, sql, p);
                return Convert.ToInt64(cmd.ExecuteScalar() ?? 0L);
            }

            stats.CarsTotal = (int)Scalar("SELECT COUNT(*) FROM Cars WHERE IsActive = 1;");
            stats.CarsBusyToday = (int)Scalar(@"SELECT COUNT(DISTINCT CarId) FROM Bookings
                WHERE Status IN ('Подтверждена', 'Выдана') AND StartDate <= $t AND EndDate > $t;", ("$t", today));
            stats.CarsInService = (int)Scalar(@"SELECT COUNT(DISTINCT CarId) FROM Maintenance
                WHERE StartDate <= $t AND EndDate > $t;", ("$t", today));
            stats.BookingsNew = (int)Scalar("SELECT COUNT(*) FROM Bookings WHERE Status = 'Новая';");
            stats.BookingsActive = (int)Scalar("SELECT COUNT(*) FROM Bookings WHERE Status IN ('Подтверждена', 'Выдана');");
            stats.ClientsTotal = (int)Scalar("SELECT COUNT(*) FROM Clients;");

            using (var rev = Db.Command(connection, @"SELECT IFNULL(SUM(TotalPrice), 0) FROM Bookings
                WHERE Status <> 'Отменена' AND StartDate >= $m;", ("$m", monthStart)))
            {
                stats.RevenueMonth = Convert.ToDecimal(rev.ExecuteScalar() ?? 0m);
            }

            using var byCat = Db.Command(connection, @"
                SELECT cat.Name, COUNT(b.Id) AS Cnt FROM Categories cat
                LEFT JOIN Cars c ON c.CategoryId = cat.Id
                LEFT JOIN Bookings b ON b.CarId = c.Id AND b.Status <> 'Отменена'
                GROUP BY cat.Id ORDER BY cat.SortOrder;");
            using SqliteDataReader r = byCat.ExecuteReader();
            while (r.Read()) stats.ByCategory.Add((Db.Str(r, "Name"), Db.Int(r, "Cnt")));
            return stats;
        }
    }

    /// <summary>Приведение телефона к виду +7XXXXXXXXXX для поиска клиента.</summary>
    public static class PhoneNormalizer
    {
        public static string Normalize(string phone)
        {
            string digits = new string((phone ?? "").Where(char.IsDigit).ToArray());
            if (digits.Length == 11 && digits[0] == '8') digits = "7" + digits[1..];
            if (digits.Length == 10) digits = "7" + digits;
            return "+" + digits;
        }
    }
}
