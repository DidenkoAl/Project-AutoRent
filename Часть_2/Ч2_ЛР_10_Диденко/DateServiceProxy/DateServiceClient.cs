// Прокси-сборка для веб-службы DateService (ЛР 10, часть 2).
// В методичке прокси создавался командой «Add Web Reference» и назывался localhost.Service.
// В .NET 8 его роль выполняет класс на основе ClientBase<T>: он сам формирует SOAP-запрос,
// отправляет его по HTTP и превращает XML-ответ в обычные значения string/int.
// Выполнил: Диденко А. Д., группа 241-363

using System.ServiceModel;

namespace DateServiceProxy
{
    /// <summary>
    /// Описание контракта службы — совпадает с WSDL службы
    /// (http://localhost:5090/DateService.asmx?wsdl).
    /// </summary>
    [ServiceContract(Namespace = "http://tempuri.org/")]
    public interface IDateService
    {
        [OperationContract]
        string GetDayOfWeek();

        [OperationContract]
        int GetDayOfMonth();

        [OperationContract]
        int GetDayOfYear();
    }

    /// <summary>
    /// Прокси-класс: клиент вызывает методы как обычные методы C#.
    /// </summary>
    public class DateServiceClient : ClientBase<IDateService>, IDateService
    {
        public const string DefaultUrl = "http://localhost:5090/DateService.asmx";

        public DateServiceClient() : this(DefaultUrl)
        {
        }

        public DateServiceClient(string url)
            : base(new BasicHttpBinding(), new EndpointAddress(url)) // SOAP 1.1 поверх HTTP
        {
        }

        public string GetDayOfWeek() => Channel.GetDayOfWeek();

        public int GetDayOfMonth() => Channel.GetDayOfMonth();

        public int GetDayOfYear() => Channel.GetDayOfYear();
    }
}
