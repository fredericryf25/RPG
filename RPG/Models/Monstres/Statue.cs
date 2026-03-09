using System;

namespace RPGConsoleV16.Models.Monstres
{
    public class Statue : Monstre
    {
        private Random _rnd = new Random();

        public Statue(int n, int d)
        {
            MonstreId = (int)TypeMonstre.Statue;
            Nom = "Statue machiavélique";
            Vie = VieMax = 350 + n * 14 * d;
            Degats = 20 + n * 2 * d; // Corrigé : base fixe
            XPDonnee = 100;
        }

        public override int Attaquer(Joueur j, ref bool petrifie)
        {
            int d = Degats;
            int chanceDegat = _rnd.Next(100);
            
            switch (chanceDegat)
            {
                case < 25:
                    d = 0;
                    Console.WriteLine("La statue reste immobile");
                    break;
                case < 60:
                    d *= 1;
                    Console.WriteLine("La statue attaque");
                    break;
                case < 85:
                    d *= 2;
                    Console.WriteLine("La statue attaque fort");
                    break;
                case < 100:
                    d = (int)(d * 2.5); // Réduit de x3 à x2.5
                    Console.WriteLine("La statue attaque très fort");
                    break;
            }
            return d;
        }

        public override string GetCompetences()
        {
            return "Attaque aléatoire (25% immobile, 35% normale, 25% x2, 15% x2.5)";
        }
    }
}
