using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using POST;


namespace LIBRARY
{
    class MANAGER : ACCOUNTANT
    {
       
        internal static void face_boos()
        {
            Class1 ADS = new Class1();
            bool theudo = true;
            while (theudo)
            {
                Console.WriteLine("1- Add Accountant \n" +
                    "2- Delete Accountant \n" +
                    "3- Shwo Accountant \n" +
                    "4- Shwo the library arithmeetic average \n" +
                    "5- Exit \n");
                switch (Console.ReadLine())
                {

                    case "1":
                        ADS.Additon_Emploees(MODEL.name_ACC, MODEL.password_ACC, MODEL.Wage_ACC);
                        break;
                    case "2":
                        ADS.DeLet_Emploees(MODEL.name_ACC, MODEL.password_ACC, MODEL.Wage_ACC);
                        break;
                    case "3":
                        ADS.Shwo_Emploees(MODEL.name_ACC, MODEL.password_ACC, MODEL.Wage_ACC);
                        break;
                    case "4":
                        Console.Clear();
                        Average();
                        break;
                    default:
                        Console.Clear();
                        theudo = false;
                        Program.face();
                        break;
                }
            }
        }
        private static void Average()
        {
            string line = "-----------------------------------";
            Console.WriteLine("At This Time : " +DateTime.Now +"\n"+ line);
            Console.WriteLine("CROP : " + Money +"\n"+line);
            Console.WriteLine("Do you want mlore details : (yes or no) : ");
            string chos = Console.ReadLine();
            if (chos == "yes" || chos == "n")
            {
                Class1.An_Average(number_goods, Sold, MODEL.Wage_ACC);
            }
            else
                Console.Clear();
            
        }


    }
}
