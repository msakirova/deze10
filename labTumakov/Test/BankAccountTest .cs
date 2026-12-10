using labTumakov.Enums;
using labTumakov.Class;

namespace labTumakov.Test
{
    public class BankAccountTests
    {
        #region Тесты банковского счета

        [Test]
        public void TestDeposit()
        {
            BankAccount account = new BankAccount(1000m);

            account.Deposit(500m);

            if (account.Balance != 1500m)
                throw new Exception();
        }

        [Test(2)]
        public void TestWithdraw()
        {
            BankAccount account = new BankAccount(1000m);

            account.Withdraw(300m);

            if (account.Balance != 700m)
                throw new Exception();
        }

        [Test(FailureMessage = "Нельзя снять больше средств, чем есть на счете")]
        public void TestWithdrawMoreThanBalance()
        {
            BankAccount account = new BankAccount(500m);

            account.Withdraw(1000m);

            if (account.Balance != 500m)
                throw new Exception();
        }

        [Test]
        public void TestNegativeBalance()
        {
            BankAccount account = new BankAccount(1000m);

            account.Balance = -500m;

            if (account.Balance != 1000m)
                throw new Exception();
        }

        [Test]
        public void TestComparison()
        {
            BankAccount firstAccount = new BankAccount(1000m);
            BankAccount secondAccount = new BankAccount(1000m);

            if (firstAccount != secondAccount)
                throw new Exception();
        }

        [Test]
        public void TestNotEqual()
        {
            BankAccount firstAccount = new BankAccount(1000m, BankAccountType.Дебетовый);

            BankAccount secondAccount = new BankAccount(1000m, BankAccountType.Накопительный);

            if (firstAccount == secondAccount)
                throw new Exception();
        }

        #endregion

        #region Тесты фабрики банковских счетов

        [Test]
        public void TestCreateAccount()
        {
            BankAccountFactory factory = new BankAccountFactory();

            int accountNumber = factory.CreateAccount(15000m);

            BankAccount account = factory.GetAccount(accountNumber);

            if (account == null || account.Balance != 15000m)
                throw new Exception();
        }

        [Test]
        public void TestGetAccount()
        {
            BankAccountFactory factory = new BankAccountFactory();

            int accountNumber = factory.CreateAccount(
                8000m, BankAccountType.Накопительный);

            BankAccount account = factory.GetAccount(accountNumber);

            if (account == null || account.AccountType != BankAccountType.Накопительный)
                throw new Exception();
        }

        [Test]
        public void TestCloseAccount()
        {
            BankAccountFactory factory = new BankAccountFactory();

            int accountNumber = factory.CreateAccount();

            bool result = factory.CloseAccount(accountNumber);

            if (!result || factory.GetAccount(accountNumber) != null)
                throw new Exception();
        }

        #endregion
    }
}
