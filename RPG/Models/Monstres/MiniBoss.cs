using System.Collections.Generic;

namespace RPGConsoleV16.Models.Monstres
{
    public class MiniBoss : Monstre
    {
        public MiniBoss(int n, int d)
        {
            MonstreId = (int)TypeMonstre.MiniBoss;
            Nom = "Slime Titan";
            Vie = VieMax = 400 + n * 15 * d;
            Degats = 28 + n * 2 * d;
            XPDonnee = 150;
        }

        public List<Monstre> Division(int n, int d)
        {
            List<Monstre> liste = new List<Monstre>();

            for (int i = 0; i < 4; i++)
            {
                Slime s = new Slime(n, d);
                s.IssuDuTitan = true;
                liste.Add(s);
            }

            return liste;
        }

        public override string GetCompetences()
        {
            return "Division (se divise en 4 Slimes à sa mort)";
        }
    }
}
