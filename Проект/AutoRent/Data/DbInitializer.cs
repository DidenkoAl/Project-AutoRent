using Microsoft.Data.Sqlite;

namespace AutoRent.Data
{
    /// <summary>
    /// Создание схемы базы данных и начальное заполнение (при первом запуске).
    /// </summary>
    public static class DbInitializer
    {
        public const string Schema = @"
CREATE TABLE IF NOT EXISTS Categories (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    Name        TEXT    NOT NULL UNIQUE,
    Description TEXT    NOT NULL DEFAULT '',
    SortOrder   INTEGER NOT NULL DEFAULT 0
);

CREATE TABLE IF NOT EXISTS Cars (
    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
    CategoryId   INTEGER NOT NULL REFERENCES Categories(Id) ON DELETE RESTRICT,
    Brand        TEXT    NOT NULL,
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

CREATE TABLE IF NOT EXISTS Clients (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName      TEXT NOT NULL,
    Phone         TEXT NOT NULL UNIQUE,
    Email         TEXT NOT NULL DEFAULT '',
    DriverLicense TEXT NOT NULL DEFAULT '',
    CreatedAt     TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS ExtraServices (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    Name        TEXT    NOT NULL,
    Description TEXT    NOT NULL DEFAULT '',
    Price       REAL    NOT NULL,
    IsDaily     INTEGER NOT NULL DEFAULT 1
);

CREATE TABLE IF NOT EXISTS Bookings (
    Id              INTEGER PRIMARY KEY AUTOINCREMENT,
    Code            TEXT    NOT NULL UNIQUE,
    CarId           INTEGER NOT NULL REFERENCES Cars(Id) ON DELETE RESTRICT,
    ClientId        INTEGER NOT NULL REFERENCES Clients(Id) ON DELETE RESTRICT,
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

CREATE INDEX IF NOT EXISTS IX_Bookings_Car_Dates ON Bookings (CarId, StartDate, EndDate);
CREATE INDEX IF NOT EXISTS IX_Cars_Category ON Cars (CategoryId);
";

        public static void Initialize(Db db)
        {
            using SqliteConnection connection = db.Open();
            using (var create = Db.Command(connection, Schema))
            {
                create.ExecuteNonQuery();
            }

            using var check = Db.Command(connection, "SELECT COUNT(*) FROM Categories;");
            if ((long)(check.ExecuteScalar() ?? 0L) > 0) return;

            using SqliteTransaction tx = connection.BeginTransaction();
            void Exec(string sql, params (string, object?)[] p)
            {
                using var cmd = Db.Command(connection, sql, p);
                cmd.Transaction = tx;
                cmd.ExecuteNonQuery();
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
                Exec(@"INSERT INTO Cars (CategoryId, Brand, Model, Year, Transmission, Fuel, Seats, BodyType, Color,
                                         PricePerDay, Deposit, Description, IsActive)
                       VALUES ($cat, $brand, $model, $year, $tr, $fuel, $seats, $body, $color, $price, $dep, $desc, 1);",
                    ("$cat", c.Cat), ("$brand", c.Brand), ("$model", c.Model), ("$year", c.Year), ("$tr", c.Tr),
                    ("$fuel", c.Fuel), ("$seats", c.Seats), ("$body", c.Body), ("$color", c.Color),
                    ("$price", (double)c.Price), ("$dep", (double)c.Deposit), ("$desc", c.Desc));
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

            // демонстрационные клиенты и бронирования (для панели администратора)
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
            // (машина, клиент, начало от сегодня, суток, статус, цена/сутки)
            var bookings = new (int Car, int Client, int From, int Days, string Status, decimal Price, string Code)[]
            {
                (5, 1, -12, 4, "Завершена", 4800, "AR-DEMO01"),
                (11, 2, -2, 5, "Выдана", 3900, "AR-DEMO02"),
                (8, 3, 2, 3, "Подтверждена", 9500, "AR-DEMO03"),
                (14, 1, 6, 7, "Новая", 7200, "AR-DEMO04"),
                (1, 2, 10, 2, "Отменена", 2500, "AR-DEMO05")
            };
            foreach (var b in bookings)
            {
                decimal basePrice = b.Price * b.Days;
                decimal discount = AutoRent.Services.PriceCalculator.GetDiscountPercent(b.Days);
                decimal total = basePrice - Math.Round(basePrice * discount / 100m, 0);
                // заявка оформлена раньше начала аренды и не позже, чем сегодня
                DateTime created = now.AddDays(Math.Min(b.From - 3, -1)).AddHours(-2 * b.Car % 9);
                Exec(@"INSERT INTO Bookings (Code, CarId, ClientId, StartDate, EndDate, Days, BasePrice, DiscountPercent,
                                             ServicesPrice, TotalPrice, Status, Comment, CreatedAt)
                       VALUES ($code, $car, $client, $start, $end, $days, $base, $disc, 0, $total, $status, '', $created);",
                    ("$code", b.Code), ("$car", b.Car), ("$client", b.Client),
                    ("$start", Db.Iso(today.AddDays(b.From))), ("$end", Db.Iso(today.AddDays(b.From + b.Days))),
                    ("$days", b.Days), ("$base", (double)basePrice), ("$disc", (double)discount),
                    ("$total", (double)total), ("$status", b.Status), ("$created", Db.IsoTime(created)));
            }
            tx.Commit();
        }
    }
}
