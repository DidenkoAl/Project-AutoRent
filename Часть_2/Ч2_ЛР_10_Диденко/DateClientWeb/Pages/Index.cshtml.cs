using System.ServiceModel;
using DateServiceProxy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DateClientWeb.Pages
{
    public class IndexModel : PageModel
    {
        public static readonly Dictionary<string, string> Methods = new()
        {
            ["GetDayOfWeek"] = "Название текущего дня недели",
            ["GetDayOfMonth"] = "Номер текущего дня в месяце",
            ["GetDayOfYear"] = "Номер текущего дня в году"
        };

        public IndexModel(IConfiguration configuration)
        {
            ServiceUrl = configuration["Services:DateServiceUrl"] ?? DateServiceClient.DefaultUrl;
        }

        public string ServiceUrl { get; }

        [BindProperty]
        public string? Method { get; set; } = "GetDayOfWeek";

        public string? Answer { get; private set; }
        public string? Error { get; private set; }

        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (Method == null || !Methods.ContainsKey(Method))
            {
                Error = "Выберите метод веб-службы";
                return;
            }

            // создание объекта, связанного с веб-службой (как localhost.Service w = new localhost.Service())
            var client = new DateServiceClient(ServiceUrl);
            try
            {
                // выбор подходящей функции веб-службы
                Answer = Method switch
                {
                    "GetDayOfWeek" => client.GetDayOfWeek(),
                    "GetDayOfMonth" => client.GetDayOfMonth().ToString(),
                    "GetDayOfYear" => client.GetDayOfYear().ToString(),
                    _ => null
                };
                client.Close();
            }
            catch (EndpointNotFoundException)
            {
                client.Abort();
                Error = "Служба не отвечает. Запустите её командой: cd DateWebService && dotnet run";
            }
            catch (CommunicationException ex)
            {
                client.Abort();
                Error = "Ошибка обмена с веб-службой: " + ex.Message;
            }
            catch (TimeoutException ex)
            {
                client.Abort();
                Error = "Превышено время ожидания: " + ex.Message;
            }
        }
    }
}
