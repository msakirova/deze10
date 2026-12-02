namespace labTumakov.Class
{
    public class ComplexNumber
    {
        private double _real;
        private double _imaginary;

        #region Конструктор и свойства

        /// <summary>
        /// Создает комплексное число
        /// </summary>
        public ComplexNumber(double real, double imaginary)
        {
            _real = real;
            _imaginary = imaginary;
        }

        public double Real { get { return _real; } }
        public double Imaginary { get { return _imaginary; } }

        #endregion

        #region Арифметические операторы

        /// <summary>
        /// Складывает комплексные числа
        /// </summary>
        public static ComplexNumber operator +(ComplexNumber first, ComplexNumber second)
        {
            return new ComplexNumber(first._real + second._real,first._imaginary + second._imaginary);
        }

        /// <summary>
        /// Вычитает комплексные числа
        /// </summary>
        public static ComplexNumber operator -(ComplexNumber first, ComplexNumber second)
        {
            return new ComplexNumber(first._real - second._real, first._imaginary - second._imaginary);
        }

        /// <summary>
        /// Умножает комплексные числа
        /// </summary>
        public static ComplexNumber operator *(ComplexNumber first, ComplexNumber second)
        {
            double real = first._real * second._real - first._imaginary * second._imaginary;
            double imaginary = first._real * second._imaginary + first._imaginary * second._real;
            return new ComplexNumber(real, imaginary);
        }

        #endregion

        #region Операторы сравнения

        /// <summary>
        /// Проверяет равенство комплексных чисел
        /// </summary>
        public static bool operator ==(ComplexNumber? first, ComplexNumber? second)
        {
            if (ReferenceEquals(first, second))
                return true;

                return false;

            return first._real == second._real && first._imaginary == second._imaginary;
        }

        /// <summary>
        /// Проверяет неравенство комплексных чисел
        /// </summary>
        public static bool operator !=(ComplexNumber? first, ComplexNumber? second)
        {
            return !(first == second);
        }

        #endregion

        #region Переопределение методов

        /// <summary>
        /// Сравнивает комплексное число с другим объектом
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ComplexNumber number && this == number;
        }

        /// <summary>
        /// Возвращает хеш-код комплексного числа
        /// </summary>
        public override int GetHashCode()
        {
            return HashCode.Combine(_real, _imaginary);
        }

        /// <summary>
        /// Возвращает комплексное число в текстовом виде
        /// </summary>
        public override string ToString()
        {
            return $"{_real} + {_imaginary}i";
        }

        #endregion
    }
}
