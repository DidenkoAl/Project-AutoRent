using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Html;

namespace AutoRent.Services
{
    /// <summary>
    /// Иллюстрация автомобиля (вид сбоку) в формате SVG по типу кузова и цвету.
    /// Используется вместо фотографий: изображение строится прямо в разметке страницы.
    /// </summary>
    public static class CarArt
    {
        private record CarShape(string Body, string Windows, (int X, int Y, int R)[] Wheels);

        private static readonly Dictionary<string, CarShape> Shapes = new()
        {
            ["sedan"] = new CarShape(
                "M18,98 C16,84 26,77 44,75 L92,70 C108,52 128,44 150,43 L198,43 C222,44 238,56 252,68 L288,73 C303,76 308,86 307,97 L307,104 C307,109 303,111 298,111 L24,111 C20,111 18,108 18,104 Z",
                "M102,69 C116,55 132,49 150,49 L170,49 L170,69 Z M178,49 L198,49 C216,50 230,58 242,69 L178,69 Z",
                new[] { (80, 111, 21), (250, 111, 21) }),
            ["hatch"] = new CarShape(
                "M22,98 C20,84 30,77 48,75 L96,69 C112,50 132,41 156,40 L226,40 C246,41 258,52 268,68 L286,74 C298,78 300,88 300,98 L300,104 C300,109 296,111 291,111 L28,111 C24,111 22,108 22,104 Z",
                "M106,68 C120,53 136,47 156,47 L178,47 L178,68 Z M186,47 L224,47 C240,48 250,56 256,68 L186,68 Z",
                new[] { (82, 111, 21), (244, 111, 21) }),
            ["suv"] = new CarShape(
                "M16,96 C14,80 24,72 42,70 L82,64 C96,44 112,32 138,31 L226,31 C250,32 262,44 274,62 L292,66 C306,70 310,82 309,94 L309,102 C309,108 305,110 300,110 L22,110 C18,110 16,107 16,102 Z",
                "M92,63 C104,46 118,38 138,38 L172,38 L172,63 Z M180,38 L224,38 C242,39 252,48 262,63 L180,63 Z",
                new[] { (78, 110, 24), (252, 110, 24) }),
            ["minivan"] = new CarShape(
                "M18,98 C16,80 26,70 44,66 L70,40 C80,30 92,27 108,27 L268,27 C286,27 296,36 300,52 L306,80 C309,90 309,96 308,100 L308,104 C308,109 304,111 299,111 L24,111 C20,111 18,108 18,104 Z",
                "M80,62 L98,40 C104,35 108,34 116,34 L150,34 L150,62 Z M158,34 L214,34 L214,62 L158,62 Z M222,34 L268,34 C282,34 288,40 291,52 L294,62 L222,62 Z",
                new[] { (78, 111, 21), (252, 111, 21) }),
            ["coupe"] = new CarShape(
                "M14,100 C12,88 22,82 42,80 L104,73 C124,56 146,50 168,50 L206,50 C228,51 244,60 260,72 L294,78 C308,81 312,90 311,99 L311,105 C311,109 307,111 302,111 L20,111 C16,111 14,108 14,104 Z",
                "M116,72 C130,60 148,55 168,55 L184,55 L184,72 Z M192,55 L206,55 C222,56 236,63 248,72 L192,72 Z",
                new[] { (82, 111, 21), (252, 111, 21) }),
        };

        private static readonly HashSet<string> LightColors = new(StringComparer.OrdinalIgnoreCase)
        {
            "#E5E7EB", "#F3F4F6", "#F8FAFC", "#FFFFFF"
        };

        public static IHtmlContent Svg(string? bodyType, string? color, string cssClass = "car-art")
        {
            string body = bodyType != null && Shapes.ContainsKey(bodyType) ? bodyType : "sedan";
            string fill = string.IsNullOrWhiteSpace(color) ? "#2563EB" : color;
            CarShape shape = Shapes[body];
            string stroke = LightColors.Contains(fill) ? " stroke=\"#94A3B8\" stroke-width=\"1.5\"" : "";
            string group = body == "minivan" ? "<g transform=\"translate(324,0) scale(-1,1)\">" : "<g>";

            var sb = new StringBuilder();
            sb.Append($"<svg class=\"{cssClass}\" xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 320 136\" role=\"img\" aria-label=\"Автомобиль\">");
            sb.Append("<ellipse cx=\"164\" cy=\"128\" rx=\"140\" ry=\"6\" fill=\"#000\" opacity=\"0.12\"/>");
            sb.Append(group);
            sb.Append($"<path d=\"{shape.Body}\" fill=\"{fill}\"{stroke}/>");
            sb.Append($"<path d=\"{shape.Windows}\" fill=\"#BFDBFE\" opacity=\"0.92\"/>");
            foreach (var (x, y, r) in shape.Wheels)
            {
                string inner = (r * 0.48).ToString("0.#", CultureInfo.InvariantCulture);
                string hub = (r * 0.16).ToString("0.#", CultureInfo.InvariantCulture);
                sb.Append($"<circle cx=\"{x}\" cy=\"{y}\" r=\"{r}\" fill=\"#1F2937\"/>");
                sb.Append($"<circle cx=\"{x}\" cy=\"{y}\" r=\"{inner}\" fill=\"#9CA3AF\"/>");
                sb.Append($"<circle cx=\"{x}\" cy=\"{y}\" r=\"{hub}\" fill=\"#4B5563\"/>");
            }
            sb.Append("</g>");
            sb.Append(body == "minivan"
                ? "<rect x=\"294\" y=\"84\" width=\"10\" height=\"7\" rx=\"2\" fill=\"#FDE68A\"/>"
                : "<rect x=\"292\" y=\"84\" width=\"12\" height=\"6\" rx=\"2\" fill=\"#FDE68A\"/>");
            sb.Append("<rect x=\"20\" y=\"86\" width=\"9\" height=\"6\" rx=\"2\" fill=\"#F87171\"/>");
            sb.Append("</svg>");
            return new HtmlString(sb.ToString());
        }
    }
}
