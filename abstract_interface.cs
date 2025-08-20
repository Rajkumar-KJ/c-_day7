using System;

public abstract class  Vehicle
{
    public string Name;
    public int Speed;

    public Vehicle(string name, int speed)
    {
        Name = name;
        Speed = speed;
    }
    public abstract void start();
}

interface IDriveable
{  
    void Drive();
}

interface IFlyable
{
    void Fly();
}

class Car : Vehicle, IDriveable
{
    public Car(string name, int speed) : base(name, speed){}

    public override void start()
    {
        Console.WriteLine("starting..");
    }

    public void Drive()
    {
        Console.WriteLine("Goo..");
    }
}

class AirPlane : Vehicle, IFlyable
{
    public AirPlane(string name, int speed) : base(name, speed) { }

    public override void start()
    {
        Console.WriteLine("starting..");
    }

    public void Fly()
    {
        Console.WriteLine("Goo..");
    }
}