using System;

namespace RPGConsoleV16.Models.Monstres
{
    public class Troll : Monstre
    {
        private Random _rnd = new Random();

        public Troll(int n, int d)
        {
            MonstreId = (int)TypeMonstre.Troll;
            Nom = "Troll";
            Vie = VieMax = 400 + n * 15 * d;
            Degats = 24 + n * 2 * d;
            XPDonnee = 100;
        }

        public override int Attaquer(Joueur j, ref bool petrifie)
        {
            if (_rnd.Next(100) < 10)
            {
                Console.WriteLine(">>> Le Troll rate son attaque !");
                return 0;
            }
            return Degats;
        }

        public override string GetCompetences()
        {
            return "Maladroit (10% chance de rater son attaque)";
        }
    }
}
