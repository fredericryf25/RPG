/*
 Jeu RPG

 Créateur   : Ryf Frédéric
 Date       : 09.02.2026
 Version    : Refactorisée en POO
 */

using RPGConsoleV16.Managers;

namespace RPGConsoleV16
{
    class Program
    {
        static void Main()
        {
            GameManager jeu = new GameManager();
            jeu.Demarrer();
        }
    }
}
