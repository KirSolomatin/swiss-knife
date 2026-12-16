using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace SwissKnife.TextMorse
{
    internal class TextMorse
    {
        public static void Run()
        {
            Console.WriteLine("=== Texte => Morse ===");
            Console.WriteLine("Texte (lettres A-Z, chiffres) :");

            //Variable stores user's phrase
            string phrase = Console.ReadLine();

            Console.WriteLine($"Résultat en Morse :{TextToMorse(phrase)}");
        }

        public static string TextToMorse(string text)
        {
            //Empty variable to return text after translation
            string textInMorse = "";
            //For each symbol in text
            foreach (char letter in text)
            {
                //Try to find every symbol of user phrase in dictionary, convert to the morse and add to the last sentence, which will be displayed
                try
                {
                    textInMorse += TextMorseDictionary.TextMorse[Convert.ToString(letter).ToLower()];
                    textInMorse += " ";
                }

                //Throw an error if the dictionary do not contain a symbol
                catch
                {
                    throw new Exception("Veuillez saisir une lettre ou un chiffre, sans caractères spéciaux");
                }
            }
            return textInMorse;
        }
    }
}
