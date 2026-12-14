using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

namespace RssApp.Rss
{
    /// <summary>
    /// Описание одной веб-страницы сайта (будущий элемент &lt;item&gt;).
    /// </summary>
    public record PageInfo(string Title, string Link, string Description, DateTime PubDate);

    /// <summary>
    /// Формирование RSS 2.0 документа через интерфейс DOM XML (XmlDocument) —
    /// так же, как в PHP-сценарии методички (DOMDocument, createElement, appendChild).
    /// </summary>
    public static class RssBuilder
    {
        public static XmlDocument Build(string siteUrl, IEnumerable<PageInfo> pages)
        {
            var dfeed = new XmlDocument();
            dfeed.AppendChild(dfeed.CreateXmlDeclaration("1.0", "utf-8", null));

            // корневой элемент <rss version="2.0">
            XmlElement erss = dfeed.CreateElement("rss");
            erss.SetAttribute("version", "2.0");
            dfeed.AppendChild(erss);

            // элемент <channel> и его обязательные дочерние элементы
            XmlElement echannel = dfeed.CreateElement("channel");
            erss.AppendChild(echannel);
            Add(dfeed, echannel, "title", "Учебный сайт Диденко А. Д. (241-363)");
            Add(dfeed, echannel, "link", siteUrl);
            Add(dfeed, echannel, "description", "Страницы сайта по курсу «Проектирование интернет-приложений»");
            Add(dfeed, echannel, "language", "ru");
            Add(dfeed, echannel, "pubDate", ToRfc822(DateTime.Now));
            Add(dfeed, echannel, "lastBuildDate", ToRfc822(DateTime.Now));
            Add(dfeed, echannel, "generator", "RssApp (ASP.NET Core, XmlDocument)");
            Add(dfeed, echannel, "ttl", "60");

            // изображение канала
            XmlElement eimage = dfeed.CreateElement("image");
            Add(dfeed, eimage, "url", siteUrl.TrimEnd('/') + "/img/rss.svg");
            Add(dfeed, eimage, "title", "Учебный сайт Диденко А. Д.");
            Add(dfeed, eimage, "link", siteUrl);
            echannel.AppendChild(eimage);

            // по одному элементу <item> на каждую страницу
            foreach (PageInfo page in pages.OrderByDescending(p => p.PubDate))
            {
                XmlElement eitem = dfeed.CreateElement("item");
                echannel.AppendChild(eitem);
                string absoluteLink = page.Link.StartsWith("http") ? page.Link : siteUrl.TrimEnd('/') + page.Link;
                Add(dfeed, eitem, "title", page.Title);
                Add(dfeed, eitem, "link", absoluteLink);
                Add(dfeed, eitem, "description", page.Description);
                Add(dfeed, eitem, "pubDate", ToRfc822(page.PubDate));
                XmlElement guid = Add(dfeed, eitem, "guid", absoluteLink);
                guid.SetAttribute("isPermaLink", "true");
            }
            return dfeed;
        }

        private static XmlElement Add(XmlDocument doc, XmlElement parent, string name, string text)
        {
            XmlElement element = doc.CreateElement(name);
            element.AppendChild(doc.CreateTextNode(text));
            parent.AppendChild(element);
            return element;
        }

        /// <summary>
        /// Дата в формате RFC 822, обязательном для RSS (аналог date('r') в PHP).
        /// </summary>
        public static string ToRfc822(DateTime date) =>
            date.ToUniversalTime().ToString("ddd, dd MMM yyyy HH:mm:ss", CultureInfo.InvariantCulture) + " GMT";

        public static string ToText(XmlDocument doc)
        {
            var settings = new XmlWriterSettings { Indent = true, Encoding = new UTF8Encoding(false) };
            using var stream = new MemoryStream();
            using (XmlWriter writer = XmlWriter.Create(stream, settings))
            {
                doc.Save(writer);
            }
            return Encoding.UTF8.GetString(stream.ToArray());
        }
    }

    /// <summary>
    /// Источники информации о страницах: файловая система или текстовый файл.
    /// </summary>
    public static class PageSource
    {
        /// <summary>
        /// Вариант 1: обход файлов *.html в папке сайта (функции работы с файловой системой).
        /// Заголовок берётся из &lt;title&gt;, описание — из &lt;meta name="description"&gt;,
        /// дата — время изменения файла.
        /// </summary>
        public static List<PageInfo> FromFileSystem(string webRoot, string folder = "site")
        {
            var result = new List<PageInfo>();
            string dir = Path.Combine(webRoot, folder);
            if (!Directory.Exists(dir)) return result;

            foreach (string file in Directory.GetFiles(dir, "*.html"))
            {
                string html = File.ReadAllText(file);
                string title = Match(html, @"<title>(.*?)</title>") ?? Path.GetFileNameWithoutExtension(file);
                string description = Match(html, @"<meta\s+name=""description""\s+content=""(.*?)""") ?? "";
                result.Add(new PageInfo(title, $"/{folder}/{Path.GetFileName(file)}", description,
                    File.GetLastWriteTime(file)));
            }
            return result;
        }

        /// <summary>
        /// Вариант 2: заранее подготовленный текстовый файл «название|адрес|описание|дата».
        /// </summary>
        public static List<PageInfo> FromTextFile(string path)
        {
            var result = new List<PageInfo>();
            if (!File.Exists(path)) return result;
            foreach (string line in File.ReadAllLines(path))
            {
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith('#')) continue;
                string[] parts = line.Split('|');
                if (parts.Length < 4) continue;
                DateTime date = DateTime.TryParseExact(parts[3].Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime d) ? d : DateTime.Today;
                result.Add(new PageInfo(parts[0].Trim(), parts[1].Trim(), parts[2].Trim(), date));
            }
            return result;
        }

        private static string? Match(string text, string pattern)
        {
            var m = Regex.Match(text, pattern, RegexOptions.IgnoreCase | RegexOptions.Singleline);
            return m.Success ? System.Net.WebUtility.HtmlDecode(m.Groups[1].Value.Trim()) : null;
        }
    }
}
