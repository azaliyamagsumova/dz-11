using BankLibrary;
using BuildingLibrary;
using RationalNumbers;

namespace tumakov_lab;

class Program
{
    public static void Task131()
    {
        Console.WriteLine("Упражнение 13.1 - 13.2, 14.1");
        var factory = new BankAccountFactory();

        var accountNumber = factory.CreateAccount(1000);
        var account = factory.GetAccount(accountNumber);
        account.Holder = "Азалия";
        account.DumpToScreen();
        
        account.Deposit(500); 
        account.Withdraw(200);
        account.Deposit(300);

        Console.WriteLine("Информация о счёте:");
        account.PrintBankAccount();

        Console.WriteLine("\nИстория операций через индексатор:");

        for (var i = 0; i < 3; i++)
        {
            BankTransaction transaction = account[i];
            Console.WriteLine($"Операция {i + 1}: дата — {transaction.DateTransaction}, сумма — {transaction.Amount}");
        }

        factory.CloseAccount(accountNumber);
    }

    public static void TaskDz131()
    {
        Console.WriteLine("\nДомашнее задание 13.1 - 13.2");
        var buildings = new Buildings();
        
        int number1 = Creator.CreateBuilding();
        int number2 = Creator.CreateBuilding(45, 9, 108, 3);
        
        Building building1 = Creator.GetBuilding(number1);
        Building building2 = Creator.GetBuilding(number2);
        
        buildings[0] = building1;
        buildings[1] = building2;
        
        Console.WriteLine("Первое здание:");
        buildings[0].PrintInfo();
        Console.WriteLine("\nВторое здание:");
        buildings[1].PrintInfo();
    }
    
    public static void Task142()
    {
        Console.WriteLine("\nУпражнение 14.2");
        object[] attributes = typeof(RationalNumber).GetCustomAttributes(typeof(DeveloperInfoAttribute), false);

        foreach (DeveloperInfoAttribute attribute in attributes)
        {
            if (attribute.DevelopmentDate == null)
                Console.WriteLine($"Разработчик: {attribute.DeveloperName}");
            else
                Console.WriteLine($"Разработчик: {attribute.DeveloperName}, дата разработки: {attribute.DevelopmentDate}");
        }
    }

    public static void TestDeveloperInfo()
    {
        Console.WriteLine("\nДомашнее задание 14.1");
        object[] attributes = typeof(Building).GetCustomAttributes(typeof(DevelopInfoAttribute), false);

        foreach (DevelopInfoAttribute attribute in attributes)
            Console.WriteLine($"Разработчик: {attribute.DeveloperName}, организация: {attribute.OrganizationName}");
    }
    
    public static void Main(string[] args)
    {
        Task131();
        TaskDz131();
        Task142();
        TestDeveloperInfo();
    }
}