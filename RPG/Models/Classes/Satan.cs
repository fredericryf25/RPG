using System;

namespace RPGConsoleV16.Models.Classes
{
    public class Satan : Joueur
    {
        private Random _rnd;

        public Satan(Random rnd)
        {
            _rnd = rnd;
            Classe = "Satan";
            ClasseId = 5;
            VieMaxBase = 666;
            VieMax = 666;
            Vie = 666;
            DegatsBase = 666;
            Recalculer();
        }

        public override int Attaquer(Monstre m, Random rnd)
        {
            int d = CalculerDegats();
            bool critique = false;
            
            // Coup critique de Satan (80%)
            if (_rnd.Next(100) < 80)
            {
                d *= 2;
                critique = true;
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
            
            // Rage quand PV très bas
            if (Vie < VieMax / 30)
            {
                Console.WriteLine(">>> Satan est en colère !");
                d *= 2;
            }
            
            int degatsReels = m.SubirDegats(d);
            
            if (critique)
            {
                Console.WriteLine($">>> COUP CRITIQUE de Satan !");
            }
            
            return degatsReels;
        }

        public override void ApresKill(Monstre m)
        {
            // Appeler la méthode de base pour appliquer l'effet Tueur
            base.ApresKill(m);
            
            int soin = m.VieMax / 2;
            Vie += soin;
            if (Vie > VieMax) Vie = VieMax;
            Console.WriteLine($">>> Tu absorbes la vie de ton ennemi (+{soin} PV)");
        }
    }
}
