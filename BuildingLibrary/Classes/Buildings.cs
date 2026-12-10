namespace BuildingLibrary;

public class Buildings
{
    private Building[] _buildings = new Building[10];
    
    public Building this[int index]
    {
        get
        {
            return _buildings[index];
        }
        set  
        {
            _buildings[index] = value;
        }
    }
}