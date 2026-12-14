using System.ServiceModel;

namespace DateWebService.Services
{
    /// <summary>
    /// Пример из методички (ASPNETCalcWebService): перевод целого десятичного числа
    /// в двоичную, восьмеричную и шестнадцатеричную системы счисления.
    /// </summary>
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

    public class CalcService : ICalcService
    {
        public string Binary(int x) => Convert.ToString(x, 2);

        public string Octal(int x) => Convert.ToString(x, 8);

        public string Hexadecimal(int x) => Convert.ToString(x, 16);
    }
}
