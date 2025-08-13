using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program.Models
{
    internal abstract class Vehicles
    { 

        // birinci hamsini acmisdim private elave ederek. Lakin elim deydi sildim yoxsa onlarida gosterecekdim
        
            public string FactoryName { get; set; }
            public string Model { get; set; }
            public string Color { get; set; }
            public double DriveTime { get; set; }  
            public double DrivePath { get; set; }  

            public double AverageSpeed()
            {
                return DrivePath / DriveTime;
            }

            public virtual void GetInfo()
            {
            Console.WriteLine($"{FactoryName} {Model} {Color} {DriveTime} {DrivePath}");
               
            }

            public override string ToString()
            {
                return $"{FactoryName} {Model}";
            }

            public abstract void DefineNatureHarmness();
        }

    }
