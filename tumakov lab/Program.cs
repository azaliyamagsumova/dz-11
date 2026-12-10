using BankLibrary;

namespace tumakov_Lab;

class Program
{
    public static void Task131()
    {
        Console.WriteLine("\nПервая операция:");
        BankTransaction transaction = account[0];

        Console.WriteLine($"Дата: {transaction.DateTransaction}");
        Console.WriteLine($"Сумма: {transaction.Amount}");
    }
    public static void Main(string[] args)
    {
        
    }
}