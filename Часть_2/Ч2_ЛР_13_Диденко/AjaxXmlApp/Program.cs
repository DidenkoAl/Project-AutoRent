// Лабораторная работа 13 (часть 2). AJAX: асинхронный обмен данными в формате XML.
// Тот же калькулятор, что в ЛР 12, но:
//   POST /api/calc.xml   — данные формы передаются методом POST, ответ — XML-документ,
//                          который клиент разбирает через xmlHttp.responseXML (буква X в AJAX);
//   POST /api/calc.json  — современный вариант: fetch() и ответ в JSON.
// Сервер хранит историю вычислений (GET /api/history.xml).
// Выполнил: Диденко А. Д., группа 241-363

using System.Collections.Concurrent;
using System.Xml.Linq;
using AjaxXmlApp;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
var app = builder.Build();

var history = new ConcurrentQueue<XElement>();

// разбор полей формы (application/x-www-form-urlencoded)
static (bool ok, double a, double b, string op) ReadForm(IFormCollection form)
{
    bool ok = Calculator.TryParse(form["a"], out double a) & Calculator.TryParse(form["b"], out double b);
    return (ok, a, b, form["op"].ToString());
}

app.MapPost("/api/calc.xml", async (HttpRequest request) =>
{
    IFormCollection form = await request.ReadFormAsync();
    var (parsed, a, b, op) = ReadForm(form);

    XElement result;
    if (!parsed)
    {
        result = new XElement("result", new XElement("error", "Введите два числа"));
    }
    else
    {
        var (ok, value, message) = Calculator.Calculate(a, b, op);
        result = new XElement("result",
            new XElement("a", Calculator.Format(a)),
            new XElement("b", Calculator.Format(b)),
            new XElement("op", op),
            new XElement("symbol", Calculator.Symbol(op)),
            ok ? new XElement("value", Calculator.Format(value)) : new XElement("error", message),
            new XElement("time", DateTime.Now.ToString("HH:mm:ss")));
        if (ok)
        {
            history.Enqueue(new XElement(result));
            while (history.Count > 10) history.TryDequeue(out _);
        }
    }
    var doc = new XDocument(new XDeclaration("1.0", "utf-8", null), result);
    return Results.Text(doc.Declaration + "\n" + doc.Root, "application/xml; charset=utf-8");
});

app.MapGet("/api/history.xml", () =>
{
    var doc = new XElement("history", history.Reverse());
    return Results.Text("<?xml version=\"1.0\" encoding=\"utf-8\"?>\n" + doc, "application/xml; charset=utf-8");
});

app.MapPost("/api/calc.json", async (HttpRequest request) =>
{
    IFormCollection form = await request.ReadFormAsync();
    var (parsed, a, b, op) = ReadForm(form);
    if (!parsed) return Results.Json(new { ok = false, error = "Введите два числа" });
    var (ok, value, message) = Calculator.Calculate(a, b, op);
    return ok
        ? Results.Json(new { ok = true, expression = $"{Calculator.Format(a)} {Calculator.Symbol(op)} {Calculator.Format(b)}", value = Calculator.Format(value) })
        : Results.Json(new { ok = false, error = message });
});

app.UseStaticFiles();
app.MapRazorPages();
app.Run();
