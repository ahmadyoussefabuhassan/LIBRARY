using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using POST;

namespace LIBRARY
{

    class ACCOUNTANT : CUSTOMER
    {
        protected static double Money = 0;
        protected static int number_goods = 0;
        static string line = "-------------------------------------------------------------";
        static string[] info = { "ID ", "NAME", "THE ITEM", "SOLD OUT" };
        internal static void face_AC()
        {
            bool theuod = true;
            while (theuod)
            {
                Console.WriteLine("1- Add Library items \n" +
                    "2- Modify existing items \n" +
                    "3- Total library Accounts \n" +
                    "4- View buyer \n" +
                    "5- Exit.");
                switch (Console.ReadLine())
                {
                    case"1":
                        Console.Clear();
                        Add_itmes();
                        break;
                    case "2":
                        Console.Clear();
                        Search();
                        break;
                    case "3":
                        Console.Clear();
                        Money = Class1.An_Average(number_goods, Sold, MODEL.Wage_ACC);
                        break;
                    case "4":
                        Console.Clear();
                        View();
                        break;
                    default:
                        Console.Clear();
                        theuod = false;
                        Program.face();
                        break;
                }
            }
        }
        private static void Add_itmes()
        {
            Console.WriteLine("How many items will you add : ");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("Please enter a number :");
            Console.ResetColor();
            int cont_add = int.Parse(Console.ReadLine());
            for (int i = 0; i < cont_add; i++)
            {
                Console.Write("Add Items Name " +(i+1 )+ " : ");
                string name_item = Console.ReadLine();
                Console.Write("Add Items price " + (i + 1) + " : ");
                double price = double.Parse(Console.ReadLine());
                for (int j = 0; price <= 1000; j++)
                {
                    Console.WriteLine("The amount is expensive. Please enter an appropriate price ");
                    price = double.Parse(Console.ReadLine());
                }
                MODEL.Wares.Add(name_item);
                MODEL.Wares.Add(price);
                Console.Clear();
            }
            number_goods += cont_add;
        }
        private static void Search()
        {
            
            if (MODEL.Wares.Count != 0)
            {
                Console.WriteLine("What is the name of the item you are looking for : ");
                string name_item = Console.ReadLine();
                if (MODEL.Wares.Contains(name_item))
                    Console.WriteLine(" Not Sold Yet ");
                else
                    Console.WriteLine("SOLD!");

                Console.WriteLine("\nDO you Want to search for another product : (yes ,no ) ");
                string Choos = Console.ReadLine();
                if (Choos == "yes" || Choos == "y")
                    Search();
                else
                    Console.ReadLine();
            }
            else
                Console.WriteLine("There are no Items currently availble ");
        } 
        private static void View()
        {
            if (MODEL.sold.Count != 0)
            {
                for (int j = 0; j < info.Length; j++)
                {
                    Console.Write(info[j] + "\t\t");
                }
                Console.WriteLine("\n" + line);
                for (int i = 0; i < MODEL.sold.Count; i++)
                {
                    Console.Write(MODEL.sold[i] + "\t\t\t");
                    if (i % 2 == 0)
                        if (i >= 4)
                            Console.WriteLine("\n" + line);
                }
                Console.WriteLine();
            }
      
        }
    }
}
