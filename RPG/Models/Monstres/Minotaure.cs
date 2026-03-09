using System;

namespace RPGConsoleV16.Models.Monstres
{
    public class Minotaure : Monstre
    {
        private Random _rnd = new Random();

        public Minotaure(int n, int d)
        {
            MonstreId = (int)TypeMonstre.Minotaure;
            Nom = "Minotaure";
            Vie = VieMax = 200 + n * 12 * d;
            Degats = 26 + n * 3 * d;
            XPDonnee = 100;
        }

        public override int Attaquer(Joueur j, ref bool petrifie)
        {
            int d = Degats;
            if (_rnd.Next(100) < 20)
            {
                d *= 2;
                Console.WriteLine(">>> Coup critique du Minotaure !");
            }
            return d;
        }

        public override string GetCompetences()
        {
            return "Coup critique (20% chance de doubler les dégâts)";
        }
    }
}
