using System;
using BankAccount;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestBankAccount
{
    [TestClass]
    public class UnitTestBankAccount
    {
        [TestMethod]
        public void TestCreateAcccount()
        {
            string customer = "Иванов Иван";
            double balance = 150.0;
            Account account = new Account(customer, balance);
            Assert.AreEqual(account.Customer, customer);
            Assert.AreEqual(account.Balance, balance);
        }

        [TestMethod]
        public void TestCredit()
        {
            string customer = "Иванов Иван";
            double balance = 150.0;
            Account account = new Account(customer, balance);
            double delta = 0.01;
            double amount = 12.52;
            double actualResult = 162.52;
            account.Credit(amount);
            double result = account.Balance;
            Assert.AreEqual(actualResult, result, delta);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void TestCreditWithAmountLessThanZero()
        {
            string customer = "Иванов Иван";
            double balance = 150.0;
            Account account = new Account(customer, balance);
            double amount = -12.52;
            account.Credit(amount);
        }

        // ---- по аналогии: списание денежных средств со счёта ----

        [TestMethod]
        public void TestDebit()
        {
            Account account = new Account("Иванов Иван", 150.0);
            account.Debit(50.25);
            Assert.AreEqual(99.75, account.Balance, 0.01);
        }

        [TestMethod]
        public void TestDebitWithAmountLessThanZero()
        {
            Account account = new Account("Иванов Иван", 150.0);
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => account.Debit(-1));
        }

        [TestMethod]
        public void TestDebitMoreThanBalance()
        {
            Account account = new Account("Иванов Иван", 150.0);
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => account.Debit(150.01));
            // при ошибке баланс не меняется
            Assert.AreEqual(150.0, account.Balance, 0.001);
        }

        [TestMethod]
        public void TestDebitWholeBalance()
        {
            Account account = new Account("Иванов Иван", 150.0);
            account.Debit(150.0);
            Assert.AreEqual(0.0, account.Balance, 0.001);
        }

        [TestMethod]
        public void TestCreateAccountWithoutCustomer()
        {
            Assert.ThrowsException<ArgumentException>(() => new Account("", 10));
        }
    }
}
