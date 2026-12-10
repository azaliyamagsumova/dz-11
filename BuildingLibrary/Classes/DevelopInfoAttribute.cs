namespace BuildingLibrary;

[AttributeUsage(AttributeTargets.Class)]
public class DevelopInfoAttribute : Attribute
{
    public string DeveloperName { get; }
    public string OrganizationName { get; }

    public DevelopInfoAttribute(string developerName, string organizationName)
    {
        DeveloperName = developerName;
        OrganizationName = organizationName;
    } 
}