namespace labTumakov.Class
{
    public class Book
    {
        private string _title;
        private string _author;
        private string _publisher;

        #region Свойства
        public string Title { get { return _title; } }
        public string Author { get { return _author; } }
        public string Publisher { get { return _publisher; } }

        #endregion

        #region Конструктор
        public Book(string title, string author, string publisher)
        {
            _title = title;
            _author = author;
            _publisher = publisher;
        }

        #endregion

        #region Вывод информации

        /// <summary>
        /// Возвращает описание книги
        /// </summary>
        public override string ToString()
        {
            return $"Название: {_title}\n Автор: {_author}\n Издательство: {_publisher}";
        }

        #endregion
    }
}
