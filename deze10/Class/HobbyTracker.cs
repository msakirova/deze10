namespace deze10.Class
{
    public class HobbyTracker
    {
        private List<Person> _people;
        public event HobbyMatchedHandler? HobbyMatched;

        #region Конструктор
        public HobbyTracker(List<Person> people)
        {
            _people = people;
        }

        #endregion

        #region Поиск реакций

        /// <summary>
        /// Выводит реакции людей, чьи увлечения совпали с событием
        /// </summary>
        public void ShowReactions(string eventName)
        {
            bool hasReactions = false;

            foreach (Person person in _people)
            {
                foreach (Hobby hobby in person.Hobbies)
                {
                    if (string.Equals(hobby.Name, eventName, StringComparison.OrdinalIgnoreCase))
                    {
                        HobbyMatched?.Invoke(person.Name, hobby.Name, hobby.Reaction);
                        hasReactions = true;
                    }
                }
            }

            if (!hasReactions)
                Console.WriteLine("Пока никто не заинтересовался этим событием");
        }

        /// <summary>
        /// Выводит реакцию человека на событие, совпавшее с его хобби
        /// </summary>
        public static void ShowHobbyReaction(string personName, string hobbyName, string reaction)
        {
            Console.WriteLine($"{personName} (хобби: {hobbyName}): {reaction}");
        }

        #endregion
    }
}
