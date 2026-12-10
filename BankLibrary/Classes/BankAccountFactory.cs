using System.Collections;

namespace BankLibrary;

public class BankAccountFactory
{
    private Hashtable _accounts = new Hashtable();

    /// <summary>
    /// Создает счет со значениями по умолчанию
    /// </summary>
    public int CreateAccount()
    {
        BankAccount account = new BankAccount();
        _accounts.Add(account.AccountNumber, account);
        return account.AccountNumber;
    }

    /// <summary>
    /// Создает счет с заданным балансом
    /// </summary>
    public int CreateAccount(decimal balance)
    {
        BankAccount account = new BankAccount(balance);
        _accounts.Add(account.AccountNumber, account);
        return account.AccountNumber;
    }

    /// <summary>
    /// Создает счет с заданным типом
    /// </summary>
    public int CreateAccount(BankAccountType accountType)
    {
        BankAccount account = new BankAccount(accountType);
        _accounts.Add(account.AccountNumber, account);

        return account.AccountNumber;
    }
    
    /// <summary>
    /// Создает счет с заданным балансом и типом
    /// </summary>
    public int CreateAccount(decimal balance, BankAccountType accountType)
    {
        BankAccount account = new BankAccount(balance, accountType);
        _accounts.Add(account.AccountNumber, account);
        return account.AccountNumber;
    }

    /// <summary>
    /// Возвраащет счет по его номеру
    /// </summary>
    public BankAccount GetAccount(int accountNumber)
    {
        return (BankAccount)_accounts[accountNumber];
    }

    /// <summary>
    /// Выводит все счета
    /// </summary>
    public void PrintAllAccounts()
    {
        foreach (BankAccount account in _accounts.Values)
        {
            account.PrintBankAccount();
        }
    }     
    /// <summary>
    /// Закрывает счет по его номеру, предварительно записав операции в файл
    /// </summary>
    /// <param name="accountNumber"></param>
    public void CloseAccount(int accountNumber)
    {
        BankAccount account = GetAccount(accountNumber);

        if (account != null)
        {
            account.Dispose();
            _accounts.Remove(accountNumber);
        }
    }
}