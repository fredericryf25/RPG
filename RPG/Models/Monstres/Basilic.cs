using System;

namespace RPGConsoleV16.Models.Monstres
{
    public class Basilic : Monstre
    {
        private Random _rnd = new Random();

        public Basilic(int n, int d)
        {
            MonstreId = (int)TypeMonstre.Basilic;
            Nom = "Basilic Venimeux";
            Vie = VieMax = 600 + n * 12 * d;
            Degats = 20 + n * 2 * d;
            XPDonnee = 100;
        }

        public override int Attaquer(Joueur j, ref bool petrifie)
        {
            int r = _rnd.Next(100);

            if (r < 80)
            {
                if (j.Poisons.Count < 3)
                {
                    j.Poisons.Add(new PoisonEffet(33, 3));
                    Console.WriteLine($">>> Le Basilic injecte un poison violent ! ({j.Poisons.Count}/3)");
                }
                else
                {
                    Console.WriteLine(">>> Le poison est déjà à son maximum !");
                }
            }
            return Degats;
        }

        public override string GetCompetences()
        {
            return "Poison mortel (80% chance, 33 dégâts/tour pendant 3 tours, max 3 stacks)";
        }
    }
}
