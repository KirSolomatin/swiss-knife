using System;
using System.Collections.Generic;
using System.Text;

namespace SwissKnife.TextMorse
{
    internal class MorseText
    {
        public static void Run()
        {
            bool isValid = false;

            Console.WriteLine("=== Morse => Texte ===");
            while (!isValid)
            {
                Console.Write("Morse (. - espace /) : ");

                string phrase = Console.ReadLine();

                try
                {
                    Console.WriteLine($"Résultat en Texte : {MorseToText(phrase)}");
                    isValid = true;
                }
                catch
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Veuillez saisir une valeur correcte.\n");
                    Console.ForegroundColor = ConsoleColor.White;
                }
            }
        }

        public static string MorseToText(string morseText)
        {
            //Variable stores user's phrase, I add a space at the end of the phrase so that the last letter is also processed by the loop
            morseText += " ";
            //Empty variable to store phrase after translation
            string morseToText = "";
            //In Morse code, a single letter can consist of several characters; this variable will store the characters that make up a single letter.
            string oneLetter = "";

            //For each symbol in user's phrase
            foreach (char symbol in morseText)
            {
                //If the symbole is a space, then the word has ended
                if (Convert.ToString(symbol) == " ")
                {
                    //Try to find every symbol of user phrase in dictionary, convert to the text and add to the morseToText, which will be displayed
                    if (TextMorseDictionary.TextMorse.ContainsValue(oneLetter))
                    {
                        morseToText += TextMorseDictionary.TextMorse.First(x => x.Value == oneLetter).Key;
                        oneLetter = "";
                    }
                    //Throw an error if the dictionary do not contain a symbol
                    else
                    {
                        throw new Exception("Valeur incorrecte");
                    }
                }

                //If symbol is . or -
                else
                {
                    oneLetter += symbol;
                }
            }

            return morseToText;
        }
    }
}
