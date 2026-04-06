using DecorationManagementSystem.DMS;
using DecorationManagementSystem.Factory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecorationManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IInfoFactory repoFactory = new DecorationFactory();

            Console.WriteLine("**********************************************************************");
            Console.WriteLine("\t\tFactory Pattern");
            Console.WriteLine("**********************************************************************");

            FactoryMethod test = new FactoryMethod(repoFactory);
            test.Run();

            Console.WriteLine("**********************************************************************");
            Console.WriteLine("\t\tMethod Pattern");
            Console.WriteLine("**********************************************************************");

            MethodPattern test2 = new MethodPattern();
            test2.Run(repoFactory);

            Console.WriteLine("**********************************************************************");
            Console.WriteLine("\t\tGoodBye");
            Console.WriteLine("**********************************************************************");

            Console.ReadKey();
        }
    }

}
