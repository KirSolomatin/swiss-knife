using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using SwissKnife.TextMorse;
using System.IO;
using System.Drawing;

namespace SwissKnife.Encryption
{
    internal class MessageEncryption
    {
        public static void Run()
        {
            string mainText = "";
            string secretMessage = "";
            int cesarKey = -1;

            Console.Write("Texte porteur :");
            mainText = Console.ReadLine();

            while (!Regex.IsMatch(secretMessage, @"^[a-zA-z0-9\s]+$"))
            {
                Console.Write("Les informaticiens aiment les défis.\r\nMessage secret (A-Z, 0-9, espace) :");
                secretMessage = Console.ReadLine();
            }



            while (cesarKey < 0 || cesarKey > 25)
            {
                Console.Write("Clé César (0 à 25) :");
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

            secretMessage = secretMessage.ToLower();

            string secretMessageEncypted = "";

            foreach (char c in secretMessage)
            {
                if (Regex.IsMatch(Convert.ToString(c), @"^[a-z]$"))
                {
                    secretMessageEncypted += (c + cesarKey) > 122 ? (char)(c + cesarKey - 26) : (char)(c + cesarKey);
                }
                else
                {
                    secretMessageEncypted += c;
                }
            }

            string secretMessageEncryptedMorse = TextMorse.TextMorse.TextToMorse(secretMessageEncypted);

            while (secretMessageEncryptedMorse.Length > mainText.Length)
            {
                Console.WriteLine("Le texte porteur est trop court, veuillez le réécrire, s'il vous plaît");
                Console.Write("Texte porteur :");
                mainText = Console.ReadLine();
            }

            string messageToExport = "";

            for (int i = 0; i < mainText.Length; i++)
            {
                if (i < secretMessageEncryptedMorse.Length)
                {
                    switch (Convert.ToString(secretMessageEncryptedMorse[i]))
                    {
                        case ".":
                            messageToExport += mainText[i] + "\u200b";
                            break;

                        case "-":
                            messageToExport += mainText[i] + "\u200c";
                            break;

                        case " ":
                            messageToExport += mainText[i] + "\u200d";
                            break;

                        case "/":
                            messageToExport += mainText[i] + "\u2060";
                            break;
                    }
                }
                else
                {
                    messageToExport += mainText[i];
                }
            }

            if (File.Exists("../../../files/stegano.txt"))
            {
                File.WriteAllText("../../../files/stegano.txt", messageToExport);
            }
            else
            {
                Directory.CreateDirectory("../../../files/");
                File.WriteAllText("../../../files/stegano.txt", messageToExport);
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Le fichier a été créé avec succès");
            Console.ForegroundColor = ConsoleColor.White;
        }
    }
}
