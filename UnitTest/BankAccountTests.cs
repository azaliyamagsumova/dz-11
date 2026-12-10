using BankLibrary;
namespace UnitTests;

public sealed class BankAccountTests
{
    // Обычное пополнение
    [Fact]
    public void Deposit_ValidAmount_IncreasesBalance()
    {
        // Arrange
        BankAccountFactory factory = new BankAccountFactory();
        int accountNumber = factory.CreateAccount(100m);
        BankAccount account = factory.GetAccount(accountNumber);

        // Act
        account.Deposit(50m);

        // Assert
        Assert.Equal(150m, account.Balance);
    }

    // Пополнение на минимальную положительную сумму
    [Fact]
    public void Deposit_MinimumPositiveAmount_IncreasesBalance()
    {
        // Arrange
        BankAccountFactory factory = new BankAccountFactory();
        int accountNumber = factory.CreateAccount(100m);
        BankAccount account = factory.GetAccount(accountNumber);

        // Act
        account.Deposit(0.01m);

        // Assert
        Assert.Equal(100.01m, account.Balance);
    }

    // Пополнение на ноль
    [Fact]
    public void Deposit_ZeroAmount_ThrowsException()
    {
        // Arrange
        BankAccountFactory factory = new BankAccountFactory();
        int accountNumber = factory.CreateAccount(100m);
        BankAccount account = factory.GetAccount(accountNumber);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => account.Deposit(0m));
    }

    // Пополнение на отрицательную сумму
    [Fact]
    public void Deposit_NegativeAmount_ThrowsException()
    {
        // Arrange
        BankAccountFactory factory = new BankAccountFactory();
        int accountNumber = factory.CreateAccount(100m);
        BankAccount account = factory.GetAccount(accountNumber);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => account.Deposit(-50m));
    }
}

