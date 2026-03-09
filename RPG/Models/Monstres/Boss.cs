using System;

namespace RPGConsoleV16.Models.Monstres
{
    public class Boss : Monstre
    {
        private bool phase2 = false;
        private bool phase3 = false;
        private bool brulureActive = false;
        private Random _rnd = new Random();

        public Boss(int diff)
        {
            MonstreId = (int)TypeMonstre.Boss;
            Nom = "Dragon";
            // Stats équilibrées pour un vrai défi
            Vie = VieMax = diff == 3 ? 18000 : diff == 2 ? 15000 : 12000;
            Degats = diff == 3 ? 300 : diff == 2 ? 250 : 180;
            XPDonnee = 5000;
        }

        public override int Attaquer(Joueur j, ref bool petrifie)
        {
            int d = Degats;

            // Coup critique 40% de chance
            if (_rnd.Next(100) < 40)
            {
                d = (int)(d * 2);
                Console.WriteLine(">>> Coup critique DÉVASTATEUR du Dragon !");
            }

            // Phase 2 à 65% PV
            if (!phase2 && Vie < VieMax * 0.65)
            {
                phase2 = true;
                Degats = (int)(Degats * 1.3);  // +30% dégâts
                Console.WriteLine("\n╔════════════════════════════════════════╗");
                Console.WriteLine("║   LE DRAGON ENTRE EN PHASE 2 !!!         ║");
                Console.WriteLine("╚════════════════════════════════════════╝");
                Console.WriteLine(">>> Il devient plus rapide et plus violent !");
                Console.WriteLine(">>> Ses écailles rougissent de rage !");
            }

            // Double attaque en phase 2 (25% de chance)
            if (phase2 && _rnd.Next(100) < 25)
            {
                Console.WriteLine(">>> Le Dragon enchaîne une deuxième attaque !");
                d += (int)(Degats * 0.6);  // 60% des dégâts
            }

            // Phase 3 à 30% PV
            if (!phase3 && Vie < VieMax * 0.30)
            {
                phase3 = true;
                Degats = (int)(Degats * 1.4);  // +40% dégâts
                Console.WriteLine("\n╔════════════════════════════════════════╗");
                Console.WriteLine("║   LE DRAGON ENTRE EN PHASE 3 !!!      ║");
                Console.WriteLine("║      RAGE ULTIME ACTIVÉE !!!          ║");
                Console.WriteLine("╚════════════════════════════════════════╝");
                Console.WriteLine(">>> Il libère toute sa puissance !");
                Console.WriteLine(">>> Ses ailes s'embrasent de flammes !");
                Console.WriteLine(">>> Les potions deviennent dangereuses...");
            }

            // Souffle de feu en phase 3 (35% de chance)
            if (phase3 && _rnd.Next(100) < 35)
            {
                brulureActive = true;
                Console.WriteLine(">>> Le Dragon te crache un souffle de feu dévastateur !");
            }

            // Dégâts de brûlure
            if (brulureActive)
            {
                int dot = j.VieMax / 10;  // 10% des PV max
                j.SubirDegats(dot);
                Console.WriteLine($">>> Tu brûles ! (-{dot} PV)");
            }

            // Attaque spéciale en phase 3 : Nova de feu (10% de chance)
            if (phase3 && _rnd.Next(100) < 10)
            {
                Console.WriteLine("\n>>> LE DRAGON DÉCHAÎNE UNE NOVA DE FEU !");
                int novaDegats = Degats;
                j.SubirDegats(novaDegats);
                Console.WriteLine($">>> Tu subis {novaDegats} dégâts supplémentaires !");
            }

            return d;
        }

        public override string GetCompetences()
        {
            return "BOSS FINAL - 3 phases (40% critique x2, Phase 2 à 65%: +30% ATK + double attaque 25%, Phase 3 à 30%: +40% ATK + brûlure 35% + Nova 10%)";
        }
    }
}
