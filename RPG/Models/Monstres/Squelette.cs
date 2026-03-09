namespace RPGConsoleV16.Models.Monstres
{
    public class Squelette : Monstre
    {
        public bool EstInvocation { get; set; }

        public Squelette(int n, int d, bool invocation = false)
        {
            MonstreId = (int)TypeMonstre.Squelette;
            Nom = "Squelette";
            Vie = VieMax = 50 + n * 8 * d;
            Degats = 12 + n * 3 * d;
            XPDonnee = 50;
            EstInvocation = invocation;

            if (EstInvocation)
            {
                // Squelettes invoqués : beaucoup plus puissants
                Degats = (int)(Degats * 2.5);  // x2.5 dégâts
                Vie = VieMax = (int)(Vie * 1.5);  // x1.5 PV
                XPDonnee = 0;
            }
        }

        public override string GetCompetences()
        {
            return "Aucune compétence spéciale";
        }
    }
}
