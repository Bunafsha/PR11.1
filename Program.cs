using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp12
{
    internal class Program
    {
        static void Main()
        {
            var car = new Car("BMW", 150);
            car.Drive();

            car.Speed = 400;
            car.Speed = -50;
            car.Drive();

            Console.ReadLine();
        }
    }
}