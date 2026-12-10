namespace BuildingLibrary
{
    [DevelopInfo("Азалия", "КФУ")]
    public class Building
    {
        private static int _lastBuildingNumber = 0;
        public int BuildingNumber { get; private set; }
        private double _height;
        private int _floorCount;
        private int _apartmentCount;
        private int _entranceCount; 
        
        public double Height
        {
            get { return _height; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Высота здания должна быть больше нуля");
                _height = value;
            }
        }

        public int FloorCount
        {
            get { return _floorCount; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Количество этажей должно быть положительным");
                _floorCount = value;
            }
        }

        public int ApartmentCount
        {
            get { return _apartmentCount; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException(
                        "Количество квартир должно быть больше нуля.");
                }

                _apartmentCount = value;
            }
        }

        public int EntranceCount
        {
            get { return _entranceCount; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException(
                        "Количество подъездов должно быть больше нуля.");
                }

                _entranceCount = value;
            }
        }

        /// <summary>
        /// Создаёт здание и присваивает ему уникальный номер
        /// </summary>
        internal Building()
        {
            BuildingNumber = GenerateBuildingNumber();
        }

        /// <summary>
        /// Генерирует следующий номер здания
        /// </summary>
        /// <returns>Уникальный номер здания</returns>
        private static int GenerateBuildingNumber()
        {
            _lastBuildingNumber++;
            return _lastBuildingNumber;
        }

        /// <summary>
        /// Проверяет возможность равномерного распределения квартир по подъездам и этажам
        /// </summary>
        public void ValidateApartmentCount()
        {
            if (_apartmentCount % (_floorCount * _entranceCount) != 0)
                throw new ArgumentException("Количество квартир должно делиться без остатка на количество подъездов и общее количество этажей");
        }

        /// <summary>
        /// Вычисляет высоту одного этажа
        /// </summary>
        /// <returns>Высота этажа в метрах</returns>
        public double CalculateFloorHeight()
        {
            return Height / FloorCount;
        }

        /// <summary>
        /// Вычисляет количество квартир в одном подъезде
        /// </summary>
        /// <returns>Количество квартир в подъезде</returns>
        public int CalculateApartmentsPerEntrance()
        {
            return ApartmentCount / EntranceCount;
        }

        /// <summary>
        /// Вычисляет количество квартир на одном этаже
        /// </summary>
        /// <returns>Количество квартир на этаже в одном подъезде</returns>
        public int CalculateApartmentsPerFloor()
        {
            return ApartmentCount / (FloorCount * EntranceCount);
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Номер здания: {BuildingNumber}, высота здания: {Height:F2}м, количество этажей: {FloorCount}, количество квартир: {ApartmentCount}, " +
                $"количество подъездов: {EntranceCount}, высота этажа: {CalculateFloorHeight():F2}м, квартир на подъезд: {CalculateApartmentsPerEntrance()}, квартир на этаж: {CalculateApartmentsPerFloor()}");
        }
    }
}