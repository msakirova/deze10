namespace deze10.Class
{ 
    public class Person
    {
        private string _name;
        private List<Hobby> _hobbies;

        #region Свойства
        public string Name { get { return _name; } }
        public List<Hobby> Hobbies { get { return _hobbies; } }

        #endregion

        #region Конструктор
        public Person(string name, List<Hobby> hobbies)
        {
            _name = name;
            _hobbies = hobbies;
        }

        #endregion
    }
}
