using DateWebService.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DateWebService.Pages
{
    public class IndexModel : PageModel
    {
        private static readonly string[] DateOperations = { "GetDayOfWeek", "GetDayOfMonth", "GetDayOfYear" };
        private static readonly string[] CalcOperations = { "Binary", "Octal", "Hexadecimal" };
        private readonly IHttpClientFactory _httpFactory;

        public IndexModel(IHttpClientFactory httpFactory)
        {
            _httpFactory = httpFactory;
        }

        public SoapCallResult? Result { get; private set; }
        public string? Operation { get; private set; }
        public string? Error { get; private set; }
        public int X { get; private set; } = 2026;

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostDateAsync(string op)
        {
            if (!DateOperations.Contains(op)) return BadRequest();
            await Invoke("/DateService.asmx", "IDateService", op, null);
            return Page();
        }

        public async Task<IActionResult> OnPostCalcAsync(string op, int x)
        {
            if (!CalcOperations.Contains(op)) return BadRequest();
            X = x;
            await Invoke("/CalcService.asmx", "ICalcService", op,
                new Dictionary<string, string> { ["x"] = x.ToString() });
            return Page();
        }

        private async Task Invoke(string path, string contract, string op, IDictionary<string, string>? args)
        {
            Operation = op;
            string url = $"{Request.Scheme}://{Request.Host}{path}";
            try
            {
                var client = new SoapTestClient(_httpFactory.CreateClient());
                Result = await client.CallAsync(url, contract, op, args);
            }
            catch (HttpRequestException ex)
            {
                Error = "Служба недоступна: " + ex.Message;
            }
        }
    }
}
