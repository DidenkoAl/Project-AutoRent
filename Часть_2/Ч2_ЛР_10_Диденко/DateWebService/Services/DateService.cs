using System.Globalization;
using System.ServiceModel;

namespace DateWebService.Services
{
    /// <summary>
    /// Контракт веб-службы (контрольное задание). В ASMX методы помечались [WebMethod],
    /// здесь — [OperationContract]; пространство имён то же, что у ASMX по умолчанию.
    /// </summary>
    [ServiceContract(Namespace = "http://tempuri.org/")]
    public interface IDateService
    {
        /// <summary>Название текущего дня недели.</summary>
        [OperationContract]
        string GetDayOfWeek();

        /// <summary>Номер текущего дня в месяце.</summary>
        [OperationContract]
        int GetDayOfMonth();

        /// <summary>Номер текущего дня в году.</summary>
        [OperationContract]
        int GetDayOfYear();
    }

    public class DateService : IDateService
    {
        private static readonly CultureInfo Russian = new("ru-RU");

        public string GetDayOfWeek()
        {
            DateTime now = DateTime.Now;
            // DateTime.Now.DayOfWeek.ToString() — как в задании, плюс русское название
            return $"{now.DayOfWeek} ({Russian.DateTimeFormat.GetDayName(now.DayOfWeek)})";
        }

        public int GetDayOfMonth() => DateTime.Now.Day;

        public int GetDayOfYear() => DateTime.Now.DayOfYear;
    }
}
