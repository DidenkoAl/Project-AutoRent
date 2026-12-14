using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PhoneValidationApp.Models;

namespace PhoneValidationApp.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public PhoneForm Form { get; set; } = new();

        public bool Submitted { get; private set; }
        public bool IsValid { get; private set; }
        public string DigitsOnly { get; private set; } = "";
        public string CountryCode { get; private set; } = "";

        public static readonly string[] Examples =
        {
            "+7 (999) 123-45-67", "+79991234567", "+1 212 555 0100", "+44 20 7946 0958",
            "89991234567", "+7 99", "+0 123 456 789", "+7 (999 123-45-67"
        };

        public static bool Check(string phone) =>
            Regex.IsMatch(phone, PhoneForm.InternationalPhonePattern);

        public void OnGet()
        {
        }

        // Обработка отправки формы (аналог обработчика Button_Click + Page.IsValid)
        public IActionResult OnPost()
        {
            Submitted = true;
            IsValid = ModelState.IsValid;   // серверная проверка всех атрибутов
            if (IsValid)
            {
                DigitsOnly = new string(Form.Phone.Where(char.IsDigit).ToArray());
                // код страны — цифры сразу после «+» до первого разделителя (не более 3)
                Match m = Regex.Match(Form.Phone, @"^\+(\d{1,3})");
                CountryCode = m.Success ? m.Groups[1].Value : "";
            }
            return Page();
        }
    }
}
