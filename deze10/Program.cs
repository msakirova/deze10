using deze10.Class;

namespace deze10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Task1();
            Task2();
        }

        #region Задача 1
        static void Task1()
        {
            Console.WriteLine("Задача 1");

            string filesDirectory = Path.Combine(AppContext.BaseDirectory, "Files");
            string studentsPath = Path.Combine(filesDirectory, "Students.txt");
            string historyPath = Path.Combine(filesDirectory, "Events.txt");

            StudentManager manager = new StudentManager();
            manager.ParticipantsSelected += StudentManager.ShowParticipantsSelected;

            if (!manager.LoadStudents(studentsPath))
            {
                Console.WriteLine("Не удалось загрузить студентов");
                Console.WriteLine();
                return;
            }

            List<string> groups = manager.GetGroups();
            if (groups.Count < 2)
            {
                Console.WriteLine("Для проведения розыгрыша необходимо минимум две группы");
                Console.WriteLine();
                return;
            }

            Console.Write("Введите название мероприятия: ");
            string eventName = Console.ReadLine() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(eventName))
            {
                Console.WriteLine("Название мероприятия не может быть пустым");
                Console.WriteLine();
                return;
            }

            Console.Write("Введите дату мероприятия (дд.мм.гггг): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime eventDate))
            {
                Console.WriteLine("Ошибка: неверный формат даты");
                Console.WriteLine();
                return;
            }

            Console.Write("Сколько студентов нужно от каждой группы: ");
            if (!int.TryParse(Console.ReadLine(), out int countPerGroup) || countPerGroup < 1)
            {
                Console.WriteLine("Ошибка: введите положительное целое число");
                Console.WriteLine();
                return;
            }

            List<Student> participants = manager.SelectParticipants(countPerGroup, historyPath);
            Event eventInfo = new Event(eventName, eventDate, participants);

            Console.WriteLine();
            Console.WriteLine("Выбранные участники:");
            foreach (Student student in participants)
                Console.WriteLine(student.ToString());

            manager.SaveEvent(eventInfo, historyPath);
            Console.WriteLine("Результаты мероприятия записаны в Events.txt.");
            Console.WriteLine();

        }

        #endregion

        #region Задача 2
        static void Task2()
        {
            Console.WriteLine("Задача 2");

            List<Person> people = new List<Person> { new Person("Анна", new List<Hobby> { new Hobby("музыка", "Обязательно послушаю новый альбом!") }), new Person("Иван", new List<Hobby> { new Hobby("футбол", "Нужно посмотреть матч!") }), new Person("Мария", new List<Hobby> { new Hobby("кино", "С удовольствием схожу на премьеру!") }), new Person("Дмитрий", new List<Hobby> { new Hobby("программирование", "Интересно попробовать новые технологии!") }) };
            HobbyTracker tracker = new HobbyTracker(people);

            tracker.HobbyMatched += HobbyTracker.ShowHobbyReaction;

            Console.Write("Введите событие: ");
            string eventName = Console.ReadLine() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(eventName))
            {
                Console.WriteLine("Название события не может быть пустым");
                Console.WriteLine();
                return;
            }

            tracker.ShowReactions(eventName.Trim());

            Console.WriteLine();
        }

        #endregion
    }
}