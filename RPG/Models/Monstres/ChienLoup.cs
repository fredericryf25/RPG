namespace RPGConsoleV16.Models.Monstres
{
    public class ChienLoup : Monstre
    {
        public ChienLoup(int n, int d)
        {
            MonstreId = (int)TypeMonstre.ChienLoup;
            Nom = "Chien Loup";
            Vie = VieMax = 120 + n * 10 * d;
            Degats = 20 + n * 3 * d;
            XPDonnee = 100;
        }

        public override string GetCompetences()
        {
            return "Aucune compétence spéciale";
        }
    }
}
