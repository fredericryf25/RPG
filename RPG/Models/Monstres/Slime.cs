namespace RPGConsoleV16.Models.Monstres
{
    public class Slime : Monstre
    {
        public bool IssuDuTitan { get; set; } = false;

        public Slime(int n, int d)
        {
            MonstreId = (int)TypeMonstre.Slime;
            Nom = "Slime";
            Vie = VieMax = 50 + n * 8 * d;
            Degats = 8 + n * 3 * d;
            XPDonnee = 50;
        }

        public override string GetCompetences()
        {
            return "Aucune compétence spéciale";
        }
    }
}
