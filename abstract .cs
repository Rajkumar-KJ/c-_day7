using System;

abstract class BankAccount
    
{
    public int AccountNumber;
    public double Balance;
    public BankAccount(int number, double balance)
    {
        AccountNumber = number;
        Balance = balance;
    }

    public abstract void Withdraw(double amount);
    public void Deposite(double amount)
    {
        if (amount > 0)
        {
            Balance += amount;
            Console.WriteLine("Deposite successful, Current BAlance : " + Balance);
        }
        else
        {
            Console.WriteLine("Deposite Failed");
        }
    }

    public void Display()
    {
        Console.WriteLine("current Balance: "+Balance);
        Console.WriteLine("Account Number: " + AccountNumber);
    }
}

class SavingsAccount: BankAccount
{
    public SavingsAccount(int number, double balance):base(number, balance){}

    public override void Withdraw(double amount)
    { 
        if(Balance - amount > 0)
        {
            Balance -= amount;
            Console.WriteLine($"Balance: {Balance}");
        }
        else
        {
            Console.WriteLine("withdraw Failed");
        }

    }
}

class CurrentAccount : BankAccount
{
    public CurrentAccount(int number, double balance) : base(number, balance) { }

    public override void Withdraw(double amount)
    {
        if (Balance > 0)
        {
            Balance -= amount;
            Console.WriteLine($"Balance: {Balance}");
        }
        else
        {
            Console.WriteLine("withdraw Failed");
        }

    }
}