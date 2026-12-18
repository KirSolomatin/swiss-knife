using SwissKnife.Conversion;
using System;
using System.Collections.Generic;
using System.Text;

namespace SwissKnife.Encryption
{
    internal class EncryptionMenu
    {
        public static void Run()
        {
            Console.WriteLine("=== Stéganographie ===");
            Console.WriteLine("1.Cacher un message");
            Console.WriteLine("2.Retrouver un message");

            Console.Write("Votre choix: ");
            //Variable stores user's phrase
            int choice;
            //Empty variable to store phrase after translation

            bool choiceIsValide = int.TryParse(Console.ReadLine(), out choice);

            if (choice > 0 && choice <= 2)
            {
                switch (choice)
                {
                    case 1:
                        MessageEncryption.Run();
                        break;
                    case 2:
                        MessageDecryption.Run();
                        break;
                }
            }
        }
    }
}
