using System.ComponentModel.DataAnnotations;

namespace PhoneValidationApp.Models
{
    /// <summary>
    /// Данные формы. Атрибуты проверки играют роль валидаторов Web Forms.
    /// </summary>
    public class PhoneForm
    {
        /// <summary>
        /// Международный формат: «+», код страны (1–3 цифры, не с нуля), далее группы цифр,
        /// разделённые пробелом или дефисом; код города можно взять в скобки.
        /// Всего от 8 до 15 цифр (рекомендация ITU-T E.164).
        /// Примеры: +7 (999) 123-45-67, +1 212 555 0100, +44 20 7946 0958, +79991234567
        /// </summary>
        public const string InternationalPhonePattern =
            @"^(?=(?:\D*\d){8,15}\D*$)\+[1-9]\d{0,2}[ -]?(\(\d{1,4}\)|\d{1,4})([ -]?\d{1,4}){1,5}$";

        [Display(Name = "Имя")]
        [Required(ErrorMessage = "Введите имя")]
        [StringLength(60, ErrorMessage = "Имя не длиннее 60 символов")]
        public string Name { get; set; } = "";

        [Display(Name = "Международный номер телефона")]
        [Required(ErrorMessage = "Введите номер телефона")]
        [RegularExpression(InternationalPhonePattern,
            ErrorMessage = "Номер должен быть в международном формате: +7 (999) 123-45-67")]
        public string Phone { get; set; } = "";
    }
}
