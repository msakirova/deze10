namespace labTumakov.Class
{
    public class BookCollection
    {
        private Book[] _books;

        #region Конструктор и свойство

        /// <summary>
        /// Создает коллекцию книг
        /// </summary>
        public BookCollection(Book[] books)
        {
            _books = new Book[books.Length];
            Array.Copy(books, _books, books.Length);
        }

        public Book[] Books{ get { return _books; } }

        #endregion

        #region Сортировка

        /// <summary>
        /// Сортирует книги с помощью переданного делегата
        /// </summary>
        public void Sort(Delegates.BookComparison comparison)
        {
            for (int i = 0; i < _books.Length - 1; i++)
            {
                for (int j = 0; j < _books.Length - i - 1; j++)
                {
                    if (comparison(_books[j], _books[j + 1]) > 0)
                    {
                        Book temporaryBook = _books[j];
                        _books[j] = _books[j + 1];
                        _books[j + 1] = temporaryBook;
                    }
                }
            }
        }

        /// <summary>
        /// Сравнивает книги по названию
        /// </summary>
        public static int CompareByTitle(Book first, Book second)
        {
            return string.Compare(first.Title, second.Title, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Сравнивает книги по автору
        /// </summary>
        public static int CompareByAuthor(Book first, Book second)
        {
            return string.Compare(first.Author, second.Author, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Сравнивает книги по издательству
        /// </summary>
        public static int CompareByPublisher(Book first, Book second)
        {
            return string.Compare(first.Publisher, second.Publisher, StringComparison.OrdinalIgnoreCase);
        }


        /// <summary>
        /// Выводит все книги коллекции
        /// </summary>
        public static void PrintBooks(BookCollection collection)
        {
            foreach (Book book in collection.Books)
                Console.WriteLine(book.ToString());
        }

        #endregion
    }
}
