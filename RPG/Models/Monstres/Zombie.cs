using System;

namespace RPGConsoleV16.Models.Monstres
{
    public class Zombie : Monstre
    {
        private bool revive = false;
        private Random _rnd = new Random();

        public Zombie(int n, int d)
        {
            MonstreId = (int)TypeMonstre.Zombie;
            Nom = "Zombie";
            Vie = VieMax = 140 + n * 10 * d;
            Degats = 18 + n * 3 * d;
            XPDonnee = 100;
        }

        public bool TenterRevivre()
        {
            if (!revive && _rnd.Next(100) < 25)
            {
                revive = true;
                Vie = VieMax / 2;
                Console.WriteLine(">>> Le Zombie se relève !");
                return true;
            }
            return false;
        }

        public override string GetCompetences()
        {
            return "Résurrection (25% chance de revenir à 50% PV)";
        }
    }
}
