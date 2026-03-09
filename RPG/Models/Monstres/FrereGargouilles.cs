namespace RPGConsoleV16.Models.Monstres
{
    public class FrereGargouilles : Monstre
    {
        public FrereGargouilles(int n, int d)
        {
            MonstreId = (int)TypeMonstre.FrereGargouilles;
            Nom = "Frère Gargouille";
            Vie = VieMax = 80 + n * 8 * d;
            Degats = 12 + n * 2 * d;
            XPDonnee = 50;
        }

        public override string GetCompetences()
        {
            return "Aucune compétence spéciale";
        }
    }
}
