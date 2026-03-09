namespace RPGConsoleV16.Models.Monstres
{
    public class ChefGargouilles : Monstre
    {
        public ChefGargouilles(int n, int d)
        {
            MonstreId = (int)TypeMonstre.ChefGargouilles;
            Nom = "Chef des Gargouilles";
            Vie = VieMax = 120 + n * 10 * d;
            Degats = 14 + n * 3 * d;
            XPDonnee = 100;
        }

        public override string GetCompetences()
        {
            return "Aucune compétence spéciale";
        }
    }
}
