namespace Program.Models
{
    internal class Car : Vehicles
    {
        public int DoorCount { get; set; }
        public bool IsElectricCar { get; set; }

        public override void GetInfo()
        {
            base.GetInfo();
            Console.WriteLine($"qapisayisi: {DoorCount}");
            Console.WriteLine($"IsElectric: {IsElectricCar}");
        }

        public override void DefineNatureHarmness()
        {
            if (IsElectricCar)
                Console.WriteLine("zereri: Low");
            else
                Console.WriteLine("zereri: High");
        }
    }
}

