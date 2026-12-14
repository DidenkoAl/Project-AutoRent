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

    /// <summary>Автомобиль автопарка (таблица Cars).</summary>
    public class Car
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = "";
        public string Brand { get; set; } = "";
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

    /// <summary>Бронирование (таблица Bookings).</summary>
    public class Booking
    {
        public int Id { get; set; }
        public string Code { get; set; } = "";
        public int CarId { get; set; }
        public int ClientId { get; set; }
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
        public List<ExtraService> Services { get; set; } = new();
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
