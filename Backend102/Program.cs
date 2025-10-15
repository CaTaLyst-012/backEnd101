using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backend102
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hey World, your Daddy is here!");
            Console.Write("Baba iya yin! 2025 no go contain us!");
            Console.WriteLine("I'm learning C#");
            Console.WriteLine(123456 + 12345);

            int Age = 60;
            Console.WriteLine($"my age is: {Age}");//concatinating

            string Name = "Catalyst ";
            string LastNAme = "Lasisi";
            Console.WriteLine($"my full name is: {Name} {LastNAme}");

            string FullName = Name + LastNAme;
            Console.WriteLine($"My full name is {FullName}");

            int x = 5, y = 7, z = 3;
            Console.WriteLine(x + y + z);
        }
    }
}
