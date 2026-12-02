namespace labTumakov.Class
{
    public class RationalNumber
    {
        private int _numerator;
        private int _denominator;

        #region Свойства
        public int Numerator { get { return _numerator; } }
        public int Denominator { get { return _denominator; } }

        #endregion

        #region Конструктор

        /// <summary>
        /// Создает рациональное число и сокращает дробь
        /// </summary>
        public RationalNumber(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new ArgumentException("Знаменатель не может быть равен нулю");

            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }

            int divisor = FindGreatestCommonDivisor(Math.Abs(numerator), denominator);
            _numerator = numerator / divisor;
            _denominator = denominator / divisor;
        }

        #endregion

        #region Вспомогательные методы

        /// <summary>
        /// Находит наибольший общий делитель
        /// </summary>
        static int FindGreatestCommonDivisor(int first, int second)
        {
            while (second != 0)
            {
                int remainder = first % second;
                first = second;
                second = remainder;
            }

            return first == 0 ? 1 : first;
        }

        /// <summary>
        /// Создает дробь из числителя и знаменателя с проверкой диапазона
        /// </summary>
        static RationalNumber CreateFromLong(long numerator, long denominator)
        {
            if (numerator > int.MaxValue || numerator < int.MinValue || denominator > int.MaxValue || denominator < int.MinValue)
                throw new OverflowException("Результат слишком большой");

            return new RationalNumber((int)numerator, (int)denominator);
        }

        #endregion

        #region Арифметические операторы

        /// <summary>
        /// Складывает две дроби
        /// </summary>
        public static RationalNumber operator +(RationalNumber first, RationalNumber second)
        {
            long numerator = (long)first._numerator * second._denominator + (long)second._numerator * first._denominator;
            long denominator = (long)first._denominator * second._denominator;
            return CreateFromLong(numerator, denominator);
        }

        /// <summary>
        /// Вычитает одну дробь из другой
        /// </summary>
        public static RationalNumber operator -(RationalNumber first, RationalNumber second)
        {
            long numerator = (long)first._numerator * second._denominator - (long)second._numerator * first._denominator;
            long denominator = (long)first._denominator * second._denominator;
            return CreateFromLong(numerator, denominator);
        }

        /// <summary>
        /// Умножает две дроби
        /// </summary>
        public static RationalNumber operator * (RationalNumber first, RationalNumber second)
        {
            return CreateFromLong((long)first._numerator * second._numerator, (long)first._denominator * second._denominator);
        }

        /// <summary>
        /// Делит одну дробь на другую
        /// </summary>
        public static RationalNumber operator / (RationalNumber first, RationalNumber second)
        {
            if (second._numerator == 0)
                throw new DivideByZeroException("Деление на ноль невозможно");

            return CreateFromLong((long)first._numerator * second._denominator,(long)first._denominator * second._numerator);
        }

        /// <summary>
        /// Возвращает остаток от деления двух дробей
        /// </summary>
        public static RationalNumber operator %(RationalNumber first, RationalNumber second)
        {
            RationalNumber quotient = first / second;
            int wholePart = (int)((double)quotient._numerator / quotient._denominator);
            return first - new RationalNumber(wholePart, 1) * second;
        }

        /// <summary>
        /// Увеличивает дробь на единиц
        /// </summary>
        public static RationalNumber operator ++(RationalNumber number)
        {
            return number + new RationalNumber(1, 1);
        }

        /// <summary>
        /// Уменьшает дробь на единицу
        /// </summary>
        public static RationalNumber operator --(RationalNumber number)
        {
            return number - new RationalNumber(1, 1);
        }

        #endregion

        #region Операторы сравнения

        /// <summary>
        /// Проверяет равенство дробей
        /// </summary>
        public static bool operator ==(RationalNumber? first, RationalNumber? second)
        {
            if (ReferenceEquals(first, second))
                return true;

            if (first is null || second is null)
                return false;

            return (long)first._numerator * second._denominator == (long)second._numerator * first._denominator;
        }

        /// <summary>
        /// Проверяет неравенство дробей
        /// </summary>
        public static bool operator !=(RationalNumber? first, RationalNumber? second)
        {
            return !(first == second);
        }

        /// <summary>
        /// Проверяет, меньше ли первая дробь второй
        /// </summary>
        public static bool operator <(RationalNumber first, RationalNumber second)
        {
            return (long)first._numerator * second._denominator < (long)second._numerator * first._denominator;
        }

        /// <summary>
        /// Проверяет, больше ли первая дробь второй
        /// </summary>
        public static bool operator >(RationalNumber first, RationalNumber second)
        {
            return second < first;
        }

        /// <summary>
        /// Проверяет, меньше ли или равна первая дробь второй
        /// </summary>
        public static bool operator <=(RationalNumber first, RationalNumber second)
        {
            return !(first > second);
        }

        /// <summary>
        /// Проверяет, больше ли или равна первая дробь второй
        /// </summary>
        public static bool operator >=(RationalNumber first, RationalNumber second)
        {
            return !(first < second);
        }

        #endregion

        #region Преобразование типов

        /// <summary>
        /// Преобразует целое число в рациональное
        /// </summary>
        public static implicit operator RationalNumber(int number)
        {
            return new RationalNumber(number, 1);
        }

        /// <summary>
        /// Преобразует вещественное число в рациональное с шестью знаками
        /// </summary>
        public static explicit operator RationalNumber(float number)
        {
            const int Precision = 1000000;
            return new RationalNumber((int)Math.Round(number * Precision), Precision);
        }

        /// <summary>
        /// Преобразует рациональное число в float
        /// </summary>
        public static explicit operator float(RationalNumber number)
        {
            return (float)number._numerator / number._denominator;
        }

        /// <summary>
        /// Преобразует рациональное число в int отбрасыванием дробной части
        /// </summary>
        public static explicit operator int(RationalNumber number)
        {
            return number._numerator / number._denominator;
        }

        #endregion

        #region Переопределение методов

        /// <summary>
        /// Сравнивает рациональное число с другим объектом
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is RationalNumber number && this == number;
        }

        /// <summary>
        /// Возвращает хеш-код рационального числа
        /// </summary>
        public override int GetHashCode()
        {
            return HashCode.Combine(_numerator, _denominator);
        }

        /// <summary>
        /// Возвращает дробь в виде строки
        /// </summary>
        public override string ToString()
        {
            return $"{_numerator}/{_denominator}";
        }

        #endregion
    }
}
