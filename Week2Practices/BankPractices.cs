using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week2Practices
{
    public class BankPractices
    {
         public static void Run()




        {
            var account = new BankAccount

            {

                AccountHolder = "Daniel",
                Balance = 1000m
            };

            account.Deposit(500m);
            account.Withdraw(200m);

            Console.WriteLine($"Account Holder: {account.AccountHolder}, you have {account.Balance} left in your account");
        }
    }
}
