using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program.Models
{
    internal class Bicycles : Vehicles
    
        {
            public string Type { get; set; }

            public override void GetInfo()
            {
                base.GetInfo();
                Console.WriteLine($"Velosiped Type: {Type}");
            }

            public override void DefineNatureHarmness()
            {
                Console.WriteLine("Zerer: None");
            }
        }

}
