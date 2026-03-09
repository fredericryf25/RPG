using System;

namespace RPGConsoleV16.Models.Monstres
{
    public class OracleDechu : Monstre
    {
        private bool phase2 = false;

        public OracleDechu(int n, int d)
        {
            MonstreId = (int)TypeMonstre.OracleDechu;
            Nom = "Oracle Déchu";
            Vie = VieMax = 180 + n * 10 * d;
            Degats = 30 + n * 3 * d;
            XPDonnee = 100;
        }

        public override int Attaquer(Joueur j, ref bool petrifie)
        {
            if (!phase2 && Vie <= VieMax / 2)
            {
                phase2 = true;
                Console.WriteLine(">>> L'Oracle perd le contrôle !");
            }

            return Degats;
        }

        public override int SubirDegats(int degats)
        {
            if (!phase2)
            {
                degats /= 2;
                Console.WriteLine(">>> L'Oracle prédit ton attaque !");
            }

            Vie -= degats;
            if (Vie < 0) Vie = 0;
            return degats;
        }

        public bool EstPhase2()
        {
            return phase2;
        }

        public override string GetCompetences()
        {
            return "Prédiction (réduit dégâts de 50% jusqu'à Phase 2 à 50% PV)";
        }
    }
}
