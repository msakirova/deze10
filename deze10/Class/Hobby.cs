namespace deze10.Class
{
    public class Hobby
    {
        private string _name;
        private string _reaction;

        #region Свойства
        public string Name { get { return _name; } }
        public string Reaction { get { return _reaction; } }

        #endregion

        #region Конструктор
        public Hobby(string name, string reaction)
        {
            _name = name;
            _reaction = reaction;
        }
        #endregion
    }
}
