using System;
using System.Collections.Generic;
using System.Linq;

namespace BestBankApp
{

    abstract class Account
    {
        public string AccountNumber { get; protected set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public decimal Balance { get; protected set; }

        // Constructor
        public Account(string userName, string password)
        {
            UserName = userName;
            Password = password;
            AccountNumber = GenerateAccountNumber();
            Balance = 0.0m;
        }



        private string GenerateAccountNumber()
        {
            Random random = new Random();
            return string.Concat(Enumerable.Range(0, 10)
                .Select(_ => random.Next(0, 10).ToString()));
        }

        // Abstract methods to be implemented by child classes
        public abstract void Deposit(decimal amount);
        public abstract void Withdraw(decimal amount);
    }


    class SavingsAccount : Account
    {
        public SavingsAccount(string userName, string password) : base(userName, password) { }

        public override void Deposit(decimal amount)
        {
            if (amount > 0)
                Balance += amount;
        }

        public override void Withdraw(decimal amount)
        {
            if (amount > 0 && amount <= Balance)
                Balance -= amount;
            else
                Console.WriteLine("Insufficient funds or invalid amount.");
        }
    }

    class CurrentAccount : Account
    {
        public CurrentAccount(string userName, string password) : base(userName, password) { }

        public override void Deposit(decimal amount)
        {
            if (amount > 0)
                Balance += amount;
        }

        public override void Withdraw(decimal amount)
        {
            if (amount > 0 && amount <= Balance)
                Balance -= amount;
            else
                Console.WriteLine("Insufficient funds or invalid amount.");
        }
    }


    class BankSystem
    {
        private List<Account> accounts = new List<Account>();

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== BEST BANK =====");
                Console.WriteLine("1. Create Account");
                Console.WriteLine("2. Log In");
                Console.WriteLine("3. Exit");
                Console.Write("Select Option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateAccount();
                        break;
                    case "2":
                        LogIn();
                        break;
                    case "3":
                        Console.WriteLine("Thank you for using Best Bank. Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid selection. Try again.");
                        break;
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }

        private void CreateAccount()
        {
            Console.Clear();
            Console.WriteLine("===== Create New Account =====");
            Console.Write("Enter Username: ");
            string userName = Console.ReadLine();
            Console.Write("Enter Password: ");
            string password = Console.ReadLine();
            Console.WriteLine("Select Account Type:");
            Console.WriteLine("1. Savings Account");
            Console.WriteLine("2. Current Account");
            Console.Write("Choice: ");
            string typeChoice = Console.ReadLine();

            Account newAccount = null;

            if (typeChoice == "1")
                newAccount = new SavingsAccount(userName, password);
            else if (typeChoice == "2")
                newAccount = new CurrentAccount(userName, password);
            else
            {
                Console.WriteLine("Invalid account type.");
                return;
            }

            accounts.Add(newAccount);
            Console.WriteLine("\nAccount successfully created!");
            Console.WriteLine($"Account Number: {newAccount.AccountNumber}");
        }

        private void LogIn()
        {
            Console.Clear();
            Console.WriteLine("===== Log In =====");
            Console.Write("Enter Username: ");
            string userName = Console.ReadLine();
            Console.Write("Enter Password: ");
            string password = Console.ReadLine();

            var userAccount = accounts.FirstOrDefault(a => a.UserName == userName && a.Password == password);
            if (userAccount != null)
            {
                Console.WriteLine($"\nWelcome back, {userAccount.UserName}!");
                UserMenu(userAccount);
            }
            else
            {
                Console.WriteLine("Invalid username or password.");
            }
        }

        private void UserMenu(Account account)
        {
            bool loggedIn = true;
            while (loggedIn)
            {
                Console.WriteLine("\n===== ACCOUNT MENU =====");
                Console.WriteLine("1. View Balance");
                Console.WriteLine("2. Deposit");
                Console.WriteLine("3. Withdraw");
                Console.WriteLine("4. Log Out");
                Console.Write("Choose Option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine($"Your Balance: ₦{account.Balance}");
                        break;
                    case "2":
                        Console.Write("Enter Deposit Amount: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal depositAmount))
                        {
                            account.Deposit(depositAmount);
                            Console.WriteLine($"Deposit successful! New Balance: ₦{account.Balance}");
                        }
                        else
                        {
                            Console.WriteLine("Invalid amount.");
                        }
                        break;
                    case "3":
                        Console.Write("Enter Withdrawal Amount: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal withdrawAmount))
                        {
                            account.Withdraw(withdrawAmount);
                            Console.WriteLine($"New Balance: ₦{account.Balance}");
                        }
                        else
                        {
                            Console.WriteLine("Invalid amount.");
                        }
                        break;
                    case "4":
                        Console.WriteLine("Logging out...");
                        loggedIn = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            BankSystem bankSystem = new BankSystem();
            bankSystem.Run();
        }
    }
}