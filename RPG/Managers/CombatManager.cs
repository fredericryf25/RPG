using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using RPGConsoleV16.Models;
using RPGConsoleV16.Models.Classes;
using RPGConsoleV16.Models.Monstres;
using RPGConsoleV16.Factories;

namespace RPGConsoleV16.Managers
{
    public class CombatManager
    {
        private readonly Random _rnd;
        private readonly MonstreFactory _monstreFactory;
        private readonly EquipementFactory _equipementFactory;
        private readonly QuestManager _questManager;

        public CombatManager(Random rnd, MonstreFactory monstreFactory, EquipementFactory equipementFactory, QuestManager questManager)
        {
            _rnd = rnd;
            _monstreFactory = monstreFactory;
            _equipementFactory = equipementFactory;
            _questManager = questManager;
        }

        public void Combat(Joueur j, List<Monstre> monstres)
        {
            bool rejouer = false;
            int xpTotalCombat = 0;
            int potionsSoinTrouvees = 0;
            int potionsRageTrouvees = 0;
            List<Equipement> equipementsTrouves = new List<Equipement>();

            Console.Clear();
            
            // Appliquer les couleurs de la zone
            j.AppliquerCouleursZone();
            
            // En mode farm (via carte ou changement de zone), restaurer tous les PV au début du combat
            bool modeFarm = j.PeutChangerZone || j.EstEnModeFarm;
            if (modeFarm)
            {
                j.Vie = j.VieMax;
                Console.WriteLine(">>> MODE FARM : Tous tes PV sont restaurés !");
                Thread.Sleep(800);
            }

            // Animations d'apparition (simplifiées pour l'instant)
            Console.WriteLine("Des ennemis apparaissent...");
            
            // Afficher la zone si en mode farm
            if (modeFarm)
            {
                int zoneAffichage = j.ZoneFarm ?? j.Zone;
                Console.WriteLine($"[Zone {zoneAffichage}: {j.GetNomZone()} - MODE FARM - XP bloquée]");
            }
            
            Thread.Sleep(800);

            while (j.Vie > 0 && monstres.Count > 0)
            {
                rejouer = false;
                Console.WriteLine("\n===== COMBAT =====\n");
                
                // ===== EFFETS SPÉCIAUX D'ACCESSOIRE =====
                
                // Régénération du Mage (début de tour)
                if (j.AccessoireEquipe != null && j.AccessoireEquipe.EffetSpecial == EffetAccessoire.RegenerationMage)
                {
                    int pourcentage = j.AccessoireEquipe.Rarete == Rarete.Legendaire ? 5 : 3;
                    int soin = (j.VieMax * pourcentage) / 100;
                    j.Vie += soin;
                    if (j.Vie > j.VieMax) j.Vie = j.VieMax;
                    Console.WriteLine($">>> Régénération magique ! +{soin} PV ({pourcentage}%)");
                    Thread.Sleep(400);
                }
                
                // Vampirisme de l'Archer (uniquement si ennemis saignent)
                if (j.AccessoireEquipe != null && j.AccessoireEquipe.EffetSpecial == EffetAccessoire.VampirismArcher)
                {
                    // Le vampirisme se déclenche lors de l'attaque, pas ici
                    // (voir dans la classe Archer)
                }

                // Application des poisons
                if (j.Poisons.Count > 0)
                {
                    Console.WriteLine(">>> Les poisons te rongent...");
                    for (int i = j.Poisons.Count - 1; i >= 0; i--)
                    {
                        var poison = j.Poisons[i];
                        Console.WriteLine($"   - Poison #{i + 1} inflige {poison.Degats} dégâts ({poison.ToursRestants} tours restants)");
                        j.SubirDegats(poison.Degats);
                        poison.ToursRestants--;
                        if (poison.ToursRestants <= 0)
                        {
                            Console.WriteLine("   - Un poison disparaît.");
                            j.Poisons.RemoveAt(i);
                        }
                    }
                    Thread.Sleep(600);
                    if (j.Vie <= 0) break;
                }

                Console.WriteLine($"{j.Classe} - PV: {j.Vie}/{j.VieMax}\n");

                if (j.ToursPotionsBloquees > 0)
                {
                    Console.WriteLine(">>> Tes potions sont inutilisables ce tour !");
                    Console.WriteLine();
                }

                if (j.ToursPetrifie > 0)
                {
                    Console.WriteLine(">>> Tu es petrifie et ne peux pas agir !");
                    j.ToursPetrifie--;
                    Thread.Sleep(800);

                    foreach (var m in monstres.ToList())
                    {
                        if (m.Vie > 0)
                        {
                            m.ActionSpeciale(monstres);
                            bool p = false;
                            int d = m.Attaquer(j, ref p);
                            int degatsReels = j.SubirDegats(d);
                            Console.WriteLine($"{m.Nom} t'inflige {degatsReels} degats !");
                            Thread.Sleep(500);
                        }
                    }

                    Console.WriteLine("\nAppuie pour continuer...");
                    Console.ReadKey(true);
                    continue;
                }

                for (int i = 0; i < monstres.Count; i++)
                    Console.WriteLine($"{i + 1}. {monstres[i].Nom} - PV: {monstres[i].Vie}/{monstres[i].VieMax}");

                Console.WriteLine();
                Console.WriteLine("1 Attaquer");
                Console.WriteLine("2 Potion");
                Console.WriteLine("3 Inventaire");
                Console.WriteLine("4 Analyser ennemis");

                int choix = LireChoix(1, 4);

                if (choix == 1)
                {
                    Monstre cible;
                    if (monstres.Count == 1)
                        cible = monstres[0];
                    else
                    {
                        Console.WriteLine("Choisis la cible :");
                        int c = LireChoix(1, monstres.Count) - 1;
                        cible = monstres[c];
                    }

                    // ===== ATTAQUE EN PREMIER (Petit Démon, etc.) =====
                    var monstresRapides = monstres.Where(m => m.AttaqueEnPremier && m.Vie > 0).ToList();
                    if (monstresRapides.Any())
                    {
                        foreach (var m in monstresRapides)
                        {
                            Console.WriteLine($"\n>>> {m.Nom} attaque en premier !");
                            bool p = false;
                            int d = m.Attaquer(j, ref p);
                            int degatsReels = j.SubirDegats(d);
                            Console.WriteLine($"{m.Nom} t'inflige {degatsReels} degats !");
                            Thread.Sleep(500);

                            if (j.Vie <= 0)
                            {
                                Console.WriteLine("\n>>> Tu es mort avant d'avoir pu agir...");
                                Console.WriteLine(">>> Game Over!");
                                Console.WriteLine("\nAppuie pour continuer...");
                                Console.ReadKey(true);
                                return;
                            }
                        }
                        Console.WriteLine();
                    }

                    if (j is Guerrier guerr)
                    {
                        Console.WriteLine("1 Attaque normale");
                        Console.WriteLine($"2 Bouclier défensif{(guerr.CooldownBouclier > 0 ? $" (Recharge: {guerr.CooldownBouclier} tours)" : "")}");

                        int g = LireChoix(1, 2);
                        if (g == 1)
                        {
<<<<<<< Updated upstream
                            int degatsReels = guerr.Attaquer(cible, _rnd);
                            Console.WriteLine($"Tu infliges {degatsReels} dégâts à {cible.Nom}");
=======
                            int degatsReels = guerr.AttaquerGuerrier(cible, _rnd);
                            Console.WriteLine($"Tu infliges {degatsReels} degats a {cible.Nom}");
>>>>>>> Stashed changes

                            if (cible.Vie <= 0)
                                GererMort(j, cible, monstres, ref rejouer, ref xpTotalCombat, ref potionsSoinTrouvees, ref potionsRageTrouvees, equipementsTrouves);
                        }
                        else
                        {
                            guerr.ActiverBouclier();
                            // Le guerrier peut rejouer après avoir activé le bouclier
                            continue;
                        }
                    }
                    else if (j is Mage mage)
                    {
                        Console.WriteLine("1 Sort dégâts");
                        Console.WriteLine("2 Sort glace zone");
                        Console.WriteLine("3 Sort soin");

                        int s = LireChoix(1, 3);
                        if (s == 1)
                        {
                            int degatsReels = mage.MagieDegats(cible, _rnd);
                            Console.WriteLine($"Tu infliges {degatsReels} degats a {cible.Nom}");
                            
                            if (cible.Vie <= 0)
                                GererMort(j, cible, monstres, ref rejouer, ref xpTotalCombat, ref potionsSoinTrouvees, ref potionsRageTrouvees, equipementsTrouves);
                        }
                        else if (s == 2)
                        {
                            mage.MagieGlaceZone(monstres, _rnd);
                            // Vérifier si des monstres sont morts
                            foreach (var m in monstres.ToList())
                            {
                                if (m.Vie <= 0)
                                    GererMort(j, m, monstres, ref rejouer, ref xpTotalCombat, ref potionsSoinTrouvees, ref potionsRageTrouvees, equipementsTrouves);
                            }
                        }
                        else
                            mage.SoinMagique();
                    }
                    else
                    {
                        if (j is Assassin assassin)
                        {
                            int degatsReels = assassin.AttaquerAvecVol(cible, _rnd);
                            Console.WriteLine($"Tu infliges {degatsReels} degats a {cible.Nom}");

                            if (cible.Vie <= 0)
                                GererMort(j, cible, monstres, ref rejouer, ref xpTotalCombat, ref potionsSoinTrouvees, ref potionsRageTrouvees, equipementsTrouves);
                        }
                        else if (j is Archer a)
                        {
                            int degatsReels = a.AttaquerArcher(cible, _rnd);
                            Console.WriteLine($"Tu infliges {degatsReels} degats a {cible.Nom}");

                            if (cible.Vie <= 0)
                                GererMort(j, cible, monstres, ref rejouer, ref xpTotalCombat, ref potionsSoinTrouvees, ref potionsRageTrouvees, equipementsTrouves);
                        }
                        else
                        {
                            int degatsReels = j.Attaquer(cible, _rnd);
                            Console.WriteLine($"Tu infliges {degatsReels} degats a {cible.Nom}");

                            if (cible.Vie <= 0)
                                GererMort(j, cible, monstres, ref rejouer, ref xpTotalCombat, ref potionsSoinTrouvees, ref potionsRageTrouvees, equipementsTrouves);
                        }
                    }
                }
                else if (choix == 2)
                {
                    bool familierVivant = monstres.Any(m => m is FamilierMaudit);
                    if (j.ToursPotionsBloquees > 0 || familierVivant)
                    {
                        Console.WriteLine(">>> Une competence ennemie bloque tes potions !");
                        Thread.Sleep(800);
                        continue;
                    }

                    Console.WriteLine("1 Potion soin");
                    Console.WriteLine("2 Potion rage");
                    Console.WriteLine("3 Retour");

                    int p = LireChoix(1, 3);
                    if (p == 1)
                        j.UtiliserPotionSoin();
                    else if (p == 2)
                        j.UtiliserPotionRage();
                    else
                        continue;

                    Console.WriteLine("Appuie pour continuer...");
                    Console.ReadKey(true);
                    continue;
                }
                else if (choix == 3)
                {
                    AfficherInventaireCombat(j);
                    Console.WriteLine("\nAppuie pour continuer...");
                    Console.ReadKey(true);
                    continue;
                }
                else if (choix == 4)
                {
                    AfficherCaracteristiquesMonstres(monstres);
                    Console.WriteLine("\nAppuie pour continuer...");
                    Console.ReadKey(true);
                    continue;
                }

                if (!rejouer)
                {
                    // Vérifier si le Guerrier a son bouclier actif
                    bool bouclierActif = false;
                    if (j is Guerrier g && g.BouclierActif)
                    {
                        bouclierActif = true;
                        Console.WriteLine("\n>>> Le bouclier du Guerrier brille !");
                        Console.WriteLine(">>> Toutes les attaques sont bloquees ce tour !");
                        g.BouclierActif = false; // Désactive après utilisation
                        Thread.Sleep(1000);
                    }

                    foreach (var m in monstres.ToList())
                    {
                        // Skip les monstres qui ont déjà attaqué en premier
                        if (m.AttaqueEnPremier) continue;

                        if (m.SaignementTours > 0)
                        {
                            Console.WriteLine($">>> {m.Nom} saigne et perd {m.SaignementDegats} PV !");
                            m.SubirDegats(m.SaignementDegats);
                            m.SaignementTours--;

                            if (m.Vie <= 0)
                            {
                                GererMort(j, m, monstres, ref rejouer, ref xpTotalCombat, ref potionsSoinTrouvees, ref potionsRageTrouvees, equipementsTrouves);
                                continue;
                            }
                        }

                        m.ActionSpeciale(monstres);
                        bool petrifie = false;
                        int d = m.Attaquer(j, ref petrifie);

                        // Si le bouclier est actif, bloquer l'attaque
                        if (bouclierActif)
                        {
                            Console.WriteLine($"{m.Nom} attaque mais le bouclier bloque tout !");
                            d = 0;
                        }
                        else
                        {
                            if (j is Archer a)
                            {
                                int chance = monstres.Count * 15;
                                if (_rnd.Next(100) < chance)
                                {
                                    Console.WriteLine($">>> L'Archer esquive ! ({chance}%)");
                                    d = 0;
                                }
                            }

                            int degatsReels = j.SubirDegats(d);
                            Console.WriteLine($"{m.Nom} t'inflige {degatsReels} degats !");
                        }

                        Thread.Sleep(400);

                        if (j.Vie <= 0)
                            break;
                    }

                    // Réduire le cooldown du bouclier
                    if (j is Guerrier guer)
                        guer.ReduireCooldown();
                }

                if (j.ToursPotionsBloquees > 0)
                    j.ToursPotionsBloquees--;

                Console.WriteLine("\nAppuie pour continuer...");
                Console.ReadKey(true);
            }

            if (j.Vie > 0)
            {
                Console.WriteLine("\n==============================");
                Console.WriteLine("        VICTOIRE");
                Console.WriteLine("==============================");
                
                // ---- PROGRESSION DES QUÊTES ----
                // Combat gagné sans mourir
                j.CombatsConsecutifsSansMourir++;
                _questManager.VerifierProgression(j, TypeObjectifQuete.GagnerSansMourir);
                
                // Combat en mode farm
                if (j.EstEnModeFarm)
                {
                    int zoneFarm = j.ZoneFarm ?? j.Zone;
                    _questManager.VerifierProgression(j, TypeObjectifQuete.GagnerCombatFarm, zoneFarm.ToString());
                }
                
                // Affichage des récompenses
                Console.WriteLine($"\n>>> XP gagnée : {xpTotalCombat}");
                int goldGagne = j.GagnerXP(xpTotalCombat);
                
                if (goldGagne > 0)
                {
                    Console.WriteLine($">>> Or gagné : {goldGagne} (niveau multiple de 10 atteint !)");
                }
                
                if (potionsSoinTrouvees > 0 || potionsRageTrouvees > 0 || equipementsTrouves.Count > 0)
                {
                    Console.WriteLine("\n>>> BUTIN TROUVÉ :");
                    if (potionsSoinTrouvees > 0)
                        Console.WriteLine($"   - {potionsSoinTrouvees} Potion(s) de soin");
                    if (potionsRageTrouvees > 0)
                        Console.WriteLine($"   - {potionsRageTrouvees} Potion(s) de rage");
                    if (equipementsTrouves.Count > 0)
                    {
                        Console.WriteLine($"   - {equipementsTrouves.Count} Équipement(s) :");
                        foreach (var eq in equipementsTrouves)
                        {
                            Console.WriteLine($"     • [{eq.GetCouleurRarete()}] {eq.Nom}");
                        }
                    }
                }
                
                // Réinitialiser le bonus ATK temporaire de l'effet Tueur
                if (j.BonusATKTemporaire > 0)
                {
                    j.BonusATKTemporaire = 0;
                    j.Recalculer();
                }
                
                Console.WriteLine("\nAppuie pour continuer...");
                Console.ReadKey(true);
            }
            else
            {
                Console.WriteLine(">>> Tu es mort...");
                Console.WriteLine(">>> Game Over!");
                
                // Réinitialiser le compteur de combats consécutifs
                j.CombatsConsecutifsSansMourir = 0;
                
                // Réinitialiser le bonus ATK temporaire de l'effet Tueur
                if (j.BonusATKTemporaire > 0)
                {
                    j.BonusATKTemporaire = 0;
                    j.Recalculer();
                }
                
                Console.WriteLine("\nAppuie pour continuer...");
                Console.ReadKey(true);
            }

            if (j is Archer archer)
                archer.ResetCombat();
            
            if (j is Guerrier guerrier)
                guerrier.ResetCombat();
        }

        private void GererMort(Joueur j, Monstre m, List<Monstre> monstres, ref bool rejouer, ref int xpTotalCombat, ref int potionsSoinTrouvees, ref int potionsRageTrouvees, List<Equipement> equipementsTrouves)
        {
            Console.WriteLine($"\n>>> Tu as vaincu {m.Nom} !");
            
            // ---- PROGRESSION DES QUÊTES ----
            _questManager.VerifierProgression(j, TypeObjectifQuete.TuerMonstre, m.MonstreId.ToString());

            // ---- DROP DE POTIONS (15% de chance + bonus Talisman) ----
            int chancePotion = 15;
            if (j.AccessoireEquipe != null && j.AccessoireEquipe.EffetSpecial == EffetAccessoire.ChanceDrop)
            {
                chancePotion += j.AccessoireEquipe.BonusChanceDrop;
            }
            
            if (_rnd.Next(100) < chancePotion)
            {
                // 65% potion de soin, 35% potion de rage
                if (_rnd.Next(100) < 65)
                {
                    if (j.PotionsSoin < j.MaxPotionsSoin)
                    {
                        j.PotionsSoin++;
                        potionsSoinTrouvees++;
                        Console.WriteLine(">>> Une potion de soin trouvée !");
                    }
                    else
                    {
                        // Convertir en or (prix de vente: 10g)
                        j.Gold += 10;
                        Console.WriteLine(">>> Une potion de soin trouvée mais ton inventaire est plein !");
                        Console.WriteLine(">>> Convertie en 10 pièces d'or");
                    }
                }
                else
                {
                    if (j.PotionsRage < j.MaxPotionsRage)
                    {
                        j.PotionsRage++;
                        potionsRageTrouvees++;
                        Console.WriteLine(">>> Une potion de rage trouvée !");
                    }
                    else
                    {
                        // Convertir en or (prix de vente: 20g)
                        j.Gold += 20;
                        Console.WriteLine(">>> Une potion de rage trouvée mais ton inventaire est plein !");
                        Console.WriteLine(">>> Convertie en 20 pièces d'or");
                    }
                }
            }
            
            // ---- DROP D'ÉQUIPEMENT ----
            // Bonus de drop si Talisman équipé
            int bonusDrop = 0;
            if (j.AccessoireEquipe != null && j.AccessoireEquipe.EffetSpecial == EffetAccessoire.ChanceDrop)
            {
                bonusDrop = j.AccessoireEquipe.BonusChanceDrop;
            }
            
            // Utiliser la zone de farm si en mode farm, sinon la zone normale
            int zoneActuelle = j.ZoneFarm ?? j.Zone;
            
            var equipement = _equipementFactory.GenererEquipement(j.Niveau, m.XPDonnee, zoneActuelle, j.ClasseId, bonusDrop);
            if (equipement != null)
            {
                Console.WriteLine($">>> [{equipement.GetCouleurRarete()}] {equipement.Nom} trouvé !");
                j.Inventaire.Add(equipement);
                equipementsTrouves.Add(equipement);
                
                // Progression quête "Obtenir X équipements"
                _questManager.VerifierProgression(j, TypeObjectifQuete.ObtenirEquipement);
            }

            // ---- ZOMBIE : tente de revivre ----
            if (m is Zombie zombie && zombie.TenterRevivre())
            {
                Console.WriteLine(">>> Le Zombie refuse de mourir !");
                rejouer = true;
                return;
            }

            // ---- SLIME TITAN : invoque à sa mort ----
            if (m is MiniBoss miniBoss)
            {
                Console.WriteLine(">>> Le Slime Titan explose en plusieurs slimes !");
                var slimes = miniBoss.Division(j.Niveau, j.Difficulte);
                foreach (var slime in slimes)
                {
                    monstres.Add(slime);
                }
                rejouer = true;
            }

            // ---- BASILIC : retire tous les poisons ----
            if (m is Basilic)
            {
                Console.WriteLine(">>> La mort du Basilic dissipe tous les poisons !");
                j.Poisons.Clear();
            }

            // ---- FAMILIER MAUDIT : libère les potions ----
            if (m is FamilierMaudit)
            {
                Console.WriteLine(">>> La malédiction se dissipe...");
            }

            // ---- INVOCATEUR : tue tous les squelettes ----
            if (m is Invocateur)
            {
                Console.WriteLine(">>> Les squelettes s'effondrent avec leur maître !");
                monstres.RemoveAll(x => x is Squelette);
            }

            // ---- BOURREAU : annule blocage potions ----
            if (m is Bourreau)
            {
                Console.WriteLine(">>> L'emprise du Bourreau disparaît...");
                j.ToursPotionsBloquees = 0;
            }

            j.ApresKill(m);
            xpTotalCombat += m.XPDonnee;
            monstres.Remove(m);

            if (j is Assassin && !(j is Archer) && !(j is Guerrier) && !(j is Mage) && monstres.Count > 0)
            {
                Console.WriteLine(">>> L'Assassin enchaîne et peut rejouer !");
                rejouer = true;
            }

            Thread.Sleep(600);
        }

        private int LireChoix(int min, int max)
        {
            int c;
            while (!int.TryParse(Console.ReadLine(), out c) || c < min || c > max)
                Console.WriteLine(">>> Choix invalide, recommence...");
            return c;
        }

        private void AfficherInventaireCombat(Joueur j)
        {
            Console.Clear();
            Console.WriteLine("===== INVENTAIRE =====\n");
            Console.WriteLine($"Classe : {j.Classe}");
            Console.WriteLine($"Niveau : {j.Niveau}");
            Console.WriteLine($"PV : {j.Vie}/{j.VieMax}");
            Console.WriteLine($"Dégâts : {j.Degats}");
            Console.WriteLine($"XP : {j.XP}/100");
            Console.WriteLine($"Or : {j.Gold}");
            Console.WriteLine();
            Console.WriteLine($"Potions de soin : {j.PotionsSoin}/{j.MaxPotionsSoin}");
            Console.WriteLine($"Potions de rage : {j.PotionsRage}/{j.MaxPotionsRage}");
            
            if (j.Poisons.Count > 0)
            {
                Console.WriteLine();
                Console.WriteLine(">>> POISONS ACTIFS :");
                for (int i = 0; i < j.Poisons.Count; i++)
                {
                    var poison = j.Poisons[i];
                    Console.WriteLine($"   - Poison #{i + 1} : {poison.Degats} dégâts/tour ({poison.ToursRestants} tours restants)");
                }
            }
        }

        private void AfficherCaracteristiquesMonstres(List<Monstre> monstres)
        {
            Console.Clear();
            Console.WriteLine("===== ANALYSE DES ENNEMIS =====\n");
            
            for (int i = 0; i < monstres.Count; i++)
            {
                var m = monstres[i];
                Console.WriteLine($"{i + 1}. {m.Nom}");
                Console.WriteLine($"   PV : {m.Vie}/{m.VieMax}");
                Console.WriteLine($"   Dégâts : {m.Degats}");
                Console.WriteLine($"   XP donnée : {m.XPDonnee}");
                
                // Afficher les statuts spéciaux
                if (m.Gele)
                    Console.WriteLine($"   >>> Gelé !");
                
                if (m.SaignementTours > 0)
                    Console.WriteLine($"   >>> Saigne ({m.SaignementDegats} dégâts/tour, {m.SaignementTours} tours)");
                
                if (m.AttaqueEnPremier)
                    Console.WriteLine($"   >>> Attaque en premier !");
                
                // Afficher les compétences du monstre
                string competences = m.GetCompetences();
                if (!string.IsNullOrEmpty(competences) && competences != "Aucune compétence spéciale")
                {
                    Console.WriteLine($"   >> Compétences : {competences}");
                }
                
                Console.WriteLine();
            }
        }
    }
}
