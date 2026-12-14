using System;

namespace BankAccount
{
    /// <summary>
    /// Банковский счёт клиента. Класс разработан через тестирование (TDD):
    /// сначала писался тест, затем код, при котором тест проходит.
    /// </summary>
    public class Account
    {
        public string Customer { get; private set; }
        public double Balance { get; private set; }

        public Account(string customer, double balance)
        {
            if (string.IsNullOrWhiteSpace(customer))
            {
                throw new ArgumentException("Не указан владелец счёта", nameof(customer));
            }
            if (balance < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(balance));
            }
            this.Customer = customer;
            this.Balance = balance;
        }

        /// <summary>
        /// Зачисление денежных средств на счёт. Сумма не может быть меньше нуля.
        /// </summary>
        public void Credit(double amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException("amount");
            }
            Balance += amount;
        }

        /// <summary>
        /// Списание денежных средств. Сумма не может быть отрицательной
        /// и не может превышать остаток на счёте.
        /// </summary>
        public void Debit(double amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException("amount", "Сумма списания меньше нуля");
            }
            if (amount > Balance)
            {
                throw new ArgumentOutOfRangeException("amount", "Сумма списания больше остатка на счёте");
            }
            Balance -= amount;
        }
    }
}
