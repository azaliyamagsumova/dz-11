namespace BankLibrary;

public class BankTransaction
{
    public DateTime DateTransaction { get; }
    public decimal Amount { get;  }
    
 
    /// <summary>
    /// Создает банковскую операцию
    /// </summary>
    /// <param name="amount">Сумма операции</param>
    public BankTransaction(decimal amount)
    {
        DateTransaction = DateTime.Now;
        Amount = amount;
    }
}