namespace deze10.Class
{
    public class Event
    {
        private string _name;
        private DateTime _date;
        private List<Student> _participants;

        #region Свойства
        public string Name { get { return _name; } }
        public DateTime Date { get { return _date; } }
        public List<Student> Participants { get { return _participants; } }
        #endregion

        #region Конструктор
        public Event(string name, DateTime date, List<Student> participants)
        {
            _name = name;
            _date = date;
            _participants = participants;
        }

        #endregion
    }
}
