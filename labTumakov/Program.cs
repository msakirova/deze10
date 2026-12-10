using labTumakov.Class;
using labTumakov.Delegates;
using labTumakov.Enums;
using labTumakov.Test;

namespace labTumakov
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccountTests tests = new BankAccountTests();

            bool testsPassed = TestRunner.RunTests(tests);

            if (!testsPassed)
            {
                Console.WriteLine("Тестирование не пройдено");
                return;
            }

            Console.WriteLine();

            Task11_1();
            Task11_2();
            DZ11_1();
            DZ11_2();
            Task12_1();
            Task12_2();
            DZ12_1();
            DZ12_2();
        }

        #region Упражнение 11.1
        static void Task11_1()
        {
            Console.WriteLine("Упражнение 11.1");
            
            BankAccountFactory factory = new BankAccountFactory();
            int firstAccount = factory.CreateAccount();
            int secondAccount = factory.CreateAccount(15000m);
            int thirdAccount = factory.CreateAccount(BankAccountType.Дебетовый);
            int fourthAccount = factory.CreateAccount(25000m, BankAccountType.Накопительный);

            Console.WriteLine($"Создан счет №{firstAccount}");
            Console.WriteLine($"Создан счет №{secondAccount}");
            Console.WriteLine($"Создан счет №{thirdAccount}");
            Console.WriteLine($"Создан счет №{fourthAccount}");

            Console.Write("Введите номер счета для закрытия: ");
            if (!int.TryParse(Console.ReadLine(), out int accountNumber))
            {
                Console.WriteLine("Ошибка: необходимо ввести целое число");
                Console.WriteLine();
                return;
            }

            bool isClosed = factory.CloseAccount(accountNumber);
            Console.WriteLine(isClosed ? "Счет закрыт" : "Счет не найден");
            Console.WriteLine();
            Console.ReadKey();
        }

        #endregion

        #region Упражнение 11.2
        static void Task11_2()
        {
            Console.WriteLine("Упражнение 11.2");

            BankAccountFactory factory = new BankAccountFactory();
            int accountNumber = factory.CreateAccount(12000m, BankAccountType.Накопительный);
            BankAccount? account = factory.GetAccount(accountNumber);

            if (account != null)
               Console.WriteLine(account.ToString());

            Console.WriteLine();
            Console.ReadKey();
        }

        #endregion

        #region Домашнее задание 11.1
        static void DZ11_1()
        {
            Console.WriteLine("Домашнее задание 11.1");

            int firstBuilding = Creator.CreateBuild(30, 10, 100, 4);
            int secondBuilding = Creator.CreateBuild(18, 6);

            Console.WriteLine($"Создано здание №{firstBuilding}");
            Console.WriteLine($"Создано здание №{secondBuilding}");

            Building? building = Creator.GetBuild(firstBuilding);
            if (building != null)
            {
                Console.WriteLine(building.ToString());
                Console.WriteLine($"Высота этажа: {building.GetFloorHeight()}");
                Console.WriteLine($"Квартир на этаже: {building.GetApartmentsPerFloor()}");
                Console.WriteLine($"Квартир в подъезде: {building.GetApartmentsPerEntrance()}");
            }

            Console.Write("Введите номер здания для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out int buildingNumber))
            {
                Console.WriteLine("Ошибка: необходимо ввести целое число");
                Console.WriteLine();
                return;
            }

            bool isDeleted = Creator.DeleteBuild(buildingNumber);
            Console.WriteLine(isDeleted ? "Здание удалено" : "Здание не найдено");
            Console.WriteLine();
        }

        #endregion

        #region Домашнее задание 11.2
        static void DZ11_2()
        {
            Console.WriteLine("Домашнее задание 11.2");

            int buildingNumber = Creator.CreateBuild(24, 8, 64, 2);
            Building? building = Creator.GetBuild(buildingNumber);

            if (building != null)
                Console.WriteLine(building.ToString());
            Console.WriteLine();
            Console.ReadKey();
        }

        #endregion

        #region Упражнение 12.1
        static void Task12_1()
        {
            Console.WriteLine("Упражнение 12.1");

            BankAccountFactory factory = new BankAccountFactory();
            int firstNumber = factory.CreateAccount(10000m, BankAccountType.Дебетовый);
            int secondNumber = factory.CreateAccount(10000m, BankAccountType.Дебетовый);
            int thirdNumber = factory.CreateAccount(5000m, BankAccountType.Кредитный);

            BankAccount? firstAccount = factory.GetAccount(firstNumber);
            BankAccount? secondAccount = factory.GetAccount(secondNumber);
            BankAccount? thirdAccount = factory.GetAccount(thirdNumber);

            if (firstAccount == null || secondAccount == null || thirdAccount == null)
            {
                Console.WriteLine("Не удалось получить счета");
                Console.WriteLine();
                return;
            }

            Console.WriteLine(firstAccount.ToString());
            Console.WriteLine(secondAccount.ToString());
            Console.WriteLine(thirdAccount.ToString());
            Console.WriteLine($"Первый и второй счета равны: {firstAccount == secondAccount}");
            Console.WriteLine($"Первый и третий счета равны: {firstAccount.Equals(thirdAccount)}");
            Console.WriteLine();
            Console.ReadKey();
        }

        #endregion

        #region Упражнение 12.2
        static void Task12_2()
        {
            Console.WriteLine("Упражнение 12.2");

            RationalNumber firstNumber = new RationalNumber(1, 2);
            RationalNumber secondNumber = new RationalNumber(3, 4);

            Console.WriteLine($"Первая дробь: {firstNumber}");
            Console.WriteLine($"Вторая дробь: {secondNumber}");
            Console.WriteLine($"Сложение: {firstNumber + secondNumber}");
            Console.WriteLine($"Вычитание: {firstNumber - secondNumber}");
            Console.WriteLine($"Умножение: {firstNumber * secondNumber}");
            Console.WriteLine($"Деление: {firstNumber / secondNumber}");
            Console.WriteLine($"Остаток: {firstNumber % secondNumber}");
            Console.WriteLine($"Первая дробь меньше второй: {firstNumber < secondNumber}");

            RationalNumber incrementedNumber = firstNumber++;
            Console.WriteLine($"После ++: {incrementedNumber}");

            RationalNumber wholeNumber = 5;
            RationalNumber convertedNumber = (RationalNumber)2.5f;
            float floatNumber = (float)convertedNumber;
            int integerNumber = (int)wholeNumber;

            Console.WriteLine($"Преобразование int в дробь: {wholeNumber}");
            Console.WriteLine($"Преобразование float в дробь: {convertedNumber}");
            Console.WriteLine($"Преобразование дроби в float: {floatNumber}");
            Console.WriteLine($"Преобразование дроби в int: {integerNumber}");
            Console.WriteLine();
            Console.ReadKey();
        }

        #endregion

        #region Домашнее задание 12.1
        static void DZ12_1()
        {
            Console.WriteLine("Домашнее задание 12.1");

            ComplexNumber firstNumber = new ComplexNumber(3, 2);
            ComplexNumber secondNumber = new ComplexNumber(1, 4);

            Console.WriteLine($"Первое число: {firstNumber}");
            Console.WriteLine($"Второе число: {secondNumber}");
            Console.WriteLine($"Сумма: {firstNumber + secondNumber}");
            Console.WriteLine($"Разность: {firstNumber - secondNumber}");
            Console.WriteLine($"Произведение: {firstNumber * secondNumber}");
            Console.WriteLine($"Числа равны: {firstNumber == secondNumber}");
            Console.WriteLine();
            Console.ReadKey();
        }

        #endregion

        #region Домашнее задание 12.2
        static void DZ12_2()
        {
            Console.WriteLine("Домашнее задание 12.2");

            Book[] books = new Book[] {new Book("Мастер и Маргарита", "Булгаков", "Эксмо"), new Book("Преступление и наказание", "Достоевский", "Азбука"), new Book("Война и мир", "Толстой", "Просвещение") };

            BookCollection collection = new BookCollection(books);
            Console.WriteLine("Сортировка по названию:");
            BookComparison comparison = BookCollection.CompareByTitle;
            collection.Sort(comparison);
            BookCollection.PrintBooks(collection);

            Console.WriteLine("Сортировка по автору:");
            comparison = BookCollection.CompareByAuthor;
            collection.Sort(comparison);
            BookCollection.PrintBooks(collection);


            Console.WriteLine("Сортировка по издательству:");
            comparison = BookCollection.CompareByPublisher;
            collection.Sort(comparison);
            BookCollection.PrintBooks(collection);
            Console.WriteLine();
            Console.ReadKey();
        }

        #endregion
    }
}