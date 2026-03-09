using System;

namespace RPGConsoleV16.Models.Monstres
{
    public class Cerbere : Monstre
    {
        private Random _rnd = new Random();

        public Cerbere(int n, int d)
        {
            MonstreId = (int)TypeMonstre.Cerbere;
            Nom = "Cerbère";
            Vie = VieMax = 250 + n * 12 * d;
            Degats = 32 + n * 2 * d;
            XPDonnee = 100;
        }

        public override int Attaquer(Joueur j, ref bool petrifie)
        {
            int d = Degats;
            if (_rnd.Next(100) < 10)
            {
                d *= 2;
                Console.WriteLine(">>> Coup critique du Cerbère !");
            }
            else if (Vie < VieMax / 10)
            {
                Console.WriteLine("Le Cerbère est enragé ! (dégâts x2)");
                d *= 2;
            }
            return d;
        }

        public override string GetCompetences()
        {
            return "Rage (dégâts x2 quand PV < 10%) + Coup critique (10% chance)";
        }
    }
}
