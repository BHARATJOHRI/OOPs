using System;
namespace Everything_About_Technical
{
    class BankAccount
    {
        // Private field (hidden from outside)
        private double balance;

        // Public method to deposit money
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                balance += amount;
            }
        }

        // Public method to withdraw money
        public void Withdraw(double amount)
        {
            if (amount > 0 && amount <= balance)
            {
                balance -= amount;
            }
        }

        // Public method to check balance
        public double GetBalance()
        {
            return balance;
        }
    }

    class Encapsulation
    {
        static void Main()
        {
            BankAccount account = new BankAccount();

            account.Deposit(5000);
            account.Withdraw(1000);

            Console.WriteLine("Balance: " + account.GetBalance());
        }
    }
}