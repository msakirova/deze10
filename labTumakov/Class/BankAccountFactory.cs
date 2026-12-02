using labTumakov.Enums;
using System.Collections;

namespace labTumakov.Class
{

    public class BankAccountFactory
    {
        private Hashtable _accounts = new Hashtable();

        #region Создание банковского счета

        /// <summary>
        /// Создает счет со значениями по умолчанию
        /// </summary>
        public int CreateAccount()
        {
            BankAccount account = new BankAccount();
            _accounts.Add(account.AccountNumber, account);
            return account.AccountNumber;
        }

        /// <summary>
        /// Создает счет с указанным балансом
        /// </summary>
        public int CreateAccount(decimal balance)
        {
            BankAccount account = new BankAccount(balance);
            _accounts.Add(account.AccountNumber, account);
            return account.AccountNumber;
        }

        /// <summary>
        /// Создает счет указанного типа
        /// </summary>
        public int CreateAccount(BankAccountType accountType)
        {
            BankAccount account = new BankAccount(accountType);
            _accounts.Add(account.AccountNumber, account);
            return account.AccountNumber;
        }

        /// <summary>
        /// Создает счет с указанными балансом и типом
        /// </summary>
        public int CreateAccount(decimal balance, BankAccountType accountType)
        {
            BankAccount account = new BankAccount(balance, accountType);
            _accounts.Add(account.AccountNumber, account);
            return account.AccountNumber;
        }

        #endregion

        #region Закрытие банковского счета

        /// <summary>
        /// Удаляет счет из хеш-таблицы по номеру
        /// </summary>
        public bool CloseAccount(int accountNumber)
        {
            if (!_accounts.ContainsKey(accountNumber))
                return false;
            _accounts.Remove(accountNumber);
            return true;
        }

        #endregion

        #region Получение счета

        /// <summary>
        /// Возвращает счет по его номеру
        /// </summary>
        public BankAccount? GetAccount(int accountNumber)
        {
            return _accounts[accountNumber] as BankAccount;
        }

        #endregion
    }
}
