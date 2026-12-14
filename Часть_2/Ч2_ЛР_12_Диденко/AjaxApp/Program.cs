// Лабораторная работа 12 (часть 2). Асинхронное взаимодействие браузера с сервером (AJAX).
// Серверная часть на ASP.NET Core вместо PHP-сценариев методички:
//   /api/hint?q=...                 — подсказки по названию автомобильной марки (аналог ghint.php)
//   /api/calc?a=..&b=..&op=add      — калькулятор для четырёх арифметических операций
// Клиентская часть — JavaScript с объектом XMLHttpRequest (wwwroot/js).
// Выполнил: Диденко А. Д., группа 241-363

using AjaxApp;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
var app = builder.Build();

// список марок автомобилей для подсказок (массив $a[] в ghint.php)
string[] brands =
{
    "Audi", "BMW", "Bentley", "Chevrolet", "Citroen", "Daewoo", "Exeed", "Ferrari", "Fiat", "Ford",
    "Geely", "Haval", "Honda", "Hyundai", "Infiniti", "Jaguar", "Jeep", "Kia", "Lada", "Land Rover",
    "Lexus", "Mazda", "Mercedes-Benz", "Mitsubishi", "Nissan", "Opel", "Peugeot", "Porsche", "Renault",
    "Skoda", "Subaru", "Suzuki", "Tank", "Tesla", "Toyota", "Volkswagen", "Volvo", "ГАЗ", "УАЗ", "Москвич"
};

// подсказки: марки, начинающиеся с введённых символов
app.MapGet("/api/hint", (string? q) =>
{
    if (string.IsNullOrWhiteSpace(q)) return Results.Text("");
    var hints = brands.Where(b => b.StartsWith(q.Trim(), StringComparison.OrdinalIgnoreCase)).ToArray();
    // возврат строки "нет вариантов", если соответствий не найдено
    return Results.Text(hints.Length == 0 ? "нет вариантов" : string.Join(", ", hints),
        "text/plain; charset=utf-8");
});

// калькулятор: результат возвращается обычным текстом (xmlHttp.responseText)
app.MapGet("/api/calc", (string? a, string? b, string? op) =>
{
    if (!Calculator.TryParse(a, out double x) || !Calculator.TryParse(b, out double y))
    {
        return Results.Text("Ошибка: введите два числа", "text/plain; charset=utf-8");
    }
    var (ok, value, message) = Calculator.Calculate(x, y, op);
    string text = ok
        ? $"{Calculator.Format(x)} {Calculator.Symbol(op)} {Calculator.Format(y)} = {Calculator.Format(value)}"
        : "Ошибка: " + message;
    return Results.Text(text, "text/plain; charset=utf-8");
});

app.UseStaticFiles();
app.MapRazorPages();
app.Run();
