using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using POST;

namespace LIBRARY
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                face();
            }
            catch 
            {
                Console.Clear();
                Console.WriteLine("Erorr");
                face();
                
            }
            
        }

        internal static void face()
        {
            bool theudo = true;
            while (theudo)
            {
                Console.WriteLine("\n************* Welcome to the libary *************\n");
                Console.WriteLine("1- MANAGER \n2- ACCOUNTANT \n3- CUSTOMER \n4- EXIT \n");
                char chos = char.Parse(Console.ReadLine());
                switch (chos)
                {
                    case '1':
                        Console.Clear();
                        if (Class1.LogIn(MODEL.name_bos, MODEL.password_bos))
                            MANAGER.face_boos();
                        else
                            Class1.LogIn(MODEL.name_bos, MODEL.password_bos);
                        break;
                    case '2':
                        Console.Clear();
                        if (Class1.LogIn(MODEL.name_ACC, MODEL.password_ACC))
                            ACCOUNTANT.face_AC();
                        else
                            Class1.LogIn(MODEL.name_ACC, MODEL.password_ACC);
                        break;
                    case '3':
                        Console.Clear();
                        CUSTOMER.face_CU();
                        break;
                    default:
                        Console.WriteLine("************* Good Luck,You Have Enlighented Me *************");
                        theudo = false;
                        break;
                }
            }
        }
    }
}
