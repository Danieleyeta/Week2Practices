// See https://aka.ms/new-console-template for more information


namespace Week2Practices
{
    class Program
    {
        static void Main(string[] args)
        {
            var account = new BankAccount

            {
                AccountHolder = "John Doe",
                Balance = 1000m
            };

            account.Deposit(500m);
            account.withdraw(200m);

            Console.WriteLine($"Account Holder: {account.AccountHolder}, you have {account.Balance} left in your account");
        }
    }
}
