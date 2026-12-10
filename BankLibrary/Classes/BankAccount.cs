using System.Diagnostics;

namespace BankLibrary;

public class BankAccount : IDisposable
{
    private static int _nextAccountNumber = 1;

    private Queue<BankTransaction> _transactions = new Queue<BankTransaction>();
    
    public int AccountNumber { get; }
    public decimal Balance { get; set; }
    public BankAccountType AccountType { get; }
    public string Holder { get; set; } = string.Empty;

    /// <summary>
    /// Генерирует следующий номер счета
    /// </summary>
    /// <returns>Уникальный номер счета</returns>
    private static int GenerateAccountNumber()
    {
        return _nextAccountNumber++;
    }

    /// <summary>
    /// Создает банковский счет со значениями по умолчанию
    /// </summary>
    internal BankAccount()
    {
        AccountNumber = GenerateAccountNumber();
        Balance = 0;
        AccountType = BankAccountType.Текущий;
    }

    /// <summary>
    /// Создает банковский счет с заданным балансом
    /// </summary>
    /// <param name="balance">баланс</param>
    internal BankAccount(decimal balance)
    {
        AccountNumber = GenerateAccountNumber();
        Balance = balance;
        AccountType = BankAccountType.Текущий;
    }

    /// <summary>
    /// Создает банковский счет с заданным типом банковского счета
    /// </summary>
    /// <param name="accountType">тип банковского счета</param>
    internal BankAccount(BankAccountType accountType)
    {
        AccountNumber = GenerateAccountNumber();
        Balance = 0;
        AccountType = accountType;
    }

    /// <summary>
    /// Создает банковский счет с заданным балансом и типом банковского счета
    /// </summary>
    /// <param name="balance">баланс</param>
    /// <param name="accountType">тип банковского счета</param>
    internal BankAccount(decimal balance, BankAccountType accountType)
    {
        AccountNumber = GenerateAccountNumber();
        Balance = balance;
        AccountType = accountType;
    }

    internal BankAccount(int accountNumber, decimal balance, BankAccountType accountType, string holder)
    {
        AccountNumber = accountNumber;
        Balance = balance;
        AccountType = accountType;
        Holder = holder;
    }

    /// <summary>
    /// Метод, который позволяет положить деньги на счет
    /// </summary>
    /// <param name="amount">Сумма пополнения</param>
    /// <exception cref="ArgumentException">Выбрасывается, если переданная сумма меньше или равна нулю</exception>
    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Сумма пополнения должна быть больше нуля");
        Balance += amount;
        _transactions.Enqueue(new BankTransaction(amount));
    }

    /// <summary>
    /// Метод, который позволяет снять деньги со счёта, если баланса достаточно
    /// </summary>
    /// <param name="amount">Сумма снятия</param>
    /// <exception cref="ArgumentException">Выбрасывается, если снимаемая сумма меньше или равна нулю</exception>
    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Сумма, снимаемая со счета, должна быть больше нуля");
        if (Balance >= amount)
        {
            Balance -= amount;
            _transactions.Enqueue(new BankTransaction(-amount));
            Console.WriteLine("Деньги успешно сняты!");
        }
        else
            Console.WriteLine("Недостаточно средств на счете");
    }

    /// <summary>
    /// Метод для перечисления денег с одного счета на другой
    /// </summary>
    /// <param name="accountFrom">аккаунт с которого переводят</param>
    /// <param name="amount">сумма перечисления</param>
    public void Transfer(BankAccount accountFrom, decimal amount)
    {
        if (accountFrom == null)
            throw new ArgumentNullException(nameof(accountFrom));

        if (amount <= 0)
            throw new ArgumentException("Сумма перевода должна быть больше нуля");

        if (accountFrom == this)
            throw new ArgumentException("Нельзя переводить деньги на тот же счет");

        if (accountFrom.Balance >= amount)
        {
            accountFrom.Withdraw(amount);
            Deposit(amount);
            Console.WriteLine("Перевод успешно выполнен!");
        }
        else
            Console.WriteLine("Недостаточно средств для перевода");
    }

    public void PrintTransactions()
    {
        Console.WriteLine("\nИстория операций: ");

        foreach (BankTransaction transaction in _transactions)
        {
            string operationType = transaction.Amount >= 0 ? "Пополнение" : "Снятие";
            Console.WriteLine($"Номер счета: {AccountNumber}, дата выполнения операции: {transaction.DateTransaction}, операция: {operationType}, сумма операции: {transaction.Amount}");
        }
    }

    public void PrintBankAccount()
    {
        Console.WriteLine($"Номер счета: {AccountNumber}, владелец: {Holder}, баланс: {Balance}, тип счета: {AccountType}");
    }

    public void Dispose()
    {
        string filePath = $"..\\..\\..\\Files\\TransactionAccount{AccountNumber}.txt";

        using (StreamWriter writer = new StreamWriter(filePath))
        {
            foreach (BankTransaction transaction in _transactions)
            {
                string operationType = transaction.Amount >= 0 ? "Пополнение" : "Снятие";
                writer.WriteLine($"Номер счета: {AccountNumber}, дата выполнения операции: {transaction.DateTransaction}, операция: {operationType}, сумма операции: {transaction.Amount}");
            }
        }

        GC.SuppressFinalize(this);
    }

    // Упражнение 12.1
    public static bool operator ==(BankAccount account1, BankAccount account2)
    {
        if (ReferenceEquals(account1, account2))
            return true;
        if (account1 is null || account2 is null)
            return false;
        return account1.Equals(account2);
    }

    public static bool operator !=(BankAccount account1, BankAccount account2)
    {
        return !(account1 == account2);
    }
    
    public override bool Equals(object? obj)
    {
        if (obj is not BankAccount account)
            return false;
        return AccountNumber == account.AccountNumber && Balance == account.Balance && AccountType == account.AccountType;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(AccountNumber, Balance, AccountType);
    }

    public override string ToString()
    {
        return $"Номер счета: {AccountNumber}, владелец: {Holder}, тип счета: {AccountType}, баланс: {Balance}";
    }
    
    // Упражнение 13.2
    public BankTransaction this[int index]
    {
        get
        {
            return _transactions.ToArray()[index];
        }
    }
    
    // Упражнение 14.1
    [Conditional("DEBUG_ACCOUNT")]
    public void DumpToScreen()
    {
        Console.WriteLine(this);
    }
}
