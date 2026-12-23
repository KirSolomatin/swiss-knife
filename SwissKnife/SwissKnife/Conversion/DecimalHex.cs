using System;
using System.Collections.Generic;
using System.Text;

namespace SwissKnife.Conversion
{
    public static class DecimalHex
    {
        public static void Run()
        {
            //Empty variable to store phrase after conversion
            string reversedResult = "";

            Console.Write("Nombre décimal : ");

            //Variable stores user's phrase
            int number;
            //Check if variable is int
            bool numberIsInt = int.TryParse(Console.ReadLine(), out number);

            while (!numberIsInt || number < 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Votre nombre ne doit pas contenir les lettres et doit être un nombre positif");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("Nombre décimal : ");

                //Check if variable is int
                numberIsInt = int.TryParse(Console.ReadLine(), out number);
            }

            while (number > 15)
            {
                reversedResult += DecimalHexDictionary.DecimalHex[Convert.ToString(number % 16)];

                number = number / 16;
            }

            reversedResult += DecimalHexDictionary.DecimalHex[Convert.ToString(number)];

            string finalResult = "";

            for (int i = reversedResult.Length - 1; i >= 0; i--)
            {
                finalResult += reversedResult[i];
            }

            Console.WriteLine($"Résultat : {finalResult}");
        }
    }
}
