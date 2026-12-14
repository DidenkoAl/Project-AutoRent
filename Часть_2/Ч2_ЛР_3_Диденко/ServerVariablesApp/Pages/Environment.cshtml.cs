using System.Collections;
using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ServerVariablesApp.Pages
{
    public class EnvironmentModel : PageModel
    {
        public SortedDictionary<string, string> Variables { get; private set; } = new();
        public string MachineName { get; private set; } = "";
        public string OsDescription { get; private set; } = "";

        public void OnGet()
        {
            MachineName = System.Environment.MachineName;
            OsDescription = RuntimeInformation.OSDescription;

            foreach (DictionaryEntry entry in System.Environment.GetEnvironmentVariables())
            {
                string name = entry.Key.ToString() ?? "";
                string value = entry.Value?.ToString() ?? "";
                Variables[name] = ServerVariablesApp.ServerVariables.Mask(name, value);
            }
        }
    }
}
