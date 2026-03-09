using System;
using System.Collections.Generic;
using System.Linq;
using RPGConsoleV16.Models;
using RPGConsoleV16.Factories;

namespace RPGConsoleV16.Managers
{
    public class QuestManager
    {
        private List<Quete> _toutesLesQuetes;
        private EquipementFactory _equipementFactory;

        public QuestManager(EquipementFactory equipementFactory)
        {
            _equipementFactory = equipementFactory;
            _toutesLesQuetes = new List<Quete>();
            InitialiserQuetes();
        }

        private void InitialiserQuetes()
        {
            int id = 1;

            // Zone 1 - Terres des Débutants
            _toutesLesQuetes.Add(new Quete(id++, 1, "Tue 10 Slimes", "Élimine 10 Slimes dans la Zone 1", (int)TypeMonstre.Slime, 10, 30));
            _toutesLesQuetes.Add(new Quete(id++, 1, "Achète 1 potion de soin", "Achète ta première potion de soin à la boutique", TypeObjectifQuete.AcheterPotion, "soin", 1, 20));
            _toutesLesQuetes.Add(new Quete(id++, 1, "Gagne 5 combats en farm", "Remporte 5 victoires en mode farm dans la Zone 1", TypeObjectifQuete.GagnerCombatFarm, "1", 5, 50));

            // Zone 2 - Forêt Sombre
            _toutesLesQuetes.Add(new Quete(id++, 2, "Tue 15 Chauves-Souris", "Élimine 15 Chauves-Souris dans la Zone 2", (int)TypeMonstre.ChauveSouris, 15, 50));
            _toutesLesQuetes.Add(new Quete(id++, 2, "Obtiens 3 équipements", "Récupère 3 équipements en combat", TypeObjectifQuete.ObtenirEquipement, "", 3, 80));
            _toutesLesQuetes.Add(new Quete(id++, 2, "Gagne 10 combats en farm", "Remporte 10 victoires en mode farm dans la Zone 2", TypeObjectifQuete.GagnerCombatFarm, "2", 10, 100));

            // Zone 3 - Montagnes Rocheuses
            _toutesLesQuetes.Add(new Quete(id++, 3, "Tue 18 Squelettes", "Élimine 18 Squelettes dans la Zone 3", (int)TypeMonstre.Squelette, 18, 100));
            _toutesLesQuetes.Add(new Quete(id++, 3, "Gagne 5 combats sans mourir", "Remporte 5 combats d'affilée sans perdre", TypeObjectifQuete.GagnerSansMourir, "", 5, 120));
            _toutesLesQuetes.Add(new Quete(id++, 3, "Équipe un objet Rare", "Équipe un équipement de rareté Rare ou supérieure", TypeObjectifQuete.EquiperRarete, "Rare", 1, 80));

            // Zone 4 - Désert Maudit
            _toutesLesQuetes.Add(new Quete(id++, 4, "Tue 20 Goblins", "Élimine 20 Goblins dans la Zone 4", (int)TypeMonstre.Goblin, 20, 150));
            _toutesLesQuetes.Add(new Quete(id++, 4, "Vends 5 équipements", "Vends 5 équipements à la boutique", TypeObjectifQuete.VendreEquipement, "", 5, 100));
            _toutesLesQuetes.Add(new Quete(id++, 4, "Gagne 15 combats en farm", "Remporte 15 victoires en mode farm dans la Zone 4", TypeObjectifQuete.GagnerCombatFarm, "4", 15, 200));

            // Zone 5 - Crypte Hantée
            _toutesLesQuetes.Add(new Quete(id++, 5, "Tue 15 Zombies", "Élimine 15 Zombies dans la Zone 5", (int)TypeMonstre.Zombie, 15, 200));
            _toutesLesQuetes.Add(new Quete(id++, 5, "Tue 10 Petits Démons", "Élimine 10 Petits Démons dans la Zone 5", (int)TypeMonstre.PetitDemon, 10, 250));
            _toutesLesQuetes.Add(new Quete(id++, 5, "Gagne 10 combats sans mourir", "Remporte 10 combats d'affilée sans perdre", TypeObjectifQuete.GagnerSansMourir, "", 10, 150));

            // Zone 6 - Volcan Ardent
            _toutesLesQuetes.Add(new Quete(id++, 6, "Tue 30 Gargouilles", "Élimine 30 Gargouilles (tous types) dans la Zone 6", GroupeMonstre.TousGargouilles, 30, 300));
            _toutesLesQuetes.Add(new Quete(id++, 6, "Tue 3 Chefs des Gargouilles", "Élimine 3 Chefs des Gargouilles dans la Zone 6", (int)TypeMonstre.ChefGargouilles, 3, 400));
            _toutesLesQuetes.Add(new Quete(id++, 6, "Équipe un objet Épique", "Équipe un équipement de rareté Épique ou supérieure", TypeObjectifQuete.EquiperRarete, "Epique", 1, 250));

            // Zone 7 - Toundra Glacée
            _toutesLesQuetes.Add(new Quete(id++, 7, "Tue 12 Minotaures", "Élimine 12 Minotaures dans la Zone 7", (int)TypeMonstre.Minotaure, 12, 400));
            _toutesLesQuetes.Add(new Quete(id++, 7, "Tue 12 Trolls", "Élimine 12 Trolls dans la Zone 7", (int)TypeMonstre.Troll, 12, 400));
            _toutesLesQuetes.Add(new Quete(id++, 7, "Tue 8 Méduses", "Élimine 8 Méduses dans la Zone 7", (int)TypeMonstre.Meduse, 8, 500));

            // Zone 8 - Ruines Anciennes
            _toutesLesQuetes.Add(new Quete(id++, 8, "Tue 10 Maîtres Occultes", "Élimine 10 Maîtres Occultes dans la Zone 8", (int)TypeMonstre.MaitreOcculte, 10, 600));
            _toutesLesQuetes.Add(new Quete(id++, 8, "Tue 10 Oracles Déchus", "Élimine 10 Oracles Déchus dans la Zone 8", (int)TypeMonstre.OracleDechu, 10, 600));
            _toutesLesQuetes.Add(new Quete(id++, 8, "Tue 8 Basilics Venimeux", "Élimine 8 Basilics Venimeux dans la Zone 8", (int)TypeMonstre.Basilic, 8, 700));

            // Zone 9 - Abysses Profonds
            _toutesLesQuetes.Add(new Quete(id++, 9, "Tue 8 Cerbères", "Élimine 8 Cerbères dans la Zone 9", (int)TypeMonstre.Cerbere, 8, 800));
            _toutesLesQuetes.Add(new Quete(id++, 9, "Tue 10 Statues machiavéliques", "Élimine 10 Statues machiavéliques dans la Zone 9", (int)TypeMonstre.Statue, 10, 800));
            _toutesLesQuetes.Add(new Quete(id++, 9, "Tue 10 Aliens", "Élimine 10 Aliens dans la Zone 9", (int)TypeMonstre.Alien, 10, 1000));

            // Zone 10 - Royaume des Ténèbres
            _toutesLesQuetes.Add(new Quete(id++, 10, "Tue 8 Bourreaux", "Élimine 8 Bourreaux dans la Zone 10", (int)TypeMonstre.Bourreau, 8, 1200));
            _toutesLesQuetes.Add(new Quete(id++, 10, "Tue 8 Invocateurs", "Élimine 8 Invocateurs dans la Zone 10", (int)TypeMonstre.Invocateur, 8, 1200));
            _toutesLesQuetes.Add(new Quete(id++, 10, "Tue 8 Chevaliers Noirs", "Élimine 8 Chevaliers Noirs dans la Zone 10", (int)TypeMonstre.ChevalierNoir, 8, 1500));
        }

        public List<Quete> ObtenirQuetesZone(int zone)
        {
            return _toutesLesQuetes.Where(q => q.Zone == zone).ToList();
        }

        public List<Quete> ObtenirToutesLesQuetes()
        {
            return _toutesLesQuetes;
        }
        
        public void ChargerProgression(Joueur j)
        {
            // Restaurer la progression des quêtes depuis le joueur
            foreach (var kvp in j.ProgressionQuetes)
            {
                var quete = _toutesLesQuetes.FirstOrDefault(q => q.Id == kvp.Key);
                if (quete != null)
                {
                    quete.QuantiteActuelle = kvp.Value.quantite;
                    quete.EstComplete = kvp.Value.complete;
                    quete.EstReclamee = kvp.Value.reclamee;
                }
            }
            
            // Marquer toutes les quêtes des zones complétées comme réclamées
            foreach (var zone in j.ZonesQuetesCompletes)
            {
                var quetesZone = ObtenirQuetesZone(zone);
                foreach (var quete in quetesZone)
                {
                    quete.QuantiteActuelle = quete.QuantiteRequise;
                    quete.EstComplete = true;
                    quete.EstReclamee = true;
                }
            }
        }
        
        public void SauvegarderProgression(Joueur j)
        {
            // Sauvegarder la progression de toutes les quêtes dans le joueur
            j.ProgressionQuetes.Clear();
            foreach (var quete in _toutesLesQuetes)
            {
                if (quete.QuantiteActuelle > 0 || quete.EstComplete || quete.EstReclamee)
                {
                    j.ProgressionQuetes[quete.Id] = (quete.QuantiteActuelle, quete.EstComplete, quete.EstReclamee);
                }
            }
        }

        public void VerifierProgression(Joueur j, TypeObjectifQuete type, string cible = "", int quantite = 1)
        {
            // Obtenir la zone débloquée (dernière zone dont toutes les quêtes sont complétées + 1)
            int zoneDebloquee = ObtenirZoneDebloquee(j);

            // Mettre à jour les quêtes de la zone débloquée
            var quetesActives = ObtenirQuetesZone(zoneDebloquee);

            foreach (var quete in quetesActives)
            {
                if (quete.EstComplete || quete.TypeObjectif != type)
                    continue;

                bool progression = false;

                switch (type)
                {
                    case TypeObjectifQuete.TuerMonstre:
                        // Cible contient maintenant l'ID du monstre sous forme de string
                        if (int.TryParse(cible, out int monstreId))
                        {
                            // Vérifier si c'est le monstre spécifique
                            if (quete.MonstreIdCible == monstreId)
                            {
                                progression = true;
                            }
                            // Vérifier si c'est un groupe de monstres
                            else if (quete.GroupeCible == GroupeMonstre.TousGargouilles)
                            {
                                // Accepter tous les types de Gargouilles
                                if (monstreId == (int)TypeMonstre.Gargouille || 
                                    monstreId == (int)TypeMonstre.FrereGargouilles || 
                                    monstreId == (int)TypeMonstre.ChefGargouilles)
                                {
                                    progression = true;
                                }
                            }
                        }
                        break;

                    case TypeObjectifQuete.AcheterPotion:
                    case TypeObjectifQuete.GagnerCombatFarm:
                    case TypeObjectifQuete.EquiperRarete:
                    case TypeObjectifQuete.VendreEquipement:
                    case TypeObjectifQuete.GagnerSansMourir:
                    case TypeObjectifQuete.ObtenirEquipement:
                        if (string.IsNullOrEmpty(quete.ObjectifCible) || quete.ObjectifCible == cible)
                        {
                            progression = true;
                        }
                        break;
                }

                if (progression)
                {
                    bool etaitComplete = quete.EstComplete;
                    quete.Progresser(quantite);

                    if (!etaitComplete && quete.EstComplete)
                    {
                        Console.WriteLine($"\n[!] Quête terminée : {quete.Titre}! Réclame ta récompense!");
                        System.Threading.Thread.Sleep(1500);
                    }
                    else if (!quete.EstComplete)
                    {
                        Console.WriteLine($"\n[+] Quête progressée : {quete.Titre} ({quete.QuantiteActuelle}/{quete.QuantiteRequise})");
                        System.Threading.Thread.Sleep(800);
                    }
                }
            }
        }

        public int ObtenirZoneDebloquee(Joueur j)
        {
            // Retourne la zone dont les quêtes sont accessibles
            for (int zone = 1; zone <= 10; zone++)
            {
                if (!ToutesQuetesZoneReclamees(zone))
                    return zone;
            }
            return 10; // Toutes les zones complétées
        }

        public bool ToutesQuetesZoneCompletes(int zone)
        {
            var quetes = ObtenirQuetesZone(zone);
            return quetes.All(q => q.EstComplete);
        }

        public bool ToutesQuetesZoneReclamees(int zone)
        {
            var quetes = ObtenirQuetesZone(zone);
            return quetes.All(q => q.EstReclamee);
        }

        public int CompterQuetesCompletesZone(int zone)
        {
            var quetes = ObtenirQuetesZone(zone);
            return quetes.Count(q => q.EstComplete);
        }

        public void ReclamerRecompense(Joueur j, Quete quete)
        {
            if (quete.EstComplete && !quete.EstReclamee)
            {
                j.Gold += quete.RecompenseOr;
                quete.EstReclamee = true;
                Console.WriteLine($"\n>>> +{quete.RecompenseOr} or!");
            }
        }

        public void ReclamerRecompenseZone(Joueur j, int zone)
        {
            if (ToutesQuetesZoneCompletes(zone) && !j.ZonesQuetesCompletes.Contains(zone))
            {
                j.ZonesQuetesCompletes.Add(zone);

                // Récompenses d'or selon la zone
                int or = zone switch
                {
                    1 => 100,
                    2 => 200,
                    3 => 300,
                    4 => 500,
                    5 => 700,
                    6 => 1000,
                    7 => 1500,
                    8 => 2000,
                    9 => 3000,
                    10 => 5000,
                    _ => 100
                };

                Console.WriteLine($"\n=== RÉCOMPENSE DE ZONE {zone} ===");
                Console.WriteLine($">>> +{or} or!");
                j.Gold += or;

                // Déterminer le type d'équipement selon la zone (cycle de 3)
                // Zone 1, 4, 7, 10: Arme
                // Zone 2, 5, 8: Armure
                // Zone 3, 6, 9: Accessoire
                TypeEquipement type = ((zone - 1) % 3) switch
                {
                    0 => TypeEquipement.Arme,      // Zones 1, 4, 7, 10
                    1 => TypeEquipement.Armure,    // Zones 2, 5, 8
                    2 => TypeEquipement.Accessoire, // Zones 3, 6, 9
                    _ => TypeEquipement.Arme
                };

                // Déterminer la rareté selon la zone
                // Zones 1-3: Rare
                // Zones 4-6: Épique
                // Zones 7-9: Légendaire
                // Zone 10: Légendaire (arme)
                Rarete rarete = zone switch
                {
                    1 or 2 or 3 => Rarete.Rare,
                    4 or 5 or 6 => Rarete.Epique,
                    _ => Rarete.Legendaire
                };

                // Créer l'équipement
                Equipement eq = CreerEquipementPourClasse(j.ClasseId, rarete, j.Niveau, type);
                j.Inventaire.Add(eq);
                Console.WriteLine($">>> {eq.Nom} [{eq.GetCouleurRarete()}] ajouté à l'inventaire!");

                Console.WriteLine("\nAppuie pour continuer...");
                Console.ReadKey(true);
            }
        }

        private Equipement CreerEquipementPourClasse(int classeId, Rarete rarete, int niveau, TypeEquipement type)
        {
            // Créer un équipement adapté à la classe
            string nom = "";
            
            if (type == TypeEquipement.Arme)
            {
                nom = classeId switch
                {
                    1 => rarete switch { Rarete.Rare => "Épée d'acier", Rarete.Epique => "Lame de feu", Rarete.Legendaire => "Excalibur", _ => "Épée rouillée" },
                    2 => rarete switch { Rarete.Rare => "Bâton runique", Rarete.Epique => "Sceptre arcanique", Rarete.Legendaire => "Bâton des anciens", _ => "Bâton de bois" },
                    3 => rarete switch { Rarete.Rare => "Dague acérée", Rarete.Epique => "Dague de l'ombre", Rarete.Legendaire => "Croc de la mort", _ => "Dague émoussée" },
                    4 => rarete switch { Rarete.Rare => "Arc composite", Rarete.Epique => "Arc elfique", Rarete.Legendaire => "Arc du destin", _ => "Arc simple" },
                    _ => "Épée rouillée"
                };
            }
            else if (type == TypeEquipement.Armure)
            {
                nom = classeId switch
                {
                    1 => rarete switch { Rarete.Rare => "Armure de mailles", Rarete.Epique => "Armure de plates", Rarete.Legendaire => "Armure divine", _ => "Armure de cuir" },
                    2 => rarete switch { Rarete.Rare => "Robe enchantée", Rarete.Epique => "Robe du mage", Rarete.Legendaire => "Robe de l'archimage", _ => "Robe simple" },
                    3 => rarete switch { Rarete.Rare => "Tunique renforcée", Rarete.Epique => "Tunique de l'ombre", Rarete.Legendaire => "Tunique immortelle", _ => "Tunique usée" },
                    4 => rarete switch { Rarete.Rare => "Plastron d'acier", Rarete.Epique => "Plastron draconique", Rarete.Legendaire => "Plastron du titan", _ => "Plastron léger" },
                    _ => "Armure de cuir"
                };
            }
            else // Accessoire
            {
                nom = classeId switch
                {
                    1 => rarete switch { Rarete.Rare => "Anneau d'argent", Rarete.Epique => "Anneau d'or", Rarete.Legendaire => "Anneau unique", _ => "Anneau de cuivre" },
                    2 => rarete switch { Rarete.Rare => "Amulette protectrice", Rarete.Epique => "Amulette du gardien", Rarete.Legendaire => "Amulette des dieux", _ => "Amulette simple" },
                    3 => rarete switch { Rarete.Rare => "Bracelet runique", Rarete.Epique => "Bracelet mystique", Rarete.Legendaire => "Bracelet éternel", _ => "Bracelet de fer" },
                    4 => rarete switch { Rarete.Rare => "Bague enchantée", Rarete.Epique => "Bague du pouvoir", Rarete.Legendaire => "Bague du destin", _ => "Bague ternie" },
                    _ => "Anneau de cuivre"
                };
            }

            // Calculer les stats
            int multiplicateur = rarete switch
            {
                Rarete.Commun => 1,
                Rarete.Rare => 2,
                Rarete.Epique => 3,
                Rarete.Legendaire => 5,
                _ => 1
            };

            int bonusDegats = 0;
            int bonusPV = 0;
            int bonusDefense = 0;
            int chanceCritique = 0;
            int chanceReduction = 0;
            int bonusChanceDrop = 0;
            EffetAccessoire effetSpecial = EffetAccessoire.Aucun;

            if (type == TypeEquipement.Arme)
            {
                bonusDegats = (3 + niveau / 5) * multiplicateur;
                
                // Bonus de classe
                int bonusClasse = rarete switch
                {
                    Rarete.Commun => 2,
                    Rarete.Rare => 3,
                    Rarete.Epique => 5,
                    Rarete.Legendaire => 8,
                    _ => 0
                };
                bonusDegats += bonusClasse;

                if (rarete == Rarete.Epique)
                    chanceCritique = 15;
                else if (rarete == Rarete.Legendaire)
                    chanceCritique = 25;
            }
            else if (type == TypeEquipement.Armure)
            {
                bonusPV = (10 + niveau / 2) * multiplicateur;
                bonusDefense = (2 + niveau / 10) * multiplicateur;
                
                // Bonus de classe
                int bonusClasse = rarete switch
                {
                    Rarete.Commun => 1,
                    Rarete.Rare => 2,
                    Rarete.Epique => 3,
                    Rarete.Legendaire => 5,
                    _ => 0
                };
                bonusDefense += bonusClasse;

                if (rarete == Rarete.Epique)
                    chanceReduction = 20;
                else if (rarete == Rarete.Legendaire)
                    chanceReduction = 30;
            }
            else // Accessoire
            {
                bonusDegats = (2 + niveau / 8) * multiplicateur;
                bonusPV = (5 + niveau / 4) * multiplicateur;
                bonusDefense = (1 + niveau / 15) * multiplicateur;

                // Effet spécial pour Épique/Légendaire
                if (rarete == Rarete.Epique || rarete == Rarete.Legendaire)
                {
                    effetSpecial = classeId switch
                    {
                        1 => EffetAccessoire.RageGuerrier,      // Anneau = Guerrier
                        2 => EffetAccessoire.RegenerationMage,  // Amulette = Mage
                        3 => EffetAccessoire.TueurAssassin,     // Bracelet = Assassin
                        4 => EffetAccessoire.VampirismArcher,   // Bague = Archer
                        _ => EffetAccessoire.Aucun
                    };
                }
            }

            return new Equipement
            {
                Nom = nom,
                Type = type,
                Rarete = rarete,
                BonusDegats = bonusDegats,
                BonusPV = bonusPV,
                BonusDefense = bonusDefense,
                NiveauRequis = niveau,
                ChanceCritique = chanceCritique,
                ChanceReduction = chanceReduction,
                EffetSpecial = effetSpecial,
                BonusChanceDrop = bonusChanceDrop
            };
        }
    }
}
