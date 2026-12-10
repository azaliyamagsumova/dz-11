using BankLibrary;
namespace BankUnitTest;

public class BankAccountTests
{
    // Обычное пополнение
    [Test]
    public void Deposit_ValidAmount_IncreasesBalance()
    {
        BankAccountFactory factory = new BankAccountFactory();
        int accountNumber = factory.CreateAccount(100m);
        BankAccount account = factory.GetAccount(accountNumber);

        account.Deposit(50m); 

        Assert.That(account.Balance, Is.EqualTo(150m));
    }

    // Пополнение на минимальную положительную сумму
    [Test]
    public void Deposit_MinimumPositiveAmount_IncreasesBalance()
    {
        BankAccountFactory factory = new BankAccountFactory();
        int accountNumber = factory.CreateAccount(100m);
        BankAccount account = factory.GetAccount(accountNumber);

        account.Deposit(0.01m);

        Assert.That(account.Balance, Is.EqualTo(100.01m));
    }

    // Пополнение на ноль
    [Test]
    public void Deposit_ZeroAmount_ThrowsException()
    {
        BankAccountFactory factory = new BankAccountFactory();
        int accountNumber = factory.CreateAccount(100m);
        BankAccount account = factory.GetAccount(accountNumber);

        Assert.Throws<ArgumentException>(() => account.Deposit(0m));
    }

    // Пополнение на отрицательную сумму
    [Test]
    public void Deposit_NegativeAmount_ThrowsException()
    {
        BankAccountFactory factory = new BankAccountFactory();
        int accountNumber = factory.CreateAccount(100m);
        BankAccount account = factory.GetAccount(accountNumber);

        Assert.Throws<ArgumentException>(() => account.Deposit(-50m));
    }
    
    // Обычное снятие
    [Test]
    public void Withdraw_ValidAmount_DecreasesBalance()
    {
        BankAccountFactory factory = new BankAccountFactory();
        int accountNumber = factory.CreateAccount(100m);
        BankAccount account = factory.GetAccount(accountNumber);

        account.Withdraw(40m);

        Assert.That(account.Balance, Is.EqualTo(60m));
    }

    // Снятие всей суммы
    [Test]
    public void Withdraw_ExactBalance_LeavesZero()
    {
        BankAccountFactory factory = new BankAccountFactory();
        int accountNumber = factory.CreateAccount(100m);
        BankAccount account = factory.GetAccount(accountNumber);

        account.Withdraw(100m);

        Assert.That(account.Balance, Is.EqualTo(0m));
    }

    // Снятие на ноль
    [Test]
    public void Withdraw_ZeroAmount_ThrowsException()
    {
        BankAccountFactory factory = new BankAccountFactory();
        int accountNumber = factory.CreateAccount(100m);
        BankAccount account = factory.GetAccount(accountNumber);

        Assert.Throws<ArgumentException>(() => account.Withdraw(0m));
    }

    // Снятие отрицательной суммы
    [Test]
    public void Withdraw_NegativeAmount_ThrowsException()
    {
        BankAccountFactory factory = new BankAccountFactory();
        int accountNumber = factory.CreateAccount(100m);
        BankAccount account = factory.GetAccount(accountNumber);

        Assert.Throws<ArgumentException>(() => account.Withdraw(-10m));
    }

    // Снятие суммы больше баланса
    [Test]
    public void Withdraw_AmountExceedsBalance_DoesNotChangeBalance()
    {
        BankAccountFactory factory = new BankAccountFactory();
        int accountNumber = factory.CreateAccount(100m);
        BankAccount account = factory.GetAccount(accountNumber);

        account.Withdraw(150m);

        Assert.That(account.Balance, Is.EqualTo(100m));
    }
    
    // Обычный перевод
    [Test]
    public void Transfer_ValidAmount_ChangesBothBalances()
    {
        BankAccountFactory factory = new BankAccountFactory();

        int firstNumber = factory.CreateAccount(100m);
        int secondNumber = factory.CreateAccount(50m);

        BankAccount firstAccount = factory.GetAccount(firstNumber);
        BankAccount secondAccount = factory.GetAccount(secondNumber);

        secondAccount.Transfer(firstAccount, 40m);

        Assert.That(firstAccount.Balance, Is.EqualTo(60m));
        Assert.That(secondAccount.Balance, Is.EqualTo(90m));
    }

// Перевод всей суммы
    [Test]
    public void Transfer_ExactBalance_TransfersAllMoney()
    {
        BankAccountFactory factory = new BankAccountFactory();

        int firstNumber = factory.CreateAccount(100m);
        int secondNumber = factory.CreateAccount(50m);

        BankAccount firstAccount = factory.GetAccount(firstNumber);
        BankAccount secondAccount = factory.GetAccount(secondNumber);

        secondAccount.Transfer(firstAccount, 100m);

        Assert.That(firstAccount.Balance, Is.EqualTo(0m));
        Assert.That(secondAccount.Balance, Is.EqualTo(150m));
    }
    
    // Перевод нулевой суммы
    [Test]
    public void Transfer_ZeroAmount_ThrowsException()
    {
        BankAccountFactory factory = new BankAccountFactory();

        int firstNumber = factory.CreateAccount(100m);
        int secondNumber = factory.CreateAccount(50m);

        BankAccount firstAccount = factory.GetAccount(firstNumber);
        BankAccount secondAccount = factory.GetAccount(secondNumber);

        Assert.Throws<ArgumentException>(
            () => secondAccount.Transfer(firstAccount, 0m));
    }

    // Перевод отрицательной суммы
    [Test]
    public void Transfer_NegativeAmount_ThrowsException()
    {
        BankAccountFactory factory = new BankAccountFactory();

        int firstNumber = factory.CreateAccount(100m);
        int secondNumber = factory.CreateAccount(50m);

        BankAccount firstAccount = factory.GetAccount(firstNumber);
        BankAccount secondAccount = factory.GetAccount(secondNumber);

        Assert.Throws<ArgumentException>(
            () => secondAccount.Transfer(firstAccount, -10m));
    }

    // Перевод суммы больше баланса
    [Test]
    public void Transfer_AmountExceedsBalance_DoesNotChangeBalances()
    {
        BankAccountFactory factory = new BankAccountFactory();

        int firstNumber = factory.CreateAccount(100m);
        int secondNumber = factory.CreateAccount(50m);

        BankAccount firstAccount = factory.GetAccount(firstNumber);
        BankAccount secondAccount = factory.GetAccount(secondNumber);

        secondAccount.Transfer(firstAccount, 150m);

        Assert.That(firstAccount.Balance, Is.EqualTo(100m));
        Assert.That(secondAccount.Balance, Is.EqualTo(50m));
    }
}