# Лабораторная работа 3 (часть 2). Основы разработки веб-приложений с помощью ASP.NET

**Выполнил:** Диденко Александр Дмитриевич, группа 241-363

**Контрольное задание:** ASP.NET-приложение, выводящее список всех переменных окружения веб-сервера.

> Web Forms (`.aspx`) и ASMX-службы работают только в .NET Framework на Windows. Работа выполнена на macOS, поэтому вместо них используется ASP.NET Core 8 (Razor Pages). Страница `.cshtml` соответствует `.aspx`, класс `PageModel` (`.cshtml.cs`) — code-behind, тег-хелперы — серверным элементам управления.

## Страницы
- `/` — пример из методички: «Hello! I am …» с переменной HTTP_USER_AGENT; время загрузки вычисляется в `OnGet` (аналог `Page_Load`).
- `/ServerVariables` — таблица переменных сервера в стиле `Request.ServerVariables`: REQUEST_METHOD, SERVER_NAME, SERVER_PORT, QUERY_STRING, REMOTE_ADDR, HTTP_* для каждого заголовка и др. В ASP.NET Core такой коллекции нет, она собирается из `HttpContext` (класс `ServerVariables`).
- `/servervariables-raw` — тот же список, сформированный кодом из методички: перебор ключей (`AllKeys`), `StringBuilder`, вывод через `Response.WriteAsync` (аналог `Response.Write`).
- `/Environment` — переменные окружения процесса веб-сервера (`Environment.GetEnvironmentVariables()`). Значения с ключами, токенами и паролями скрываются.

## Запуск
```
cd ServerVariablesApp
dotnet run
```
Открыть http://localhost:5030
