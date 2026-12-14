using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RssApp.Pages
{
    public record FeedItem(string Title, string Link, string Description, string PubDate);
    public record Feed(string Title, string Link, string Description, List<FeedItem> Items);

    /// <summary>
    /// Простой RSS-ридер: загружает поток по HTTP и разбирает его методами XML DOM.
    /// </summary>
    public class ReaderModel : PageModel
    {
        private readonly IHttpClientFactory _httpFactory;

        public ReaderModel(IHttpClientFactory httpFactory)
        {
            _httpFactory = httpFactory;
        }

        [BindProperty(SupportsGet = true)]
        public string? Url { get; set; }

        public Feed? Feed { get; private set; }
        public string? Error { get; private set; }

        public string LocalFeed(string path) => $"{Request.Scheme}://{Request.Host}{path}";

        public async Task OnGetAsync()
        {
            if (string.IsNullOrWhiteSpace(Url))
            {
                Url = LocalFeed("/rss.xml");
            }
            if (!Uri.TryCreate(Url, UriKind.Absolute, out Uri? uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                Error = "Укажите адрес, начинающийся с http:// или https://";
                return;
            }

            try
            {
                HttpClient http = _httpFactory.CreateClient();
                http.Timeout = TimeSpan.FromSeconds(10);
                string xml = await http.GetStringAsync(uri);

                var doc = new XmlDocument();
                doc.LoadXml(xml);
                XmlNode? channel = doc.SelectSingleNode("/rss/channel");
                if (channel == null)
                {
                    Error = "Документ не является RSS 2.0 (нет элемента rss/channel)";
                    return;
                }

                var items = new List<FeedItem>();
                foreach (XmlNode item in channel.SelectNodes("item")!)
                {
                    items.Add(new FeedItem(
                        Text(item, "title"),
                        Text(item, "link"),
                        StripTags(Text(item, "description")),
                        Text(item, "pubDate")));
                }
                Feed = new Feed(Text(channel, "title"), Text(channel, "link"), Text(channel, "description"), items);
            }
            catch (HttpRequestException ex)
            {
                Error = "Не удалось загрузить поток: " + ex.Message;
            }
            catch (TaskCanceledException)
            {
                Error = "Превышено время ожидания ответа";
            }
            catch (XmlException ex)
            {
                Error = "Ошибка разбора XML: " + ex.Message;
            }
        }

        private static string Text(XmlNode node, string name) => node.SelectSingleNode(name)?.InnerText ?? "";

        private static string StripTags(string html)
        {
            string text = Regex.Replace(html, "<.*?>", " ");
            text = System.Net.WebUtility.HtmlDecode(text).Trim();
            return text.Length > 300 ? text[..300] + "…" : text;
        }
    }
}
