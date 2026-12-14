using System.Text;
using System.Xml.Linq;

namespace DateWebService.Services
{
    /// <summary>
    /// Результат тестового вызова: сам SOAP-запрос, ответ и извлечённое значение.
    /// </summary>
    public record SoapCallResult(string RequestXml, string ResponseXml, string? Value, int StatusCode);

    /// <summary>
    /// Отправляет «сырой» SOAP 1.1 запрос к службе — так же, как это делала
    /// тестовая страница ASMX-службы. Нужен, чтобы увидеть обмен XML-сообщениями.
    /// </summary>
    public class SoapTestClient
    {
        private const string Ns = "http://tempuri.org/";
        private static readonly XNamespace SoapEnv = "http://schemas.xmlsoap.org/soap/envelope/";
        private readonly HttpClient _http;

        public SoapTestClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<SoapCallResult> CallAsync(string serviceUrl, string contract, string operation,
            IDictionary<string, string>? parameters = null)
        {
            XNamespace ns = Ns;
            var body = new XElement(ns + operation);
            if (parameters != null)
            {
                foreach (var p in parameters)
                {
                    body.Add(new XElement(ns + p.Key, p.Value));
                }
            }
            var envelope = new XDocument(
                new XElement(SoapEnv + "Envelope",
                    new XAttribute(XNamespace.Xmlns + "soap", SoapEnv),
                    new XElement(SoapEnv + "Body", body)));

            string requestXml = envelope.ToString();
            using var content = new StringContent(requestXml, Encoding.UTF8, "text/xml");
            using var request = new HttpRequestMessage(HttpMethod.Post, serviceUrl) { Content = content };
            // SOAPAction = пространство имён + имя контракта + имя операции
            request.Headers.Add("SOAPAction", $"\"{Ns}{contract}/{operation}\"");

            using HttpResponseMessage response = await _http.SendAsync(request);
            string responseXml = await response.Content.ReadAsStringAsync();

            string? value = null;
            try
            {
                XDocument doc = XDocument.Parse(responseXml);
                responseXml = doc.ToString();               // форматирование для вывода
                value = doc.Descendants(ns + (operation + "Result")).FirstOrDefault()?.Value
                        ?? doc.Descendants().FirstOrDefault(e => e.Name.LocalName == "faultstring")?.Value;
            }
            catch (System.Xml.XmlException)
            {
                // ответ не XML — показываем как есть
            }
            return new SoapCallResult(requestXml, responseXml, value, (int)response.StatusCode);
        }
    }
}
