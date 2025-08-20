using System;
class Program
{
    static void Main(string[] args)
    {
        Manager m1 = new Manager("John", 80000, 5000);
        m1.Display();
        m1.DisplayManager();

        Employee e1 = new Employee("Rohan", 50000, 3);
        e1.Display();
        e1.DisplayEmployee();

        Console.WriteLine("\n");

        ExpressOrder order = new ExpressOrder(101, 2500, "Credit Card", "Same-Day");
        order.ShowOrder();
        order.ShowPayment();
        order.ShowDelivery();

        Console.WriteLine("\n");

        SavingsAccount s1 = new SavingsAccount(1234, 1000);
        s1.Display();
        s1.Deposite(500);
        s1.Display();
        s1.Withdraw(300);
        s1.Withdraw(1200); 

        Console.WriteLine("\n");

        CurrentAccount c1 = new CurrentAccount(1234, 1000);
        c1.Display();
        c1.Deposite(500);
        c1.Display();
        c1.Withdraw(300);
        c1.Withdraw(1200);

        Console.WriteLine("\n");

        IPayment Payment1 = new CreditCardPayment();
        Payment1.Pay(1500);

        Console.WriteLine("\n");

        Car car1 = new Car("Toyota", 250);
        car1.start();
        car1.Drive();

        AirPlane plane1 = new AirPlane("Toyota", 250);
        plane1.start();
        plane1.Fly();


    }

}   
