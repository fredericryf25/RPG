using System;

namespace RPGConsoleV16.Models.Classes
{
    public class Guerrier : Joueur
    {
        public bool BouclierActif { get; set; } = false;
        public int CooldownBouclier { get; set; } = 0;

        public Guerrier()
        {
            Classe = "Guerrier";
            ClasseId = 1;
            VieMaxBase = 250;
            VieMax = 250;
            Vie = 250;
            DegatsBase = 28; // Réduit de 30 à 28 (compétence compense)
            Recalculer();
        }

        public void ActiverBouclier()
        {
            if (CooldownBouclier > 0)
            {
                Console.WriteLine($">>> Bouclier en recharge ! ({CooldownBouclier} tours restants)");
                return;
            }

            BouclierActif = true;
            CooldownBouclier = 3;
            Console.WriteLine(">>> Le Guerrier lève son bouclier !");
            Console.WriteLine(">>> Toutes les attaques ennemies seront bloquées au prochain tour !");
        }

        public void ReduireCooldown()
        {
            if (CooldownBouclier > 0)
                CooldownBouclier--;
        }

        public void ResetCombat()
        {
            BouclierActif = false;
            CooldownBouclier = 0;
        }
    }
}
