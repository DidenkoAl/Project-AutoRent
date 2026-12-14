using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ServerVariablesApp.Pages
{
    public class ServerVariablesModel : PageModel
    {
        public SortedDictionary<string, string> Variables { get; private set; } = new();

        public void OnGet()
        {
            Variables = ServerVariablesApp.ServerVariables.Collect(HttpContext);
        }
    }
}
