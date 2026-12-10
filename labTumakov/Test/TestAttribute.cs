namespace labTumakov.Test
{
    [AttributeUsage(AttributeTargets.Method)]
    public class TestAttribute : Attribute
    {
        public int Repetitions { get; set; }
        public string FailureMessage { get; set; }

        /// <summary>
        /// Создает атрибут с одним повторением
        /// </summary>
        public TestAttribute() : this(1)
        {
        }

        /// <summary>
        /// Создает атрибут с заданным количеством повторений
        /// </summary>
        public TestAttribute(int repetitions)
        {
            Repetitions = repetitions;
            FailureMessage = "Тест не пройден";
        }
    }
}
