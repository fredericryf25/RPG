using System;
using System.Collections.Generic;

namespace RPGConsoleV16.Models.Classes
{
    public class Archer : Joueur
    {
        private HashSet<Monstre> dejaTouches = new HashSet<Monstre>();

        public Archer()
        {
            Classe = "Archer";
            ClasseId = 4;
            VieMaxBase = 150; // Augmenté de 130 à 150
            VieMax = 150;
            Vie = 150;
            DegatsBase = 24; // Augmenté de 20 à 24
            Recalculer();
        }

        public int AttaquerArcher(Monstre m, Random rnd)
        {
            int d = CalculerDegats();
            bool critique = false;

            if (!dejaTouches.Contains(m))
            {
                d *= 2;
                Console.WriteLine(">>> Tir précis ! (x2 dégâts)");

                m.SaignementTours = 3;
                m.SaignementDegats = m.VieMax * 10 / 100;

                Console.WriteLine($">>> {m.Nom} saigne pendant 3 tours !");
                dejaTouches.Add(m);
            }
            
            // Effet coup critique de l'arme épique/légendaire
            if (ArmeEquipee != null && ArmeEquipee.ChanceCritique > 0)
            {
                int roll = rnd.Next(100);
                if (roll < ArmeEquipee.ChanceCritique)
                {
                    d *= 2;
                    critique = true;
                }
            }
            
            int degatsReels = m.SubirDegats(d);
            
            if (critique && ArmeEquipee != null)
            {
                Console.WriteLine($">>> COUP CRITIQUE ! (x2 dégâts - {ArmeEquipee.ChanceCritique}% chance)");
            }
            
            // Vampirisme de l'Archer (uniquement si l'ennemi saigne)
            if (AccessoireEquipe != null && AccessoireEquipe.EffetSpecial == EffetAccessoire.VampirismArcher && m.SaignementTours > 0)
            {
                int pourcentage = AccessoireEquipe.Rarete == Rarete.Legendaire ? 25 : 15;
                int soin = (degatsReels * pourcentage) / 100;
                Vie += soin;
                if (Vie > VieMax) Vie = VieMax;
                Console.WriteLine($">>> Vampirisme ! +{soin} PV ({pourcentage}% des dégâts)");
            }

            return degatsReels;
        }

        public void ResetCombat()
        {
            dejaTouches.Clear();
        }
    }
}
