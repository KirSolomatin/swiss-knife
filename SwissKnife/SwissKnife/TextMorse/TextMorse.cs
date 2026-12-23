using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SwissKnife.TextMorse
{
    internal class TextMorse
    {
        public static void Run()
        {
            Console.WriteLine("=== Texte => Morse ===");
            Console.Write("Texte (lettres A-Z, chiffres) : ");

            //Variable stores user's phrase
            string phrase = Console.ReadLine();

            Console.WriteLine($"Résultat en Morse :{TextToMorse(phrase)}");
        }

        public static string TextToMorse(string text)
        {
            //Empty variable to return text after translation
            string textInMorse = "";

            //While a text contains characters other than letters, numbers, and spaces, we ask an user to re-enter the text.
            while (!Regex.IsMatch(text, @"^[a-zA-Z0-9 ]+$"))
            {
                Console.Write("Texte (lettres A-Z, chiffres) :");
                text = Console.ReadLine();
            }

            //For each symbol in text
            foreach (char letter in text)
            {
                //Try to find every symbol of user phrase in dictionary, convert to the morse and add to the last sentence, which will be displayed
                textInMorse += TextMorseDictionary.TextMorse[Convert.ToString(letter).ToLower()];
                textInMorse += " ";
            }
            return textInMorse;
        }
    }
}
