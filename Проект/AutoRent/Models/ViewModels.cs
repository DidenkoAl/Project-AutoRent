using System.ComponentModel.DataAnnotations;
using AutoRent.Data;
using AutoRent.Services;

namespace AutoRent.Models
{
    public class HomeViewModel
    {
        public List<Category> Categories { get; set; } = new();
        public List<Car> Popular { get; set; } = new();
        public DiscountRule? TopDiscount { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
    }

    public class CatalogViewModel
    {
        public CarFilter Filter { get; set; } = new();
        public List<Car> Cars { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<Brand> Brands { get; set; } = new();
        public bool DatesSelected => Filter.Start.HasValue && Filter.End.HasValue;
    }

    public class CarDetailsViewModel
    {
        public Car Car { get; set; } = new();
        public List<ExtraService> Services { get; set; } = new();
        public List<(DateTime Start, DateTime End)> BusyPeriods { get; set; } = new();
        public List<DiscountRule> DiscountRules { get; set; } = new();
        public List<Car> Similar { get; set; } = new();
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
    }

    /// <summary>Форма бронирования (данные клиента и параметры аренды).</summary>
    public class BookingForm
    {
        public int CarId { get; set; }

        [Display(Name = "Дата получения")]
        [DataType(DataType.Date)]
        public DateTime Start { get; set; }

        [Display(Name = "Дата возврата")]
        [DataType(DataType.Date)]
        public DateTime End { get; set; }

        [Display(Name = "Пункт получения")]
        [Range(1, int.MaxValue, ErrorMessage = "Выберите пункт получения")]
        public int PickupBranchId { get; set; }

        [Display(Name = "Пункт возврата")]
        [Range(1, int.MaxValue, ErrorMessage = "Выберите пункт возврата")]
        public int ReturnBranchId { get; set; }

        [Display(Name = "Фамилия, имя, отчество")]
        [Required(ErrorMessage = "Укажите ФИО")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "ФИО — от 5 до 100 символов")]
        public string FullName { get; set; } = "";

        [Display(Name = "Телефон")]
        [Required(ErrorMessage = "Укажите телефон")]
        [RegularExpression(@"^\+?[78][\s\-]?\(?\d{3}\)?[\s\-]?\d{3}[\s\-]?\d{2}[\s\-]?\d{2}$",
            ErrorMessage = "Формат: +7 (999) 123-45-67")]
        public string Phone { get; set; } = "";

        [Display(Name = "E-mail")]
        [Required(ErrorMessage = "Укажите e-mail")]
        [EmailAddress(ErrorMessage = "Неверный формат e-mail")]
        public string Email { get; set; } = "";

        [Display(Name = "Водительское удостоверение")]
        [Required(ErrorMessage = "Укажите номер водительского удостоверения")]
        [RegularExpression(@"^\d{2}\s?\d{2}\s?\d{6}$", ErrorMessage = "10 цифр: 77 12 345678")]
        public string DriverLicense { get; set; } = "";

        [Display(Name = "Комментарий")]
        [StringLength(500)]
        public string? Comment { get; set; }

        public List<int> ServiceIds { get; set; } = new();

        [Range(typeof(bool), "true", "true", ErrorMessage = "Необходимо согласие с условиями аренды")]
        public bool AcceptTerms { get; set; }
    }

    public class BookingPageViewModel
    {
        public BookingForm Form { get; set; } = new();
        public Car Car { get; set; } = new();
        public List<ExtraService> Services { get; set; } = new();
        public List<Branch> Branches { get; set; } = new();
        public PriceQuote? Quote { get; set; }
    }

    public class LookupViewModel
    {
        [Display(Name = "Код бронирования")]
        public string? Code { get; set; }

        [Display(Name = "Телефон")]
        public string? Phone { get; set; }

        public Booking? Booking { get; set; }
        public bool Searched { get; set; }
    }

    public class LoginViewModel
    {
        [Required(ErrorMessage = "Введите логин")]
        [Display(Name = "Логин")]
        public string Login { get; set; } = "";

        [Required(ErrorMessage = "Введите пароль")]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        public string Password { get; set; } = "";

        public string? ReturnUrl { get; set; }
    }

    public class DashboardViewModel
    {
        public DashboardStats Stats { get; set; } = new();
        public List<Booking> Upcoming { get; set; } = new();
    }

    public class CarFormViewModel
    {
        public Car Car { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<Brand> Brands { get; set; } = new();
        public bool IsNew => Car.Id == 0;

        public static readonly string[] Transmissions = { "АКПП", "МКПП" };
        public static readonly string[] Fuels = { "Бензин", "Дизель", "Гибрид", "Электро" };
        public static readonly (string Value, string Name)[] BodyTypes =
        {
            ("sedan", "Седан"), ("hatch", "Хэтчбек"), ("suv", "Кроссовер / внедорожник"),
            ("minivan", "Минивэн"), ("coupe", "Купе")
        };
    }

    /// <summary>Страница «Справочники»: пункты выдачи и правила скидок.</summary>
    public class DirectoriesViewModel
    {
        public List<Branch> Branches { get; set; } = new();
        public List<DiscountRule> DiscountRules { get; set; } = new();
        public List<ExtraService> Services { get; set; } = new();
    }

    /// <summary>Форма добавления сотрудника.</summary>
    public class EmployeeForm
    {
        [Required(ErrorMessage = "Введите логин")]
        [RegularExpression(@"^[a-zA-Z0-9_.\-]{3,30}$", ErrorMessage = "Латинские буквы, цифры, точка, дефис; 3–30 символов")]
        public string Login { get; set; } = "";

        [Required(ErrorMessage = "Введите ФИО")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "ФИО — от 5 до 100 символов")]
        public string FullName { get; set; } = "";

        public string Role { get; set; } = EmployeeRole.Manager;

        [Required(ErrorMessage = "Введите пароль")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Пароль — не короче 8 символов")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";
    }

    public class EmployeesViewModel
    {
        public List<Employee> Employees { get; set; } = new();
        public EmployeeForm Form { get; set; } = new();
        public int CurrentId { get; set; }
    }

    /// <summary>Форма постановки автомобиля на обслуживание.</summary>
    public class MaintenanceForm
    {
        public int CarId { get; set; }
        [DataType(DataType.Date)]
        public DateTime Start { get; set; } = DateTime.Today;
        [DataType(DataType.Date)]
        public DateTime End { get; set; } = DateTime.Today.AddDays(1);
        public string Kind { get; set; } = MaintenanceRecord.Kinds[0];
        [StringLength(300)]
        public string? Comment { get; set; }
    }

    public class MaintenanceViewModel
    {
        public List<MaintenanceRecord> Records { get; set; } = new();
        public List<Car> Cars { get; set; } = new();
        public MaintenanceForm Form { get; set; } = new();
    }
}
