using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PhoneValidationApp.Pages
{
    public class TaxiOrder
    {
        [Display(Name = "Пассажир")]
        [Required(ErrorMessage = "Укажите пассажира")]
        public string Passenger { get; set; } = "";

        [Display(Name = "Тариф")]
        public string Tariff { get; set; } = "Комфорт";

        [Display(Name = "Количество мест")]
        [Range(1, 6, ErrorMessage = "Количество мест — от 1 до 6")]
        public int Seats { get; set; } = 1;

        public string Payment { get; set; } = "Карта";

        [Display(Name = "Дата поездки")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;

        public bool ChildSeat { get; set; }

        [Display(Name = "E-mail")]
        [Required(ErrorMessage = "Укажите e-mail")]
        [EmailAddress(ErrorMessage = "Неверный формат e-mail")]
        public string Email { get; set; } = "";

        [Display(Name = "Повторите e-mail")]
        [Compare(nameof(Email), ErrorMessage = "E-mail не совпадает")]
        public string EmailConfirm { get; set; } = "";

        [Display(Name = "Комментарий")]
        public string? Comment { get; set; }
    }

    public class ControlsModel : PageModel
    {
        [BindProperty]
        public TaxiOrder Order { get; set; } = new();

        public string? Result { get; private set; }

        public List<SelectListItem> Tariffs { get; } = new()
        {
            new SelectListItem("Эконом", "Эконом"),
            new SelectListItem("Комфорт", "Комфорт"),
            new SelectListItem("Бизнес", "Бизнес")
        };

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (Order.Date < DateTime.Today)
            {
                // собственная проверка (аналог CustomValidator)
                ModelState.AddModelError("Order.Date", "Дата поездки не может быть в прошлом");
            }
            if (!ModelState.IsValid)
            {
                return Page();
            }
            Result = $"{Order.Passenger}: тариф «{Order.Tariff}», мест — {Order.Seats}, " +
                     $"оплата — {Order.Payment.ToLower()}, дата — {Order.Date:dd.MM.yyyy}" +
                     (Order.ChildSeat ? ", с детским креслом" : "") +
                     (string.IsNullOrWhiteSpace(Order.Comment) ? "" : $". Комментарий: {Order.Comment}");
            return Page();
        }
    }
}
