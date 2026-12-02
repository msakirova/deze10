namespace deze10.Class
{
    public class Student
    {
        private string _name;
        private string _group;

        #region Свойства
        public string Name { get { return _name; } }
        public string Group { get { return _group; } }

        #endregion

        #region Конструктор
        public Student(string name, string group)
        {
            _name = name;
            _group = group;
        }

        #endregion

        #region Вывод информации
        public override string ToString()
        {
            return $"{_name} ({_group})";
        }

        #endregion
    }
}
