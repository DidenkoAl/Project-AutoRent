using Microsoft.AspNetCore.Mvc.RazorPages;
using RssApp.Rss;

namespace RssApp.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IWebHostEnvironment _env;

        public IndexModel(IWebHostEnvironment env)
        {
            _env = env;
        }

        public List<PageInfo> Pages { get; private set; } = new();
        public string RssText { get; private set; } = "";

        public void OnGet()
        {
            Pages = PageSource.FromFileSystem(_env.WebRootPath);
            var doc = RssBuilder.Build($"{Request.Scheme}://{Request.Host}/", Pages);
            RssText = RssBuilder.ToText(doc);
        }
    }
}
