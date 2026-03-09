using System;

namespace RPGConsoleV16.Models.Monstres
{
    public class Alien : Monstre
    {
        private bool cocon = true;

        public Alien(int n, int d)
        {
            MonstreId = (int)TypeMonstre.Alien;
            Nom = "Alien";
            Vie = VieMax = 280 + n * 14 * d;
            Degats = 18 + n * 2 * d; // Corrigé : base fixe
            XPDonnee = 100;
        }

        public override int Attaquer(Joueur j, ref bool petrifie)
        {
            Degats += 30; 
            Console.WriteLine($">>> L'Alien absorbe de l'énergie ! (+15 dégâts, total: {Degats})");

            if (cocon)
            {
                Console.WriteLine(">>> L'Alien est protégé dans son cocon !");
                return 0;
            }

            Console.WriteLine(">>> L'Alien attaque avec toute sa puissance !");
            return Degats;
        }

        public override int SubirDegats(int degats)
        {
            if (Vie > VieMax * 0.8)
            {
                degats /= 4;
                Console.WriteLine(">>> L'Alien est protégé par son cocon !");
            }

            Vie -= degats;
            if (Vie < 0) Vie = 0;

            if (Vie <= VieMax * 0.8 && cocon)
            {
                cocon = false;
                Console.WriteLine(">>> Le cocon se brise ! L'Alien se réveille !");
            }

            return degats;
        }

        public override string GetCompetences()
        {
            return "Cocon protecteur (réduit dégâts de 75% jusqu'à 80% PV) + Absorption d'énergie (+15 ATK par tour)";
        }
    }
}
