using System.ServiceModel;
using DateServiceProxy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DateClientWeb.Pages
{
    public class CalcModel : PageModel
    {
        private readonly string _url;

        public CalcModel(IConfiguration configuration)
        {
            _url = configuration["Services:CalcServiceUrl"] ?? CalcServiceClient.DefaultUrl;
        }

        [BindProperty] public int Operand { get; set; } = 255;
        [BindProperty] public int NumBase { get; set; } = 16;

        public string Answer { get; private set; } = "no result";
        public bool IsError { get; private set; }

        public void OnGet()
        {
        }

        // обработка нажатия кнопки Convert (button1_Click в методичке)
        public void OnPost()
        {
            var w = new CalcServiceClient(_url);
            try
            {
                Answer = NumBase switch
                {
                    2 => w.Binary(Operand),
                    8 => w.Octal(Operand),
                    16 => w.Hexadecimal(Operand),
                    _ => "base is undefined"
                };
                w.Close();
            }
            catch (CommunicationException ex)
            {
                w.Abort();
                IsError = true;
                Answer = "Служба недоступна: " + ex.Message;
            }
        }
    }
}
