using System.Collections;

namespace labTumakov.Class
{
    public class Creator
    {
        private static Hashtable _buildings = new Hashtable();
        private Creator()
        {
        }

        #region Создание зданий

        /// <summary>
        /// Создает здание со всеми характеристиками
        /// </summary>
        public static int CreateBuild(double height, int floors, int apartments, int entrances)
        {
            if (height <= 0 || floors <= 0 || apartments < 0 || entrances < 0)
                return 0;

            Building building = new Building(height, floors, apartments, entrances);
            _buildings.Add(building.BuildingNumber, building);
            return building.BuildingNumber;
        }

        /// <summary>
        /// Создает здание по высоте и количеству этажей
        /// </summary>
        public static int CreateBuild(double height, int floors)
        {
            if (height <= 0 || floors <= 0)
                return 0;

            Building building = new Building(height, floors);
            _buildings.Add(building.BuildingNumber, building);
            return building.BuildingNumber;
        }

        #endregion

        #region Удаление здания

        /// <summary>
        /// Удаляет здание из хеш-таблицы по номеру
        /// </summary>
        public static bool DeleteBuild(int buildingNumber)
        {
            if (!_buildings.ContainsKey(buildingNumber))
                return false;

            _buildings.Remove(buildingNumber);
            return true;
        }

        #endregion

        #region Получение здания

        /// <summary>
        /// Возвращает здание по номеру.
        /// </summary>
        public static Building? GetBuild(int buildingNumber)
        {
            return _buildings[buildingNumber] as Building;
        }

        #endregion
    }
}
