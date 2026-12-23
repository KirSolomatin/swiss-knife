using System;
using System.Collections.Generic;
using System.Text;

namespace SwissKnife.Conversion
{
    internal class BinaryOctal
    {
        public static void Run()
        {
            //Does conversion in 2 steps. 1) Binary -> decimal 2) Decimal -> octal
            double binaryDecimal = 0;

            Console.Write("Nombre binaire : ");

            //Variable stores user's number
            long number;

            //We check if user's number is a number
            bool numberIsInt = long.TryParse(Console.ReadLine(), out number);
            //Variable that check if user's number is binary
            bool numberIsBinary = true;

            if (numberIsInt)
            {
                //Binary decimal conversion
                //We multiply each digit of the binary number by the corresponding power of two
                for (int i = 0; i < Convert.ToString(number).Length; i++)
                {
                    //We subtract 48 because when we convert a string to a number, we get the character's value in the ASCII table
                    int digit = Convert.ToString(number)[i] - 48;
                    //Check if digit of number is binary
                    if (digit == 1 || digit == 0)
                    {
                        binaryDecimal += digit * Math.Pow(2, Convert.ToString(number).Length - 1 - i);
                    }
                    else
                    {
                        numberIsBinary = false;
                        break;
                    }
                }
                //Decimal octal conversion
                if (numberIsBinary)
                {
                    string reversedResult = "";
                    int decimalNumber = (int)binaryDecimal;
                    while (decimalNumber > 7)
                    {
                        reversedResult += decimalNumber % 8;

                        decimalNumber = decimalNumber / 8;
                    }

                    reversedResult += decimalNumber;

                    string finalResult = "";

                    for (int i = reversedResult.Length - 1; i >= 0; i--)
                    {
                        finalResult += reversedResult[i];
                    }

                    Console.WriteLine($"Résultat : {finalResult}");
                }
            }

            if (!numberIsBinary)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ce n'est pas un nombre binaire");
                Console.ForegroundColor = ConsoleColor.White;
            }
        }
    }
}
