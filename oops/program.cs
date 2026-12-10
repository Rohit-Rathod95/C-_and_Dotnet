using System;

interface RBI
{
    void calculateIntrest();
}

abstract class BankAccount
{
    protected int cust_id;
    protected string cust_name;
    protected string city;
    protected long accountNo;
    protected long balance;
    protected decimal intrestAmount;

    public void inputdata()
    {
        Console.WriteLine("Enter Customer ID:");
        cust_id = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter Customer Name:");
        cust_name = Console.ReadLine();

        Console.WriteLine("Enter City:");
        city = Console.ReadLine();

        Console.WriteLine("Enter Account Number:");
        accountNo = long.Parse(Console.ReadLine());

        Console.WriteLine("Enter Initial Balance:");
        balance = long.Parse(Console.ReadLine());
    }

    public void displaydata()
    {
        Console.WriteLine("\n--- Customer Details ---");
        Console.WriteLine("Name: " + cust_name);
        Console.WriteLine("ID: " + cust_id);
        Console.WriteLine("City: " + city);
        Console.WriteLine("Account No: " + accountNo);
        Console.WriteLine("Balance: " + balance);
    }

    public abstract void deposit();
    public abstract void withdraw();
    public abstract void intrest();
}

abstract class SavingsAccount : BankAccount, RBI
{
    protected const decimal minIntrestRate = 4m;
    protected const long minBalance = 1000;
    protected const long maxWithdrawal = 50000;

    public override void withdraw()
    {
        Console.WriteLine("Enter withdrawal amount:");
        long n = long.Parse(Console.ReadLine());

        if (n <= 0 || n > maxWithdrawal || balance - n < minBalance)
        {
            Console.WriteLine("Cannot Withdraw!");
        }
        else
        {
            balance -= n;
            Console.WriteLine("Updated Balance: " + balance);
        }
    }

    public override void deposit()
    {
        Console.WriteLine("Enter deposit amount:");
        long n = long.Parse(Console.ReadLine());

        if (n <= 0)
        {
            Console.WriteLine("Invalid Amount!");
            return;
        }

        balance += n;
        Console.WriteLine("Updated Balance: " + balance);
    }

    public abstract void calculateIntrest();
}

abstract class CurrentAccount : BankAccount, RBI
{
    protected const decimal minIntrestRate = 2m;
    protected const long minBalance = 500;
    protected const long maxWithdrawal = 100000;

    public override void withdraw()
    {
        Console.WriteLine("Enter withdrawal amount:");
        long n = long.Parse(Console.ReadLine());

        if (n <= 0 || n > maxWithdrawal || balance - n < minBalance)
        {
            Console.WriteLine("Cannot Withdraw!");
        }
        else
        {
            balance -= n;
            Console.WriteLine("Updated Balance: " + balance);
        }
    }

    public override void deposit()
    {
        Console.WriteLine("Enter deposit amount:");
        long n = long.Parse(Console.ReadLine());

        if (n <= 0)
        {
            Console.WriteLine("Invalid Amount!");
            return;
        }

        balance += n;
        Console.WriteLine("Updated Balance: " + balance);
    }

    public abstract void calculateIntrest();
}

class Intrest1 : SavingsAccount
{
    public override void calculateIntrest()
    {
        Console.WriteLine("Enter Savings Interest Rate:");
        decimal rate = decimal.Parse(Console.ReadLine());

        if (rate < minIntrestRate)
        {
            Console.WriteLine("Interest rate cannot be below 4%!");
            return;
        }

        intrestAmount = (balance * rate) / 100;

        Console.WriteLine("Interest Rate: " + rate + "%");
        Console.WriteLine("Interest Amount: " + intrestAmount);
    }

    public override void intrest()
    {
        calculateIntrest();
    }
}

class Intrest2 : CurrentAccount
{
    public override void calculateIntrest()
    {
        Console.WriteLine("Enter Current Account Interest Rate:");
        decimal rate = decimal.Parse(Console.ReadLine());

        if (rate < minIntrestRate)
        {
            Console.WriteLine("Interest rate cannot be below 2%!");
            return;
        }

        intrestAmount = (balance * rate) / 100;

        Console.WriteLine("Interest Rate: " + rate + "%");
        Console.WriteLine("Interest Amount: " + intrestAmount);
    }

    public override void intrest()
    {
        calculateIntrest();
    }
}

class Program
{
    public static void Main()
    {
        BankAccount acc;

        Console.WriteLine("Select Account Type:");
        Console.WriteLine("1. Savings Account");
        Console.WriteLine("2. Current Account");

        int type = int.Parse(Console.ReadLine());

        if (type == 1)
        {
            acc = new Intrest1();
        }
        else if (type == 2)
        {
            acc = new Intrest2();
        }
        else
        {
            Console.WriteLine("Invalid Account Type!");
            return;
        }

        int choice;

        do
        {
            Console.WriteLine("\n===== BANK MENU =====");
            Console.WriteLine("1. Input Customer Data");
            Console.WriteLine("2. Display Customer Data");
            Console.WriteLine("3. Deposit Money");
            Console.WriteLine("4. Withdraw Money");
            Console.WriteLine("5. Calculate Interest");
            Console.WriteLine("0. Exit");

            Console.WriteLine("Enter Choice:");
            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    acc.inputdata();
                    break;

                case 2:
                    acc.displaydata();
                    break;

                case 3:
                    acc.deposit();
                    break;

                case 4:
                    acc.withdraw();
                    break;

                case 5:
                    RBI rbi = (RBI)acc;
                    rbi.calculateIntrest();
                    break;

                case 0:
                    Console.WriteLine("Thank You!");
                    break;

                default:
                    Console.WriteLine("Invalid Choice!");
                    break;
            }

        } while (choice != 0);
    }
}