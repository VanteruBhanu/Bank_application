using System;

namespace SimpleBank
{
    class Account
    {
        public string AccountId;
        public string HolderName;
        public decimal Balance;

        public Account(string id, string name, decimal openingAmount)
        {
            AccountId = id;
            HolderName = name;
            Balance = openingAmount;
        }

        public void Deposit(decimal amount)
        {
            Balance += amount;
            Console.WriteLine("Deposit successful. New Balance = " + Balance);
        }

        public void Withdraw(decimal amount)
        {
            if (amount > Balance)
            {
                Console.WriteLine("Not enough balance!");
            }
            else
            {
                Balance -= amount;
                Console.WriteLine("Withdrawal successful. Remaining Balance = " + Balance);
            }
        }

        public void ShowInfo()
        {
            Console.WriteLine("\n---- Account Details ----");
            Console.WriteLine("Account ID: " + AccountId);
            Console.WriteLine("Name: " + HolderName);
            Console.WriteLine("Balance: " + Balance);
            Console.WriteLine("-------------------------");
        }
    }

    class Bank
    {
        Account[] accounts = new Account[100];   // store 100 accounts
        int count = 0;                           // how many accounts created

        public void CreateAccount()
        {
            Console.Write("Enter Account Holder Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Opening Balance: ");
            decimal balance = Convert.ToDecimal(Console.ReadLine());

            string id = "ACC-" + (1000 + count + 1);
            accounts[count] = new Account(id, name, balance);
            count++;

            Console.WriteLine("\nAccount Created Successfully!");
            accounts[count - 1].ShowInfo();
        }

        public void ShowAccount()
        {
            Console.Write("Enter Account ID: ");
            string id = Console.ReadLine();

            for (int i = 0; i < count; i++)
            {
                if (accounts[i].AccountId == id)
                {
                    accounts[i].ShowInfo();
                    return;
                }
            }
            Console.WriteLine("Account not found!");
        }

        public void Deposit()
        {
            Console.Write("Enter Account ID: ");
            string id = Console.ReadLine();

            for (int i = 0; i < count; i++)
            {
                if (accounts[i].AccountId == id)
                {
                    Console.Write("Enter amount: ");
                    decimal amount = Convert.ToDecimal(Console.ReadLine());
                    accounts[i].Deposit(amount);
                    return;
                }
            }
            Console.WriteLine("Account not found!");
        }

        public void Withdraw()
        {
            Console.Write("Enter Account ID: ");
            string id = Console.ReadLine();

            for (int i = 0; i < count; i++)
            {
                if (accounts[i].AccountId == id)
                {
                    Console.Write("Enter amount: ");
                    decimal amount = Convert.ToDecimal(Console.ReadLine());
                    accounts[i].Withdraw(amount);
                    return;
                }
            }
            Console.WriteLine("Account not found!");
        }

        public void ShowAllAccounts()
        {
            if (count == 0)
            {
                Console.WriteLine("No accounts created yet!");
                return;
            }

            Console.WriteLine("\n------ All Accounts ------");
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(accounts[i].AccountId + " | " + accounts[i].HolderName + " | " + accounts[i].Balance);
            }
            Console.WriteLine("--------------------------");
        }
    }

    class Program
    {
        static void Main()
        {
            Bank bank = new Bank();
            bool run = true;

            while (run)
            {
                Console.WriteLine("\n*** BANK MENU ***");
                Console.WriteLine("1. Create Account");
                Console.WriteLine("2. Show Account Information");
                Console.WriteLine("3. Deposit");
                Console.WriteLine("4. Withdraw");
                Console.WriteLine("5. Show All Accounts");
                Console.WriteLine("6. Exit");
                Console.Write("Enter Your Choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": bank.CreateAccount(); break;
                    case "2": bank.ShowAccount(); break;
                    case "3": bank.Deposit(); break;
                    case "4": bank.Withdraw(); break;
                    case "5": bank.ShowAllAccounts(); break;
                    case "6": run = false; Console.WriteLine("Thank you!"); break;
                    default: Console.WriteLine("Invalid choice!"); break;
                }
            }
        }
    }
}
