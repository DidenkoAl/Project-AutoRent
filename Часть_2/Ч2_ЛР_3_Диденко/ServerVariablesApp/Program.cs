// Лабораторная работа 3 (часть 2). Основы разработки веб-приложений с помощью ASP.NET.
// Аналог проекта ASP.NET Web Application (Web Forms) на ASP.NET Core Razor Pages:
// Web Forms работают только в .NET Framework на Windows, а Razor Pages — на macOS.
// Страница .cshtml соответствует .aspx, а класс PageModel (.cshtml.cs) — code-behind (.aspx.cs).
// Выполнил: Диденко А. Д., группа 241-363

using System.Text;
using ServerVariablesApp;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();

var app = builder.Build();
app.UseStaticFiles();
app.MapRazorPages();

// Вариант «как в методичке»: ответ формируется вручную через StringBuilder и Response.Write
// (в ASP.NET Core — Response.WriteAsync). Адрес: /servervariables-raw
app.MapGet("/servervariables-raw", async (HttpContext context) =>
{
    SortedDictionary<string, string> variables = ServerVariables.Collect(context);
    string[] rkeys = variables.Keys.ToArray();               // аналог ServerVariables.AllKeys
    var output = new StringBuilder();
    output.Append("<html><head><meta charset=\"utf-8\"><title>Server variables</title></head><body>");
    foreach (string rkey in rkeys)
    {
        output.Append(rkey + "=" + System.Net.WebUtility.HtmlEncode(variables[rkey]) + "<br>");
    }
    output.Append("</body></html>");
    context.Response.ContentType = "text/html; charset=utf-8";
    await context.Response.WriteAsync(output.ToString());
});

app.Run();
