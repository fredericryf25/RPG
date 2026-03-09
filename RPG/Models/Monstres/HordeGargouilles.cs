namespace RPGConsoleV16.Models.Monstres
{
    public class HordeGargouilles : Monstre
    {
        public HordeGargouilles(int n, int d)
        {
            MonstreId = (int)TypeMonstre.Gargouille;
            Nom = "Gargouille";
            Vie = VieMax = 60 + n * 8 * d;
            Degats = 8 + n * 3 * d;
            XPDonnee = 25;
        }

        public override string GetCompetences()
        {
            return "Aucune compétence spéciale";
        }
    }
}
