# Лабораторная работа 4 (часть 2). Серверные элементы управления ASP.NET

**Выполнил:** Диденко Александр Дмитриевич, группа 241-363

**Контрольное задание:** веб-приложение для ввода международного телефонного номера с проверкой элементом `<asp:RegularExpressionValidator>`.

> Web Forms (`.aspx`) и ASMX-службы работают только в .NET Framework на Windows. Работа выполнена на macOS, поэтому вместо них используется ASP.NET Core 8 (Razor Pages). Страница `.cshtml` соответствует `.aspx`, класс `PageModel` (`.cshtml.cs`) — code-behind, тег-хелперы — серверным элементам управления.

## Что сделано
- `Models/PhoneForm.cs` — поле `Phone` с атрибутами `[Required]` и `[RegularExpression]` (аналоги RequiredFieldValidator и RegularExpressionValidator).
- Шаблон номера: «+», код страны 1–3 цифры, далее группы цифр через пробел или дефис, код города можно взять в скобки; всего 8–15 цифр (стандарт E.164). Подходят `+7 (999) 123-45-67`, `+79991234567`, `+1 212 555 0100`; не подходят `89991234567`, `+7 99`.
- Проверка идёт и в браузере (jQuery Validation), и на сервере (`ModelState.IsValid`). Флажок на странице отключает проверку в браузере, чтобы показать серверную.
- `/Controls` — другие элементы управления: TextBox, DropDownList, RadioButton, CheckBox, Calendar (дата), а также RangeValidator, CompareValidator, ValidationSummary и собственная проверка (аналог CustomValidator).

## Запуск
```
cd PhoneValidationApp
dotnet run
```
Открыть http://localhost:5040
