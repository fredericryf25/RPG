using System;

namespace RPGConsoleV16.Models.Monstres
{
    public class Bourreau : Monstre
    {
        private bool attaqueChargee = false;

        public Bourreau(int n, int d)
        {
            MonstreId = (int)TypeMonstre.Bourreau;
            Nom = "Bourreau";
            Vie = VieMax = 350 + n * 16 * d;
            Degats = 6 + n * 3 * d;
            XPDonnee = 180;
        }

        public override int Attaquer(Joueur j, ref bool petrifie)
        {
            if (!attaqueChargee)
            {
                Console.WriteLine(">>> Le Bourreau lève sa hache...");
                Console.WriteLine(">>> Tes potions seront bloquées au prochain tour !");

                attaqueChargee = true;
                j.ToursPotionsBloquees = 2;

                return 0;
            }
            else
            {
                Console.WriteLine(">>> Le Bourreau abat sa hache avec une force dévastatrice !");
                attaqueChargee = false;

                return Degats * 3;
            }
        }

        public override string GetCompetences()
        {
            return "Exécution (charge 1 tour, bloque potions, puis frappe x3 dégâts)";
        }
    }
}
