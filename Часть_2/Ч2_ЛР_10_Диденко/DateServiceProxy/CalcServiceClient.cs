// Прокси для примера из методички (служба перевода чисел ASPNETCalcWebService).

using System.ServiceModel;

namespace DateServiceProxy
{
    [ServiceContract(Namespace = "http://tempuri.org/")]
    public interface ICalcService
    {
        [OperationContract]
        string Binary(int x);

        [OperationContract]
        string Octal(int x);

        [OperationContract]
        string Hexadecimal(int x);
    }

    public class CalcServiceClient : ClientBase<ICalcService>, ICalcService
    {
        public const string DefaultUrl = "http://localhost:5090/CalcService.asmx";

        public CalcServiceClient() : this(DefaultUrl)
        {
        }

        public CalcServiceClient(string url)
            : base(new BasicHttpBinding(), new EndpointAddress(url))
        {
        }

        public string Binary(int x) => Channel.Binary(x);

        public string Octal(int x) => Channel.Octal(x);

        public string Hexadecimal(int x) => Channel.Hexadecimal(x);
    }
}
