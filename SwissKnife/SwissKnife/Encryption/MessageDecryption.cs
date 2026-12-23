using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks; 

namespace SwissKnife.Encryption
{
    internal class MessageDecryption
    {
        public static void Run()
        {
            string filePath = "";
            string fileText = "";

            Console.Write("Fichier à lire : ");
            filePath = Console.ReadLine();

            while (!File.Exists(filePath))
            {
                Console.Write("Fichier introuvable! Saisissez le nom correct du fichier : ");
                filePath = Console.ReadLine();
            }

            fileText = File.ReadAllText(filePath);

            int cesarKey = -1;

            while (cesarKey < 0 || cesarKey > 25)
            {
                Console.Write("Clé César (0 à 25) : ");
                try
                {
                    cesarKey = Convert.ToInt16(Console.ReadLine());
                }
                catch
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Veuillez saisir un nombre");
                    Console.ForegroundColor = ConsoleColor.White;
                }
            }

            string morseInEncryptedMessage = "";

            for (int i = 0; i < fileText.Length; i++)
            {
                switch (Convert.ToString(fileText[i]))
                {
                    case "\u200b":
                        morseInEncryptedMessage += ".";
                        break;
                    case "\u200c":
                        morseInEncryptedMessage += "-";
                        break;
                    case "\u200d":
                        morseInEncryptedMessage += " ";
                        break;
                    case "\u2060":
                        morseInEncryptedMessage += "/";
                        break;
                }
            }

            string encryptedMessage = TextMorse.MorseText.MorseToText(morseInEncryptedMessage);

            string decryptedMessage = "";

            foreach (char c in encryptedMessage)
            {
                if (Regex.IsMatch(Convert.ToString(c), @"^[a-z]$"))
                {
                    decryptedMessage += (c - cesarKey) < 97 ? (char)(c - cesarKey + 26) : (char)(c - cesarKey);
                }
                else
                {
                    decryptedMessage += c;
                }
            }

            if (decryptedMessage != "")
            {
                Console.WriteLine($"Morse trouvé : {morseInEncryptedMessage}");
                Console.WriteLine($"Message chiffré : {encryptedMessage}");
                Console.WriteLine($"Message secret : {decryptedMessage}");
            }
            else
            {
                Console.WriteLine("Aucun message caché");
            }
        }
    }
}
