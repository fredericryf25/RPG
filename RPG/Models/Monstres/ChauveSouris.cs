using System;

namespace RPGConsoleV16.Models.Monstres
{
    public class ChauveSouris : Monstre
    {
        public ChauveSouris(int n, int d)
        {
            MonstreId = (int)TypeMonstre.ChauveSouris;
            Nom = "Chauve Souris";
            Vie = VieMax = 30 + n * 9 * d;
            Degats = 12 + n * 3 * d;
            XPDonnee = 50;
        }

        public override int Attaquer(Joueur j, ref bool petrifie)
        {
            j.SubirDegats(8);
            Console.WriteLine(">>> La Chauve Souris te vole 8 PV !");
            return Degats;
        }

        public override string GetCompetences()
        {
            return "Vol de vie (vole 8 PV supplémentaires à chaque attaque)";
        }
    }
}
