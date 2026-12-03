namespace deze10.Class
{

    public class StudentManager
    {
        private List<Student> _students;
        private Random _random;
        public event ParticipantsSelectedHandler? ParticipantsSelected;

        #region Конструктор
        public StudentManager()
        {
            _students = new List<Student>();
            _random = new Random();
        }

        #endregion

        #region Загрузка студентов

        /// <summary>
        /// Загружает студентов из файла, где имя и группа разделены точкой с запятой
        /// </summary>
        public bool LoadStudents(string filePath)
        {
            if (!File.Exists(filePath))
                return false;

            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                string[] parts = line.Split(';');
                if (parts.Length != 2)
                    continue;

                string name = parts[0].Trim();
                string group = parts[1].Trim();
                if (name.Length > 0 && group.Length > 0)
                    _students.Add(new Student(name, group));
            }

            return _students.Count > 0;
        }

        #endregion

        #region Получение групп

        /// <summary>
        /// Возвращает список учебных групп без повторений
        /// </summary>
        public List<string> GetGroups()
        {
            List<string> groups = new List<string>();

            foreach (Student student in _students)
            {
                string groupName = student.Group.Split('-')[0].Trim();

                if (!groups.Contains(groupName))
                    groups.Add(groupName);
            }

            return groups;
        }
        #endregion

        #region Выбор участников

        /// <summary>
        /// Выбирает заданное количество студентов от каждой группы
        /// </summary>
        public List<Student> SelectParticipants(int countPerGroup, string historyPath)
        {
            List<List<string>> recentParticipants = LoadRecentParticipants(historyPath);
            List<Student> selectedStudents = new List<Student>();

            foreach (string group in GetGroups())
            {
                List<Student> groupStudents = _students.Where(student => student.Group.Split('-')[0].Trim() == group).ToList();

                List<Student> notRecentlySelected = new List<Student>();
                List<Student> recentlySelected = new List<Student>();

                foreach (Student student in groupStudents)
                {
                    bool participatedRecently = recentParticipants.Any(
                        eventParticipants => eventParticipants.Contains(student.Name + ";" + student.Group));

                    if (participatedRecently)
                        recentlySelected.Add(student);
                    else
                        notRecentlySelected.Add(student);
                }

                Shuffle(notRecentlySelected);
                Shuffle(recentlySelected);

                foreach (Student student in notRecentlySelected)
                {
                    if (selectedStudents.Count(studentInList =>
                        studentInList.Group.Split('-')[0].Trim() == group) >= countPerGroup)
                        break;

                    selectedStudents.Add(student);
                }

                foreach (Student student in recentlySelected)
                {
                    if (selectedStudents.Count(studentInList =>
                        studentInList.Group.Split('-')[0].Trim() == group) >= countPerGroup)
                        break;

                    selectedStudents.Add(student);
                }
            }

            ParticipantsSelected?.Invoke(selectedStudents.Count);

            return selectedStudents;
        }

        /// <summary>
        /// Перемешивает список случайным образом
        /// </summary>
        void Shuffle(List<Student> students)
        {
            for (int i = students.Count - 1; i > 0; i--)
            {
                int randomIndex = _random.Next(i + 1);
                Student temporaryStudent = students[i];
                students[i] = students[randomIndex];
                students[randomIndex] = temporaryStudent;
            }
        }

        /// <summary>
        /// Загружает списки участников трех последних мероприятий
        /// </summary>
        List<List<string>> LoadRecentParticipants(string historyPath)
        {
            List<List<string>> recentParticipants = new List<List<string>>();
            if (!File.Exists(historyPath))
                return recentParticipants;

            string[] lines = File.ReadAllLines(historyPath);
            List<string>? currentEvent = null;

            foreach (string line in lines)
            {
                string[] parts = line.Split(';');
                if (parts.Length == 0)
                    continue;

                if (parts[0] == "EVENT")
                {
                    currentEvent = new List<string>();
                    recentParticipants.Add(currentEvent);
                }
                else if (parts[0] == "STUDENT" && parts.Length >= 3 && currentEvent != null)
                    currentEvent.Add(parts[1] + ";" + parts[2]);
            }

            if (recentParticipants.Count > 3)
                recentParticipants = recentParticipants.Skip(recentParticipants.Count - 3).ToList();

            return recentParticipants;

        }


        /// <summary>
        /// Выводит сообщение о количестве выбранных участников
        /// </summary>
        public static void ShowParticipantsSelected(int count)
        {
            Console.WriteLine($"Событие обработано: выбрано участников — {count}");
        }
        #endregion

        #region Сохранение мероприятия

        /// <summary>
        /// Записывает мероприятие и выбранных участников в файл истории
        /// </summary>
        public void SaveEvent(Event eventInfo, string historyPath)
        {
            string? directory = Path.GetDirectoryName(historyPath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            using StreamWriter writer = new StreamWriter(historyPath, true);
            writer.WriteLine($"EVENT;{eventInfo.Date:dd.MM.yyyy};{eventInfo.Name}");
            foreach (Student student in eventInfo.Participants)
                writer.WriteLine($"STUDENT;{student.Name};{student.Group}");
        }

        #endregion
    }
}
