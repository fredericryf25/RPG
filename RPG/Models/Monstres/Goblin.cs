using System;

namespace RPGConsoleV16.Models.Monstres
{
    public class Goblin : Monstre
    {
        private Random _rnd = new Random();

        public Goblin(int n, int d)
        {
            MonstreId = (int)TypeMonstre.Goblin;
            Nom = "Goblin";
            Vie = VieMax = 40 + n * 9 * d;
            Degats = 14 + n * 3 * d;
            XPDonnee = 50;
        }

        public override int Attaquer(Joueur j, ref bool petrifie)
        {
            int d = Degats;
            if (_rnd.Next(100) < 10)
            {
                d *= 2;
                Console.WriteLine(">>> Coup critique du Goblin !");
            }
            return d;
        }

        public override string GetCompetences()
        {
            return "Coup critique (10% chance de doubler les dégâts)";
        }
    }
}
