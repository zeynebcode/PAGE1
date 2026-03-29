using System.Collections.Generic;

public class Vehicle
{private string brand;
   private int year;
    private string model;
    public Vehicle(string brand, int year, string model) 
    {
        Brand = brand;
        Year = year;
        Model = model;
    }

    public string Brand
    {
        get{ return brand; }
        set{ brand = value; }
    }

    public int Year
    {
        get { return year; }
        set { if (value >= 1900)
            { year = value; }

            else { Console.WriteLine( "Ili sehv daxil etdiniz("); }    
                    
                    }
    }

    public string Model
    {
        get { return model; }
        set { model = value; }
    }

    public virtual string GetInfo()
    {
         return $"{Brand} ,{year} ,{model}";    
    }


}

public class Car : Vehicle
{
    private string FuelType;
    private int DoorCount;

    public string fuelType
    {
        get { return FuelType; }
        set { FuelType = value; }
    }
    public int doorCount
    {
        get { return DoorCount; }
        set { DoorCount = value; }
    }


    public Car(string brand,int year,string model, string FuelType, int DoorCount) : base(brand,year,model) 
    {
       this. FuelType = FuelType;
       this. DoorCount = DoorCount;

    }

    public override string GetInfo()
    { return base.GetInfo() + $" Fuel:{FuelType}, Doors:{DoorCount}"; }

}
public class Motorcycle : Vehicle
{
    private string fuelType;
    private double EngineSize;
        
    public string FuelType
    {
        get { return fuelType; }
        set { fuelType = value; }
    }

public double engineSize
    {
        get { return EngineSize; }
        set { EngineSize = value; }

    }
    public Motorcycle(string brand,int year,string model, string FuelType, double EngineSize): base(brand,year,model) 
    {
    this.FuelType=FuelType; 

    this.EngineSize=EngineSize;
    
    }
    public override string GetInfo()
    {
        return base.GetInfo() + $" Fuel:{FuelType}";
    }
}


public class Truck : Vehicle 
{
    private int loadCapacity;
        public int LoadCapacity
    {
        get { return loadCapacity; }
        set { loadCapacity = value; }

    }
    public Truck(string brand,int year,string model, int LoadCapasity) : base(brand,year,model)
    {
       this. loadCapacity = loadCapacity;
    }
    public override string GetInfo()
    {
        return base.GetInfo() + $" Load:{loadCapacity}";
    }
}



 class Garage
{

    private List<Vehicle> Vehicles = new List<Vehicle>();

    public void AddVehicle(Vehicle V)
    {
        Vehicles.Add(V);
    }

    public void ShowAllVehicles()
    {
        foreach (var v in Vehicles)
        { Console.WriteLine(v.GetInfo()); }
    }
   
        
    }

class Program
{
    static void Main()
    {

        Garage garage = new Garage();
 

        Console.WriteLine("Car brand:");
        string brand = Console.ReadLine();


        Console.WriteLine( "year:");
        int year =int.Parse( Console.ReadLine());

        Console.WriteLine("model:");
        string model = Console.ReadLine();

        Car car=new Car("Porsche", 2024, "911 Carrera", "petrol", 2);

        Motorcycle motorcycle = new Motorcycle("Kawasaki",2023,"Ninja ZX-10R", "Petrol", 998.0);

        Truck truck = new Truck("Kenworth",2024,"W900", 20000);

        garage.AddVehicle(car);
        garage.AddVehicle(motorcycle);
        garage.AddVehicle(truck);

        Console.WriteLine( "all vehicles:");
        garage.ShowAllVehicles();

    }


}




      