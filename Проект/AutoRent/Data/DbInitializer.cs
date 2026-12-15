using AutoRent.Models;
using AutoRent.Services;
using Microsoft.Data.Sqlite;

namespace AutoRent.Data
{
    /// <summary>
    /// Создание схемы базы данных (12 таблиц) и начальное заполнение при первом запуске.
    /// </summary>
    public static class DbInitializer
    {
        /// <summary>Версия схемы (PRAGMA user_version). База старой версии пересоздаётся.</summary>
        public const int SchemaVersion = 2;

        public const string Schema = @"
-- ===== Справочники =====
CREATE TABLE IF NOT EXISTS Categories (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    Name        TEXT    NOT NULL UNIQUE,
    Description TEXT    NOT NULL DEFAULT '',
    SortOrder   INTEGER NOT NULL DEFAULT 0
);

CREATE TABLE IF NOT EXISTS Brands (
    Id      INTEGER PRIMARY KEY AUTOINCREMENT,
    Name    TEXT    NOT NULL UNIQUE COLLATE NOCASE,
    Country TEXT    NOT NULL DEFAULT ''
);

CREATE TABLE IF NOT EXISTS Branches (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    Name      TEXT    NOT NULL UNIQUE,
    Address   TEXT    NOT NULL,
    Phone     TEXT    NOT NULL DEFAULT '',
    WorkHours TEXT    NOT NULL DEFAULT '',
    IsActive  INTEGER NOT NULL DEFAULT 1
);

CREATE TABLE IF NOT EXISTS ExtraServices (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    Name        TEXT    NOT NULL,
    Description TEXT    NOT NULL DEFAULT '',
    Price       REAL    NOT NULL,
    IsDaily     INTEGER NOT NULL DEFAULT 1
);

CREATE TABLE IF NOT EXISTS DiscountRules (
    Id      INTEGER PRIMARY KEY AUTOINCREMENT,
    MinDays INTEGER NOT NULL UNIQUE CHECK (MinDays BETWEEN 1 AND 365),
    Percent REAL    NOT NULL CHECK (Percent > 0 AND Percent < 100)
);

-- ===== Автопарк =====
CREATE TABLE IF NOT EXISTS Cars (
    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
    CategoryId   INTEGER NOT NULL REFERENCES Categories(Id) ON DELETE RESTRICT,
    BrandId      INTEGER NOT NULL REFERENCES Brands(Id) ON DELETE RESTRICT,
    Model        TEXT    NOT NULL,
    Year         INTEGER NOT NULL CHECK (Year BETWEEN 1990 AND 2100),
    Transmission TEXT    NOT NULL DEFAULT 'АКПП',
    Fuel         TEXT    NOT NULL DEFAULT 'Бензин',
    Seats        INTEGER NOT NULL DEFAULT 5 CHECK (Seats BETWEEN 2 AND 9),
    BodyType     TEXT    NOT NULL DEFAULT 'sedan',
    Color        TEXT    NOT NULL DEFAULT '#2563EB',
    PricePerDay  REAL    NOT NULL CHECK (PricePerDay > 0),
    Deposit      REAL    NOT NULL DEFAULT 0,
    Description  TEXT    NOT NULL DEFAULT '',
    IsActive     INTEGER NOT NULL DEFAULT 1
);

-- ===== Люди =====
CREATE TABLE IF NOT EXISTS Clients (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName      TEXT NOT NULL,
    Phone         TEXT NOT NULL UNIQUE,
    Email         TEXT NOT NULL DEFAULT '',
    DriverLicense TEXT NOT NULL DEFAULT '',
    CreatedAt     TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Employees (
    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
    Login        TEXT    NOT NULL UNIQUE COLLATE NOCASE,
    FullName     TEXT    NOT NULL,
    Role         TEXT    NOT NULL CHECK (Role IN ('Администратор', 'Менеджер')),
    PasswordHash TEXT    NOT NULL,
    PasswordSalt TEXT    NOT NULL,
    IsActive     INTEGER NOT NULL DEFAULT 1,
    CreatedAt    TEXT    NOT NULL
);

-- ===== Операции =====
CREATE TABLE IF NOT EXISTS Bookings (
    Id              INTEGER PRIMARY KEY AUTOINCREMENT,
    Code            TEXT    NOT NULL UNIQUE,
    CarId           INTEGER NOT NULL REFERENCES Cars(Id) ON DELETE RESTRICT,
    ClientId        INTEGER NOT NULL REFERENCES Clients(Id) ON DELETE RESTRICT,
    PickupBranchId  INTEGER NOT NULL REFERENCES Branches(Id) ON DELETE RESTRICT,
    ReturnBranchId  INTEGER NOT NULL REFERENCES Branches(Id) ON DELETE RESTRICT,
    StartDate       TEXT    NOT NULL,
    EndDate         TEXT    NOT NULL,
    Days            INTEGER NOT NULL,
    BasePrice       REAL    NOT NULL,
    DiscountPercent REAL    NOT NULL DEFAULT 0,
    ServicesPrice   REAL    NOT NULL DEFAULT 0,
    TotalPrice      REAL    NOT NULL,
    Status          TEXT    NOT NULL DEFAULT 'Новая',
    Comment         TEXT    NOT NULL DEFAULT '',
    CreatedAt       TEXT    NOT NULL,
    CHECK (EndDate > StartDate)
);

CREATE TABLE IF NOT EXISTS BookingServices (
    BookingId INTEGER NOT NULL REFERENCES Bookings(Id) ON DELETE CASCADE,
    ServiceId INTEGER NOT NULL REFERENCES ExtraServices(Id) ON DELETE RESTRICT,
    Price     REAL    NOT NULL,
    PRIMARY KEY (BookingId, ServiceId)
);

CREATE TABLE IF NOT EXISTS BookingStatusHistory (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
    BookingId  INTEGER NOT NULL REFERENCES Bookings(Id) ON DELETE CASCADE,
    OldStatus  TEXT    NULL,
    NewStatus  TEXT    NOT NULL,
    ChangedAt  TEXT    NOT NULL,
    EmployeeId INTEGER NULL REFERENCES Employees(Id) ON DELETE RESTRICT,
    Comment    TEXT    NOT NULL DEFAULT ''
);

CREATE TABLE IF NOT EXISTS Maintenance (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
    CarId      INTEGER NOT NULL REFERENCES Cars(Id) ON DELETE CASCADE,
    StartDate  TEXT    NOT NULL,
    EndDate    TEXT    NOT NULL,
    Kind       TEXT    NOT NULL,
    Comment    TEXT    NOT NULL DEFAULT '',
    EmployeeId INTEGER NULL REFERENCES Employees(Id) ON DELETE RESTRICT,
    CHECK (EndDate > StartDate)
);

CREATE INDEX IF NOT EXISTS IX_Cars_Category ON Cars (CategoryId);
CREATE INDEX IF NOT EXISTS IX_Cars_Brand ON Cars (BrandId);
CREATE INDEX IF NOT EXISTS IX_Bookings_Car_Dates ON Bookings (CarId, StartDate, EndDate);
CREATE INDEX IF NOT EXISTS IX_History_Booking ON BookingStatusHistory (BookingId, ChangedAt);
CREATE INDEX IF NOT EXISTS IX_Maintenance_Car_Dates ON Maintenance (CarId, StartDate, EndDate);
";

        // порядок удаления: сначала зависимые таблицы
        private static readonly string[] Tables =
        {
            "BookingStatusHistory", "BookingServices", "Maintenance", "Bookings", "Cars", "Clients",
            "Employees", "ExtraServices", "DiscountRules", "Branches", "Brands", "Categories"
        };

        public static void Initialize(Db db, IConfiguration configuration)
        {
            using SqliteConnection connection = db.Open();

            long Scalar(string sql)
            {
                using var cmd = Db.Command(connection, sql);
                return Convert.ToInt64(cmd.ExecuteScalar() ?? 0L);
            }
            void Run(string sql)
            {
                using var cmd = Db.Command(connection, sql);
                cmd.ExecuteNonQuery();
            }

            // база первой версии (6 таблиц, марка строкой в Cars) содержит только демо-данные — пересоздаём
            bool hasTables = Scalar("SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = 'Categories';") > 0;
            if (hasTables && Scalar("PRAGMA user_version;") < SchemaVersion)
            {
                foreach (string t in Tables) Run($"DROP TABLE IF EXISTS {t};");
            }
            Run(Schema);
            Run($"PRAGMA user_version = {SchemaVersion};");

            // первый администратор — из настроек (на хостинге: переменные Admin__Login, Admin__Password)
            EnsureAdmin(connection, configuration);

            if (Scalar("SELECT COUNT(*) FROM Categories;") > 0) return;
            Seed(connection);
        }

        /// <summary>Создание учётной записи администратора, если сотрудников ещё нет.</summary>
        private static void EnsureAdmin(SqliteConnection connection, IConfiguration configuration)
        {
            string password = configuration["Admin:Password"] ?? "";
            if (password.Length == 0) return;   // пароль не задан — вход в панель закрыт
            using (var count = Db.Command(connection, "SELECT COUNT(*) FROM Employees;"))
            {
                if (Convert.ToInt64(count.ExecuteScalar() ?? 0L) > 0) return;
            }
            (string hash, string salt) = PasswordHasher.Hash(password);
            using var cmd = Db.Command(connection, @"
                INSERT INTO Employees (Login, FullName, Role, PasswordHash, PasswordSalt, IsActive, CreatedAt)
                VALUES ($login, $name, $role, $hash, $salt, 1, $t);",
                ("$login", configuration["Admin:Login"] ?? "admin"),
                ("$name", configuration["Admin:FullName"] ?? "Администратор"),
                ("$role", EmployeeRole.Admin), ("$hash", hash), ("$salt", salt), ("$t", Db.IsoTime(DateTime.Now)));
            cmd.ExecuteNonQuery();
        }

        private static void Seed(SqliteConnection connection)
        {
            using SqliteTransaction tx = connection.BeginTransaction();
            long Exec(string sql, params (string, object?)[] p)
            {
                using var cmd = Db.Command(connection, sql + " SELECT last_insert_rowid();", p);
                cmd.Transaction = tx;
                return Convert.ToInt64(cmd.ExecuteScalar() ?? 0L);
            }

            var categories = new (string Name, string Description)[]
            {
                ("Эконом", "Компактные и экономичные автомобили для поездок по городу"),
                ("Комфорт", "Просторные седаны и хэтчбеки для работы и путешествий"),
                ("Бизнес", "Представительские автомобили для деловых встреч"),
                ("Кроссовер", "Высокий клиренс и полный привод для любых дорог"),
                ("Минивэн", "Вместительные автомобили для семьи и компании до 7 человек")
            };
            for (int i = 0; i < categories.Length; i++)
            {
                Exec("INSERT INTO Categories (Name, Description, SortOrder) VALUES ($n, $d, $s);",
                    ("$n", categories[i].Name), ("$d", categories[i].Description), ("$s", i + 1));
            }

            var brands = new (string Name, string Country)[]
            {
                ("BMW", "Германия"), ("Haval", "Китай"), ("Hyundai", "Южная Корея"), ("Kia", "Южная Корея"),
                ("Lada", "Россия"), ("Mercedes-Benz", "Германия"), ("Renault", "Франция"), ("Skoda", "Чехия"),
                ("Tesla", "США"), ("Toyota", "Япония"), ("Volkswagen", "Германия")
            };
            var brandId = new Dictionary<string, long>();
            foreach (var b in brands)
            {
                brandId[b.Name] = Exec("INSERT INTO Brands (Name, Country) VALUES ($n, $c);", ("$n", b.Name), ("$c", b.Country));
            }

            // CategoryId, марка, модель, год, КПП, топливо, мест, кузов, цвет, цена, залог, описание
            var cars = new (int Cat, string Brand, string Model, int Year, string Tr, string Fuel, int Seats,
                string Body, string Color, decimal Price, decimal Deposit, string Desc)[]
            {
                (1, "Hyundai", "Solaris", 2023, "АКПП", "Бензин", 5, "sedan", "#E5E7EB", 2500, 10000, "Надёжный городской седан с экономичным двигателем 1,6 л."),
                (1, "Kia", "Rio X", 2022, "АКПП", "Бензин", 5, "hatch", "#DC2626", 2400, 10000, "Хэтчбек с увеличенным клиренсом — удобно парковаться и ездить по городу."),
                (1, "Lada", "Vesta", 2024, "МКПП", "Бензин", 5, "sedan", "#1E40AF", 1900, 8000, "Самый доступный вариант для поездок по городу и области."),
                (1, "Renault", "Logan", 2021, "МКПП", "Бензин", 5, "sedan", "#6B7280", 1800, 8000, "Вместительный багажник 510 л и низкий расход топлива."),
                (2, "Toyota", "Camry", 2023, "АКПП", "Бензин", 5, "sedan", "#111827", 4800, 20000, "Комфортный седан бизнес-уровня: кожаный салон, климат-контроль."),
                (2, "Skoda", "Octavia", 2022, "АКПП", "Бензин", 5, "hatch", "#2563EB", 3600, 15000, "Лифтбек с большим багажником и адаптивным круиз-контролем."),
                (2, "Volkswagen", "Jetta", 2021, "АКПП", "Бензин", 5, "sedan", "#F3F4F6", 3400, 15000, "Тихий и плавный автомобиль для дальних поездок."),
                (3, "Mercedes-Benz", "E 200", 2023, "АКПП", "Бензин", 5, "sedan", "#0F172A", 9500, 50000, "Представительский седан с панорамной крышей и ассистентами водителя."),
                (3, "BMW", "530i", 2022, "АКПП", "Бензин", 5, "sedan", "#1E3A8A", 9000, 50000, "Динамичный бизнес-седан с полным приводом xDrive."),
                (3, "BMW", "M4", 2023, "АКПП", "Бензин", 4, "coupe", "#F59E0B", 14000, 80000, "Спортивное купе для особых случаев."),
                (4, "Haval", "Jolion", 2023, "АКПП", "Бензин", 5, "suv", "#16A34A", 3900, 15000, "Компактный кроссовер с богатой комплектацией."),
                (4, "Toyota", "RAV4", 2022, "АКПП", "Гибрид", 5, "suv", "#B91C1C", 5900, 25000, "Гибридный кроссовер с полным приводом и расходом 5,5 л/100 км."),
                (4, "Tesla", "Model Y", 2023, "АКПП", "Электро", 5, "suv", "#F8FAFC", 7900, 40000, "Электрокроссовер: запас хода до 500 км, автопилот."),
                (5, "Kia", "Carnival", 2022, "АКПП", "Дизель", 7, "minivan", "#374151", 7200, 30000, "Семиместный минивэн с раздвижными дверями."),
                (5, "Volkswagen", "Multivan", 2021, "АКПП", "Дизель", 7, "minivan", "#0EA5E9", 6800, 30000, "Трансформируемый салон для семьи и большой компании.")
            };
            foreach (var c in cars)
            {
                Exec(@"INSERT INTO Cars (CategoryId, BrandId, Model, Year, Transmission, Fuel, Seats, BodyType, Color,
                                         PricePerDay, Deposit, Description, IsActive)
                       VALUES ($cat, $brand, $model, $year, $tr, $fuel, $seats, $body, $color, $price, $dep, $desc, 1);",
                    ("$cat", c.Cat), ("$brand", brandId[c.Brand]), ("$model", c.Model), ("$year", c.Year), ("$tr", c.Tr),
                    ("$fuel", c.Fuel), ("$seats", c.Seats), ("$body", c.Body), ("$color", c.Color),
                    ("$price", (double)c.Price), ("$dep", (double)c.Deposit), ("$desc", c.Desc));
            }

            var branches = new (string Name, string Address, string Phone, string Hours)[]
            {
                ("Центральный офис", "Москва, ул. Тверская, 22", "+74951234567", "ежедневно 8:00–22:00"),
                ("Аэропорт Шереметьево", "Терминал B, парковка P3, стойка AutoRent", "+74951234568", "круглосуточно"),
                ("Аэропорт Внуково", "Терминал A, многоуровневый паркинг, 1 этаж", "+74951234569", "круглосуточно")
            };
            foreach (var b in branches)
            {
                Exec("INSERT INTO Branches (Name, Address, Phone, WorkHours, IsActive) VALUES ($n, $a, $p, $h, 1);",
                    ("$n", b.Name), ("$a", b.Address), ("$p", b.Phone), ("$h", b.Hours));
            }

            var services = new (string Name, string Desc, decimal Price, bool Daily)[]
            {
                ("Детское кресло", "Для детей от 9 месяцев до 12 лет", 300, true),
                ("GPS-навигатор", "Навигатор с актуальными картами России", 200, true),
                ("Дополнительный водитель", "Право управления для второго водителя", 500, false),
                ("Полная страховка (КАСКО без франшизы)", "Ответственность клиента за повреждения — 0 ₽", 900, true),
                ("Доставка автомобиля по адресу", "В пределах МКАД в удобное время", 1500, false)
            };
            foreach (var s in services)
            {
                Exec("INSERT INTO ExtraServices (Name, Description, Price, IsDaily) VALUES ($n, $d, $p, $daily);",
                    ("$n", s.Name), ("$d", s.Desc), ("$p", (double)s.Price), ("$daily", s.Daily));
            }

            foreach (DiscountRule r in PriceCalculator.DefaultRules)
            {
                Exec("INSERT INTO DiscountRules (MinDays, Percent) VALUES ($d, $p);", ("$d", r.MinDays), ("$p", (double)r.Percent));
            }

            // демонстрационные клиенты, бронирования с журналом статусов и обслуживание
            long? adminId = null;
            using (var a = Db.Command(connection, "SELECT Id FROM Employees ORDER BY Id LIMIT 1;"))
            {
                a.Transaction = tx;
                object? id = a.ExecuteScalar();
                if (id != null) adminId = Convert.ToInt64(id);
            }

            DateTime now = DateTime.Now;
            var clients = new (string Name, string Phone, string Email)[]
            {
                ("Петров Иван Сергеевич", "+79161234567", "petrov@example.ru"),
                ("Смирнова Анна Олеговна", "+79037654321", "smirnova@example.ru"),
                ("Ковалёв Дмитрий Андреевич", "+79265550011", "kovalev@example.ru")
            };
            foreach (var cl in clients)
            {
                Exec("INSERT INTO Clients (FullName, Phone, Email, DriverLicense, CreatedAt) VALUES ($n, $p, $e, '', $t);",
                    ("$n", cl.Name), ("$p", cl.Phone), ("$e", cl.Email), ("$t", Db.IsoTime(now.AddDays(-20))));
            }

            DateTime today = DateTime.Today;
            // (машина, клиент, начало от сегодня, суток, статус, цена/сутки, код, пункт получения, пункт возврата)
            var bookings = new (int Car, int Client, int From, int Days, string Status, decimal Price, string Code, int Pickup, int Return)[]
            {
                (5, 1, -12, 4, BookingStatus.Completed, 4800, "AR-DEMO01", 1, 1),
                (11, 2, -2, 5, BookingStatus.Issued, 3900, "AR-DEMO02", 2, 1),
                (8, 3, 2, 3, BookingStatus.Confirmed, 9500, "AR-DEMO03", 1, 3),
                (14, 1, 6, 7, BookingStatus.New, 7200, "AR-DEMO04", 3, 3),
                (1, 2, 10, 2, BookingStatus.Cancelled, 2500, "AR-DEMO05", 1, 1)
            };
            foreach (var b in bookings)
            {
                decimal basePrice = b.Price * b.Days;
                decimal discount = PriceCalculator.GetDiscountPercent(b.Days, PriceCalculator.DefaultRules);
                decimal total = basePrice - Math.Round(basePrice * discount / 100m, 0);
                // заявка оформлена раньше начала аренды и не позже, чем сегодня
                DateTime created = now.AddDays(Math.Min(b.From - 3, -1)).AddHours(-2 * b.Car % 9);
                long id = Exec(@"INSERT INTO Bookings (Code, CarId, ClientId, PickupBranchId, ReturnBranchId, StartDate, EndDate,
                                             Days, BasePrice, DiscountPercent, ServicesPrice, TotalPrice, Status, Comment, CreatedAt)
                       VALUES ($code, $car, $client, $pick, $ret, $start, $end, $days, $base, $disc, 0, $total, $status, '', $created);",
                    ("$code", b.Code), ("$car", b.Car), ("$client", b.Client), ("$pick", b.Pickup), ("$ret", b.Return),
                    ("$start", Db.Iso(today.AddDays(b.From))), ("$end", Db.Iso(today.AddDays(b.From + b.Days))),
                    ("$days", b.Days), ("$base", (double)basePrice), ("$disc", (double)discount),
                    ("$total", (double)total), ("$status", b.Status), ("$created", Db.IsoTime(created)));

                // журнал статусов: путь от «Новой» до текущего статуса
                DateTime startAt = today.AddDays(b.From), endAt = today.AddDays(b.From + b.Days);
                var path = new List<(string? From, string To, DateTime At, bool ByClient, string Comment)>
                {
                    (null, BookingStatus.New, created, true, "Оформлено на сайте")
                };
                if (b.Status == BookingStatus.Cancelled)
                {
                    path.Add((BookingStatus.New, BookingStatus.Cancelled, created.AddHours(5), true, "Отменено клиентом"));
                }
                if (b.Status is BookingStatus.Confirmed or BookingStatus.Issued or BookingStatus.Completed)
                {
                    path.Add((BookingStatus.New, BookingStatus.Confirmed, created.AddMinutes(40), false, "Клиент подтвердил по телефону"));
                }
                if (b.Status is BookingStatus.Issued or BookingStatus.Completed)
                {
                    path.Add((BookingStatus.Confirmed, BookingStatus.Issued, startAt.AddHours(10), false, "Автомобиль выдан, пробег зафиксирован"));
                }
                if (b.Status == BookingStatus.Completed)
                {
                    path.Add((BookingStatus.Issued, BookingStatus.Completed, endAt.AddHours(18), false, "Возвращён без замечаний"));
                }
                foreach (var step in path)
                {
                    Exec(@"INSERT INTO BookingStatusHistory (BookingId, OldStatus, NewStatus, ChangedAt, EmployeeId, Comment)
                           VALUES ($b, $old, $new, $at, $emp, $c);",
                        ("$b", id), ("$old", step.From), ("$new", step.To), ("$at", Db.IsoTime(step.At)),
                        ("$emp", step.ByClient ? null : adminId), ("$c", step.Comment));
                }
            }

            // (машина, начало от сегодня, суток, вид, комментарий)
            var maintenance = new (int Car, int From, int Days, string Kind, string Comment)[]
            {
                (5, -30, 2, "Ремонт", "Замена переднего бампера после ДТП"),
                (3, -1, 3, "Плановое ТО", "ТО-2: масло, фильтры, тормозные колодки"),
                (10, 20, 1, "Шиномонтаж", "Сезонная замена шин")
            };
            foreach (var m in maintenance)
            {
                Exec(@"INSERT INTO Maintenance (CarId, StartDate, EndDate, Kind, Comment, EmployeeId)
                       VALUES ($car, $s, $e, $k, $c, $emp);",
                    ("$car", m.Car), ("$s", Db.Iso(today.AddDays(m.From))), ("$e", Db.Iso(today.AddDays(m.From + m.Days))),
                    ("$k", m.Kind), ("$c", m.Comment), ("$emp", adminId));
            }
            tx.Commit();
        }
    }
}
