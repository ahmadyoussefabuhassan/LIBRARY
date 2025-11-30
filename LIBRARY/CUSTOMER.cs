using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using POST;

namespace LIBRARY
{
    class CUSTOMER
    {
        protected static double Sold = 0;
        internal static void face_CU()
        {
            bool theuod = true;
            while (theuod)
            {
                Console.WriteLine("Choose what you want plese : \n" +
               "1- Buing \n" +
               "2- Exit \n");
                switch (Console.ReadLine())
                {
                    case "1":
                        Console.Clear();
                        Buing();
                        break;
                    default:
                        Console.Clear();
                        theuod = false;
                        Program.face();
                        break;
                }
            }
        }
        private static void Buing()
        {
            for (int i = 0; i < MODEL.Wares.Count; i++)
            {
                Console.Write(MODEL.Wares[i]+"\t\t");
                if (i%2==0)
                    if (i>2)
                        Console.WriteLine("\n");
                
            }
            Console.WriteLine("\nHow many wathes do you want to buy : ");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("Please enter a number :");
            Console.ResetColor();
            int Number =  int.Parse(Console.ReadLine());
            Console.Write("What is yor name pleas : ");
            string name_CU = Console.ReadLine();
            for (int i = 0; i < Number; i++)
            {
                Console.Write("What is the product you want "+(i + 1)+" : ");
                string name_PR = Console.ReadLine();
                double pirce = 0.0;
                if (MODEL.Wares.Contains(name_PR))
                {
                    Console.Write("Enter the price  "+ (i + 1) + " : ");
                    pirce = double.Parse(Console.ReadLine());
                    for (int l = 0; MODEL.Wares.Contains(name_PR); l++)
                    {
                        Console.WriteLine("You did not enter the required price Try again.");
                    }
                    MODEL.Wares.Remove(name_PR);
                    MODEL.Wares.Remove(pirce);

                }
                Class1.Wite();
                Console.WriteLine("Purchase successfully");
                MODEL.sold.Add(i + 1);
                MODEL.sold.Add(name_CU);
                MODEL.sold.Add(name_PR);
                MODEL.sold.Add(pirce);
            }
            Sold += Number;
        }

    }
}
