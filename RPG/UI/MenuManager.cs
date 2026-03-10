using System;
using System.IO;
using System.Collections.Generic;
using RPGConsoleV16.Models;
using RPGConsoleV16.Models.Classes;
using RPGConsoleV16.Models.Monstres;
using RPGConsoleV16.Factories;
using RPGConsoleV16.Managers;

namespace RPGConsoleV16.UI
{
    public class MenuManager
    {
        private readonly JoueurFactory _joueurFactory;
        private readonly SaveManager _saveManager;
        private readonly CombatManager _combatManager;
        private readonly MonstreFactory _monstreFactory;
        private readonly QuestManager _questManager;
        private readonly EquipementFactory _equipementFactory;

        public MenuManager(JoueurFactory joueurFactory, SaveManager saveManager, CombatManager combatManager, MonstreFactory monstreFactory, QuestManager questManager)
        {
            _joueurFactory = joueurFactory;
            _saveManager = saveManager;
            _combatManager = combatManager;
            _monstreFactory = monstreFactory;
            _questManager = questManager;
            _equipementFactory = new EquipementFactory(new Random());
        }

        // ========================================
        // MÉTHODES D'AFFICHAGE STANDARDISÉES
        // ========================================
        
        private void AfficherEntete(string titre, string? sousTitre = null)
        {
            Console.WriteLine("========================================");
            Console.WriteLine($"  {titre}");
            if (!string.IsNullOrEmpty(sousTitre))
                Console.WriteLine($"  {sousTitre}");
            Console.WriteLine("========================================");
        }

        private void AfficherSeparateur()
        {
            Console.WriteLine("----------------------------------------");
        }

        private void AfficherLigneFin()
        {
            Console.WriteLine("========================================");
        }

        private void AfficherStats(Joueur j)
        {
            Console.WriteLine($"  Or: {j.Gold}  |  PV: {j.Vie}/{j.VieMax}");
            Console.WriteLine($"  ATK: {j.Degats}  |  DEF: {j.Defense}");
        }

        private void AfficherIndicateurQuetes(Joueur j)
        {
            int zoneDebloquee = _questManager.ObtenirZoneDebloquee(j);
            int nbQuetesCompletes = _questManager.CompterQuetesCompletesZone(zoneDebloquee);
            int nbQuetesAReclamer = _questManager.ObtenirQuetesZone(zoneDebloquee).Count(q => q.EstComplete && !q.EstReclamee);
            
            if (nbQuetesAReclamer > 0)
                Console.WriteLine($"  [!] Quetes Zone {zoneDebloquee}: {nbQuetesCompletes}/3 ({nbQuetesAReclamer} a reclamer)");
            else
                Console.WriteLine($"  [+] Quetes Zone {zoneDebloquee}: {nbQuetesCompletes}/3");
        }

        // ========================================
        // MENUS PRINCIPAUX
        // ========================================


        public void MenuJouer()
        { 
            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Clear();
            
            AfficherEntete("RPG CONSOLE");
            Console.WriteLine();
            Console.WriteLine("  1. Nouvelle partie");
            Console.WriteLine("  2. Charger partie");
            Console.WriteLine("  3. Quitter");
            Console.WriteLine();
            AfficherLigneFin();

            int c = LireChoix(1, 3);
            if (c == 1) NouvellePartie();
            else if (c == 2) ChargerPartie();
        }

        public void MenuRegles()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Clear();
            Console.WriteLine("=== RÈGLES DU JEU ===\n");
            
            Console.WriteLine("OBJECTIF :");
            Console.WriteLine("  Survivre aux combats, monter de niveau et vaincre le Dragon au niveau 100+\n");
            
            Console.WriteLine("CLASSES DISPONIBLES :");
            Console.WriteLine("  • Guerrier  : 250 PV, 28 dégâts, Bouclier défensif (bloque tout 1 tour)");
            Console.WriteLine("  • Mage      : 140 PV, 28 dégâts, Sorts puissants (dégâts, zone, soin)");
            Console.WriteLine("  • Assassin  : 160 PV, 30 dégâts, Vol de vie + rejoue après kill");
            Console.WriteLine("  • Archer    : 150 PV, 24 dégâts, Premier coup x2 + saignement + esquive");
            Console.WriteLine("  • ???       : Classe cachée à découvrir...\n");
            
            Console.WriteLine("DIFFICULTÉ :");
            Console.WriteLine("  • Facile    : +15 XP par combat, ennemis -20% stats");
            Console.WriteLine("  • Moyen     : XP normale, ennemis normaux");
            Console.WriteLine("  • Difficile : XP normale, ennemis +30% stats\n");
            
            Console.WriteLine("COMBAT :");
            Console.WriteLine("  • Tour par tour contre 1 ou plusieurs ennemis");
            Console.WriteLine("  • Choisis ta cible si plusieurs ennemis");
            Console.WriteLine("  • Certains ennemis ont des capacités spéciales (poison, pétrification, etc.)");
            Console.WriteLine("  • Les boss ont plusieurs phases de combat\n");
            
            Console.WriteLine("PROGRESSION :");
            Console.WriteLine("  • 100 XP = 1 niveau");
            Console.WriteLine("  • Par niveau : +12 PV max, +3 dégâts");
            Console.WriteLine("  • Tous les 10 niveaux : +100 gold (ou +200 pour classe cachée)");
            Console.WriteLine("  • Niveaux 1-9 : ~50 XP par monstre (2 combats = 1 niveau)");
            Console.WriteLine("  • Niveaux 10+ : ~100 XP par monstre (1 combat = 1 niveau)\n");
            
            Console.WriteLine("POTIONS :");
            Console.WriteLine("  • Potion de soin : Restaure 10% PV max (max 10)");
            Console.WriteLine("  • Potion de rage : Double les dégâts pour 1 tour (max 6)");
            Console.WriteLine("  • Attention : certains ennemis peuvent bloquer les potions !\n");
            
            Console.WriteLine("BOUTIQUE :");
            Console.WriteLine("  • Potion de soin : 15 gold (stock limité : 8)");
            Console.WriteLine("  • Potion de rage : 30 gold (stock limité : 5)");
            Console.WriteLine("  • Le stock se recharge à chaque visite\n");
            
            Console.WriteLine("SAUVEGARDE :");
            Console.WriteLine("  • 5 emplacements disponibles");
            Console.WriteLine("  • Sauvegarde manuelle uniquement (pas d'auto-save)");
            Console.WriteLine("  • Sauvegarde rapide : réutilise le dernier emplacement\n");
            
            Console.WriteLine("CONSEILS :");
            Console.WriteLine("  • Sauvegarde régulièrement !");
            Console.WriteLine("  • Achète des potions avant les combats difficiles");
            Console.WriteLine("  • Chaque classe a un style de jeu unique");
            Console.WriteLine("  • Les ennemis deviennent plus forts avec ton niveau\n");
            
            Console.WriteLine("Appuie sur une touche pour revenir au menu...");
            Console.ReadKey(true);
        }

        public void MenuCredit()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("Créateur     : Ryf Frédéric");
            Console.WriteLine("Aide         : ChatGPT");
            Console.WriteLine("Programme    : C# (csharp)");
            Console.WriteLine("\nAppuie pour quitter...");
            Console.ReadKey(true);
        }

        private void NouvellePartie()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Clear();
            
            // Proposer le tutoriel à chaque nouveau slot
            Console.WriteLine("=== NOUVEAU PERSONNAGE ===\n");
            Console.WriteLine("Veux-tu faire le tutoriel interactif?");
            Console.WriteLine("(Il dure environ 5-7 minutes et t'apprendra toutes les bases)\n");
            Console.WriteLine("1. Oui, faire le tutoriel");
            Console.WriteLine("2. Non, commencer directement\n");
            
            int choixTuto = LireChoix(1, 2);
            
            if (choixTuto == 1)
            {
                // Lancer le tutoriel
                TutorielInteractif();
                return; // Le tutoriel lance la partie après
            }
            
            Console.Clear();
            Console.WriteLine("Difficulté : 1 Facile  2 Moyen  3 Difficile");
            int diff = LireChoix(1, 3);

            Joueur j = ChoisirClasse();
            j.Difficulte = diff;
            j.Gold = 30;

            Console.WriteLine("\n>>> Ton aventure commence...");
            Console.ReadKey();
            BoucleJeu(j);
        }

        private Joueur ChoisirClasse()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.Black;
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Choisis ta classe :");
                Console.WriteLine("1 Guerrier");
                Console.WriteLine("2 Mage");
                Console.WriteLine("3 Assassin");
                Console.WriteLine("4 Archer");

                int choix = LireChoix(1, 5);
                Joueur j = _joueurFactory.Creer(choix);

                AfficherDescriptionClasse(j);

                Console.WriteLine("\n1 Confirmer");
                Console.WriteLine("2 Revenir au choix");

                int confirm = LireChoix(1, 2);
                if (confirm == 1) return j;
            }
        }

        private void AfficherDescriptionClasse(Joueur j)
        {
            Console.Clear();
            Console.WriteLine("=== FICHE DE CLASSE ===");
            Console.WriteLine($"Classe : {j.Classe}");
            Console.WriteLine($"Vie    : {j.VieMax}");
            Console.WriteLine($"Dégâts : {j.DegatsBase}");

            if (j is Guerrier)
            {
                Console.WriteLine("\nPouvoir : Bouclier défensif");
                Console.WriteLine("  - Bloque TOUTES les attaques ennemies au prochain tour");
                Console.WriteLine("  - Permet de rejouer immédiatement après activation");
                Console.WriteLine("  - Cooldown : 4 tours");
            }
            if (j is Mage)
            {
                Console.WriteLine("\nPouvoir : Soin magique puissant");
                Console.WriteLine("Pouvoir : Attaque de zone qui peut geler les ennemis");
            }
            if (j is Assassin)
            {
                Console.WriteLine("\nPouvoir : Se soigne à chaque attaque (20% des dégâts)");
                Console.WriteLine("Pouvoir : Se soigne après chaque kill (20% PV max ennemi)");
                Console.WriteLine("Pouvoir : S'il tue un ennemi, il peut rejouer");
            }
            if (j is Archer)
            {
                Console.WriteLine("\nPouvoir : Le premier coup fait 2x plus de dégâts");
                Console.WriteLine("Pouvoir : La première attaque applique un saignement qui inflige 10% des PV max pendant 3 tours");
                Console.WriteLine("Pouvoir : L'archer a 15% de chance d'esquive pour chaque ennemi vivant");
            }
            if (j is Satan)
            {
                Console.WriteLine("\nPersonnage caché");
                Console.WriteLine("Pouvoir : 80% chance coup critique");
                Console.WriteLine("Pouvoir : Se soigne après chaque kill");
                Console.WriteLine("Pouvoir : Quand moins de 30% de PV, devient en mode rage");
                Console.WriteLine("Pouvoir : Boost XP x10");
            }
        }

        private void ChargerPartie()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Clear();
            AfficherEntete("CHARGER UNE PARTIE");
            _saveManager.AfficherSlots();

            Console.WriteLine("Choisis un slot (1 à 5) :");
            int slot = LireChoix(1, 5) - 1;

            Joueur j = _saveManager.Charger(slot);
            if (j != null)
            {
                // Charger la progression des quêtes
                _questManager.ChargerProgression(j);
                BoucleJeu(j);
            }
        }

        private void BoucleJeu(Joueur j)
        {
            // Réinitialiser les couleurs au démarrage
            Console.ResetColor();
            
            // Appliquer les couleurs de la zone au démarrage
            j.AppliquerCouleursZone();
            
            while (j.Vie > 0)
            {
                Console.Clear();
                AfficherEntete($"MENU - Niveau {j.Niveau} - Zone {j.Zone}", j.GetNomZone());
                AfficherStats(j);
                AfficherSeparateur();
                AfficherIndicateurQuetes(j);
                AfficherSeparateur();
                Console.WriteLine();
                Console.WriteLine("  1. Explorer (E)");
                Console.WriteLine("  2. Inventaire (I)");
                Console.WriteLine("  3. Boutique (B)");
                Console.WriteLine("  4. Carte des zones (C)");
                Console.WriteLine("  5. Quetes (Q)");
                
                if (j.PeutChangerZone)
                {
                    Console.WriteLine("  6. Changer de zone (disponible!)");
                    Console.WriteLine("  7. Sauvegarder (S)");
                    Console.WriteLine("  8. Sauvegarde rapide");
                    Console.WriteLine("  9. Quitter");
                    Console.WriteLine();
                    AfficherLigneFin();
                    Console.WriteLine(">>> Raccourcis: E=Explorer, I=Inventaire, B=Boutique, C=Carte, Q=Quetes, S=Sauvegarder");

                    string input = Console.ReadLine()?.ToUpper() ?? "";
                    int c = 0;
                    
                    // Gérer les raccourcis
                    if (input == "E") c = 1;
                    else if (input == "I") c = 2;
                    else if (input == "B") c = 3;
                    else if (input == "C") c = 4;
                    else if (input == "Q") c = 5;
                    else if (input == "S") c = 7;
                    else if (!int.TryParse(input, out c) || c < 1 || c > 9)
                    {
                        Console.WriteLine(">>> Choix invalide, recommence...");
                        System.Threading.Thread.Sleep(800);
                        continue;
                    }
                    
                    if (c == 1) _combatManager.Combat(j, _monstreFactory.Generer(j));
                    else if (c == 2) AfficherInventaire(j);
                    else if (c == 3) Boutique(j);
                    else if (c == 4) MenuCarteZones(j);
                    else if (c == 5) MenuQuetes(j);
                    else if (c == 6) MenuChangerZone(j);
                    else if (c == 7) SauvegarderPartie(j);
                    else if (c == 8)
                    {
                        _questManager.SauvegarderProgression(j);
                        _saveManager.SauvegardeRapide(j);
                    }
                    else
                    {
                        // Proposer de sauvegarder avant de quitter
                        Console.Clear();
                        Console.WriteLine("=== QUITTER ===\n");
                        Console.WriteLine("Veux-tu sauvegarder avant de quitter ?");
                        Console.WriteLine("1. Oui, sauvegarder");
                        Console.WriteLine("2. Non, quitter sans sauvegarder");
                        
                        int choixSauvegarde = LireChoix(1, 2);
                        if (choixSauvegarde == 1)
                        {
                            _questManager.SauvegarderProgression(j);
                            _saveManager.SauvegardeRapide(j);
                        }
                        
                        Console.ResetColor();
                        return;
                    }
                }
                else
                {
                    Console.WriteLine("  6. Sauvegarder (S)");
                    Console.WriteLine("  7. Sauvegarde rapide");
                    Console.WriteLine("  8. Quitter");
                    Console.WriteLine();
                    AfficherLigneFin();
                    Console.WriteLine(">>> Raccourcis: E=Explorer, I=Inventaire, B=Boutique, C=Carte, Q=Quetes, S=Sauvegarder");

                    string input = Console.ReadLine()?.ToUpper() ?? "";
                    int c = 0;
                    
                    // Gérer les raccourcis
                    if (input == "E") c = 1;
                    else if (input == "I") c = 2;
                    else if (input == "B") c = 3;
                    else if (input == "C") c = 4;
                    else if (input == "Q") c = 5;
                    else if (input == "S") c = 6;
                    else if (!int.TryParse(input, out c) || c < 1 || c > 8)
                    {
                        Console.WriteLine(">>> Choix invalide, recommence...");
                        System.Threading.Thread.Sleep(800);
                        continue;
                    }
                    
                    if (c == 1) _combatManager.Combat(j, _monstreFactory.Generer(j));
                    else if (c == 2) AfficherInventaire(j);
                    else if (c == 3) Boutique(j);
                    else if (c == 4) MenuCarteZones(j);
                    else if (c == 5) MenuQuetes(j);
                    else if (c == 6) SauvegarderPartie(j);
                    else if (c == 7)
                    {
                        _questManager.SauvegarderProgression(j);
                        _saveManager.SauvegardeRapide(j);
                    }
                    else
                    {
                        // Proposer de sauvegarder avant de quitter
                        Console.Clear();
                        Console.WriteLine("=== QUITTER ===\n");
                        Console.WriteLine("Veux-tu sauvegarder avant de quitter ?");
                        Console.WriteLine("1. Oui, sauvegarder");
                        Console.WriteLine("2. Non, quitter sans sauvegarder");
                        
                        int choixSauvegarde = LireChoix(1, 2);
                        if (choixSauvegarde == 1)
                        {
                            _questManager.SauvegarderProgression(j);
                            _saveManager.SauvegardeRapide(j);
                        }
                        
                        Console.ResetColor();
                        return;
                    }
                }
            }
        }
        
        private bool BoucleJeuFarm(Joueur j)
        {
            // Appliquer les couleurs de la zone de farm
            j.AppliquerCouleursZone();
            
            while (j.Vie > 0)
            {
                Console.Clear();
                int zoneAffichage = j.ZoneFarm ?? j.Zone;
                AfficherEntete($"MODE FARM - Niveau {j.Niveau} - Zone {zoneAffichage}", j.GetNomZone());
                AfficherStats(j);
                AfficherSeparateur();
                AfficherIndicateurQuetes(j);
                AfficherSeparateur();
                Console.WriteLine();
                Console.WriteLine("  >>> MODE FARM : PV restaures a chaque combat, pas d'XP");
                Console.WriteLine();
                Console.WriteLine("  1. Combat (C)");
                Console.WriteLine("  2. Inventaire (I)");
                Console.WriteLine("  3. Boutique (B)");
                Console.WriteLine("  4. Quetes (Q)");
                Console.WriteLine("  5. Retour a la carte (R)");
                Console.WriteLine("  6. Sauvegarder (S)");
                Console.WriteLine("  7. Sauvegarde rapide");
                Console.WriteLine("  8. Menu principal (M)");
                Console.WriteLine("  9. Quitter");
                Console.WriteLine();
                AfficherLigneFin();
                Console.WriteLine(">>> Raccourcis: C=Combat, I=Inventaire, B=Boutique, Q=Quetes, R=Retour carte, M=Menu, S=Sauvegarder");

                string input = Console.ReadLine()?.ToUpper() ?? "";
                int c = 0;
                
                // Gérer les raccourcis
                if (input == "C") c = 1;
                else if (input == "I") c = 2;
                else if (input == "B") c = 3;
                else if (input == "Q") c = 4;
                else if (input == "R") c = 5;
                else if (input == "S") c = 6;
                else if (input == "M") c = 8;
                else if (!int.TryParse(input, out c) || c < 1 || c > 9)
                {
                    Console.WriteLine(">>> Choix invalide, recommence...");
                    System.Threading.Thread.Sleep(800);
                    continue;
                }
                
                if (c == 1) _combatManager.Combat(j, _monstreFactory.Generer(j));
                else if (c == 2) AfficherInventaire(j);
                else if (c == 3) Boutique(j);
                else if (c == 4) MenuQuetes(j);
                else if (c == 5)
                {
                    // Retour à la carte
                    j.ZoneFarm = null;
                    Console.ResetColor();
                    j.AppliquerCouleursZone();
                    return false; // Retour à la carte, pas au menu principal
                }
                else if (c == 6) SauvegarderPartie(j);
                else if (c == 7)
                {
                    _questManager.SauvegarderProgression(j);
                    _saveManager.SauvegardeRapide(j);
                }
                else if (c == 8)
                {
                    // Retour direct au menu principal
                    j.ZoneFarm = null;
                    Console.ResetColor();
                    j.AppliquerCouleursZone();
                    return true; // Retour au menu principal
                }
                else
                {
                    // Proposer de sauvegarder avant de quitter
                    Console.Clear();
                    Console.WriteLine("=== QUITTER ===\n");
                    Console.WriteLine("Veux-tu sauvegarder avant de quitter ?");
                    Console.WriteLine("1. Oui, sauvegarder");
                    Console.WriteLine("2. Non, quitter sans sauvegarder");
                    
                    int choixSauvegarde = LireChoix(1, 2);
                    if (choixSauvegarde == 1)
                    {
                        _questManager.SauvegarderProgression(j);
                        _saveManager.SauvegardeRapide(j);
                    }
                    
                    j.ZoneFarm = null;
                    Console.ResetColor();
                    return true; // Retour au menu principal
                }
            }
            
            // Si le joueur meurt, retour au menu principal
            return true;
        }

        private void SauvegarderPartie(Joueur j)
        {
            Console.Clear();
            AfficherEntete("SAUVEGARDER");
            _saveManager.AfficherSlots();

            Console.WriteLine("Choisis un slot (1 à 5) :");
            int slot = LireChoix(1, 5) - 1;

            Console.WriteLine("Nom de la sauvegarde :");
            string nom = Console.ReadLine();

            // Sauvegarder la progression des quêtes avant de sauvegarder
            _questManager.SauvegarderProgression(j);
            _saveManager.Sauvegarder(j, slot, nom);
        }

        private void Boutique(Joueur j)
        {
            int stockSoin = 8, stockRage = 5;
            
            // Déterminer la zone actuelle (farm ou normale)
            int zoneActuelle = j.ZoneFarm ?? j.Zone;
            
            // Vérifier si le stock doit être réinitialisé (1 heure écoulée)
            if (!j.DerniereReinitialisationBoutique.ContainsKey(zoneActuelle) ||
                (DateTime.Now - j.DerniereReinitialisationBoutique[zoneActuelle]).TotalHours >= 1 ||
                !j.StockBoutiqueParZone.ContainsKey(zoneActuelle) ||
                j.StockBoutiqueParZone[zoneActuelle].Count == 0)
            {
                // Régénérer le stock pour cette zone
                GenererStockBoutiqueZone(j, zoneActuelle);
                j.DerniereReinitialisationBoutique[zoneActuelle] = DateTime.Now;
            }
            
            // Récupérer le stock et les prix de la zone actuelle
            var stockEquipements = j.StockBoutiqueParZone[zoneActuelle];
            var prixEquipements = j.PrixBoutiqueParZone[zoneActuelle];
            
            // Calculer le temps restant avant réinitialisation
            TimeSpan tempsRestant = TimeSpan.FromHours(1) - (DateTime.Now - j.DerniereReinitialisationBoutique[zoneActuelle]);
            
            while (true)
            {
                Console.Clear();
                AfficherEntete($"BOUTIQUE - Zone {zoneActuelle}", j.GetNomZoneParNumero(zoneActuelle));
                Console.WriteLine($"  Or: {j.Gold}");
                Console.WriteLine($"  Renouvellement dans: {tempsRestant.Hours}h {tempsRestant.Minutes}m");
                AfficherSeparateur();
                Console.WriteLine();
                Console.WriteLine("  --- POTIONS ---");
                Console.WriteLine($"  1. Potion soin (15 or) - Stock: {stockSoin}");
                Console.WriteLine($"  2. Potion rage (30 or) - Stock: {stockRage}");
                Console.WriteLine();
                Console.WriteLine("  --- EQUIPEMENTS ---");
                Console.WriteLine();
                
                if (stockEquipements.Count == 0)
                {
                    Console.WriteLine("  >>> Tous les equipements ont ete achetes!");
                    Console.WriteLine("  >>> Revenez apres le renouvellement");
                }
                else
                {
                    for (int i = 0; i < stockEquipements.Count; i++)
                    {
                        var eq = stockEquipements[i];
                        int prix = prixEquipements[i];
                        Console.Write($"  {i + 3}. [{eq.GetCouleurRarete()}] {eq.Nom} (Niv. {eq.NiveauRequis}) - {prix}g");
                        
                        if (eq.BonusDegats > 0) Console.Write($" | +{eq.BonusDegats}ATK");
                        if (eq.BonusPV > 0) Console.Write($" | +{eq.BonusPV}PV");
                        if (eq.BonusDefense > 0) Console.Write($" | +{eq.BonusDefense}DEF");
                        
                        if (eq.ChanceCritique > 0)
                            Console.Write($" | Crit {eq.ChanceCritique}%");
                        if (eq.ChanceReduction > 0)
                            Console.Write($" | Reduction {eq.ChanceReduction}%");
                        if (eq.EffetSpecial != EffetAccessoire.Aucun)
                            Console.Write($" | {eq.EffetSpecial}");
                        
                        Console.WriteLine();
                    }
                }
                
                Console.WriteLine();
                Console.WriteLine($"  {stockEquipements.Count + 3}. Quitter");
                Console.WriteLine();
                AfficherLigneFin();

                int maxChoix = stockEquipements.Count + 3;
                int c = LireChoix(1, maxChoix);
                
                if (c == 1 && stockSoin > 0 && j.Gold >= 15 && j.PotionsSoin < j.MaxPotionsSoin)
                {
                    j.Gold -= 15;
                    j.PotionsSoin++;
                    stockSoin--;
                    Console.WriteLine(">>> Achat potion soin");
                    
                    // Progression quête "Acheter X potions de soin"
                    _questManager.VerifierProgression(j, TypeObjectifQuete.AcheterPotion, "soin");
                }
                else if (c == 2 && stockRage > 0 && j.Gold >= 30 && j.PotionsRage < j.MaxPotionsRage)
                {
                    j.Gold -= 30;
                    j.PotionsRage++;
                    stockRage--;
                    Console.WriteLine(">>> Achat potion rage");
                    
                    // Progression quête "Acheter X potions de rage"
                    _questManager.VerifierProgression(j, TypeObjectifQuete.AcheterPotion, "rage");
                }
                else if (c >= 3 && c < maxChoix)
                {
                    // Achat d'équipement
                    int indexEq = c - 3;
                    if (indexEq < stockEquipements.Count)
                    {
                        var eq = stockEquipements[indexEq];
                        int prix = prixEquipements[indexEq];
                        
                        if (j.Gold >= prix)
                        {
                            Console.Clear();
                            AfficherEntete("ACHAT D'EQUIPEMENT");
                            Console.WriteLine();
                            Console.WriteLine(eq.AfficherStats());
                            Console.WriteLine();
                            Console.WriteLine($"  Prix: {prix} or");
                            Console.WriteLine($"  Or actuel: {j.Gold}");
                            Console.WriteLine($"  Or apres achat: {j.Gold - prix}");
                            Console.WriteLine();
                            AfficherSeparateur();
                            Console.WriteLine();
                            Console.WriteLine("  1. Confirmer l'achat");
                            Console.WriteLine("  2. Annuler");
                            Console.WriteLine();
                            AfficherLigneFin();
                            
                            int confirm = LireChoix(1, 2);
                            if (confirm == 1)
                            {
                                j.Gold -= prix;
                                j.Inventaire.Add(eq);
                                stockEquipements.RemoveAt(indexEq);
                                prixEquipements.RemoveAt(indexEq);
                                Console.WriteLine($"\n>>> {eq.Nom} achete!");
                                Console.WriteLine(">>> L'equipement a ete ajoute a ton inventaire");
                            }
                            else
                            {
                                Console.WriteLine("\n>>> Achat annule");
                            }
                        }
                        else
                        {
                            Console.WriteLine($">>> Pas assez d'or! (Il te manque {prix - j.Gold} or)");
                        }
                    }
                }
                else if (c == maxChoix)
                {
                    return;
                }
                else
                {
                    Console.WriteLine(">>> Achat impossible");
                }

                Console.ReadKey();
                
                // Recalculer le temps restant
                tempsRestant = TimeSpan.FromHours(1) - (DateTime.Now - j.DerniereReinitialisationBoutique[zoneActuelle]);
            }
        }
        
        private void GenererStockBoutiqueZone(Joueur j, int zone)
        {
            var stock = new List<Equipement>();
            var prix = new List<int>();
            
            // Générer 4 équipements pour cette zone
            for (int i = 0; i < 4; i++)
            {
                Equipement eq = _equipementFactory.GenererEquipementBoutique(zone, j.ClasseId);
                int prixEq = _equipementFactory.CalculerPrixBoutique(eq, zone);
                
                stock.Add(eq);
                prix.Add(prixEq);
            }
            
            j.StockBoutiqueParZone[zone] = stock;
            j.PrixBoutiqueParZone[zone] = prix;
        }
        
        private void AfficherInventaire(Joueur j)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== INVENTAIRE =====\n");
                Console.WriteLine($"Classe : {j.Classe}");
                Console.WriteLine($"Niveau : {j.Niveau}");
                Console.WriteLine($"PV : {j.Vie}/{j.VieMax}");
                Console.WriteLine($"Degats : {j.Degats}");
                Console.WriteLine($"Defense : {j.Defense}");
                Console.WriteLine($"XP : {j.XP}/100");
                Console.WriteLine($"Or : {j.Gold}");
                Console.WriteLine();
                Console.WriteLine($"Potions de soin : {j.PotionsSoin}/{j.MaxPotionsSoin}");
                Console.WriteLine($"Potions de rage : {j.PotionsRage}/{j.MaxPotionsRage}");
                
                Console.WriteLine();
                Console.WriteLine("EQUIPEMENT ACTUEL:");
                Console.WriteLine();
                
                // Arme
                if (j.ArmeEquipee != null)
                {
                    string classeArme = j.ArmeEquipee.GetClasseCorrespondante();
                    string bonusArme = j.ArmeEquipee.GetBonusClasseTexte();
                    Console.Write($"Arme      : [{j.ArmeEquipee.GetCouleurRarete()}] {j.ArmeEquipee.Nom}");
                    if (!string.IsNullOrEmpty(classeArme))
                    {
                        Console.Write($" (Classe: {classeArme}");
                        if (!string.IsNullOrEmpty(bonusArme))
                            Console.Write($" {bonusArme}");
                        Console.Write(")");
                    }
                    Console.WriteLine();
                }
                else
                {
                    Console.WriteLine("Arme      : Aucune");
                }
                
                // Armure
                if (j.ArmureEquipee != null)
                {
                    string classeArmure = j.ArmureEquipee.GetClasseCorrespondante();
                    string bonusArmure = j.ArmureEquipee.GetBonusClasseTexte();
                    Console.Write($"Armure    : [{j.ArmureEquipee.GetCouleurRarete()}] {j.ArmureEquipee.Nom}");
                    if (!string.IsNullOrEmpty(classeArmure))
                    {
                        Console.Write($" (Classe: {classeArmure}");
                        if (!string.IsNullOrEmpty(bonusArmure))
                            Console.Write($" {bonusArmure}");
                        Console.Write(")");
                    }
                    Console.WriteLine();
                }
                else
                {
                    Console.WriteLine("Armure    : Aucune");
                }
                
                // Accessoire
                if (j.AccessoireEquipe != null)
                {
                    string classeAccessoire = j.AccessoireEquipe.GetClasseCorrespondante();
                    string bonusAccessoire = j.AccessoireEquipe.GetBonusClasseTexte();
                    Console.Write($"Accessoire: [{j.AccessoireEquipe.GetCouleurRarete()}] {j.AccessoireEquipe.Nom}");
                    if (!string.IsNullOrEmpty(classeAccessoire))
                    {
                        Console.Write($" (Classe: {classeAccessoire}");
                        if (!string.IsNullOrEmpty(bonusAccessoire))
                            Console.Write($" {bonusAccessoire}");
                        Console.Write(")");
                    }
                    Console.WriteLine();
                }
                else
                {
                    Console.WriteLine("Accessoire: Aucun");
                }
                
                Console.WriteLine();
<<<<<<< Updated upstream
                Console.WriteLine($"  1. Voir la classe");
                Console.WriteLine($"  2. Gerer l'equipement ({j.Inventaire.Count} objets)");
                Console.WriteLine($"  3. Quitter");
                Console.WriteLine();
                AfficherLigneFin();
=======
                Console.WriteLine($"1. Voir la classe");
                Console.WriteLine($"2. Gerer l'equipement ({j.Inventaire.Count} objets)");
                Console.WriteLine($"3. Statistiques");
                Console.WriteLine($"4. Quitter");
>>>>>>> Stashed changes

                int c = LireChoix(1, 3);
                if (c == 1)
                {
                    AfficherDescriptionClasse(j);
                    Console.WriteLine("\nAppuie sur une touche pour revenir...");
                    Console.ReadKey(true);
                }
                else if (c == 2)
                {
                    GererEquipement(j);
                }
                else
                {
                    break;
                }
            }
        }

        private int LireChoix(int min, int max)
        {
            int c;
            while (!int.TryParse(Console.ReadLine(), out c) || c < min || c > max)
                Console.WriteLine(">>> Choix invalide, recommence...");
            return c;
        }
        
        private int LireChoixAvecRaccourcis(int min, int max, bool menuPrincipal = false, bool sousMenu = false)
        {
            while (true)
            {
                string input = Console.ReadLine()?.ToUpper() ?? "";
                
                // Raccourcis globaux
                if (input == "Q" && !menuPrincipal)
                {
                    Console.WriteLine(">>> Retour au menu principal...");
                    System.Threading.Thread.Sleep(500);
                    return -1; // Code spécial pour retour menu principal
                }
                
                if (input == "R" && sousMenu)
                {
                    return max; // Retour = dernière option
                }
                
                // Essayer de parser comme nombre
                if (int.TryParse(input, out int c) && c >= min && c <= max)
                {
                    return c;
                }
                
                Console.WriteLine(">>> Choix invalide, recommence... (Q=Menu principal, R=Retour)");
            }
        }

        private void MenuChangerZone(Joueur j)
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║        CHANGEMENT DE ZONE                      ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");
            
            Console.WriteLine($"Zone actuelle: Zone {j.Zone} - {j.GetNomZone()}");
            
            if (j.Zone <= 10)
            {
                Console.WriteLine($"Niveaux: {(j.Zone - 1) * 10 + 1}-{j.Zone * 10}\n");
            }
            else
            {
                Console.WriteLine($"Niveau: {j.Niveau}\n");
            }
            
            Console.WriteLine($"Niveau actuel: {j.Niveau}");
            Console.WriteLine($"XP: {j.XP}/100");
            
            if (j.XP >= 100)
            {
                Console.WriteLine($">>> Tu as assez d'XP pour passer niveau {j.Niveau + 1}!");
            }
            
            Console.WriteLine();
            
            // Afficher la zone suivante
            if (j.Zone < 10)
            {
                Console.WriteLine($"Zone suivante: Zone {j.Zone + 1} - {GetNomZoneParNumero(j.Zone + 1)}");
                Console.WriteLine($"Niveaux: {j.Zone * 10 + 1}-{(j.Zone + 1) * 10}\n");
            }
            else if (j.Zone == 10 && j.Niveau >= 99)
            {
                Console.WriteLine("Zone suivante: Zone 11 - Antre du Dragon");
                Console.WriteLine("Niveau: 100+\n");
                Console.WriteLine(">>> ATTENTION: BOSS FINAL - DRAGON <<<\n");
            }
            else if (j.Zone == 11 && j.Niveau >= 999)
            {
                Console.WriteLine("Zone suivante: Zone 12 - Domaine Divin");
                Console.WriteLine("Niveau: 1000+\n");
                Console.WriteLine(">>> ATTENTION: BOSS SECRET - DIEU <<<\n");
            }
            
            Console.WriteLine(">>> ATTENTION:");
            Console.WriteLine("• Si tu avances: Tu monteras de niveau et les ennemis seront plus forts!");
            Console.WriteLine("• Si tu restes: Tu continues à farmer avec PV restaurés à chaque combat\n");
            
            bool peutAvancer = false;
            
            if (j.Zone < 10)
            {
                peutAvancer = true;
            }
            else if (j.Zone == 10 && j.Niveau >= 99)
            {
                peutAvancer = true;
            }
            else if (j.Zone == 11 && j.Niveau >= 999)
            {
                peutAvancer = true;
            }
            
            if (peutAvancer)
            {
                Console.WriteLine("1. Avancer vers la zone suivante (monter de niveau)");
                Console.WriteLine("2. Rester dans cette zone (mode farm)");
                Console.WriteLine("3. Annuler");
                
                int choix = LireChoix(1, 3);
                
                if (choix == 1)
                {
                    // Faire monter de niveau avec l'XP accumulée
                    while (j.XP >= 100)
                    {
                        j.XP -= 100;
                        j.Niveau++;
                        j.VieMaxBase += 12;
                        j.DegatsBase += 3;
                        j.Recalculer();
                        j.Vie = j.VieMax;
                        
                        if (j.Niveau % 10 == 0)
                        {
                            if (j.ClasseId == 5)
                                j.Gold += 200;
                            else
                                j.Gold += 100;
                        }
                    }
                    
                    j.Zone++;
                    j.PeutChangerZone = false;
                    AnimationChangementZone(j);
                }
                else if (choix == 2)
                {
                    Console.WriteLine($"\n>>> Tu restes en Zone {j.Zone} pour farmer");
                    Console.WriteLine(">>> Tes PV seront restaurés à chaque combat");
                    Console.WriteLine(">>> Tu peux changer de zone à tout moment depuis le menu");
                    System.Threading.Thread.Sleep(2000);
                }
            }
            else
            {
                if (j.Zone == 10)
                {
                    Console.WriteLine($">>> Tu dois atteindre le niveau 99 pour affronter le Dragon!");
                    Console.WriteLine($">>> Continue à farmer pour gagner de l'XP");
                }
                else if (j.Zone == 11)
                {
                    Console.WriteLine($">>> Tu dois atteindre le niveau 999 pour affronter le Dieu!");
                    Console.WriteLine($">>> Continue à farmer pour gagner de l'XP");
                }
                else
                {
                    Console.WriteLine(">>> Tu as atteint la fin du jeu!");
                }
                
                Console.WriteLine("\n1. Rester dans cette zone (mode farm)");
                Console.WriteLine("2. Annuler");
                
                int choix = LireChoix(1, 2);
                
                if (choix == 1)
                {
                    Console.WriteLine($"\n>>> Tu restes en Zone {j.Zone} pour farmer");
                    Console.WriteLine(">>> Tes PV seront restaurés à chaque combat");
                    System.Threading.Thread.Sleep(2000);
                }
            }
        }
        
        private void MenuCarteZones(Joueur j)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("╔════════════════════════════════════════════════════╗");
                Console.WriteLine("║              CARTE DES ZONES                       ║");
                Console.WriteLine("╚════════════════════════════════════════════════════╝\n");
                
                Console.WriteLine($"Niveau actuel: {j.Niveau} | Zone de progression: {j.Zone}\n");
                Console.WriteLine("Zones disponibles:\n");
                
                for (int i = 1; i <= j.Zone; i++)
                {
                    string nomZone = j.GetNomZoneParNumero(i);
                    int niveauMin = (i - 1) * 10 + 1;
                    int niveauMax = i * 10;
                    
                    // Vérifier si le joueur a atteint le niveau maximum de la zone (dernier niveau)
                    int niveauRequis = i * 10 - 1; // Zone 1 = niveau 9, Zone 2 = niveau 19, etc.
                    bool peutAcceder = j.Niveau >= niveauRequis;
                    
                    string statut;
                    if (i == j.Zone)
                        statut = "[ZONE ACTUELLE]";
                    else if (peutAcceder)
                        statut = "[Disponible]";
                    else
                        statut = $"[Verrouillée - Niveau {niveauRequis} requis]";
                    
                    Console.WriteLine($"{i}. Zone {i}: {nomZone} (Niv. {niveauMin}-{niveauMax}) {statut}");
                }
                
                Console.WriteLine($"\n{j.Zone + 1}. Retour au menu principal");
                Console.WriteLine("\n>>> Choisis une zone pour y farmer (PV restaurés, pas d'XP)");
                Console.WriteLine(">>> Les monstres de la zone apparaissent avec ta force actuelle");
                Console.WriteLine(">>> Tu dois avoir atteint le niveau requis pour accéder à la zone");
                
                int choix = LireChoix(1, j.Zone + 1);
                
                if (choix == j.Zone + 1)
                {
                    // Retour au menu principal - réinitialiser les couleurs
                    j.ZoneFarm = null;
                    Console.ResetColor();
                    j.AppliquerCouleursZone();
                    return;
                }
                
                // Vérifier si le joueur peut accéder à cette zone
                int niveauRequisZone = choix * 10 - 1; // Zone 1 = niveau 9, Zone 2 = niveau 19, etc.
                if (j.Niveau < niveauRequisZone)
                {
                    Console.Clear();
                    Console.WriteLine("╔════════════════════════════════════════╗");
                    Console.WriteLine("║          ZONE VERROUILLÉE              ║");
                    Console.WriteLine("╚════════════════════════════════════════╝\n");
                    Console.WriteLine($"Zone {choix}: {j.GetNomZoneParNumero(choix)}");
                    Console.WriteLine($"Niveau requis: {niveauRequisZone}");
                    Console.WriteLine($"Ton niveau actuel: {j.Niveau}");
                    Console.WriteLine($"\n>>> Tu dois atteindre le niveau {niveauRequisZone} pour accéder à cette zone!");
                    Console.WriteLine("\nAppuie pour continuer...");
                    Console.ReadKey(true);
                    continue;
                }
                
                // Sélection d'une zone pour farm
                j.ZoneFarm = choix;
                AnimationEntreeZoneFarm(j);
                bool retourMenuPrincipal = BoucleJeuFarm(j);
                
                // Si on revient ici, vérifier si c'est pour retour menu principal
                j.ZoneFarm = null;
                Console.ResetColor();
                j.AppliquerCouleursZone();
                
                // Si le joueur a demandé retour menu principal, sortir de la carte
                if (retourMenuPrincipal)
                    return;
            }
        }
        
        private void AnimationEntreeZoneFarm(Joueur j)
        {
            Console.Clear();
            
            // Animation de transition
            Console.WriteLine("\n\n\n");
            Console.WriteLine("          Téléportation vers la zone...");
            System.Threading.Thread.Sleep(800);
            
            Console.WriteLine("          ▓▓▓▓▓▓▓▓▓▓");
            System.Threading.Thread.Sleep(400);
            
            // Appliquer les couleurs de la zone de farm
            j.AppliquerCouleursZone();
            Console.Clear();
            
            int zoneAffichage = j.ZoneFarm ?? j.Zone;
            
            // Animation d'entrée dans la zone
            Console.WriteLine("\n\n");
            Console.WriteLine("╔════════════════════════════════════════════════════╗");
            Console.WriteLine($"║                                                    ║");
            Console.WriteLine($"║          ZONE {zoneAffichage}: {j.GetNomZone().ToUpper().PadRight(30)}║");
            Console.WriteLine($"║                  MODE FARM                         ║");
            Console.WriteLine($"║                                                    ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");
            
            System.Threading.Thread.Sleep(1000);
            
            // Afficher les infos
            Console.WriteLine("\n");
            Console.WriteLine($">>> Niveau du joueur: {j.Niveau}");
            Console.WriteLine($">>> PV: {j.Vie}/{j.VieMax}");
            Console.WriteLine($">>> Dégâts: {j.Degats}");
            Console.WriteLine($">>> Or: {j.Gold}");
            
            System.Threading.Thread.Sleep(800);
            
            // Description de la zone
            Console.WriteLine("\n");
            AfficherDescriptionZone(zoneAffichage);
            
            Console.WriteLine("\n");
            Console.WriteLine(">>> MODE FARM ACTIVÉ:");
            Console.WriteLine("  • PV restaurés à 100% avant chaque combat");
            Console.WriteLine("  • Aucune XP gagnée");
            Console.WriteLine("  • Drops d'équipement et potions normaux");
            Console.WriteLine("  • Monstres selon ton niveau actuel");
            
            Console.WriteLine("\n\n>>> Appuie pour commencer à farmer...");
            Console.ReadKey(true);
        }

        private string GetNomZoneParNumero(int zone)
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

        private void AnimationChangementZone(Joueur j)
        {
            Console.Clear();
            
            // Animation de transition
            Console.WriteLine("\n\n\n");
            Console.WriteLine("          Changement de zone...");
            System.Threading.Thread.Sleep(800);
            
            Console.WriteLine("          ▓▓▓▓▓▓▓▓▓▓");
            System.Threading.Thread.Sleep(400);
            
            // Appliquer les nouvelles couleurs
            j.AppliquerCouleursZone();
            Console.Clear();
            
            // Animation d'entrée dans la nouvelle zone
            Console.WriteLine("\n\n");
            Console.WriteLine("╔════════════════════════════════════════════════════╗");
            Console.WriteLine($"║                                                    ║");
            Console.WriteLine($"║          ZONE {j.Zone}: {j.GetNomZone().ToUpper().PadRight(30)}║");
            Console.WriteLine($"║                                                    ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");
            
            System.Threading.Thread.Sleep(1000);
            
            // Afficher le niveau atteint
            Console.WriteLine("\n");
            Console.WriteLine($">>> Niveau {j.Niveau} atteint !");
            Console.WriteLine($">>> PV: {j.Vie}/{j.VieMax}");
            Console.WriteLine($">>> Dégâts: {j.Degats}");
            
            System.Threading.Thread.Sleep(1000);
            
            // Description de la zone
            Console.WriteLine("\n");
            AfficherDescriptionZone(j.Zone);
            
            Console.WriteLine("\n\n>>> Appuie pour continuer ton aventure...");
            Console.ReadKey(true);
        }

        private void AfficherDescriptionZone(int zone)
        {
            switch (zone)
            {
                case 1:
                    Console.WriteLine("  Les terres verdoyantes où tout aventurier commence.");
                    Console.WriteLine("  Des créatures faibles peuplent ces lieux paisibles.");
                    break;
                case 2:
                    Console.WriteLine("  Une forêt dense et sombre où rôdent les morts-vivants.");
                    Console.WriteLine("  L'obscurité cache de nombreux dangers...");
                    break;
                case 3:
                    Console.WriteLine("  Des montagnes escarpées habitées par des créatures robustes.");
                    Console.WriteLine("  Le froid et la pierre sont tes seuls compagnons.");
                    break;
                case 4:
                    Console.WriteLine("  Un désert aride où le soleil brûle et le poison coule.");
                    Console.WriteLine("  Les créatures exotiques y règnent en maîtres.");
                    break;
                case 5:
                    Console.WriteLine("  Une crypte ancienne où les morts refusent de reposer.");
                    Console.WriteLine("  La magie noire imprègne chaque pierre...");
                    break;
                case 6:
                    Console.WriteLine("  Un volcan actif où la lave coule à flots.");
                    Console.WriteLine("  Les démons et créatures infernales y prospèrent.");
                    break;
                case 7:
                    Console.WriteLine("  Une toundra glacée balayée par des vents éternels.");
                    Console.WriteLine("  Seuls les plus forts survivent au froid mordant.");
                    break;
                case 8:
                    Console.WriteLine("  Des ruines millénaires chargées de magie ancienne.");
                    Console.WriteLine("  Les secrets oubliés attendent d'être découverts...");
                    break;
                case 9:
                    Console.WriteLine("  Les profondeurs abyssales où la lumière n'existe plus.");
                    Console.WriteLine("  Des horreurs indicibles rampent dans les ténèbres.");
                    break;
                case 10:
                    Console.WriteLine("  Le royaume des ténèbres, domaine du mal absolu.");
                    Console.WriteLine("  Seuls les héros légendaires osent s'y aventurer...");
                    break;
            }
        }

        private void TutorielInteractif()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║         TUTORIEL INTERACTIF            ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");
            
            Console.WriteLine("Bienvenue dans ce RPG console!");
            Console.WriteLine("Je vais t'apprendre toutes les bases du jeu.\n");
            Console.WriteLine("Pour ce tutoriel, tu vas jouer un APPRENTI.");
            Console.WriteLine("(Tu pourras choisir ta vraie classe après)\n");
            Console.WriteLine("Appuie sur une touche pour continuer...");
            Console.ReadKey(true);
            
            // Créer un Apprenti pour le tutoriel
            Joueur j = new Apprenti();
            j.Difficulte = 1;
            j.Gold = 50;
            j.PotionsSoin = 2;
            
            // === ÉTAPE 1: Présentation du personnage ===
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║       ÉTAPE 1: TON PERSONNAGE          ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");
            Console.WriteLine($"Classe : {j.Classe}");
            Console.WriteLine($"PV : {j.Vie}/{j.VieMax}");
            Console.WriteLine($"Dégâts : {j.Degats}");
            Console.WriteLine($"Or : {j.Gold}");
            Console.WriteLine($"Potions de soin : {j.PotionsSoin}\n");
            Console.WriteLine("• PV: Tes points de vie. Si tu arrives à 0, c'est Game Over!");
            Console.WriteLine("• Dégâts: Les dégâts que tu infliges aux ennemis");
            Console.WriteLine("• Or: Sert à acheter des équipements et potions");
            Console.WriteLine("• Potions: Restaurent tes PV en combat\n");
            Console.WriteLine("Appuie pour continuer...");
            Console.ReadKey(true);
            
            // === ÉTAPE 2: Premier combat (1 Slime) ===
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║     ÉTAPE 2: TON PREMIER COMBAT        ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");
            Console.WriteLine("Tu vas affronter un Slime pour apprendre les bases du combat.");
            Console.WriteLine("Suis bien les instructions!\n");
            Console.WriteLine("Appuie pour commencer le combat...");
            Console.ReadKey(true);
            
            // Créer un slime tutoriel
            var slime1 = new Slime(1, 1);
            slime1.Vie = slime1.VieMax = 50;
            slime1.Degats = 5;
            slime1.XPDonnee = 30;
            
            List<Monstre> monstres1 = new List<Monstre> { slime1 };
            
            // Combat 1 avec instructions strictes
            PremierCombatTutoriel(j, monstres1);
            
            // === ÉTAPE 3: Équipement trouvé ===
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║        VICTOIRE! BUTIN TROUVÉ          ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");
            Console.WriteLine(">>> Tu as vaincu le Slime!");
            Console.WriteLine($">>> +{slime1.XPDonnee} XP\n");
            
            // Créer une arme commune pour le tutoriel
            var arme = new Equipement
            {
                Nom = "Épée d'Entraînement",
                Type = TypeEquipement.Arme,
                Rarete = Rarete.Commun,
                BonusDegats = 50,
                BonusPV = 0,
                BonusDefense = 0,
                NiveauRequis = 1
            };
            
            j.Inventaire.Add(arme);
            Console.WriteLine($">>> [{arme.GetCouleurRarete()}] {arme.Nom} trouvée!");
            Console.WriteLine($">>> Bonus: +{arme.BonusDegats} Dégâts\n");
            Console.WriteLine("Les ennemis peuvent laisser tomber des équipements!");
            Console.WriteLine("Il existe 3 types: Armes, Armures, Accessoires\n");
            Console.WriteLine("Appuie pour continuer...");
            Console.ReadKey(true);
            
            // === ÉTAPE 4: Équiper l'arme ===
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║      ÉTAPE 3: ÉQUIPER TON ARME         ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");
            Console.WriteLine("Tu dois maintenant équiper l'arme que tu as trouvée.");
            Console.WriteLine("Cela augmentera tes dégâts!\n");
            Console.WriteLine("Appuie pour ouvrir l'inventaire...");
            Console.ReadKey(true);
            
            EquiperArmeTutoriel(j, arme);
            
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║         ARME ÉQUIPÉE!                  ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");
            Console.WriteLine($">>> {arme.Nom} équipée avec succès!\n");
            Console.WriteLine("Tes stats ont changé:");
            Console.WriteLine($"• Dégâts: {j.Degats} (avant: 25)\n");
            Console.WriteLine("Les équipements sont essentiels pour devenir plus fort!");
            Console.WriteLine("Plus tu progresses, plus tu trouveras d'équipements puissants.\n");
            Console.WriteLine("Appuie pour continuer...");
            Console.ReadKey(true);
            
            // === ÉTAPE 5: Deuxième combat (2 Slimes) ===
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║     ÉTAPE 4: COMBAT MULTIPLE           ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");
            Console.WriteLine("Cette fois, tu vas affronter 2 Slimes en même temps!");
            Console.WriteLine("Tu vas apprendre à:");
            Console.WriteLine("• Choisir ta cible");
            Console.WriteLine("• Utiliser une potion de soin\n");
            Console.WriteLine("Appuie pour commencer le combat...");
            Console.ReadKey(true);
            
            // Créer 2 slimes
            var slime2a = new Slime(1, 1);
            slime2a.Vie = slime2a.VieMax = 40;
            slime2a.Degats = 5;
            slime2a.XPDonnee = 25;
            
            var slime2b = new Slime(1, 1);
            slime2b.Vie = slime2b.VieMax = 40;
            slime2b.Degats = 5;
            slime2b.XPDonnee = 25;
            
            List<Monstre> monstres2 = new List<Monstre> { slime2a, slime2b };
            
            // Combat 2 avec choix de cible et potion
            DeuxiemeCombatTutoriel(j, monstres2);
            
            // === ÉTAPE 6: Explications finales ===
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║        VICTOIRE! BIEN JOUÉ!            ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");
            Console.WriteLine("Tu maîtrises maintenant les bases du combat!");
            Console.WriteLine("Passons aux explications finales...\n");
            Console.WriteLine("Appuie pour continuer...");
            Console.ReadKey(true);
            
            ExplicationRaretes();
            ExplicationBoutique();
            ExplicationQuetes();
            ExplicationZones();
            ExplicationClasses();
            ConseilsFinaux();
            
            // === FIN DU TUTORIEL ===
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║      TUTORIEL TERMINÉ!                 ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");
            Console.WriteLine("Tu es maintenant prêt à commencer ta vraie aventure!");
            Console.WriteLine("\n>>> NOTE: Le tutoriel était un mode d'entraînement.");
            Console.WriteLine(">>> Tu vas maintenant créer ton VRAI personnage!\n");
            Console.WriteLine("Appuie pour continuer...");
            Console.ReadKey(true);
            
            // === CRÉER LE VRAI PERSONNAGE ===
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║    CRÉATION DE TON PERSONNAGE          ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");
            Console.WriteLine("Choisis la difficulté:");
            Console.WriteLine("1. Facile  (+15 XP par combat)");
            Console.WriteLine("2. Moyen   (XP normale)");
            Console.WriteLine("3. Difficile (Monstres plus forts)\n");
            
            int diff = LireChoix(1, 3);
            
            Console.WriteLine("\nMaintenant, choisis ta classe:");
            Joueur vraiJoueur = ChoisirClasse();
            vraiJoueur.Difficulte = diff;
            vraiJoueur.Gold = 30;
            
            Console.WriteLine("\n>>> Ton aventure commence...");
            Thread.Sleep(1000);
            
            // Lancer le vrai jeu avec le nouveau personnage
            BoucleJeu(vraiJoueur);
        }

        private void PremierCombatTutoriel(Joueur j, List<Monstre> monstres)
        {
            Random rnd = new Random();
            int etape = 1; // 1=Analyser, 2=Attaquer, 3=Re-attaquer
            
            while (j.Vie > 0 && monstres.Count > 0)
            {
                Console.Clear();
                Console.WriteLine("===== COMBAT TUTORIEL =====\n");
                Console.WriteLine($"{j.Classe} - PV: {j.Vie}/{j.VieMax}\n");
                Console.WriteLine($"1. {monstres[0].Nom} - PV: {monstres[0].Vie}/{monstres[0].VieMax}\n");
                
                // Instructions selon l'étape
                if (etape == 1)
                {
                    Console.WriteLine(">>> INSTRUCTION: Choisis l'option 4 pour ANALYSER l'ennemi!");
                    Console.WriteLine(">>> C'est important de connaître les stats de tes adversaires.\n");
                }
                else if (etape == 2)
                {
                    Console.WriteLine(">>> INSTRUCTION: Maintenant, choisis l'option 1 pour ATTAQUER!\n");
                }
                else if (etape == 3)
                {
                    Console.WriteLine(">>> INSTRUCTION: Attaque encore une fois pour finir le combat!\n");
                }
                
                Console.WriteLine("1 Attaquer");
                Console.WriteLine("2 Potion");
                Console.WriteLine("3 Inventaire");
                Console.WriteLine("4 Analyser ennemi");
                
                int choix = LireChoix(1, 4);
                
                // Validation stricte selon l'étape
                if (etape == 1 && choix != 4)
                {
                    Console.WriteLine("\n>>> ERREUR: Pour le tutoriel, tu dois d'abord ANALYSER l'ennemi (option 4)!");
                    Console.WriteLine(">>> Réessaie...");
                    Thread.Sleep(1500);
                    continue;
                }
                else if ((etape == 2 || etape == 3) && choix != 1)
                {
                    Console.WriteLine("\n>>> ERREUR: Pour le tutoriel, tu dois ATTAQUER (option 1)!");
                    Console.WriteLine(">>> Réessaie...");
                    Thread.Sleep(1500);
                    continue;
                }
                
                // Exécuter l'action
                if (choix == 4) // Analyser
                {
                    Console.WriteLine($"\n=== ANALYSE: {monstres[0].Nom} ===");
                    Console.WriteLine($"PV : {monstres[0].Vie}/{monstres[0].VieMax}");
                    Console.WriteLine($"Dégâts : {monstres[0].Degats}");
                    Console.WriteLine($"XP donnée : {monstres[0].XPDonnee}");
                    Console.WriteLine("\n>>> Parfait! Tu sais maintenant ce qui t'attend.");
                    Console.WriteLine(">>> Analyser les ennemis est toujours une bonne idée!");
                    etape = 2;
                }
                else if (choix == 1) // Attaquer
                {
                    int degats = j.Attaquer(monstres[0], rnd);
                    Console.WriteLine($"\n>>> Tu infliges {degats} dégâts au Slime!");
                    
                    if (monstres[0].Vie <= 0)
                    {
                        Console.WriteLine("\n>>> Le Slime est vaincu!");
                        monstres.Clear();
                        break;
                    }
                    
                    // Le slime riposte
                    Console.WriteLine($"\n>>> Le Slime riposte et t'inflige {monstres[0].Degats} dégâts!");
                    j.SubirDegats(monstres[0].Degats);
                    
                    if (etape == 2)
                        etape = 3;
                }
                
                Console.WriteLine("\nAppuie pour continuer...");
                Console.ReadKey(true);
            }
        }
        
        private void EquiperArmeTutoriel(Joueur j, Equipement arme)
        {
            Console.Clear();
            Console.WriteLine("===== INVENTAIRE =====\n");
            Console.WriteLine("Voici ton inventaire:");
            Console.WriteLine($"\n1. [{arme.GetCouleurRarete()}] {arme.Nom}");
            Console.WriteLine($"   Type: {arme.Type}");
            Console.WriteLine($"   Bonus: +{arme.BonusDegats} Dégâts\n");
            Console.WriteLine(">>> INSTRUCTION: Tape 1 pour équiper cette arme!\n");
            
            int choix = LireChoix(1, 1);
            
            // Équiper l'arme
            j.ArmeEquipee = arme;
            j.Recalculer();
            
            Console.WriteLine($"\n>>> {arme.Nom} équipée!");
            Thread.Sleep(800);
        }
        
        private void DeuxiemeCombatTutoriel(Joueur j, List<Monstre> monstres)
        {
            Random rnd = new Random();
            int etape = 1; // 1=Choisir cible, 2=Utiliser potion, 3=Finir
            bool aUtilisePotion = false;
            
            while (j.Vie > 0 && monstres.Count > 0)
            {
                Console.Clear();
                Console.WriteLine("===== COMBAT TUTORIEL =====\n");
                Console.WriteLine($"{j.Classe} - PV: {j.Vie}/{j.VieMax}\n");
                
                for (int i = 0; i < monstres.Count; i++)
                    Console.WriteLine($"{i + 1}. {monstres[i].Nom} - PV: {monstres[i].Vie}/{monstres[i].VieMax}");
                
                Console.WriteLine();
                
                // Instructions selon l'étape
                if (etape == 1)
                {
                    Console.WriteLine(">>> INSTRUCTION: Attaque le Slime de ton choix (option 1)!");
                    Console.WriteLine(">>> Quand il y a plusieurs ennemis, tu peux choisir ta cible.\n");
                }
                else if (etape == 2 && !aUtilisePotion)
                {
                    Console.WriteLine(">>> INSTRUCTION: Utilise une POTION DE SOIN (option 2)!");
                    Console.WriteLine(">>> Les potions sont essentielles pour survivre.\n");
                }
                else
                {
                    Console.WriteLine(">>> INSTRUCTION: Continue d'attaquer pour finir le combat!\n");
                }
                
                Console.WriteLine("1 Attaquer");
                Console.WriteLine("2 Potion");
                Console.WriteLine("3 Inventaire");
                Console.WriteLine("4 Analyser ennemis");
                
                int choix = LireChoix(1, 4);
                
                // Validation stricte
                if (etape == 1 && choix != 1)
                {
                    Console.WriteLine("\n>>> ERREUR: Pour le tutoriel, tu dois ATTAQUER (option 1)!");
                    Console.WriteLine(">>> Réessaie...");
                    Thread.Sleep(1500);
                    continue;
                }
                else if (etape == 2 && !aUtilisePotion && choix != 2)
                {
                    Console.WriteLine("\n>>> ERREUR: Pour le tutoriel, tu dois utiliser une POTION (option 2)!");
                    Console.WriteLine(">>> Réessaie...");
                    Thread.Sleep(1500);
                    continue;
                }
                
                // Exécuter l'action
                if (choix == 1) // Attaquer
                {
                    Monstre cible;
                    if (monstres.Count == 1)
                    {
                        cible = monstres[0];
                    }
                    else
                    {
                        Console.WriteLine("\nChoisis ta cible:");
                        for (int i = 0; i < monstres.Count; i++)
                            Console.WriteLine($"{i + 1}. {monstres[i].Nom}");
                        
                        int c = LireChoix(1, monstres.Count) - 1;
                        cible = monstres[c];
                        
                        if (etape == 1)
                        {
                            Console.WriteLine("\n>>> Bien! Tu as choisi ta cible.");
                            etape = 2;
                        }
                    }
                    
                    int degats = j.Attaquer(cible, rnd);
                    Console.WriteLine($"\n>>> Tu infliges {degats} dégâts à {cible.Nom}!");
                    
                    if (cible.Vie <= 0)
                    {
                        Console.WriteLine($"\n>>> {cible.Nom} vaincu!");
                        monstres.Remove(cible);
                        
                        if (monstres.Count == 0)
                            break;
                    }
                    
                    // Les slimes ripostent
                    foreach (var m in monstres)
                    {
                        Console.WriteLine($"\n>>> {m.Nom} t'attaque pour {m.Degats} dégâts!");
                        j.SubirDegats(m.Degats);
                    }
                    
                    if (aUtilisePotion)
                        etape = 3;
                }
                else if (choix == 2) // Potion
                {
                    Console.WriteLine("\n1 Potion soin (restaure 10% PV max)");
                    Console.WriteLine("2 Retour");
                    int p = LireChoix(1, 2);
                    
                    if (p == 1)
                    {
                        j.UtiliserPotionSoin();
                        aUtilisePotion = true;
                        Console.WriteLine("\n>>> Parfait! Les potions peuvent te sauver la vie!");
                        
                        // Les slimes attaquent
                        foreach (var m in monstres)
                        {
                            Console.WriteLine($"\n>>> {m.Nom} t'attaque pour {m.Degats} dégâts!");
                            j.SubirDegats(m.Degats);
                        }
                        
                        etape = 3;
                    }
                    else
                        continue;
                }
                else if (choix == 3) // Inventaire
                {
                    Console.WriteLine($"\n=== INVENTAIRE ===");
                    Console.WriteLine($"PV : {j.Vie}/{j.VieMax}");
                    Console.WriteLine($"Dégâts : {j.Degats}");
                    Console.WriteLine($"Potions soin : {j.PotionsSoin}");
                }
                else if (choix == 4) // Analyser
                {
                    Console.WriteLine("\n=== ANALYSE DES ENNEMIS ===");
                    foreach (var m in monstres)
                    {
                        Console.WriteLine($"\n{m.Nom}:");
                        Console.WriteLine($"  PV : {m.Vie}/{m.VieMax}");
                        Console.WriteLine($"  Dégâts : {m.Degats}");
                    }
                }
                
                Console.WriteLine("\nAppuie pour continuer...");
                Console.ReadKey(true);
            }
        }
        
        private void ExplicationRaretes()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║    ÉTAPE 5: RARETÉS D'ÉQUIPEMENTS      ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");
            Console.WriteLine("Il existe 4 raretés d'équipements:\n");
            Console.WriteLine("1. COMMUN (blanc)");
            Console.WriteLine("   • Stats de base");
            Console.WriteLine("   • Arme: 50 ATK | Armure: 100 PV, 10 DEF\n");
            Console.WriteLine("2. RARE (bleu)");
            Console.WriteLine("   • Stats moyennes");
            Console.WriteLine("   • Arme: 100 ATK | Armure: 250 PV, 25 DEF\n");
            Console.WriteLine("3. ÉPIQUE (violet)");
            Console.WriteLine("   • Bonnes stats + EFFET SPÉCIAL");
            Console.WriteLine("   • Arme: 200 ATK + 15% crit");
            Console.WriteLine("   • Armure: 500 PV, 50 DEF + 15% réduction\n");
            Console.WriteLine("4. LÉGENDAIRE (orange)");
            Console.WriteLine("   • Excellentes stats + EFFET SPÉCIAL PUISSANT");
            Console.WriteLine("   • Arme: 400 ATK + 25% crit");
            Console.WriteLine("   • Armure: 1000 PV, 100 DEF + 25% réduction\n");
            Console.WriteLine("Plus la rareté est élevée, plus l'équipement est puissant!");
            Console.WriteLine("\nAppuie pour continuer...");
            Console.ReadKey(true);
        }
        
        private void ExplicationBoutique()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║       ÉTAPE 6: LA BOUTIQUE             ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");
            Console.WriteLine("Entre chaque combat, tu peux visiter la boutique.\n");
            Console.WriteLine("Tu peux y acheter:");
            Console.WriteLine("• Potions de soin (15 or): Restaure 10% de tes PV max");
            Console.WriteLine("• Potions de rage (30 or): Double tes dégâts au prochain coup");
            Console.WriteLine("• Équipements: Armes, armures et accessoires adaptés à ton niveau\n");
            Console.WriteLine("Le stock d'équipements change selon ta zone!");
            Console.WriteLine("Plus tu progresses, meilleurs sont les équipements disponibles.\n");
            Console.WriteLine("Appuie pour continuer...");
            Console.ReadKey(true);
        }
        
        private void ExplicationQuetes()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║       ÉTAPE 7: LES QUÊTES              ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");
            Console.WriteLine("Le jeu propose des quêtes avec des objectifs variés:\n");
            Console.WriteLine("• Tuer des monstres spécifiques");
            Console.WriteLine("• Obtenir des équipements");
            Console.WriteLine("• Gagner des combats sans mourir");
            Console.WriteLine("• Farmer des zones spécifiques\n");
            Console.WriteLine("Récompenses:");
            Console.WriteLine("• Or");
            Console.WriteLine("• Équipements légendaires");
            Console.WriteLine("• Potions\n");
            Console.WriteLine("Consulte régulièrement le menu des quêtes!");
            Console.WriteLine("\nAppuie pour continuer...");
            Console.ReadKey(true);
        }
        
        private void ExplicationZones()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║    ÉTAPE 8: ZONES ET MODE FARM         ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");
            Console.WriteLine("Le jeu contient 12 zones avec difficulté progressive:");
            Console.WriteLine("• Zone 1-10: Progression normale");
            Console.WriteLine("• Zone 11 (niveau 99): Antre du Dragon");
            Console.WriteLine("• Zone 12 (niveau 999): Domaine Divin\n");
            Console.WriteLine("MODE FARM:");
            Console.WriteLine("• Rejoue les zones débloquées");
            Console.WriteLine("• Farme des équipements et de l'or");
            Console.WriteLine("• Utilise la CARTE pour accéder rapidement aux zones");
            Console.WriteLine("• L'XP est bloquée en mode farm (pas de montée de niveau)\n");
            Console.WriteLine("C'est essentiel pour obtenir de meilleurs équipements!");
            Console.WriteLine("\nAppuie pour continuer...");
            Console.ReadKey(true);
        }
        
        private void ExplicationClasses()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║       ÉTAPE 9: LES 4 CLASSES           ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");
            Console.WriteLine("1. GUERRIER");
            Console.WriteLine("   • 200 PV, 20 ATK");
            Console.WriteLine("   • Compétence: Bouclier défensif (bloque tout 1 tour)");
            Console.WriteLine("   • Accessoire: Anneau de Rage (bonus ATK si PV bas)\n");
            Console.WriteLine("2. MAGE");
            Console.WriteLine("   • 120 PV, 28 ATK");
            Console.WriteLine("   • 3 sorts: Dégâts, Glace zone, Soin");
            Console.WriteLine("   • Accessoire: Amulette de Régénération (3%/5% PV par tour)\n");
            Console.WriteLine("3. ASSASSIN");
            Console.WriteLine("   • 140 PV, 26 ATK");
            Console.WriteLine("   • Vol de vie + Enchaînement après kill");
            Console.WriteLine("   • Accessoire: Bracelet du Tueur (+25/+50 ATK par kill)\n");
            Console.WriteLine("4. ARCHER");
            Console.WriteLine("   • 150 PV, 24 ATK");
            Console.WriteLine("   • Tir précis (x2 + saignement) + Esquive");
            Console.WriteLine("   • Accessoire: Bague Vampirique (vol de vie SI saignement)\n");
            Console.WriteLine("Chaque classe a son propre style de jeu!");
            Console.WriteLine("\nAppuie pour continuer...");
            Console.ReadKey(true);
        }
        
        private void ConseilsFinaux()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║      ÉTAPE 10: CONSEILS FINAUX         ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");
            Console.WriteLine("Quelques astuces importantes:\n");
            Console.WriteLine("• SAUVEGARDE régulièrement (5 slots disponibles)");
            Console.WriteLine("• ANALYSE les ennemis avant d'attaquer");
            Console.WriteLine("• Certains monstres ont des compétences spéciales:");
            Console.WriteLine("  → Poison, pétrification, invocations, etc.");
            Console.WriteLine("• Équipe toujours les équipements de TA classe");
            Console.WriteLine("  → Bonus supplémentaires!");
            Console.WriteLine("• Utilise le MODE FARM pour obtenir de meilleurs équipements");
            Console.WriteLine("• Les combats de groupe affaiblissent les ennemis");
            Console.WriteLine("• Consulte les RÈGLES dans le menu principal\n");
            Console.WriteLine("Bon courage, aventurier!");
            Console.WriteLine("\nAppuie pour continuer...");
            Console.ReadKey(true);
        }

        private void GererEquipement(Joueur j)
                {
                    while (true)
                    {
                        Console.Clear();
                        Console.WriteLine("=== GESTION DE L'ÉQUIPEMENT ===\n");

                        if (j.Inventaire.Count == 0)
                        {
                            Console.WriteLine(">>> Ton inventaire est vide!");
                            Console.WriteLine("\nAppuie pour revenir...");
                            Console.ReadKey(true);
                            return;
                        }

                        // Trier les équipements par type, puis par rareté (Légendaire → Commun)
                        var armes = j.Inventaire
                            .FindAll(e => e.Type == TypeEquipement.Arme)
                            .OrderByDescending(e => (int)e.Rarete)
                            .ToList();
                        var armures = j.Inventaire
                            .FindAll(e => e.Type == TypeEquipement.Armure)
                            .OrderByDescending(e => (int)e.Rarete)
                            .ToList();
                        var accessoires = j.Inventaire
                            .FindAll(e => e.Type == TypeEquipement.Accessoire)
                            .OrderByDescending(e => (int)e.Rarete)
                            .ToList();

                        Console.WriteLine($"Équipement dans l'inventaire ({j.Inventaire.Count} objets):\n");

                        int index = 1;
                        var indexToEquipement = new Dictionary<int, Equipement>();

                        // Afficher les armes
                        if (armes.Count > 0)
                        {
                            Console.WriteLine("--- ARMES ---");
                            foreach (var eq in armes)
                            {
                                indexToEquipement[index] = eq;
                                bool estEquipe = j.ArmeEquipee == eq;
                                Console.Write($"{index}. [{eq.GetCouleurRarete()}] {eq.Nom}");

                                // Afficher la classe correspondante avec bonus
                                string classeCorrespondante = eq.GetClasseCorrespondante();
                                if (!string.IsNullOrEmpty(classeCorrespondante))
                                {
                                    string bonusClasse = eq.GetBonusClasseTexte();
                                    Console.Write($" | Classe: {classeCorrespondante}");
                                    if (!string.IsNullOrEmpty(bonusClasse))
                                        Console.Write($" ({bonusClasse})");
                                }

                                if (eq.BonusDegats > 0) Console.Write($" | +{eq.BonusDegats}ATK");
                                if (eq.ChanceCritique > 0) Console.Write($" | Crit {eq.ChanceCritique}%");
                                if (estEquipe) Console.Write(" [ÉQUIPÉ]");
                                Console.WriteLine();
                                index++;
                            }
                            Console.WriteLine();
                        }

                        // Afficher les armures
                        if (armures.Count > 0)
                        {
                            Console.WriteLine("--- ARMURES ---");
                            foreach (var eq in armures)
                            {
                                indexToEquipement[index] = eq;
                                bool estEquipe = j.ArmureEquipee == eq;
                                Console.Write($"{index}. [{eq.GetCouleurRarete()}] {eq.Nom}");

                                // Afficher la classe correspondante avec bonus
                                string classeCorrespondante = eq.GetClasseCorrespondante();
                                if (!string.IsNullOrEmpty(classeCorrespondante))
                                {
                                    string bonusClasse = eq.GetBonusClasseTexte();
                                    Console.Write($" | Classe: {classeCorrespondante}");
                                    if (!string.IsNullOrEmpty(bonusClasse))
                                        Console.Write($" ({bonusClasse})");
                                }

                                if (eq.BonusPV > 0) Console.Write($" | +{eq.BonusPV}PV");
                                if (eq.BonusDefense > 0) Console.Write($" | +{eq.BonusDefense}DEF");
                                if (eq.ChanceReduction > 0) Console.Write($" | Réduction {eq.ChanceReduction}%");
                                if (estEquipe) Console.Write(" [ÉQUIPÉ]");
                                Console.WriteLine();
                                index++;
                            }
                            Console.WriteLine();
                        }

                        // Afficher les accessoires
                        if (accessoires.Count > 0)
                        {
                            Console.WriteLine("--- ACCESSOIRES ---");
                            foreach (var eq in accessoires)
                            {
                                indexToEquipement[index] = eq;
                                bool estEquipe = j.AccessoireEquipe == eq;
                                Console.Write($"{index}. [{eq.GetCouleurRarete()}] {eq.Nom}");

                                // Afficher la classe correspondante avec bonus (si applicable)
                                string classeCorrespondante = eq.GetClasseCorrespondante();
                                if (!string.IsNullOrEmpty(classeCorrespondante))
                                {
                                    string bonusClasse = eq.GetBonusClasseTexte();
                                    Console.Write($" | Classe: {classeCorrespondante}");
                                    if (!string.IsNullOrEmpty(bonusClasse))
                                        Console.Write($" ({bonusClasse})");
                                }

                                if (eq.BonusDegats > 0) Console.Write($" | +{eq.BonusDegats}ATK");
                                if (eq.BonusPV > 0) Console.Write($" | +{eq.BonusPV}PV");
                                if (eq.BonusDefense > 0) Console.Write($" | +{eq.BonusDefense}DEF");
                                if (eq.EffetSpecial != EffetAccessoire.Aucun) Console.Write($" | {eq.EffetSpecial}");
                                if (estEquipe) Console.Write(" [ÉQUIPÉ]");
                                Console.WriteLine();
                                index++;
                            }
                            Console.WriteLine();
                        }

                        Console.WriteLine("-------------------------");
                        Console.WriteLine($"{index}. Vente en masse");
                        Console.WriteLine($"{index + 1}. Retour");
                        Console.WriteLine("\nChoisis un équipement pour voir ses détails:");

                        int choix = LireChoix(1, index + 1);

                        if (choix == index + 1)
                            break;
                        else if (choix == index)
                            MenuVenteEnMasse(j);
                        else
                        {
                            var equipement = indexToEquipement[choix];
                            AfficherDetailsEquipement(j, equipement);
                        }
                    }
                }


        private void AfficherDetailsEquipement(Joueur j, Equipement eq)
        {
            Console.Clear();
            Console.WriteLine("=== DÉTAILS DE L'ÉQUIPEMENT ===\n");
            Console.WriteLine(eq.AfficherStats());
            Console.WriteLine();
            
            // Calculer le prix de vente (30% du prix d'achat estimé)
            int prixVente = _equipementFactory.CalculerPrixRevente(eq);
            
            Console.WriteLine($">>> Prix de vente: {prixVente} or\n");
            
            bool dejaEquipe = false;
            
            if (eq.Type == TypeEquipement.Arme && j.ArmeEquipee == eq)
                dejaEquipe = true;
            else if (eq.Type == TypeEquipement.Armure && j.ArmureEquipee == eq)
                dejaEquipe = true;
            else if (eq.Type == TypeEquipement.Accessoire && j.AccessoireEquipe == eq)
                dejaEquipe = true;
            
            if (dejaEquipe)
            {
                Console.WriteLine(">>> Cet équipement est actuellement équipé!");
                Console.WriteLine("\n1. Déséquiper");
                Console.WriteLine("2. Retour");
                
                int c = LireChoix(1, 2);
                if (c == 1)
                {
                    DesequiperEquipement(j, eq);
                }
            }
            else
            {
                Console.WriteLine("1. Équiper");
                Console.WriteLine("2. Vendre");
                Console.WriteLine("3. Retour");
                
                int c = LireChoix(1, 3);
                if (c == 1)
                {
                    EquiperEquipement(j, eq);
                }
                else if (c == 2)
                {
                    VendreEquipement(j, eq, prixVente);
                }
            }
        }

        private void EquiperEquipement(Joueur j, Equipement eq)
        {
            // Déséquiper l'ancien équipement du même type
            if (eq.Type == TypeEquipement.Arme && j.ArmeEquipee != null)
            {
                Console.WriteLine($">>> Tu déséquipes {j.ArmeEquipee.Nom}");
                j.ArmeEquipee = null;
            }
            else if (eq.Type == TypeEquipement.Armure && j.ArmureEquipee != null)
            {
                Console.WriteLine($">>> Tu déséquipes {j.ArmureEquipee.Nom}");
                j.ArmureEquipee = null;
            }
            else if (eq.Type == TypeEquipement.Accessoire && j.AccessoireEquipe != null)
            {
                Console.WriteLine($">>> Tu déséquipes {j.AccessoireEquipe.Nom}");
                j.AccessoireEquipe = null;
            }
            
            // Équiper le nouvel équipement
            if (eq.Type == TypeEquipement.Arme)
                j.ArmeEquipee = eq;
            else if (eq.Type == TypeEquipement.Armure)
                j.ArmureEquipee = eq;
            else if (eq.Type == TypeEquipement.Accessoire)
                j.AccessoireEquipe = eq;
            
            // Recalculer les stats
            j.Recalculer();
            
            Console.WriteLine($"\n>>> Tu équipes {eq.Nom}!");
            Console.WriteLine($">>> Nouvelles stats: {j.Degats} ATK | {j.VieMax} PV | {j.Defense} DEF");
            
            // Progression quête "Équiper un objet Rare/Épique"
            if (eq.Rarete == Rarete.Rare || eq.Rarete == Rarete.Epique || eq.Rarete == Rarete.Legendaire)
            {
                _questManager.VerifierProgression(j, TypeObjectifQuete.EquiperRarete, eq.Rarete.ToString());
            }
            
            Console.WriteLine("\nAppuie pour continuer...");
            Console.ReadKey(true);
        }

        private void DesequiperEquipement(Joueur j, Equipement eq)
        {
            if (eq.Type == TypeEquipement.Arme)
                j.ArmeEquipee = null;
            else if (eq.Type == TypeEquipement.Armure)
                j.ArmureEquipee = null;
            else if (eq.Type == TypeEquipement.Accessoire)
                j.AccessoireEquipe = null;
            
            j.Recalculer();
            
            Console.WriteLine($"\n>>> Tu déséquipes {eq.Nom}");
            Console.WriteLine($">>> Nouvelles stats: {j.Degats} ATK | {j.VieMax} PV | {j.Defense} DEF");
            Console.WriteLine("\nAppuie pour continuer...");
            Console.ReadKey(true);
        }

        private void VendreEquipement(Joueur j, Equipement eq, int prix)
        {
            Console.Clear();
            Console.WriteLine("=== VENDRE ÉQUIPEMENT ===\n");
            Console.WriteLine($"Équipement: [{eq.GetCouleurRarete()}] {eq.Nom}");
            Console.WriteLine($"Prix de vente: {prix} or");
            Console.WriteLine($"\nOr actuel: {j.Gold}");
            Console.WriteLine($"Or après vente: {j.Gold + prix}");
            Console.WriteLine("\n>>> Confirmer la vente?");
            Console.WriteLine("1. Oui, vendre");
            Console.WriteLine("2. Non, annuler");
            
            int c = LireChoix(1, 2);
            if (c == 1)
            {
                j.Inventaire.Remove(eq);
                j.Gold += prix;
                Console.WriteLine($"\n>>> {eq.Nom} vendu pour {prix} or!");
                Console.WriteLine($">>> Or total: {j.Gold}");
                
                // Progression quête "Vendre X équipements"
                _questManager.VerifierProgression(j, TypeObjectifQuete.VendreEquipement);
            }
            else
            {
                Console.WriteLine("\n>>> Vente annulée");
            }
            
            Console.WriteLine("\nAppuie pour continuer...");
            Console.ReadKey(true);
        }

        private void MenuVenteEnMasse(Joueur j)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== VENTE EN MASSE ===\n");
                Console.WriteLine("1. Vendre par rareté uniquement");
                Console.WriteLine("2. Vendre par type + rareté");
                Console.WriteLine("3. Vendre tout (sauf équipé)");
                Console.WriteLine("4. Retour");
                
                int choix = LireChoix(1, 4);
                
                if (choix == 1)
                    VendreParRarete(j);
                else if (choix == 2)
                    VendreParTypeEtRarete(j);
                else if (choix == 3)
                    VendreTout(j);
                else
                    break;
            }
        }

        private void VendreParRarete(Joueur j)
        {
            Console.Clear();
            Console.WriteLine("=== VENDRE PAR RARETÉ ===\n");
            Console.WriteLine("1. Tous les Communs");
            Console.WriteLine("2. Tous les Rares");
            Console.WriteLine("3. Tous les Épiques");
            Console.WriteLine("4. Tous les Légendaires");
            Console.WriteLine("5. Retour");
            
            int choix = LireChoix(1, 5);
            if (choix == 5) return;
            
            Rarete rarete = choix switch
            {
                1 => Rarete.Commun,
                2 => Rarete.Rare,
                3 => Rarete.Epique,
                4 => Rarete.Legendaire,
                _ => Rarete.Commun
            };
            
            VendreEquipements(j, rarete, null);
        }

        private void VendreParTypeEtRarete(Joueur j)
        {
            Console.Clear();
            Console.WriteLine("=== VENDRE PAR TYPE + RARETÉ ===\n");
            Console.WriteLine("Choisis le type:");
            Console.WriteLine("1. Armes");
            Console.WriteLine("2. Armures");
            Console.WriteLine("3. Accessoires");
            Console.WriteLine("4. Retour");
            
            int choixType = LireChoix(1, 4);
            if (choixType == 4) return;
            
            TypeEquipement type = choixType switch
            {
                1 => TypeEquipement.Arme,
                2 => TypeEquipement.Armure,
                3 => TypeEquipement.Accessoire,
                _ => TypeEquipement.Arme
            };
            
            Console.Clear();
            Console.WriteLine($"=== VENDRE {type.ToString().ToUpper()}S ===\n");
            Console.WriteLine("Choisis la rareté:");
            Console.WriteLine("1. Communs");
            Console.WriteLine("2. Rares");
            Console.WriteLine("3. Épiques");
            Console.WriteLine("4. Légendaires");
            Console.WriteLine("5. Retour");
            
            int choixRarete = LireChoix(1, 5);
            if (choixRarete == 5) return;
            
            Rarete rarete = choixRarete switch
            {
                1 => Rarete.Commun,
                2 => Rarete.Rare,
                3 => Rarete.Epique,
                4 => Rarete.Legendaire,
                _ => Rarete.Commun
            };
            
            VendreEquipements(j, rarete, type);
        }

        private void VendreTout(Joueur j)
        {
            var equipementsAVendre = j.Inventaire
                .Where(eq => eq != j.ArmeEquipee && eq != j.ArmureEquipee && eq != j.AccessoireEquipe)
                .ToList();
            
            if (equipementsAVendre.Count == 0)
            {
                Console.Clear();
                Console.WriteLine("=== VENDRE TOUT ===\n");
                Console.WriteLine(">>> Aucun équipement à vendre (tout est équipé ou inventaire vide)!");
                Console.WriteLine("\nAppuie pour continuer...");
                Console.ReadKey(true);
                return;
            }
            
            // Calculer le prix total (30% du prix d'achat estimé pour chaque équipement)
            int totalOr = 0;
            foreach (var eq in equipementsAVendre)
            {
                totalOr += _equipementFactory.CalculerPrixRevente(eq);
            }
            
            Console.Clear();
            Console.WriteLine("=== VENDRE TOUT ===\n");
            Console.WriteLine($"Équipements à vendre: {equipementsAVendre.Count}");
            Console.WriteLine($"Or total: {totalOr}");
            Console.WriteLine($"\nOr actuel: {j.Gold}");
            Console.WriteLine($"Or après vente: {j.Gold + totalOr}");
            Console.WriteLine("\n>>> Confirmer la vente?");
            Console.WriteLine("1. Oui, tout vendre");
            Console.WriteLine("2. Non, annuler");
            
            int c = LireChoix(1, 2);
            if (c == 1)
            {
                int nbVendus = equipementsAVendre.Count;
                foreach (var eq in equipementsAVendre)
                {
                    j.Inventaire.Remove(eq);
                }
                j.Gold += totalOr;
                
                Console.WriteLine($"\n>>> {nbVendus} équipements vendus pour {totalOr} or!");
                Console.WriteLine($">>> Or total: {j.Gold}");
                
                // Progression quête
                for (int i = 0; i < nbVendus; i++)
                {
                    _questManager.VerifierProgression(j, TypeObjectifQuete.VendreEquipement);
                }
            }
            else
            {
                Console.WriteLine("\n>>> Vente annulée");
            }
            
            Console.WriteLine("\nAppuie pour continuer...");
            Console.ReadKey(true);
        }

        private void VendreEquipements(Joueur j, Rarete rarete, TypeEquipement? type)
        {
            var equipementsAVendre = j.Inventaire
                .Where(eq => eq.Rarete == rarete && 
                            eq != j.ArmeEquipee && 
                            eq != j.ArmureEquipee && 
                            eq != j.AccessoireEquipe &&
                            (!type.HasValue || eq.Type == type.Value))
                .ToList();
            
            if (equipementsAVendre.Count == 0)
            {
                Console.Clear();
                Console.WriteLine("=== VENTE EN MASSE ===\n");
                Console.WriteLine(">>> Aucun équipement correspondant à vendre!");
                Console.WriteLine("\nAppuie pour continuer...");
                Console.ReadKey(true);
                return;
            }
            
            // Calculer le prix total (30% du prix d'achat estimé pour chaque équipement)
            int totalOr = 0;
            foreach (var eq in equipementsAVendre)
            {
                totalOr += _equipementFactory.CalculerPrixRevente(eq);
            }
            
            int prixMoyen = totalOr / equipementsAVendre.Count;
            
            Console.Clear();
            Console.WriteLine("=== VENTE EN MASSE ===\n");
            
            if (type.HasValue)
                Console.WriteLine($"Type: {type.Value}");
            Console.WriteLine($"Rareté: {rarete}");
            Console.WriteLine($"Équipements à vendre: {equipementsAVendre.Count}");
            Console.WriteLine($"Prix moyen: {prixMoyen} or");
            Console.WriteLine($"Or total: {totalOr}");
            Console.WriteLine($"\nOr actuel: {j.Gold}");
            Console.WriteLine($"Or après vente: {j.Gold + totalOr}");
            
            Console.WriteLine("\n>>> Aperçu des équipements:");
            int count = 0;
            foreach (var eq in equipementsAVendre.Take(5))
            {
                Console.WriteLine($"  - [{eq.GetCouleurRarete()}] {eq.Nom}");
                count++;
            }
            if (equipementsAVendre.Count > 5)
                Console.WriteLine($"  ... et {equipementsAVendre.Count - 5} autres");
            
            Console.WriteLine("\n>>> Confirmer la vente?");
            Console.WriteLine("1. Oui, vendre");
            Console.WriteLine("2. Non, annuler");
            
            int c = LireChoix(1, 2);
            if (c == 1)
            {
                int nbVendus = equipementsAVendre.Count;
                foreach (var eq in equipementsAVendre)
                {
                    j.Inventaire.Remove(eq);
                }
                j.Gold += totalOr;
                
                Console.WriteLine($"\n>>> {nbVendus} équipements vendus pour {totalOr} or!");
                Console.WriteLine($">>> Or total: {j.Gold}");
                
                // Progression quête
                for (int i = 0; i < nbVendus; i++)
                {
                    _questManager.VerifierProgression(j, TypeObjectifQuete.VendreEquipement);
                }
            }
            else
            {
                Console.WriteLine("\n>>> Vente annulée");
            }
            
            Console.WriteLine("\nAppuie pour continuer...");
            Console.ReadKey(true);
        }
        
        private void MenuQuetes(Joueur j)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== QUÊTES ===\n");
                
                int zoneDebloquee = _questManager.ObtenirZoneDebloquee(j);
                var toutesQuetes = _questManager.ObtenirToutesLesQuetes();
                
                // Afficher toutes les zones
                for (int zone = 1; zone <= 10; zone++)
                {
                    var quetesZone = _questManager.ObtenirQuetesZone(zone);
                    string nomZone = j.GetNomZoneParNumero(zone);
                    
                    // Déterminer le statut de la zone
                    string statut;
                    if (zone < zoneDebloquee)
                    {
                        statut = "[COMPLÉTÉE]";
                    }
                    else if (zone == zoneDebloquee)
                    {
                        int nbCompletes = _questManager.CompterQuetesCompletesZone(zone);
                        statut = $"[EN COURS - {nbCompletes}/3]";
                    }
                    else
                    {
                        statut = "[VERROUILLÉE]";
                    }
                    
                    Console.WriteLine($"--- ZONE {zone} : {nomZone.ToUpper()} {statut} ---");
                    
                    if (zone <= zoneDebloquee)
                    {
                        foreach (var quete in quetesZone)
                        {
                            Console.WriteLine($"  {quete.AfficherProgression()}");
                        }
                        
                        // Afficher la récompense de zone
                        if (_questManager.ToutesQuetesZoneCompletes(zone))
                        {
                            if (j.ZonesQuetesCompletes.Contains(zone))
                            {
                                Console.WriteLine("  >>> Récompense de zone réclamée!");
                            }
                            else
                            {
                                Console.WriteLine("  >>> RÉCOMPENSE DE ZONE DISPONIBLE!");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine($"  Complète toutes les quêtes de Zone {zone - 1} pour débloquer");
                    }
                    
                    Console.WriteLine();
                }
                
                Console.WriteLine("1. Réclamer les récompenses disponibles");
                Console.WriteLine("2. Retour");
                
                int choix = LireChoix(1, 2);
                
                if (choix == 1)
                {
                    ReclamerRecompensesQuetes(j);
                }
                else
                {
                    break;
                }
            }
        }
        
        private void ReclamerRecompensesQuetes(Joueur j)
        {
            Console.Clear();
            Console.WriteLine("=== RÉCLAMER RÉCOMPENSES ===\n");
            
            bool recompensesReclamees = false;
            int zoneDebloquee = _questManager.ObtenirZoneDebloquee(j);
            
            // Réclamer les récompenses de quêtes individuelles
            for (int zone = 1; zone <= zoneDebloquee; zone++)
            {
                var quetes = _questManager.ObtenirQuetesZone(zone);
                foreach (var quete in quetes)
                {
                    if (quete.EstComplete && !quete.EstReclamee)
                    {
                        Console.WriteLine($"✅ {quete.Titre} (Zone {zone})");
                        _questManager.ReclamerRecompense(j, quete);
                        recompensesReclamees = true;
                    }
                }
            }
            
            // Réclamer les récompenses de zone
            for (int zone = 1; zone <= zoneDebloquee; zone++)
            {
                if (_questManager.ToutesQuetesZoneCompletes(zone) && !j.ZonesQuetesCompletes.Contains(zone))
                {
                    _questManager.ReclamerRecompenseZone(j, zone);
                    recompensesReclamees = true;
                }
            }
            
            if (!recompensesReclamees)
            {
                Console.WriteLine(">>> Aucune récompense à réclamer pour le moment");
                Console.WriteLine("\nAppuie pour continuer...");
                Console.ReadKey(true);
            }
        }
<<<<<<< Updated upstream
=======

        private void AfficherStatistiques(Joueur j)
        {
            Console.Clear();
            Console.WriteLine("===== STATISTIQUES =====\n");
            
            Console.WriteLine("COMBAT:");
            Console.WriteLine($"  Ennemis tues     : {j.TotalEnnemiesTues}");
            Console.WriteLine($"  Combats gagnes   : {j.TotalCombatsGagnes}");
            Console.WriteLine($"  Morts            : {j.TotalMorts}");
            Console.WriteLine($"  Coups portes     : {j.TotalCoupsPortes}");
            Console.WriteLine($"  Coups critiques  : {j.TotalCoupsCritiques}");
            
            if (j.TotalCoupsPortes > 0)
            {
                double tauxCrit = (double)j.TotalCoupsCritiques / j.TotalCoupsPortes * 100;
                Console.WriteLine($"  Taux de critique : {tauxCrit:F1}%");
            }
            
            Console.WriteLine();
            Console.WriteLine("DEGATS:");
            Console.WriteLine($"  Degats infliges  : {j.TotalDegatsInfliges:N0}");
            Console.WriteLine($"  Degats recus     : {j.TotalDegatsRecus:N0}");
            
            if (j.TotalCombatsGagnes > 0)
            {
                Console.WriteLine($"  Moyenne degats/combat : {j.TotalDegatsInfliges / j.TotalCombatsGagnes:N0}");
            }
            
            Console.WriteLine();
            Console.WriteLine("CONSOMMABLES:");
            Console.WriteLine($"  Potions soin utilisees : {j.TotalPotionsSoinUtilisees}");
            Console.WriteLine($"  Potions rage utilisees : {j.TotalPotionsRageUtilisees}");
            
            Console.WriteLine();
            Console.WriteLine("ECONOMIE:");
            Console.WriteLine($"  Or gagne            : {j.TotalOrGagne:N0}");
            Console.WriteLine($"  Or depense          : {j.TotalOrDepense:N0}");
            Console.WriteLine($"  Or actuel           : {j.Gold:N0}");
            Console.WriteLine($"  Equipements trouves : {j.TotalEquipementsTrouves}");
            
            Console.WriteLine("\nAppuie pour revenir...");
            Console.ReadKey(true);
        }

        public void AfficherGuideConsole()
        {
            string cheminGuide = "GUIDE_JOUEUR.md";
            
            if (!File.Exists(cheminGuide))
            {
                Console.WriteLine("\n>>> Erreur : Le fichier GUIDE_JOUEUR.md est introuvable !");
                Console.WriteLine("\nAppuie pour continuer...");
                Console.ReadKey(true);
                return;
            }
            
            try
            {
                string[] lignes = File.ReadAllLines(cheminGuide);
                int ligneActuelle = 0;
                int lignesParPage = 35;
                int totalPages = (lignes.Length / lignesParPage) + (lignes.Length % lignesParPage > 0 ? 1 : 0);
                
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("GUIDE DU JOUEUR\n");
                    
                    // Afficher une page
                    for (int i = 0; i < lignesParPage && ligneActuelle + i < lignes.Length; i++)
                    {
                        Console.WriteLine(lignes[ligneActuelle + i]);
                    }
                    
                    int pageActuelle = (ligneActuelle / lignesParPage) + 1;
                    Console.WriteLine($"\n--- Page {pageActuelle}/{totalPages} ---");
                    Console.WriteLine("[Fleche Gauche] Page precedente | [Fleche Droite] Page suivante | [Q] Quitter");
                    
                    var touche = Console.ReadKey(true);
                    
                    if (touche.Key == ConsoleKey.Q)
                        break;
                    else if (touche.Key == ConsoleKey.LeftArrow)
                    {
                        // Page précédente
                        if (ligneActuelle > 0)
                            ligneActuelle -= lignesParPage;
                    }
                    else if (touche.Key == ConsoleKey.RightArrow)
                    {
                        // Page suivante
                        if (ligneActuelle + lignesParPage < lignes.Length)
                            ligneActuelle += lignesParPage;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n>>> Erreur lors de la lecture : {ex.Message}");
                Console.WriteLine("\nAppuie pour continuer...");
                Console.ReadKey(true);
            }
        }
>>>>>>> Stashed changes
    }
}
