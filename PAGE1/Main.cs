//using System.Globalization;
//using Microsoft.VisualBasic.FileIO;

//class Program
//{
//    static void Main()
//    {
//        Garage garage = new Garage();

//        // CAR
//        Console.Write("Brand: ");
//        string brand = Console.ReadLine();

//        Console.Write("Model: ");
//        string model = Console.ReadLine();

//        Console.Write("Year: ");
//        int year = int.Parse(Console.ReadLine());

//        Console.Write("Fuel: ");
//        string fuel = Console.ReadLine();

//        Console.Write("Door: ");
//        int door = int.Parse(Console.ReadLine());

//        Car car = new Car(string brand,string model,int year,string fuel,int door);

//        // MOTORCYCLE (qısa yazdım eyni qayda ilə)
//        Motorcycle moto = new Motorcycle("Yamaha", "R1", 2021, "Petrol", 1.0);

//        // TRUCK
//        Truck truck = new Truck("Volvo", "FH", 2019, 5000);

//        garage.AddVehicle(car);
//        garage.AddVehicle(moto);
//        garage.AddVehicle(truck);

//        garage.ShowAllVehicles();
//    }
//}