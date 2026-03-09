using System;

namespace RPGConsoleV16.Models.Monstres
{
    public class ChevalierNoir : Monstre
    {
        private bool paradeActive = false;
        private Random _rnd = new Random();

        public ChevalierNoir(int n, int d)
        {
            MonstreId = (int)TypeMonstre.ChevalierNoir;
            Nom = "Chevalier Noir";
            Vie = VieMax = 600 + n * 16 * d;
            Degats = 44 + n * 3 * d;
            XPDonnee = 100;
        }

        public override int Attaquer(Joueur j, ref bool petrifie)
        {
            int r = _rnd.Next(100);

            if (r < 30)
            {
                paradeActive = true;
                Console.WriteLine("Le Chevalier Noir lève son bouclier !");
                return 0;
            }

            Console.WriteLine("Le Chevalier Noir frappe lourdement !");
            return Degats;
        }

        public override int SubirDegats(int degats)
        {
            if (paradeActive)
            {
                Console.WriteLine(">>> Le Chevalier Noir bloque ton attaque !");
                paradeActive = false;
                return 0;
            }
            Vie -= degats;
            if (Vie < 0) Vie = 0;
            return degats;
        }

        public override string GetCompetences()
        {
            return "Parade (30% chance de bloquer la prochaine attaque)";
        }
    }
}
