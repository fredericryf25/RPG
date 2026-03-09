namespace RPGConsoleV16.Models.Monstres
{
    public class Serpent : Monstre
    {
        public Serpent(int n, int d)
        {
            MonstreId = (int)TypeMonstre.Serpent;
            Nom = "Serpent";
            Vie = VieMax = 70 + n * 10 * d;
            Degats = 14 + n * 3 * d;
            XPDonnee = 50;
        }

        public override string GetCompetences()
        {
            return "Aucune compétence spéciale";
        }
    }
}
