using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace SwissKnife.Conversion
{
    public static class OctalBinary
    {
        public static void Run()
        {
            //Empty variable to store the result
            double octalDecimal = 0;

            Console.Write("Nombre octal : ");

            //Variable stores user's number
            string number = Console.ReadLine();
            if (Regex.IsMatch(number, @"^[0-7]+$"))
            {
                //We multiply each digit of the octal number by the corresponding power of two
                for (int i = 0; i < number.Length; i++)
                {
                    //We subtract 48 because when we convert a string to a number, we get the character's value in the ASCII table
                    int digit = number[i] - 48;
                    //Check if digit of number is in interval from 0 to 7
                    if (digit >= 0 && digit <= 7)
                    {
                        octalDecimal += digit * Math.Pow(8, Convert.ToString(number).Length - 1 - i);
                    }
                }

                int decimalNumber = (int)octalDecimal;
                string reversedResult = "";

                while (decimalNumber > 1)
                {
                    reversedResult += decimalNumber % 2;

                    decimalNumber = decimalNumber / 2;
                }

                reversedResult += decimalNumber;

                string finalResult = "";

                for (int i = reversedResult.Length - 1; i >= 0; i--)
                {
                    finalResult += reversedResult[i];
                }

                Console.WriteLine($"Résultat : {finalResult}");
            }

            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ce n'est pas un nombre octal");
                Console.ForegroundColor = ConsoleColor.White;
            }
        }
    }
}
