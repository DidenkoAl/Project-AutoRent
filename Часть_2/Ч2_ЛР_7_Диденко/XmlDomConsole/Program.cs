// Лабораторная работа 7 (часть 2). Обработка XML документа с помощью XML DOM на C#.
// Тот же контрольный пример, что и в web/*.html, но средствами .NET (класс XmlDocument):
// 1) формируется HTML-страница с таблицей «номер — студент — оценка»;
// 2) цифровые оценки заменяются словесными и сохраняется изменённый XML.
// Выполнил: Диденко А. Д., группа 241-363

using System.Text;
using System.Xml;

namespace XmlDomConsole
{
    internal class Program
    {
        static readonly Dictionary<string, string> Words = new()
        {
            ["5"] = "excellent",
            ["4"] = "good",
            ["3"] = "satisfactory",
            ["2"] = "unsatisfactory"
        };

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            string xmlPath = args.Length > 0
                ? args[0]
                : Path.Combine(AppContext.BaseDirectory, "gradeReport.xml");

            var doc = new XmlDocument();
            doc.Load(xmlPath);
            XmlElement root = doc.DocumentElement!;

            // --- Задание 1: HTML-таблица ---
            string html = BuildHtml(doc);
            string htmlPath = Path.Combine(Directory.GetCurrentDirectory(), "result_table.html");
            File.WriteAllText(htmlPath, html, Encoding.UTF8);
            Console.WriteLine($"Ведомость №{root.GetAttribute("id")}, {Text(root, "subject")}");
            PrintRecords(doc);
            Console.WriteLine($"HTML-страница сохранена: {htmlPath}");
            Console.WriteLine();

            // --- Задание 2: замена оценок ---
            XmlNodeList grades = doc.GetElementsByTagName("grade");
            foreach (XmlNode grade in grades)
            {
                XmlNode? textNode = grade.FirstChild;          // текстовый узел внутри <grade>
                if (textNode != null && Words.TryGetValue(textNode.Value!.Trim(), out string? word))
                {
                    textNode.Value = word;                       // изменение nodeValue
                }
            }
            Console.WriteLine("После замены оценок словами:");
            PrintRecords(doc);

            string newXmlPath = Path.Combine(Directory.GetCurrentDirectory(), "gradeReport_words.xml");
            doc.Save(newXmlPath);
            Console.WriteLine($"Изменённый XML сохранён: {newXmlPath}");
        }

        static string Text(XmlNode parent, string tag) =>
            parent.SelectSingleNode(tag)?.InnerText ?? "";

        static void PrintRecords(XmlDocument doc)
        {
            Console.WriteLine($"{"Номер",-6} {"Студент",-12} Оценка");
            foreach (XmlElement rec in doc.GetElementsByTagName("gradeRecord"))
            {
                Console.WriteLine($"{rec.GetAttribute("id"),-6} {Text(rec, "student"),-12} {Text(rec, "grade")}");
            }
        }

        static string BuildHtml(XmlDocument doc)
        {
            XmlElement root = doc.DocumentElement!;
            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html><html lang=\"ru\"><head><meta charset=\"UTF-8\">");
            sb.AppendLine("<title>Экзаменационная ведомость</title>");
            sb.AppendLine("<style>table{border-collapse:collapse}th,td{border:1px solid #999;padding:4px 10px}</style>");
            sb.AppendLine("</head><body>");
            sb.AppendLine($"<h2>Ведомость №{root.GetAttribute("id")} от {Text(root, "date")}</h2>");
            sb.AppendLine($"<p>Дисциплина: {Text(root, "subject")}<br>Экзаменатор: {Text(root, "examiner")}</p>");
            sb.AppendLine("<table><tr><th>Номер</th><th>Студент</th><th>Оценка</th></tr>");
            foreach (XmlElement rec in doc.GetElementsByTagName("gradeRecord"))
            {
                sb.AppendLine($"<tr><td>{rec.GetAttribute("id")}</td><td>{Text(rec, "student")}</td>" +
                              $"<td>{Text(rec, "grade")}</td></tr>");
            }
            sb.AppendLine("</table></body></html>");
            return sb.ToString();
        }
    }
}
