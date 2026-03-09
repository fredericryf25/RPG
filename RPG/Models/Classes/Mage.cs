using System;
using System.Collections.Generic;

namespace RPGConsoleV16.Models.Classes
{
    public class Mage : Joueur
    {
        public Mage()
        {
            Classe = "Mage";
            ClasseId = 2;
            VieMaxBase = 140;
            VieMax = 140;
            Vie = 140;
            DegatsBase = 28;
            Recalculer();
        }

        public int MagieDegats(Monstre m, Random rnd)
        {
            int d = CalculerDegats();
            bool critique = false;
            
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
            
            Console.WriteLine($">>> Tu lances un sort de feu ! ({d} dégâts)");
            int degatsReels = m.SubirDegats(d);
            
            if (critique && ArmeEquipee != null)
            {
                Console.WriteLine($">>> COUP CRITIQUE ! (x2 dégâts - {ArmeEquipee.ChanceCritique}% chance)");
            }
            
            return degatsReels;
        }

        public void SoinMagique()
        {
            int soin = VieMax / 5;
            Vie += soin;
            if (Vie > VieMax) Vie = VieMax;
            Console.WriteLine($">>> Soin magique ! +{soin} PV");
        }

        public int MagieGlaceZone(List<Monstre> monstres, Random rnd)
        {
            int d = Degats / 2;
            Console.WriteLine(">>> Tu lances une vague de glace !");
            foreach (var m in monstres)
            {
                m.SubirDegats(d);
                Console.WriteLine($" - {m.Nom} subit {d} dégâts de glace");

                if (rnd.Next(100) < 10)
                {
                    m.Gele = true;
                    Console.WriteLine($"   > {m.Nom} est gelé !");
                }
            }
            return d;
        }
    }
}
