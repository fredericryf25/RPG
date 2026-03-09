namespace RPGConsoleV16.Models.Monstres
{
    public class PetitDemon : Monstre
    {
        public PetitDemon(int n, int d)
        {
            MonstreId = (int)TypeMonstre.PetitDemon;
            Nom = "Petit Démon";
            Vie = VieMax = 130 + n * 10 * d;
            Degats = 22 + n * 3 * d;
            XPDonnee = 100;
            AttaqueEnPremier = true;
        }

        public override string GetCompetences()
        {
            return "Vitesse démoniaque (attaque toujours en premier)";
        }
    }
}
