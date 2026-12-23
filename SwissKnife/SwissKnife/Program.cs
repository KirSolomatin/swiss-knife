using SwissKnife.Conversion;
using SwissKnife.Encryption;
using SwissKnife.TextMorse;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace SwissKnife
{
    internal class Program
    {
        /*
            * Auteur : Solomatin Kiril
            * Date : 23.12.2026
            *
            * Partie 1 :
            * Qu'est-ce que le code Morse ?
            * Le code Morse est un système de codage du texte 
            * dans lequel chaque lettre, chiffre ou caractère spécial correspond à une séquence spécifique de points et de tirets.
            * Pourquoi coder l'information ?
            * L'ordinateur ne reconnaît ni les lettres, ni les chiffres, ni les caractères spéciaux ; 
            * tout ce qu'il perçoit, ce sont des zéros et des uns. 
            * C'est pourquoi, pour transmettre des informations via l'ordinateur, lui donner des commandes, etc., 
            * nous devons coder ces informations sous forme de zéros et d'uns. 
            *
            * Partie 2 :
            * Qu'est-ce qu'une base numérique (décimal, binaire, octal, hexadécimal) ?
            * Une façon d'écrire un même nombre de différentes manières. 
            * Par exemple, le nombre 22 en binaire : 10110 ; en hexadécimal : 16 ; et en octal : 26.
            * Pourquoi représenter un nombre dans une autre base ?
            * Par exemple, pour transmettre une information à un ordinateur (système binaire)
            * ou pour écrire le même nombre, mais de manière plus courte (système hexadécimal).
            *
            * Partie 3 :
            * Qu'est-ce que la stéganographie?
            * Un moyen de transmettre des informations tout en gardant secrète le fait que ces informations ont été transmises
            * Quelle est la différence entre la stéganographie et le chiffrement ?
            * Le chiffrement diffère de la stéganographie en ce sens que nous ne gardons pas secret le fait même que des informations sont transmises ; 
            * nous rendons simplement ces informations accessibles uniquement à ceux qui disposent de la clé.
        */
        static void Main(string[] args)
        {
            bool active = true;

            //The cycle will repeat until one of the options isn't selected
            while (active)
            {
                Console.WriteLine("=== Couteau Suisse ===");
                Console.WriteLine("1.Texte => Morse"); //Translate from text to morse
                Console.WriteLine("2.Morse => Texte"); //Translate from morse to text
                Console.WriteLine("3.Conversion de bases");
                Console.WriteLine("4.Stéganographie");
                Console.WriteLine("0.Quitter");
                Console.Write("Votre choix : ");

                //The variable stores the user's input
                string choice = Console.ReadLine();

                Console.WriteLine();

                switch (choice)
                {
                    //If user choiced 1 option
                    case "1":
                        TextMorse.TextMorse.Run();
                        Console.WriteLine();
                        break;
                    case "2":
                        MorseText.Run();
                        Console.WriteLine();
                        break;
                    case "3":
                        BasicConversion.Run();
                        Console.WriteLine();
                        break;
                    case "4":
                        EncryptionMenu.Run();
                        Console.WriteLine();
                        break;
                    case "0":
                        active = false;
                        break;
                    default:
                        Console.WriteLine("Choix invalide");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}