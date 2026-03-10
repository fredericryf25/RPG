/*
 Jeu RPG

 Créateur   : Ryf Frédéric
 Date       : 09.02.2026
 Version    : Refactorisée en POO
 */

using System;
using System.Text;
using RPGConsoleV16.Managers;

namespace RPGConsoleV16
{
    class Program
    {
        static void Main()
        {
            // Configurer l'encodage UTF-8 pour afficher les émojis
            Console.OutputEncoding = Encoding.UTF8;
            
            GameManager jeu = new GameManager();
            jeu.Demarrer();
        }
    }
}
