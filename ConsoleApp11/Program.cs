using System;

class Program
{
    static void Main(string[] args)
    {
        Car car1 = new Car("Toyota", "Camry", 2022, 4);
        Motorcycle moto1 = new Motorcycle("Yamaha", "R1", 2023, false);

        Vehicle[] vehicles = { car1, moto1 };

        foreach (Vehicle vehicle in vehicles)
        {
            Console.WriteLine(vehicle.GetInfo());
            vehicle.StartEngine();
        }

        Console.ReadKey();
    }
}

abstract class Vehicle
{
    protected string brand;
    protected string model;
    protected int year;

    public Vehicle(string brand, string model, int year)
    {
        this.brand = brand;
        this.model = model;
        this.year = year;
    }

    public abstract void StartEngine();

    public virtual string GetInfo()
    {
        return "Марка: " + brand + ", модель: " + model + ", год: " + year;
    }
}

interface IDrivable
{
    void Drive();
}

class Car : Vehicle, IDrivable
{
    private int numberOfDoors;

    public int NumberOfDoors
    {
        get { return numberOfDoors; }
        set { numberOfDoors = value; }
    }

    public Car(string brand, string model, int year, int numberOfDoors)
        : base(brand, model, year)
    {
        this.numberOfDoors = numberOfDoors;
    }

    public override void StartEngine()
    {
        Console.WriteLine("Двигатель автомобиля запущен");
    }

    public override string GetInfo()
    {
        return base.GetInfo() + ", дверей: " + numberOfDoors;
    }

    public void Drive()
    {
        Console.WriteLine("Автомобиль едет");
    }
}

class Motorcycle : Vehicle, IDrivable
{
    private bool hasSidecar;

    public bool HasSidecar
    {
        get { return hasSidecar; }
        set { hasSidecar = value; }
    }

    public Motorcycle(string brand, string model, int year, bool hasSidecar)
        : base(brand, model, year)
    {
        this.hasSidecar = hasSidecar;
    }

    public override void StartEngine()
    {
        Console.WriteLine("Двигатель мотоцикла запущен");
    }

    public override string GetInfo()
    {
        return base.GetInfo() + ", коляска: " + (hasSidecar ? "есть" : "нет");
    }

    public void Drive()
    {
        Console.WriteLine("Мотоцикл едет");
    }
}

