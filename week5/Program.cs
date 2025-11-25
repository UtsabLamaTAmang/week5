class Program
{
    static void Main()
    {
        BankAccount acc = new BankAccount("ACC123", 5000);
        Console.WriteLine("Account Number: " + acc.AccountNumber);

        acc.Deposit(2000);
        acc.Withdraw(1000);

        Console.WriteLine("Remaining Balance: " + acc.Balance);
    }
}
