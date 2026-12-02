using labTumakov.Enums;

namespace labTumakov.Class
{
    public class BankAccount
    {
        private static int _nextAccountNumber = 1;
        private int _accountNumber;
        private decimal _balance;
        private BankAccountType _accountType;

        #region Свойства
        public int AccountNumber { get { return _accountNumber; } }
        public decimal Balance 
        { 
            get { return _balance; }
            set
            {
                if (value >= 0)
                    _balance = value;
            }
        }
        public BankAccountType AccountType {get { return _accountType; } }
        #endregion

        #region Конструкторы

        /// <summary>
        /// Создает банковский счет с нулевым балансом
        /// </summary>
        internal BankAccount()
        {
            _accountNumber = _nextAccountNumber;
            _nextAccountNumber++;
            _balance = 0;
            _accountType = BankAccountType.Дебетовый;
        }

        /// <summary>
        /// Создает банковский счет с нулевым балансом
        /// </summary>
        internal BankAccount(BankAccountType accountType)
        {
            _accountNumber = _nextAccountNumber;
            _nextAccountNumber++;
            _balance = 0;
            _accountType = accountType;
        }

        /// <summary>
        /// Создает банковский счет с указанным балансом
        /// </summary>
        internal BankAccount(decimal balance)
        {
            _accountNumber = _nextAccountNumber;
            _nextAccountNumber++;
            _balance = balance >= 0 ? balance : 0;
            _accountType = BankAccountType.Дебетовый;
        }

        internal BankAccount(decimal balance, BankAccountType accountType)
        {
            _accountNumber = _nextAccountNumber;
            _nextAccountNumber++;
            _balance = balance >= 0 ? balance : 0;
            _accountType= accountType;
        }

        #endregion

        #region Методы
        /// <summary>
        /// Пополняет счет на положительную сумму
        /// </summary>
        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                _balance += amount;
                Console.WriteLine("Счет успешно поплнен");
            }
            else
                Console.WriteLine("Сумма поплнения должна быть положительна");
        }

       /// <summary>
       /// Снимает деньги со счета
       /// </summary>
        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
                Console.WriteLine("Сумма должна быть положительна");
            else if (amount > _balance)
                Console.WriteLine("Недостаточно средств");
            else
            {
                _balance -= amount;
                Console.WriteLine("Деньги успешно сняты");
            }
        }

        /// <summary>
        /// Выводит информацию о счете
        /// </summary>
        public void PrintInformation()
        {
            Console.WriteLine($"Тип счета: {_accountType}\n Номер счета: {_accountNumber}\n Баланс: {_balance}");
        }

        /// <summary>
        /// Сравнивает два банковских счета
        /// </summary>
        public override bool Equals(object? obj)
        {
            if (obj is not BankAccount other) return false;

            return _accountNumber == other._accountNumber && _balance == other._balance && _accountType == other._accountType;
                
        }
        
        /// <summary>
        /// Возвразает хэшкод банковского счета
        /// </summary>
        public override int GetHashCode()
        {
            return HashCode.Combine(_accountNumber, _balance, _accountType);
        }

        /// <summary>
        /// Сравнивает два счета по балансу и типу
        /// </summary>
        public static bool operator ==(BankAccount? first, BankAccount? second)
        {
            if (ReferenceEquals(first, second))
                return true;

            if (first is null || second is null)
                return false;

            return first._balance == second._balance &&
                   first._accountType == second._accountType;
        }

        /// <summary>
        /// Проверяет, различаются ли два счета по балансу или типу
        /// </summary>
        public static bool operator !=(BankAccount? first, BankAccount? second)
        {
            return !(first == second);
        }

        #endregion


    }


}
