using System.Collections;

namespace BuildingLibrary;

public class Creator
{
    private static Hashtable _buildings = new Hashtable();

    private Creator()
    {
    }

    /// <summary>
    /// Создает здание с параметрами по умолчанию
    /// </summary>
    public static int CreateBuilding() 
    {
        Building building = new Building
        {
            Height = 30,
            FloorCount = 10,
            ApartmentCount = 100,
            EntranceCount = 2
        };
        _buildings.Add(building.BuildingNumber, building);
        return building.BuildingNumber;
    }

    /// <summary>
    /// Создает здание с параметрами, которые передали при вызове
    /// </summary>
    public static int CreateBuilding(double height, int floorCount, int apartmentCount, int entranceCount)
    {
        Building building = new Building
        {
            Height = height,
            FloorCount = floorCount,
            ApartmentCount = apartmentCount,
            EntranceCount = entranceCount
        };
        building.ValidateApartmentCount();
        _buildings.Add(building.BuildingNumber, building);
        return building.BuildingNumber;
    }

    public static void DeleteBuilding(int buildingNumber)
    {
        if (_buildings.ContainsKey(buildingNumber))
        {
            _buildings.Remove(buildingNumber);
            Console.WriteLine($"Здание №{buildingNumber} удалено!");
        }
        else
        {
            Console.WriteLine($"Здание №{buildingNumber} не найдено");
        }
    }

    public static void PrintAllBuildings()
    {
        foreach (Building building in _buildings.Values)
            building.PrintInfo();
    }
    
    /// <summary>
    /// Возвращает здание из хеш-таблицы по его номеру.
    /// </summary>
    /// <param name="buildingNumber"></param>
    /// <returns></returns>
    public static Building GetBuilding(int buildingNumber)
    {
        return (Building)_buildings[buildingNumber];
    }
}