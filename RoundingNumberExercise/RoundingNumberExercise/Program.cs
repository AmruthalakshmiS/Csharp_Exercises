using System;
using System.Collections.Generic;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;

namespace RoundingNumberExercise
{
    internal class Program
    {

    //        Instructions
    //If the number's last three digits are greater than or equal to 500; it should "round up" the number.

    //If the number's last three digits are less than 500; it should "round down" the number.

    //If the number is less than 500; it should round up to 1000.



    //Eg:

    //Input: 499  Output: 1000

    //Input: 500  Output: 1000

    //Input: 999  Output: 1000

    //Input: 1000 Output: 1000

    //Input: 1499 Output: 1000

    //Input: 1500 Output: 2000



    //Note: Don't use any predefined math functions.
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number:");
            int number = Convert.ToInt32(Console.ReadLine());
            var lastThreeDigits = number % 1000;

            if (number < 500)
            {
                Console.WriteLine($"{number} is less than 500 so rounded to 1000");
            }
            else if(number % 1000 < 500)
            {
                Console.WriteLine($"last 3 digits({lastThreeDigits}) of {number} less than 500 so rounded down as {number-lastThreeDigits}");
            }
            else if(number % 1000 >= 500)
            {
                if(lastThreeDigits == 500)
                {
                    Console.WriteLine($"last 3 digits({lastThreeDigits}) of {number} greater than or equal to 500 so rounded up as {number+500}");
                }
                else
                {
                    var remaining = 1000 - lastThreeDigits;//remaing is greater than 500. so  first remove 500 and then remove the remaing
                    Console.WriteLine(remaining);
                    Console.WriteLine($"last 3 digits({lastThreeDigits}) of {number} greater than or equal to 500 so rounded up as {number + remaining}");
                }
            }
        }
    }
}
