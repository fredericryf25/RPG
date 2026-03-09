namespace RPGConsoleV16.Models.Monstres
{
    public class MaitreOcculte : Monstre
    {
        public MaitreOcculte(int n, int d)
        {
            MonstreId = (int)TypeMonstre.MaitreOcculte;
            Nom = "Maître Occulte";
            Vie = VieMax = 320 + n * 12 * d;
            Degats = 38 + n * 2 * d;
            XPDonnee = 60;
        }

        public override string GetCompetences()
        {
            return "Aucune compétence spéciale";
        }
    }
}
