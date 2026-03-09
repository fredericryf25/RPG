using System;
using System.Collections.Generic;
using RPGConsoleV16.Models;

namespace RPGConsoleV16.Factories
{
    public class EquipementFactory
    {
        private readonly Random _rnd;

        // Noms d'équipements par type et rareté
        private readonly Dictionary<TypeEquipement, Dictionary<Rarete, string[]>> _noms = new()
        {
            {
                TypeEquipement.Arme, new Dictionary<Rarete, string[]>
                {
                    { Rarete.Commun, new[] { "Épée rouillée", "Dague émoussée", "Bâton de bois", "Arc simple" } },
                    { Rarete.Rare, new[] { "Épée d'acier", "Dague acérée", "Bâton runique", "Arc composite" } },
                    { Rarete.Epique, new[] { "Lame de feu", "Dague de l'ombre", "Sceptre arcanique", "Arc elfique" } },
                    { Rarete.Legendaire, new[] { "Excalibur", "Croc de la mort", "Bâton des anciens", "Arc du destin" } }
                }
            },
            {
                TypeEquipement.Armure, new Dictionary<Rarete, string[]>
                {
                    { Rarete.Commun, new[] { "Armure de cuir", "Robe simple", "Tunique usée", "Plastron léger" } },
                    { Rarete.Rare, new[] { "Armure de mailles", "Robe enchantée", "Tunique renforcée", "Plastron d'acier" } },
                    { Rarete.Epique, new[] { "Armure de plates", "Robe du mage", "Tunique de l'ombre", "Plastron draconique" } },
                    { Rarete.Legendaire, new[] { "Armure divine", "Robe de l'archimage", "Tunique immortelle", "Plastron du titan" } }
                }
            },
            {
                TypeEquipement.Accessoire, new Dictionary<Rarete, string[]>
                {
                    { Rarete.Commun, new[] { "Anneau de cuivre", "Amulette simple", "Bracelet de fer", "Bague ternie" } },
                    { Rarete.Rare, new[] { "Anneau d'argent", "Amulette protectrice", "Bracelet runique", "Bague enchantée" } },
                    { Rarete.Epique, new[] { "Anneau d'or", "Amulette du gardien", "Bracelet mystique", "Bague du pouvoir", "Talisman de la fortune" } },
                    { Rarete.Legendaire, new[] { "Anneau unique", "Amulette des dieux", "Bracelet éternel", "Bague du destin", "Talisman du collectionneur" } }
                }
            }
        };

        public EquipementFactory(Random rnd)
        {
            _rnd = rnd;
        }

        /// <summary>
        /// Génère un équipement aléatoire basé sur le niveau du joueur et la zone
        /// </summary>
        /// <param name="niveauJoueur">Niveau du joueur</param>
        /// <param name="xpMonstre">XP donnée par le monstre (détermine la chance de drop)</param>
        /// <param name="zone">Zone actuelle (détermine la rareté)</param>
        /// <param name="classeId">ID de la classe du joueur (pour accessoires uniques)</param>
        /// <param name="bonusDrop">Bonus de chance de drop (Talisman)</param>
        /// <returns>Un équipement ou null si pas de drop</returns>
        public Equipement GenererEquipement(int niveauJoueur, int xpMonstre, int zone, int classeId = 1, int bonusDrop = 0)
        {
            // Déterminer la chance de drop basée sur la force du monstre
            int chanceDrop = DeterminerChanceDrop(xpMonstre);
            
            // Appliquer le bonus de drop du Talisman
            chanceDrop += bonusDrop;
            
            if (_rnd.Next(100) >= chanceDrop)
                return null; // Pas de drop
            
            // Déterminer la rareté basée sur la zone
            Rarete rarete = DeterminerRarete(zone);
            
            // Choisir un type d'équipement aléatoire
            TypeEquipement type = (TypeEquipement)_rnd.Next(3);
            
            // Créer l'équipement
            return CreerEquipement(type, rarete, niveauJoueur, classeId);
        }

        private int DeterminerChanceDrop(int xpMonstre)
        {
            // Monstres faibles (< 60 XP): 10% de chance
            if (xpMonstre < 60)
                return 10;
            
            // Boss/MiniBoss (>= 150 XP): 25% de chance
            if (xpMonstre >= 150)
                return 25;
            
            // Monstres normaux: 15% de chance
            return 15;
        }

        private Rarete DeterminerRarete(int zone)
        {
            int roll = _rnd.Next(100);
            
            return zone switch
            {
                // Zone 1 - Terres des Débutants: Principalement Commun
                1 => roll < 1 ? Rarete.Legendaire : roll < 5 ? Rarete.Epique : roll < 20 ? Rarete.Rare : Rarete.Commun,
                // 1% Légendaire, 4% Épique, 15% Rare, 80% Commun
                
                // Zone 2 - Forêt Sombre: Plus de Rares
                2 => roll < 2 ? Rarete.Legendaire : roll < 10 ? Rarete.Epique : roll < 35 ? Rarete.Rare : Rarete.Commun,
                // 2% Légendaire, 8% Épique, 25% Rare, 65% Commun
                
                // Zone 3 - Montagnes Rocheuses: Équilibré
                3 => roll < 3 ? Rarete.Legendaire : roll < 15 ? Rarete.Epique : roll < 45 ? Rarete.Rare : Rarete.Commun,
                // 3% Légendaire, 12% Épique, 30% Rare, 55% Commun
                
                // Zone 4 - Désert Maudit: Plus d'Épiques
                4 => roll < 5 ? Rarete.Legendaire : roll < 25 ? Rarete.Epique : roll < 60 ? Rarete.Rare : Rarete.Commun,
                // 5% Légendaire, 20% Épique, 35% Rare, 40% Commun
                
                // Zone 5 - Crypte Hantée: Encore plus d'Épiques
                5 => roll < 7 ? Rarete.Legendaire : roll < 30 ? Rarete.Epique : roll < 65 ? Rarete.Rare : Rarete.Commun,
                // 7% Légendaire, 23% Épique, 35% Rare, 35% Commun
                
                // Zone 6 - Volcan Ardent: Beaucoup d'Épiques
                6 => roll < 10 ? Rarete.Legendaire : roll < 35 ? Rarete.Epique : roll < 70 ? Rarete.Rare : Rarete.Commun,
                // 10% Légendaire, 25% Épique, 35% Rare, 30% Commun
                
                // Zone 7 - Toundra Glacée: Très bonnes chances
                7 => roll < 12 ? Rarete.Legendaire : roll < 40 ? Rarete.Epique : roll < 72 ? Rarete.Rare : Rarete.Commun,
                // 12% Légendaire, 28% Épique, 32% Rare, 28% Commun
                
                // Zone 8 - Ruines Anciennes: Excellentes chances
                8 => roll < 15 ? Rarete.Legendaire : roll < 45 ? Rarete.Epique : roll < 75 ? Rarete.Rare : Rarete.Commun,
                // 15% Légendaire, 30% Épique, 30% Rare, 25% Commun
                
                // Zone 9 - Abysses Profonds: Presque que du bon
                9 => roll < 18 ? Rarete.Legendaire : roll < 50 ? Rarete.Epique : roll < 78 ? Rarete.Rare : Rarete.Commun,
                // 18% Légendaire, 32% Épique, 28% Rare, 22% Commun
                
                // Zone 10+ - Royaume des Ténèbres: Le meilleur loot
                _ => roll < 22 ? Rarete.Legendaire : roll < 57 ? Rarete.Epique : roll < 83 ? Rarete.Rare : Rarete.Commun,
                // 22% Légendaire, 35% Épique, 26% Rare, 17% Commun
            };
        }

        private Equipement CreerEquipement(TypeEquipement type, Rarete rarete, int niveauJoueur, int classeId)
        {
            // Choisir un nom aléatoire
            string[] nomsDisponibles = _noms[type][rarete];
            string nom = nomsDisponibles[_rnd.Next(nomsDisponibles.Length)];
            
            // Niveau requis = niveau du joueur (pas de variation)
            int niveauRequis = niveauJoueur;
            
            // STATS FIXES PAR RARETÉ
            int bonusDegats = 0;
            int bonusPV = 0;
            int bonusDefense = 0;
            int chanceCritique = 0;
            int chanceReduction = 0;
            EffetAccessoire effetSpecial = EffetAccessoire.Aucun;
            
            // Bonus basés sur le type d'équipement et la rareté
            switch (type)
            {
                case TypeEquipement.Arme:
                    bonusDegats = rarete switch
                    {
                        Rarete.Commun => 50,
                        Rarete.Rare => 100,
                        Rarete.Epique => 200,
                        Rarete.Legendaire => 400,
                        _ => 50
                    };
                    
                    // Critique uniquement pour Épique et Légendaire
                    if (rarete == Rarete.Epique)
                        chanceCritique = 15;
                    else if (rarete == Rarete.Legendaire)
                        chanceCritique = 25;
                    break;
                    
                case TypeEquipement.Armure:
                    (bonusPV, bonusDefense, chanceReduction) = rarete switch
                    {
                        Rarete.Commun => (100, 10, 0),
                        Rarete.Rare => (250, 25, 0),
                        Rarete.Epique => (500, 50, 15),
                        Rarete.Legendaire => (1000, 100, 25),
                        _ => (100, 10, 0)
                    };
                    break;
                    
                case TypeEquipement.Accessoire:
                    (bonusDegats, bonusPV, bonusDefense) = rarete switch
                    {
                        Rarete.Commun => (30, 50, 5),
                        Rarete.Rare => (60, 100, 10),
                        Rarete.Epique => (120, 200, 20),
                        Rarete.Legendaire => (250, 400, 40),
                        _ => (30, 50, 5)
                    };
                    
                    // Effet spécial uniquement pour Épique et Légendaire
                    if (rarete == Rarete.Epique || rarete == Rarete.Legendaire)
                    {
                        // Talisman: Effet universel (augmente les drops)
                        if (nom.Contains("Talisman"))
                            effetSpecial = EffetAccessoire.ChanceDrop;
                        // Déterminer l'effet selon le nom de l'accessoire
                        else if (nom.Contains("Anneau"))
                            effetSpecial = EffetAccessoire.RageGuerrier;      // Anneau = Guerrier
                        else if (nom.Contains("Amulette"))
                            effetSpecial = EffetAccessoire.RegenerationMage;  // Amulette = Mage
                        else if (nom.Contains("Bracelet"))
                            effetSpecial = EffetAccessoire.TueurAssassin;     // Bracelet = Assassin
                        else if (nom.Contains("Bague"))
                            effetSpecial = EffetAccessoire.VampirismArcher;   // Bague = Archer
                    }
                    break;
            }
            
            // Bonus de drop pour Talisman
            int bonusChanceDrop = 0;
            if (nom.Contains("Talisman"))
            {
                bonusChanceDrop = rarete switch
                {
                    Rarete.Epique => 10,      // +10% de chance de drop
                    Rarete.Legendaire => 15,  // +15% de chance de drop
                    _ => 0
                };
            }
            
            return new Equipement
            {
                Nom = nom,
                Type = type,
                Rarete = rarete,
                BonusDegats = bonusDegats,
                BonusPV = bonusPV,
                BonusDefense = bonusDefense,
                NiveauRequis = niveauRequis,
                ChanceCritique = chanceCritique,
                ChanceReduction = chanceReduction,
                EffetSpecial = effetSpecial,
                BonusChanceDrop = bonusChanceDrop
            };
        }
        
        /// <summary>
        /// Génère un équipement pour la boutique selon la zone
        /// </summary>
        public Equipement GenererEquipementBoutique(int zone, int classeId)
        {
            // Déterminer le niveau de l'équipement selon la zone
            int niveauMin = Math.Max(1, (zone - 1) * 8);
            int niveauMax = zone * 8 + 2;
            int niveau = _rnd.Next(niveauMin, niveauMax + 1);
            
            // Déterminer la rareté selon la zone
            Rarete rarete = DeterminerRareteBoutique(zone);
            
            // Choisir un type d'équipement aléatoire
            TypeEquipement type = (TypeEquipement)_rnd.Next(3);
            
            // Créer l'équipement
            return CreerEquipement(type, rarete, niveau, classeId);
        }

        /// <summary>
        /// Détermine la rareté des équipements en boutique selon la zone
        /// </summary>
        private Rarete DeterminerRareteBoutique(int zone)
        {
            int roll = _rnd.Next(100);
            
            return zone switch
            {
                1 => roll < 1 ? Rarete.Legendaire : roll < 5 ? Rarete.Epique : roll < 30 ? Rarete.Rare : Rarete.Commun,
                2 => roll < 2 ? Rarete.Legendaire : roll < 12 ? Rarete.Epique : roll < 40 ? Rarete.Rare : Rarete.Commun,
                3 => roll < 5 ? Rarete.Legendaire : roll < 20 ? Rarete.Epique : roll < 50 ? Rarete.Rare : Rarete.Commun,
                4 => roll < 7 ? Rarete.Legendaire : roll < 25 ? Rarete.Epique : roll < 55 ? Rarete.Rare : Rarete.Commun,
                5 => roll < 10 ? Rarete.Legendaire : roll < 30 ? Rarete.Epique : roll < 60 ? Rarete.Rare : Rarete.Commun,
                6 => roll < 12 ? Rarete.Legendaire : roll < 35 ? Rarete.Epique : roll < 65 ? Rarete.Rare : Rarete.Commun,
                7 => roll < 15 ? Rarete.Legendaire : roll < 40 ? Rarete.Epique : roll < 70 ? Rarete.Rare : Rarete.Commun,
                8 => roll < 17 ? Rarete.Legendaire : roll < 45 ? Rarete.Epique : roll < 75 ? Rarete.Rare : Rarete.Commun,
                9 => roll < 22 ? Rarete.Legendaire : roll < 52 ? Rarete.Epique : roll < 80 ? Rarete.Rare : Rarete.Commun,
                _ => roll < 25 ? Rarete.Legendaire : roll < 60 ? Rarete.Epique : roll < 85 ? Rarete.Rare : Rarete.Commun, // Zone 10+
            };
        }

        /// <summary>
        /// Calcule le prix d'un équipement pour la boutique
        /// </summary>
        public int CalculerPrixBoutique(Equipement eq, int zone)
        {
            // Calculer les bonus totaux
            int bonusStats = eq.BonusDegats + eq.BonusPV + eq.BonusDefense;
            
            // Prix de base
            int prixBase = eq.NiveauRequis * 10 + bonusStats * 5;
            
            // Multiplicateur de rareté
            double multRarete = eq.Rarete switch
            {
                Rarete.Commun => 1.0,
                Rarete.Rare => 2.5,
                Rarete.Epique => 5.0,
                Rarete.Legendaire => 10.0,
                _ => 1.0
            };
            
            // Multiplicateur de zone
            double multZone = zone switch
            {
                1 => 0.6,
                2 => 0.8,
                3 => 1.0,
                4 => 1.2,
                5 => 1.4,
                6 => 1.6,
                7 => 1.8,
                8 => 2.0,
                9 => 2.3,
                _ => 2.5 // Zone 10+
            };
            
            return (int)(prixBase * multRarete * multZone);
        }

        /// <summary>
        /// Calcule le prix de revente d'un équipement (30% du prix d'achat)
        /// </summary>
        public int CalculerPrixRevente(Equipement eq)
        {
            // Estimer le prix d'achat moyen (zone 5 comme référence)
            int prixEstime = CalculerPrixBoutique(eq, 5);
            return (int)(prixEstime * 0.3);
        }
    }
}
