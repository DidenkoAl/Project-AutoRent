using System.Text;
using AutoRent.Models;
using Microsoft.Data.Sqlite;

namespace AutoRent.Data
{
    /// <summary>Параметры фильтра каталога.</summary>
    public class CarFilter
    {
        public int? CategoryId { get; set; }
        public string? Transmission { get; set; }
        public string? Fuel { get; set; }
        public int? MinSeats { get; set; }
        public decimal? MaxPrice { get; set; }
        public DateTime? Start { get; set; }
        public DateTime? End { get; set; }
        public string? Search { get; set; }
        public string Sort { get; set; } = "price";
    }

    /// <summary>
    /// Доступ к таблицам Categories и Cars через ADO.NET.
    /// Все запросы параметризованы (защита от SQL-инъекций).
    /// </summary>
    public class CarRepository
    {
        private readonly Db _db;

        public CarRepository(Db db)
        {
            _db = db;
        }

        private const string SelectCar = @"
            SELECT c.Id, c.CategoryId, cat.Name AS CategoryName, c.Brand, c.Model, c.Year, c.Transmission,
                   c.Fuel, c.Seats, c.BodyType, c.Color, c.PricePerDay, c.Deposit, c.Description, c.IsActive
            FROM Cars c
            JOIN Categories cat ON cat.Id = c.CategoryId";

        private static Car Map(SqliteDataReader r) => new Car
        {
            Id = Db.Int(r, "Id"),
            CategoryId = Db.Int(r, "CategoryId"),
            CategoryName = Db.Str(r, "CategoryName"),
            Brand = Db.Str(r, "Brand"),
            Model = Db.Str(r, "Model"),
            Year = Db.Int(r, "Year"),
            Transmission = Db.Str(r, "Transmission"),
            Fuel = Db.Str(r, "Fuel"),
            Seats = Db.Int(r, "Seats"),
            BodyType = Db.Str(r, "BodyType"),
            Color = Db.Str(r, "Color"),
            PricePerDay = Db.Dec(r, "PricePerDay"),
            Deposit = Db.Dec(r, "Deposit"),
            Description = Db.Str(r, "Description"),
            IsActive = Db.Bool(r, "IsActive")
        };

        // ---------------- Категории ----------------

        public List<Category> GetCategories()
        {
            var list = new List<Category>();
            using SqliteConnection connection = _db.Open();
            using var cmd = Db.Command(connection, @"
                SELECT cat.Id, cat.Name, cat.Description, cat.SortOrder,
                       COUNT(c.Id) AS CarsCount, IFNULL(MIN(c.PricePerDay), 0) AS MinPrice
                FROM Categories cat
                LEFT JOIN Cars c ON c.CategoryId = cat.Id AND c.IsActive = 1
                GROUP BY cat.Id
                ORDER BY cat.SortOrder, cat.Name;");
            using SqliteDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Category
                {
                    Id = Db.Int(r, "Id"),
                    Name = Db.Str(r, "Name"),
                    Description = Db.Str(r, "Description"),
                    SortOrder = Db.Int(r, "SortOrder"),
                    CarsCount = Db.Int(r, "CarsCount"),
                    MinPrice = Db.Dec(r, "MinPrice")
                });
            }
            return list;
        }

        public void AddCategory(Category category)
        {
            using SqliteConnection connection = _db.Open();
            using var cmd = Db.Command(connection,
                "INSERT INTO Categories (Name, Description, SortOrder) VALUES ($n, $d, (SELECT IFNULL(MAX(SortOrder), 0) + 1 FROM Categories));",
                ("$n", category.Name.Trim()), ("$d", category.Description ?? ""));
            cmd.ExecuteNonQuery();
        }

        /// <summary>Удаление класса; false — если в классе есть автомобили.</summary>
        public bool DeleteCategory(int id)
        {
            using SqliteConnection connection = _db.Open();
            using var count = Db.Command(connection, "SELECT COUNT(*) FROM Cars WHERE CategoryId = $id;", ("$id", id));
            if ((long)(count.ExecuteScalar() ?? 0L) > 0) return false;
            using var cmd = Db.Command(connection, "DELETE FROM Categories WHERE Id = $id;", ("$id", id));
            cmd.ExecuteNonQuery();
            return true;
        }

        // ---------------- Автомобили ----------------

        /// <summary>
        /// Каталог с фильтрами. SQL-запрос собирается из условий, значения передаются параметрами.
        /// Если заданы даты — исключаются автомобили, занятые пересекающимися бронированиями.
        /// </summary>
        public List<Car> Search(CarFilter f, bool onlyActive = true)
        {
            var sql = new StringBuilder(SelectCar + " WHERE 1 = 1");
            var p = new List<(string, object?)>();

            if (onlyActive) sql.Append(" AND c.IsActive = 1");
            if (f.CategoryId.HasValue) { sql.Append(" AND c.CategoryId = $cat"); p.Add(("$cat", f.CategoryId.Value)); }
            if (!string.IsNullOrEmpty(f.Transmission)) { sql.Append(" AND c.Transmission = $tr"); p.Add(("$tr", f.Transmission)); }
            if (!string.IsNullOrEmpty(f.Fuel)) { sql.Append(" AND c.Fuel = $fuel"); p.Add(("$fuel", f.Fuel)); }
            if (f.MinSeats.HasValue) { sql.Append(" AND c.Seats >= $seats"); p.Add(("$seats", f.MinSeats.Value)); }
            if (f.MaxPrice.HasValue) { sql.Append(" AND c.PricePerDay <= $max"); p.Add(("$max", (double)f.MaxPrice.Value)); }
            if (!string.IsNullOrWhiteSpace(f.Search))
            {
                sql.Append(" AND (c.Brand || ' ' || c.Model) LIKE $q");
                p.Add(("$q", "%" + f.Search.Trim() + "%"));
            }
            if (f.Start.HasValue && f.End.HasValue && f.End > f.Start)
            {
                sql.Append(@" AND NOT EXISTS (
                    SELECT 1 FROM Bookings b
                    WHERE b.CarId = c.Id AND b.Status IN ('Новая', 'Подтверждена', 'Выдана')
                      AND b.StartDate < $end AND b.EndDate > $start)");
                p.Add(("$start", Db.Iso(f.Start.Value)));
                p.Add(("$end", Db.Iso(f.End.Value)));
            }
            sql.Append(f.Sort switch
            {
                "price_desc" => " ORDER BY c.PricePerDay DESC",
                "year" => " ORDER BY c.Year DESC, c.PricePerDay",
                "name" => " ORDER BY c.Brand, c.Model",
                _ => " ORDER BY c.PricePerDay"
            });

            var list = new List<Car>();
            using SqliteConnection connection = _db.Open();
            using var cmd = Db.Command(connection, sql.ToString(), p.ToArray());
            using SqliteDataReader r = cmd.ExecuteReader();
            while (r.Read()) list.Add(Map(r));
            return list;
        }

        public List<Car> GetAll() => Search(new CarFilter { Sort = "name" }, onlyActive: false);

        public List<Car> GetPopular(int count)
        {
            var list = new List<Car>();
            using SqliteConnection connection = _db.Open();
            using var cmd = Db.Command(connection, SelectCar + @"
                LEFT JOIN Bookings b ON b.CarId = c.Id
                WHERE c.IsActive = 1
                GROUP BY c.Id
                ORDER BY COUNT(b.Id) DESC, c.PricePerDay
                LIMIT $n;", ("$n", count));
            using SqliteDataReader r = cmd.ExecuteReader();
            while (r.Read()) list.Add(Map(r));
            return list;
        }

        public Car? GetById(int id)
        {
            using SqliteConnection connection = _db.Open();
            using var cmd = Db.Command(connection, SelectCar + " WHERE c.Id = $id;", ("$id", id));
            using SqliteDataReader r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public int Insert(Car car)
        {
            using SqliteConnection connection = _db.Open();
            using var cmd = Db.Command(connection, @"
                INSERT INTO Cars (CategoryId, Brand, Model, Year, Transmission, Fuel, Seats, BodyType, Color,
                                  PricePerDay, Deposit, Description, IsActive)
                VALUES ($cat, $brand, $model, $year, $tr, $fuel, $seats, $body, $color, $price, $dep, $desc, $active);
                SELECT last_insert_rowid();", CarParameters(car));
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void Update(Car car)
        {
            var p = CarParameters(car).ToList();
            p.Add(("$id", car.Id));
            using SqliteConnection connection = _db.Open();
            using var cmd = Db.Command(connection, @"
                UPDATE Cars SET CategoryId = $cat, Brand = $brand, Model = $model, Year = $year,
                       Transmission = $tr, Fuel = $fuel, Seats = $seats, BodyType = $body, Color = $color,
                       PricePerDay = $price, Deposit = $dep, Description = $desc, IsActive = $active
                WHERE Id = $id;", p.ToArray());
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Удаление автомобиля. Если по нему есть бронирования, запись не удаляется,
        /// а снимается с публикации (IsActive = 0), чтобы сохранить историю.
        /// </summary>
        public bool Delete(int id)
        {
            using SqliteConnection connection = _db.Open();
            using var count = Db.Command(connection, "SELECT COUNT(*) FROM Bookings WHERE CarId = $id;", ("$id", id));
            if ((long)(count.ExecuteScalar() ?? 0L) > 0)
            {
                using var hide = Db.Command(connection, "UPDATE Cars SET IsActive = 0 WHERE Id = $id;", ("$id", id));
                hide.ExecuteNonQuery();
                return false;
            }
            using var cmd = Db.Command(connection, "DELETE FROM Cars WHERE Id = $id;", ("$id", id));
            cmd.ExecuteNonQuery();
            return true;
        }

        private static (string, object?)[] CarParameters(Car car) => new (string, object?)[]
        {
            ("$cat", car.CategoryId), ("$brand", car.Brand.Trim()), ("$model", car.Model.Trim()), ("$year", car.Year),
            ("$tr", car.Transmission), ("$fuel", car.Fuel), ("$seats", car.Seats), ("$body", car.BodyType),
            ("$color", car.Color), ("$price", (double)car.PricePerDay), ("$dep", (double)car.Deposit),
            ("$desc", car.Description ?? ""), ("$active", car.IsActive)
        };
    }
}
