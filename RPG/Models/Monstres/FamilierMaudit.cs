namespace RPGConsoleV16.Models.Monstres
{
    public class FamilierMaudit : Monstre
    {
        public FamilierMaudit(int n, int d)
        {
            MonstreId = (int)TypeMonstre.FamilierMaudit;
            Nom = "Familier Maudit";
            Vie = VieMax = 140 + n * 10 * d;
            Degats = 12 + n * 2 * d;
            XPDonnee = 40;
        }

        public override string GetCompetences()
        {
            return "Malédiction (bloque l'utilisation des potions tant qu'il est vivant)";
        }
    }
}
