namespace RPGConsoleV16.Models.Monstres
{
    public class Araignee : Monstre
    {
        public Araignee(int n, int d)
        {
            MonstreId = (int)TypeMonstre.Araignee;
            Nom = "Araignée";
            Vie = VieMax = 40 + n * 8 * d;
            Degats = 10 + n * 3 * d;
            XPDonnee = 50;
        }

        public override string GetCompetences()
        {
            return "Aucune compétence spéciale";
        }
    }
}
