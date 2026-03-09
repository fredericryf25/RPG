using System;

namespace RPGConsoleV16.Models.Classes
{
    public class Assassin : Joueur
    {
        public Assassin()
        {
            Classe = "Assassin";
            ClasseId = 3;
            VieMaxBase = 160;
            VieMax = 160;
            Vie = 160;
            DegatsBase = 30; // Réduit de 32 à 30
            Recalculer();
        }

        public int AttaquerAvecVol(Monstre m, Random rnd)
        {
            int degats = CalculerDegats();
            bool critique = false;
            
            // Effet coup critique de l'arme épique/légendaire
            if (ArmeEquipee != null && ArmeEquipee.ChanceCritique > 0)
            {
                int roll = rnd.Next(100);
                if (roll < ArmeEquipee.ChanceCritique)
                {
                    degats *= 2;
                    critique = true;
                }
            }
            
            int degatsReels = m.SubirDegats(degats);
            
            if (critique && ArmeEquipee != null)
            {
                Console.WriteLine($">>> COUP CRITIQUE ! (x2 dégâts - {ArmeEquipee.ChanceCritique}% chance)");
            }
            
            int soin = degatsReels / 5; // Réduit de 25% à 20%

            if (soin > 0)
            {
                Vie += soin;
                if (Vie > VieMax) Vie = VieMax;
                Console.WriteLine($">>> L'Assassin vole {soin} PV !");
            }
            return degatsReels;
        }

        public override void ApresKill(Monstre m)
        {
            // Appeler la méthode de base pour appliquer l'effet Tueur
            base.ApresKill(m);
            
            int soin = m.VieMax / 5; // Réduit de 25% à 20%
            Vie += soin;
            if (Vie > VieMax)
                Vie = VieMax;
            Console.WriteLine($">>> L'Assassin absorbe {soin} PV !");
        }
    }
}
