using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ServerVariablesApp.Pages
{
    // Класс модели страницы — аналог code-behind класса _Default : System.Web.UI.Page
    public class IndexModel : PageModel
    {
        public DateTime LoadedAt { get; private set; }

        // OnGet вызывается при загрузке страницы (аналог Page_Load)
        public void OnGet()
        {
            LoadedAt = DateTime.Now;
        }
    }
}
