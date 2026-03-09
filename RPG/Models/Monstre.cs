using System.Collections.Generic;

namespace RPGConsoleV16.Models
{
public abstract class Monstre
        {
            public int MonstreId { get; set; }  // ID unique du monstre
            public string Nom { get; set; }
            public int Vie { get; set; }
            public int VieMax { get; set; }
            public int Degats { get; set; }
            public int XPDonnee { get; set; }
            public bool Gele { get; set; } = false;
            public int SaignementTours { get; set; } = 0;
            public int SaignementDegats { get; set; } = 0;
            public bool AttaqueEnPremier { get; set; } = false;

            public virtual int Attaquer(Joueur j, ref bool petrifie) => Degats;

            public virtual int SubirDegats(int degats)
            {
                Vie -= degats;
                if (Vie < 0) Vie = 0;
                return degats;
            }

            public virtual void ActionSpeciale(List<Monstre> monstres)
            {
                // Par défaut : rien
            }

            public void AppliquerNerfGroupe(int tailleGroupe)
            {
                if (tailleGroupe <= 1)
                    return;

                double reduction = 1.0;

                if (tailleGroupe == 2)
                    reduction = 0.80;  // -20% 
                else if (tailleGroupe == 3)
                    reduction = 0.70;  // -30%
                else if (tailleGroupe == 4)
                    reduction = 0.60;  // -40% 
                else
                    reduction = 0.50;  // -50% pour 5+ monstres

                Vie = (int)(Vie * reduction);
                VieMax = Vie;
                Degats = (int)(Degats * reduction);
            }

            public virtual string GetCompetences()
            {
                return "Aucune compétence spéciale";
            }
        }

}
