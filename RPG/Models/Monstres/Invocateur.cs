using System;
using System.Collections.Generic;
using System.Linq;

namespace RPGConsoleV16.Models.Monstres
{
    public class Invocateur : Monstre
    {
        private int tours = 0;

        public Invocateur(int n, int d)
        {
            MonstreId = (int)TypeMonstre.Invocateur;
            Nom = "Invocateur";
            Vie = VieMax = 1500 + n * 12 * d;
            Degats = 12 + n * 2 * d;
            XPDonnee = 250;
        }

        public override void ActionSpeciale(List<Monstre> monstres)
        {
            tours++;

            int nbSquelettes = monstres.Count(m => m is Squelette);

            // Au premier tour, invoquer 2 squelettes supplémentaires (en plus des 2 de départ)
            if (tours == 1)
            {
                Console.WriteLine(">>> L'Invocateur invoque 2 squelettes supplémentaires !");
                monstres.Add(new Squelette(15, 5, true));
                monstres.Add(new Squelette(15, 5, true));
                return;
            }

            // Puis invoquer 2 squelettes tous les 3 tours si moins de 4 squelettes
            if (tours % 3 == 0 && nbSquelettes < 4)
            {
                int nbAInvoc = Math.Min(2, 4 - nbSquelettes);

                Console.WriteLine($">>> L'Invocateur invoque {nbAInvoc} squelette(s) !");

                for (int i = 0; i < nbAInvoc; i++)
                    monstres.Add(new Squelette(15, 5, true));
            }
        }

        public override int Attaquer(Joueur j, ref bool petrifie)
        {
            Console.WriteLine(">>> L'Invocateur lance un sort d'ombre !");
            return Degats;
        }

        public override string GetCompetences()
        {
            return "Nécromancie (arrive avec 2 squelettes, invoque 2 autres au 1er tour, puis 2 tous les 3 tours, max 4)";
        }
    }
}
