using Microsoft.AspNetCore.Http.Features;

namespace ServerVariablesApp
{
    /// <summary>
    /// В классическом ASP.NET есть коллекция Request.ServerVariables (переменные сервера IIS
    /// в стиле CGI: REQUEST_METHOD, SERVER_PORT, HTTP_USER_AGENT и т. д.).
    /// В ASP.NET Core такой коллекции нет, поэтому она собирается из свойств HttpContext.
    /// </summary>
    public static class ServerVariables
    {
        public static SortedDictionary<string, string> Collect(HttpContext context)
        {
            HttpRequest request = context.Request;
            ConnectionInfo connection = context.Connection;
            var vars = new SortedDictionary<string, string>(StringComparer.Ordinal)
            {
                ["REQUEST_METHOD"] = request.Method,
                ["SERVER_PROTOCOL"] = request.Protocol,
                ["SERVER_NAME"] = request.Host.Host,
                ["SERVER_PORT"] = (request.Host.Port ?? connection.LocalPort).ToString(),
                ["HTTPS"] = request.IsHttps ? "on" : "off",
                ["URL"] = request.Path.ToString(),
                ["PATH_INFO"] = request.Path.ToString(),
                ["PATH_BASE"] = request.PathBase.ToString(),
                ["QUERY_STRING"] = request.QueryString.HasValue ? request.QueryString.Value!.TrimStart('?') : "",
                ["REMOTE_ADDR"] = connection.RemoteIpAddress?.ToString() ?? "",
                ["REMOTE_PORT"] = connection.RemotePort.ToString(),
                ["LOCAL_ADDR"] = connection.LocalIpAddress?.ToString() ?? "",
                ["CONTENT_TYPE"] = request.ContentType ?? "",
                ["CONTENT_LENGTH"] = request.ContentLength?.ToString() ?? "0",
                ["SERVER_SOFTWARE"] = "Kestrel (ASP.NET Core " + Environment.Version + ")",
                ["APPL_PHYSICAL_PATH"] = AppContext.BaseDirectory,
                ["ALL_HTTP"] = string.Join("; ", request.Headers.Select(h => h.Key + ": " + h.Value))
            };

            // Если приложение запущено под IIS, доступны настоящие серверные переменные
            var iisVariables = context.Features.Get<IServerVariablesFeature>();
            if (iisVariables != null && iisVariables["SERVER_SOFTWARE"] is string iisName)
            {
                vars["SERVER_SOFTWARE"] = iisName;
            }

            // Каждый заголовок запроса — переменная HTTP_<ИМЯ> (User-Agent -> HTTP_USER_AGENT)
            foreach (var header in request.Headers)
            {
                string key = "HTTP_" + header.Key.ToUpperInvariant().Replace('-', '_');
                vars[key] = header.Value.ToString();
            }
            return vars;
        }

        /// <summary>
        /// Скрывает значения переменных, похожих на секреты (ключи, токены, пароли).
        /// </summary>
        public static string Mask(string name, string value)
        {
            string upper = name.ToUpperInvariant();
            string[] secretMarkers = { "KEY", "TOKEN", "SECRET", "PASSWORD", "PASSWD", "CREDENTIAL" };
            return secretMarkers.Any(marker => upper.Contains(marker)) ? "******** (скрыто)" : value;
        }
    }
}
