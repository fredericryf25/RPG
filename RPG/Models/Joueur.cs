using System;
using System.Collections.Generic;

namespace RPGConsoleV16.Models
{
    public abstract class Joueur
    {
        public string Classe { get; set; }
        public int ClasseId { get; set; }
        public int Vie { get; set; }
        public int VieMax { get; set; }
        public int DegatsBase { get; set; }
        public int Degats { get; set; }
        public int Niveau { get; set; } = 1;
        public int XP { get; set; } = 0;
        public int Difficulte { get; set; }
        public int PotionsSoin { get; set; } = 5;
        public int PotionsRage { get; set; } = 2;
        public int MaxPotionsSoin { get; set; } = 10;
        public int MaxPotionsRage { get; set; } = 6;
        public bool RageActive { get; set; } = false;
        public int Gold { get; set; } = 0;
        public List<PoisonEffet> Poisons { get; set; } = new List<PoisonEffet>();
        public int ToursPetrifie { get; set; } = 0;
        public int ToursPotionsBloquees { get; set; } = 0;
        
        // Système d'équipement
        public int VieMaxBase { get; set; }
        public int Defense { get; set; } = 0;
        public Equipement ArmeEquipee { get; set; } = null;
        public Equipement ArmureEquipee { get; set; } = null;
        public Equipement AccessoireEquipe { get; set; } = null;
        public List<Equipement> Inventaire { get; set; } = new List<Equipement>();
        
        // Effets spéciaux d'équipement
        public int BonusATKTemporaire { get; set; } = 0; // Pour l'effet Tueur de l'Assassin
        
        // Système de zones
        public int Zone { get; set; } = 1;
        public bool PeutChangerZone { get; set; } = false;
        public int? ZoneFarm { get; set; } = null; // Zone où le joueur farm (null = progression normale)
        public bool EstEnModeFarm => ZoneFarm != null;
        
        // Système de quêtes
        public List<int> ZonesQuetesCompletes { get; set; } = new List<int>(); // Zones dont toutes les quêtes sont réclamées
        public int CombatsConsecutifsSansMourir { get; set; } = 0; // Pour les quêtes "Gagner X combats sans mourir"
        public Dictionary<int, (int quantite, bool complete, bool reclamee)> ProgressionQuetes { get; set; } = new Dictionary<int, (int, bool, bool)>(); // ID quête -> (quantité, complète, réclamée)

        // Système de boutiques par zone (10 boutiques indépendantes)
        public Dictionary<int, DateTime> DerniereReinitialisationBoutique { get; set; } = new Dictionary<int, DateTime>();
        public Dictionary<int, List<Equipement>> StockBoutiqueParZone { get; set; } = new Dictionary<int, List<Equipement>>();
        public Dictionary<int, List<int>> PrixBoutiqueParZone { get; set; } = new Dictionary<int, List<int>>();

        public void Recalculer()
        {
            // Recalculer les dégâts
            Degats = DegatsBase + BonusATKTemporaire;
            if (ArmeEquipee != null) Degats += ArmeEquipee.BonusDegats;
            if (AccessoireEquipe != null) Degats += AccessoireEquipe.BonusDegats;
            
            // Recalculer les PV max
            VieMax = VieMaxBase;
            if (ArmureEquipee != null) VieMax += ArmureEquipee.BonusPV;
            if (AccessoireEquipe != null) VieMax += AccessoireEquipe.BonusPV;
            
            // Recalculer la défense
            Defense = 0;
            if (ArmureEquipee != null) Defense += ArmureEquipee.BonusDefense;
            if (AccessoireEquipe != null) Defense += AccessoireEquipe.BonusDefense;
            
            // Ajuster la vie actuelle si elle dépasse le nouveau max
            if (Vie > VieMax) Vie = VieMax;
        }

        public virtual int Attaquer(Monstre m, Random rnd)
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
            
            int degatsReels = m.SubirDegats(d);
            
            if (critique && ArmeEquipee != null)
            {
                Console.WriteLine($">>> COUP CRITIQUE ! (x2 dégâts - {ArmeEquipee.ChanceCritique}% chance)");
            }
            
            return degatsReels;
        }

        public virtual int SubirDegats(int degats)
        {
            int degatsFinaux = degats;
            
            // Effet de réduction de l'armure épique/légendaire
            if (ArmureEquipee != null && ArmureEquipee.ChanceReduction > 0)
            {
                Random rnd = new Random();
                if (rnd.Next(100) < ArmureEquipee.ChanceReduction)
                {
                    int degatsAvant = degatsFinaux;
                    degatsFinaux = degatsFinaux * 3 / 4; // Réduit de 25%
                    Console.WriteLine($">>> L'armure absorbe une partie des dégâts ! ({degatsAvant} → {degatsFinaux}, {ArmureEquipee.ChanceReduction}% chance)");
                }
            }
            
            // Appliquer la réduction de défense
            int degatsReduits = Math.Max(1, degatsFinaux - Defense);
            Vie -= degatsReduits;
            if (Vie < 0) Vie = 0;
            
            return degatsReduits; // Retourner les dégâts réellement subis
        }

        public void UtiliserPotionSoin()
        {
            if (PotionsSoin > 0)
            {
                PotionsSoin--;
                int soin = VieMax / 10;
                Vie += soin;
                if (Vie > VieMax) Vie = VieMax;
                Console.WriteLine($">>> Potion de soin utilisée ({soin} PV)");
            }
            else Console.WriteLine(">>> Plus de potion de soin !");
        }

        public void UtiliserPotionRage()
        {
            if (PotionsRage > 0)
            {
                PotionsRage--;
                RageActive = true;
                Console.WriteLine(">>> La rage monte en toi !");
            }
            else Console.WriteLine(">>> Plus de potion de rage !");
        }

        public int CalculerDegats()
        {
            int d = Degats;

            // Effet Rage (potion)
            if (RageActive)
            {
                d *= 2;
                Console.WriteLine(">>> La rage monte en toi !");
                RageActive = false;
            }
            
            // Effet Rage du Guerrier (accessoire épique/légendaire)
            if (AccessoireEquipe != null && AccessoireEquipe.EffetSpecial == EffetAccessoire.RageGuerrier)
            {
                float pourcentagePVPerdus = 1.0f - ((float)Vie / VieMax);
                
                if (AccessoireEquipe.Rarete == Rarete.Epique)
                {
                    // Épique: +1% dégâts pour chaque 2% PV perdus (max +50% à 0% PV)
                    float bonus = pourcentagePVPerdus / 2.0f; // Diviser par 2 car 1% pour chaque 2%
                    if (bonus > 0)
                    {
                        d = (int)(d * (1.0f + bonus));
                        Console.WriteLine($">>> Rage du guerrier ! (+{(int)(bonus * 100)}% dégâts)");
                    }
                }
                else if (AccessoireEquipe.Rarete == Rarete.Legendaire)
                {
                    // Légendaire: +1% dégâts pour chaque 1% PV perdus sous 50% PV max (max +50% à 0% PV)
                    if (Vie < VieMax / 2)
                    {
                        float pourcentageSous50 = 0.5f - ((float)Vie / VieMax);
                        float bonus = pourcentageSous50; // 1% pour chaque 1% sous 50%
                        d = (int)(d * (1.0f + bonus));
                        Console.WriteLine($">>> Rage du guerrier ULTIME ! (+{(int)(bonus * 100)}% dégâts)");
                    }
                }
            }

            return d;
        }

        public int GagnerXP(int xp)
        {
            int goldGagne = 0;
            int niveauAvant = Niveau;
            
            // En mode farm via carte, ne pas gagner d'XP du tout
            if (EstEnModeFarm)
            {
                Console.WriteLine(">>> MODE FARM : Pas d'XP gagnée");
                return 0;
            }
            
            // En mode farm (PeutChangerZone = true), ne pas gagner d'XP du tout
            if (PeutChangerZone)
            {
                Console.WriteLine(">>> MODE FARM : Pas d'XP gagnée");
                Console.WriteLine(">>> Change de zone pour continuer à progresser");
                return 0;
            }
            
            if (ClasseId == 5)
            {
                XP += xp * 10;
                while (XP >= 100)
                {
                    // Si on atteint le niveau max de la zone, bloquer et activer le mode farm
                    if (Niveau + 1 >= Zone * 10)
                    {
                        PeutChangerZone = true;
                        Console.WriteLine($">>> Tu as assez d'XP pour le niveau {Niveau + 1}!");
                        Console.WriteLine($">>> Change de zone pour monter de niveau et débloquer la Zone {Zone + 1}!");
                        break; // Sortir de la boucle, ne pas monter de niveau
                    }
                    
                    XP -= 100;
                    Niveau++;
                    VieMaxBase += 15;
                    DegatsBase += 4;
                    Recalculer();
                    Vie = VieMax;
                    Console.WriteLine($">>> Niveau {Niveau} atteint !");
                    
                    if (Niveau % 10 == 0)
                    {
                        Gold += 200;
                        goldGagne += 200;
                    }
                }
            }
            else
            {
                int xpReel = Difficulte == 1 ? xp + 15 : Difficulte == 2 ? xp : xp;
                XP += xpReel;
                while (XP >= 100)
                {
                    // Si on atteint le niveau max de la zone, bloquer et activer le mode farm
                    if (Niveau + 1 >= Zone * 10)
                    {
                        PeutChangerZone = true;
                        Console.WriteLine($">>> Tu as assez d'XP pour le niveau {Niveau + 1}!");
                        Console.WriteLine($">>> Change de zone pour monter de niveau et débloquer la Zone {Zone + 1}!");
                        break; // Sortir de la boucle, ne pas monter de niveau
                    }
                    
                    XP -= 100;
                    Niveau++;
                    VieMaxBase += 15;
                    DegatsBase += 4;
                    Recalculer();
                    Vie = VieMax;
                    Console.WriteLine($">>> Niveau {Niveau} atteint !");
                    
                    if (Niveau % 10 == 0)
                    {
                        Gold += 100;
                        goldGagne += 100;
                    }
                }
            }
            
            return goldGagne;
        }

        public virtual void ApresKill(Monstre m)
        {
            // Effet Tueur de l'Assassin (accessoire épique/légendaire)
            if (AccessoireEquipe != null && AccessoireEquipe.EffetSpecial == EffetAccessoire.TueurAssassin)
            {
                // +25 ATK pour Épique, +50 ATK pour Légendaire (temporaire, durée du combat)
                int bonus = AccessoireEquipe.Rarete == Rarete.Legendaire ? 50 : 25;
                BonusATKTemporaire += bonus;
                Recalculer();
                Console.WriteLine($">>> Instinct du tueur ! (+{bonus} ATK temporaire, total: +{BonusATKTemporaire})");
            }
        }

        public string GetNomZone()
        {
            int zoneAffichage = ZoneFarm ?? Zone;
            return zoneAffichage switch
            {
                1 => "Terres des Débutants",
                2 => "Forêt Sombre",
                3 => "Montagnes Rocheuses",
                4 => "Désert Maudit",
                5 => "Crypte Hantée",
                6 => "Volcan Ardent",
                7 => "Toundra Glacée",
                8 => "Ruines Anciennes",
                9 => "Abysses Profonds",
                10 => "Royaume des Ténèbres",
                11 => "Antre du Dragon",
                12 => "Domaine Divin",
                _ => $"Zone {zoneAffichage}"
            };
        }

        public void AppliquerCouleursZone()
        {
            int zoneAffichage = ZoneFarm ?? Zone;
            
            switch (zoneAffichage)
            {
                case 1: // Terres des Débutants - Vert clair
                    Console.BackgroundColor = ConsoleColor.DarkGreen;
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
                case 2: // Forêt Sombre - Vert foncé
                    Console.BackgroundColor = ConsoleColor.Black;
                    Console.ForegroundColor = ConsoleColor.Green;
                    break;
                case 3: // Montagnes Rocheuses - Gris
                    Console.BackgroundColor = ConsoleColor.DarkGray;
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
                case 4: // Désert Maudit - Jaune/Sable
                    Console.BackgroundColor = ConsoleColor.DarkYellow;
                    Console.ForegroundColor = ConsoleColor.Black;
                    break;
                case 5: // Crypte Hantée - Violet sombre
                    Console.BackgroundColor = ConsoleColor.DarkMagenta;
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
                case 6: // Volcan Ardent - Rouge
                    Console.BackgroundColor = ConsoleColor.DarkRed;
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;
                case 7: // Toundra Glacée - Cyan/Bleu
                    Console.BackgroundColor = ConsoleColor.DarkCyan;
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
                case 8: // Ruines Anciennes - Bleu foncé
                    Console.BackgroundColor = ConsoleColor.DarkBlue;
                    Console.ForegroundColor = ConsoleColor.Gray;
                    break;
                case 9: // Abysses Profonds - Noir/Rouge
                    Console.BackgroundColor = ConsoleColor.Black;
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
                case 10: // Royaume des Ténèbres - Noir/Blanc
                    Console.BackgroundColor = ConsoleColor.Black;
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
                case 11: // Antre du Dragon - Rouge vif
                    Console.BackgroundColor = ConsoleColor.Red;
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;
                case 12: // Domaine Divin - Blanc/Or
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    break;
                default:
                    Console.ResetColor();
                    break;
            }
        }
        
        public string GetNomZoneParNumero(int zone)
        {
            return zone switch
            {
                1 => "Terres des Débutants",
                2 => "Forêt Sombre",
                3 => "Montagnes Rocheuses",
                4 => "Désert Maudit",
                5 => "Crypte Hantée",
                6 => "Volcan Ardent",
                7 => "Toundra Glacée",
                8 => "Ruines Anciennes",
                9 => "Abysses Profonds",
                10 => "Royaume des Ténèbres",
                11 => "Antre du Dragon",
                12 => "Domaine Divin",
                _ => $"Zone {zone}"
            };
        }
    }
}
