namespace AutoRent.Models
{
    /// <summary>Класс автомобиля (таблица Categories).</summary>
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public int SortOrder { get; set; }
        public int CarsCount { get; set; }          // вычисляемое поле для витрины
        public decimal MinPrice { get; set; }       // минимальная цена в классе
    }

    /// <summary>Марка автомобиля (справочник Brands).</summary>
    public class Brand
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Country { get; set; } = "";
        public int CarsCount { get; set; }          // вычисляемое поле
    }

    /// <summary>Автомобиль автопарка (таблица Cars).</summary>
    public class Car
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = "";
        public int BrandId { get; set; }
        public string Brand { get; set; } = "";     // название марки (JOIN с Brands)
        public string Model { get; set; } = "";
        public int Year { get; set; }
        public string Transmission { get; set; } = "АКПП";
        public string Fuel { get; set; } = "Бензин";
        public int Seats { get; set; } = 5;
        public string BodyType { get; set; } = "sedan";   // sedan, hatch, suv, minivan, coupe
        public string Color { get; set; } = "#2563EB";
        public decimal PricePerDay { get; set; }
        public decimal Deposit { get; set; }
        public string Description { get; set; } = "";
        public bool IsActive { get; set; } = true;

        public string Title => $"{Brand} {Model}";
    }

    /// <summary>Клиент (таблица Clients).</summary>
    public class Client
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
        public string DriverLicense { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public int BookingsCount { get; set; }
    }

    /// <summary>Дополнительная услуга (таблица ExtraServices).</summary>
    public class ExtraService
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Price { get; set; }
        public bool IsDaily { get; set; }           // цена за сутки или разовая
    }

    /// <summary>Пункт выдачи и возврата автомобилей (таблица Branches).</summary>
    public class Branch
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Address { get; set; } = "";
        public string Phone { get; set; } = "";
        public string WorkHours { get; set; } = "";
        public bool IsActive { get; set; } = true;
    }

    /// <summary>Сотрудник прокатной компании с доступом к панели (таблица Employees).</summary>
    public class Employee
    {
        public int Id { get; set; }
        public string Login { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Role { get; set; } = EmployeeRole.Manager;
        public string PasswordHash { get; set; } = "";
        public string PasswordSalt { get; set; } = "";
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>Роли сотрудников.</summary>
    public static class EmployeeRole
    {
        public const string Admin = "Администратор";   // всё, включая сотрудников и тарифы
        public const string Manager = "Менеджер";       // бронирования, автопарк, обслуживание
        public static readonly string[] All = { Admin, Manager };
    }

    /// <summary>Правило скидки за длительность аренды (таблица DiscountRules).</summary>
    public class DiscountRule
    {
        public int Id { get; set; }
        public int MinDays { get; set; }
        public decimal Percent { get; set; }
    }

    /// <summary>Период обслуживания автомобиля — ТО, ремонт (таблица Maintenance).</summary>
    public class MaintenanceRecord
    {
        public int Id { get; set; }
        public int CarId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Kind { get; set; } = "";
        public string Comment { get; set; } = "";
        public int? EmployeeId { get; set; }

        // данные связанных таблиц (JOIN)
        public string CarTitle { get; set; } = "";
        public string CarColor { get; set; } = "";
        public string CarBodyType { get; set; } = "sedan";
        public string EmployeeName { get; set; } = "";

        public static readonly string[] Kinds = { "Плановое ТО", "Ремонт", "Шиномонтаж", "Мойка и химчистка" };
    }

    /// <summary>Запись журнала изменения статуса брони (таблица BookingStatusHistory).</summary>
    public class StatusChange
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public string? OldStatus { get; set; }
        public string NewStatus { get; set; } = "";
        public DateTime ChangedAt { get; set; }
        public int? EmployeeId { get; set; }
        public string EmployeeName { get; set; } = "";   // пусто — действие клиента на сайте
        public string Comment { get; set; } = "";
    }

    /// <summary>Бронирование (таблица Bookings).</summary>
    public class Booking
    {
        public int Id { get; set; }
        public string Code { get; set; } = "";
        public int CarId { get; set; }
        public int ClientId { get; set; }
        public int PickupBranchId { get; set; }
        public int ReturnBranchId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Days { get; set; }
        public decimal BasePrice { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal ServicesPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = BookingStatus.New;
        public string Comment { get; set; } = "";
        public DateTime CreatedAt { get; set; }

        // данные связанных таблиц (JOIN)
        public string CarTitle { get; set; } = "";
        public string CarColor { get; set; } = "";
        public string CarBodyType { get; set; } = "sedan";
        public string ClientName { get; set; } = "";
        public string ClientPhone { get; set; } = "";
        public string ClientEmail { get; set; } = "";
        public string PickupBranch { get; set; } = "";
        public string PickupAddress { get; set; } = "";
        public string ReturnBranch { get; set; } = "";
        public string ReturnAddress { get; set; } = "";
        public List<ExtraService> Services { get; set; } = new();
        public List<StatusChange> History { get; set; } = new();
    }

    /// <summary>Статусы бронирования.</summary>
    public static class BookingStatus
    {
        public const string New = "Новая";
        public const string Confirmed = "Подтверждена";
        public const string Issued = "Выдана";
        public const string Completed = "Завершена";
        public const string Cancelled = "Отменена";

        public static readonly string[] All = { New, Confirmed, Issued, Completed, Cancelled };

        /// <summary>Статусы, при которых автомобиль занят на даты брони.</summary>
        public static readonly string[] Blocking = { New, Confirmed, Issued };

        /// <summary>Допустимые переходы: новая → подтверждена/отменена, подтверждена → выдана/отменена, выдана → завершена.</summary>
        public static string[] Next(string status) => status switch
        {
            New => new[] { Confirmed, Cancelled },
            Confirmed => new[] { Issued, Cancelled },
            Issued => new[] { Completed },
            _ => Array.Empty<string>()
        };

        public static bool CanChange(string from, string to) => Next(from).Contains(to);

        public static string CssClass(string status) => status switch
        {
            New => "badge-new",
            Confirmed => "badge-confirmed",
            Issued => "badge-issued",
            Completed => "badge-completed",
            Cancelled => "badge-cancelled",
            _ => ""
        };
    }
}
