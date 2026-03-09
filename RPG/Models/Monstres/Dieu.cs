using System;

namespace RPGConsoleV16.Models.Monstres
{
    public class Dieu : Monstre
    {
        public Dieu()
        {
            MonstreId = (int)TypeMonstre.Dieu;
            Nom = "Dieu";
            Vie = VieMax = 100000;
            Degats = 1000;
            XPDonnee = 1000000;
        }

        public override int Attaquer(Joueur j, ref bool petrifie)
        {
            int d = Degats;
            if (Vie < VieMax / 10)
            {
                d *= 10;
                Console.WriteLine("Le Dieu est en mode sérieux");
            }
            return d;
        }

        public override string GetCompetences()
        {
            return "Mode sérieux (dégâts x10 quand PV < 10%)";
        }
    }
}
