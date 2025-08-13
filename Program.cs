using Program.Models;
using System.Reflection;

namespace Program
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Vehicles[] vehicles = new Vehicles[3];

            vehicles[0] = new Car
            {
                FactoryName = "Audi",
                Model = "RS7",
                Color = "Black",
                DriveTime = 2,
                DrivePath = 150,
                DoorCount = 4,
                IsElectricCar = true
            };

            vehicles[1] = new Car
            {
                FactoryName = "Mercedes",
                Model = "CLA",
                Color = "Black",
                DriveTime = 3,
                DrivePath = 210,
                DoorCount = 4,
                IsElectricCar = false
            };

            vehicles[2] = new Bicycles
            {
                FactoryName = "Giant",
                Model = "Escape 3",
                Color = "Blue",
                DriveTime = 2,
                DrivePath = 30,
                Type = "Road"
            };

            for (int i = 0; i < vehicles.Length; i++) //Sadece burda chatgpt istifade eledim cunku foreach bilmirik ve yadimdan cixdi ne etmeliyem
            {
                Console.WriteLine("tranzit haqqinda melumat");
                Console.WriteLine(vehicles[i].ToString());
                vehicles[i].AverageSpeed();
                vehicles[i].GetInfo();
                vehicles[i].DefineNatureHarmness();
                Console.WriteLine();
            }
        }
    }
}
