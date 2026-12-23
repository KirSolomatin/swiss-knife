using System;
using System.Collections.Generic;
using System.Text;

namespace SwissKnife.Conversion
{
    internal class DecimalOctal
    {
        public static void Run()
        {
            //Empty variable to store phrase after conversion
            string reversedResult = "";

            Console.Write("Nombre décimal : ");

            //Variable stores user's phrase
            int number;
            //Check if number is int
            bool numberIsInt = int.TryParse(Console.ReadLine(), out number);

            if (numberIsInt)
            {
                while (number > 7)
                {
                    reversedResult += number % 8;

                    number = number / 8;
                }

                reversedResult += number;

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
                Console.WriteLine("Votre nombre ne doit pas contenir les lettres");
                Console.ForegroundColor = ConsoleColor.White;
            }
        }
    }
}
