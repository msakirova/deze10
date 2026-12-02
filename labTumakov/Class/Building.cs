namespace labTumakov.Class
{
    public class Building
    {
        private static int _lastBuildingNumber = 0;
        private int _buildingNumber;
        private double _height;
        private int _floors;
        private int _apartments;
        private int _entrances;

        #region Свойства

        public int BuildingNumber { get { return _buildingNumber; } }
        public double Height { get { return _height; } }
        public int Floors { get { return _floors; } }
        public int Apartments { get { return _apartments; } }
        public int Entrances { get { return _entrances; } }

        #endregion

        #region Конструкторы

        /// <summary>
        /// Создает здание с заданными характеристиками
        /// </summary>
        internal Building(double height, int floors, int apartments, int entrances)
        {
            _buildingNumber = _lastBuildingNumber;
            _lastBuildingNumber++;
            _height = height;
            _floors = floors;
            _apartments = apartments;
            _entrances = entrances;
        }

        /// <summary>
        /// Создает здание с высотой и количеством этажей
        /// </summary>
        internal Building(double height, int floors)
        {
            _buildingNumber = _lastBuildingNumber;
            _lastBuildingNumber++;
            _height = height;
            _floors = floors;
            _apartments = 0;
            _entrances = 0;
        }

        #endregion

        #region Расчет характеристик

        /// <summary>
        /// Вычисляет высоту одного этажа
        /// </summary>
        public double GetFloorHeight()
        {
            if (_floors == 0)
                return 0;

            return _height / _floors;
        }

        /// <summary>
        /// Вычисляет количество квартир на одном этаже
        /// </summary>
        public int GetApartmentsPerFloor()
        {
            if (_floors == 0)
                return 0;

            return _apartments / _floors;
        }

        /// <summary>
        /// Вычисляет количество квартир в одном подъезде.
        /// </summary>
        public int GetApartmentsPerEntrance()
        {
            if (_entrances == 0)
                return 0;

            return _apartments / _entrances;
        }

        #endregion

        #region Вывод информации

        /// <summary>
        /// Возвращает информацию о здании
        /// </summary>
        public void PrintInformation()
        {
            Console.WriteLine($"Номер: {_buildingNumber}\n Высота: {_height}\n Этажей: {_floors}\n Квартир: {_apartments}\n Подъездов: {_entrances}");
        }

        #endregion
    }
}
