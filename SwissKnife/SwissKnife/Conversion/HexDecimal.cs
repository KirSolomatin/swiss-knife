using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace SwissKnife.Conversion
{
    internal class HexDecimal
    {
        public static void Run()
        {
            //Empty variable to store the result
            double result = 0;

            Console.Write("Nombre hexadécimal : ");

            //Variable stores user's number
            string number = Console.ReadLine().ToLower();
            if (Regex.IsMatch(number, @"^[a-f0-9]+$"))
            {
                //We multiply each digit of the octal number by the corresponding power of two
                for (int i = 0; i < number.Length; i++)
                {
                    //We subtract 48 if character is number from 0 to 9 or 91 if it's a letter
                    //because when we convert a string to a number, we get the character's value in the ASCII table
                    int digit = Regex.IsMatch(number[i].ToString(), @"^[0-9]+$") ? number[i] - 48 : number[i] - 87;
                    //Check if digit of number is in interval from 0 to 15
                    if (digit >= 0 && digit <= 15)
                    {
                        result += digit * Math.Pow(16, Convert.ToString(number).Length - 1 - i);
                    }
                }
                Console.WriteLine($"Résultat : {result}");
            }

            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ce n'est pas un nombre hexadécimal");
                Console.ForegroundColor = ConsoleColor.White;
            }
        }
    }
}
