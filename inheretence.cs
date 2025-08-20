using System;
using System.Diagnostics.Contracts;
class Inheretence
{
    public string Name; //{ get; set; }
    public double Salary; //{ get; set; }

   public Inheretence(string name, double salary)
    {
        Name = name;
        Salary = salary;
    }

    public void Display()
    {
        Console.WriteLine($"Name: {Name}, Salary: {Salary}");
    }
}

class Manager: Inheretence
{
    public double Bonus; //{ get; set; }
        
    public Manager(string name, double salary, double bonus) : base(name, salary) 
    {
        Bonus = bonus;
    }

    public void DisplayManager()
    {
        Console.WriteLine($"Bonus: {Bonus}");
    }
}

class Employee : Inheretence
{
    public int Contract_years;// { get; set; }

    public Employee(string name, Double salary, int contract):base(name, salary)
    {
        Contract_years = contract;
    }
    public void DisplayEmployee()
    {
        Console.WriteLine($"Contract Years: {Contract_years}");
    }
}

