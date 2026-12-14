using System;
using System.Collections.Generic;
using System.Text;

namespace SwissKnife.Encryption
{
    internal class MessageEncryption
    {
        public static void Run()
        {
            string mainText = "";
            string secretMessage = "";
            int cesarKey;
            Console.Write("Texte porteur :");
            mainText = Console.ReadLine();

            while (!Regex.IsMatch(secretMessage, @"^[a-f0-9\s]+$"))
            {
                Console.WriteLine("Les informaticiens aiment les défis.\r\nMessage secret (A-Z, 0-9, espace) :");
                secretMessage = Console.ReadLine();
            }

            while (cesarKey < 0 || cesarKey > 25)
            {
                Console.Write("Clé César (0 à 25) :");
                cesarKey = Console.ReadLine().Conv;
            }
        }
    }
}
