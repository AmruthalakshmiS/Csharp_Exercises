using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FeetToCm
{
    public class Program
    {
            //Write a progam to convert persons ht in feet and inches to cm
            //        Instructions
            //Eg:

            //feet = 5

            //inches = 7

            //output: 170.18 cm



            //Formula:

            //1 inch = 2.54 cm

            //1 feet = 12 inches
        static void Main(string[] args)
        {
            System.Console.WriteLine("Enter your height in feet:");
            //double ht = Convert.ToDouble(Console.ReadLine());
            string ft = System.Console.ReadLine();
            int feet;

            System.Console.WriteLine("Enter your height in inches:");
            string inch = System.Console.ReadLine();
            double inches;
            
            if (int.TryParse(ft, out feet))
            {
                double feetToinches = feet * 12;
                if (double.TryParse(inch, out inches))
                {
                    double totalInches = feetToinches + inches;
                    double htInCm = totalInches * 2.54;
                    System.Console.WriteLine("Your ht in cm:  " + htInCm);
                }
                else
                {
                    System.Console.WriteLine("Invalid input for inches");
                }
            }
            else
            {
               System.Console.WriteLine("Invalid Input for feet");
            }

        }
    }
}
