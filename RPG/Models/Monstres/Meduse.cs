using System;

namespace RPGConsoleV16.Models.Monstres
{
    public class Meduse : Monstre
    {
        private Random _rnd = new Random();

        public Meduse(int n, int d)
        {
            MonstreId = (int)TypeMonstre.Meduse;
            Nom = "Méduse";
            Vie = VieMax = 250 + n * 12 * d;
            Degats = 24 + n * 3 * d;
            XPDonnee = 100;
        }

        public override int Attaquer(Joueur j, ref bool petrifie)
        {
            int d = Degats;

            if (_rnd.Next(100) < 25)
            {
                Console.WriteLine(">>> La Méduse te pétrifie !");
                j.ToursPetrifie = 1;
            }

            return d;
        }

        public override string GetCompetences()
        {
            return "Pétrification (25% chance de paralyser 1 tour)";
        }
    }
}
