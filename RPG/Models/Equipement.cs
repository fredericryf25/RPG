using System;

namespace RPGConsoleV16.Models
{
    public enum TypeEquipement
    {
        Arme,
        Armure,
        Accessoire
    }

    public enum Rarete
    {
        Commun,
        Rare,
        Epique,
        Legendaire
    }

    public enum EffetAccessoire
    {
        Aucun,
        RageGuerrier,      // Guerrier: Plus de dégâts quand PV bas
        RegenerationMage,  // Mage: Régénération passive
        TueurAssassin,     // Assassin: Bonus ATK après kill
        VampirismArcher,   // Archer: Se soigne sur saignement
        ChanceDrop         // Universel: Augmente les chances de drop
    }

    public class Equipement
    {
        public string Nom { get; set; }
        public TypeEquipement Type { get; set; }
        public Rarete Rarete { get; set; }
        public int BonusDegats { get; set; }
        public int BonusPV { get; set; }
        public int BonusDefense { get; set; }
        public int NiveauRequis { get; set; }
        
        // Effets spéciaux pour Épique/Légendaire
        public int ChanceCritique { get; set; } = 0;        // Pour armes
        public int ChanceReduction { get; set; } = 0;       // Pour armures
        public EffetAccessoire EffetSpecial { get; set; } = EffetAccessoire.Aucun; // Pour accessoires
        public int BonusChanceDrop { get; set; } = 0;       // Pour Talisman (Épique: +10%, Légendaire: +15%)

        public string GetCouleurRarete()
        {
            return Rarete switch
            {
                Rarete.Commun => "COMMUN",
                Rarete.Rare => "RARE",
                Rarete.Epique => "ÉPIQUE",
                Rarete.Legendaire => "LÉGENDAIRE",
                _ => "COMMUN"
            };
        }

        public string AfficherStats()
        {
            string stats = $"[{GetCouleurRarete()}] {Nom}\n";
            stats += $"Type: {Type}\n";
            
            // Afficher la classe correspondante avec bonus
            string classeCorrespondante = GetClasseCorrespondante();
            if (!string.IsNullOrEmpty(classeCorrespondante))
            {
                string bonusClasse = GetBonusClasseTexte();
                stats += $"Classe: {classeCorrespondante}";
                if (!string.IsNullOrEmpty(bonusClasse))
                    stats += $" ({bonusClasse})";
                stats += "\n";
            }
            
            stats += "Bonus:\n";
            if (BonusDegats > 0) stats += $"  +{BonusDegats} Dégâts\n";
            if (BonusPV > 0) stats += $"  +{BonusPV} PV Max\n";
            if (BonusDefense > 0) stats += $"  +{BonusDefense} Défense\n";
            
            // Afficher les effets spéciaux
            if (ChanceCritique > 0)
                stats += $"  >> {ChanceCritique}% chance de coup critique (x2 dégâts)\n";
            
            if (ChanceReduction > 0)
                stats += $"  >> {ChanceReduction}% chance de réduire les dégâts de 25%\n";
            
            if (EffetSpecial != EffetAccessoire.Aucun)
            {
                stats += "  >> Effet spécial: ";
                stats += EffetSpecial switch
                {
                    EffetAccessoire.RageGuerrier => Rarete == Rarete.Legendaire
                        ? "Rage du guerrier (+1% dégâts par 1% PV perdu sous 50% PV, max +50%)\n"
                        : "Rage du guerrier (+1% dégâts par 2% PV perdu, max +50%)\n",
                    EffetAccessoire.RegenerationMage => Rarete == Rarete.Legendaire
                        ? "Régénération magique (5% PV max par tour)\n"
                        : "Régénération magique (3% PV max par tour)\n",
                    EffetAccessoire.TueurAssassin => Rarete == Rarete.Legendaire 
                        ? "Instinct du tueur (+50 ATK par kill, durée du combat)\n"
                        : "Instinct du tueur (+25 ATK par kill, durée du combat)\n",
                    EffetAccessoire.VampirismArcher => Rarete == Rarete.Legendaire
                        ? "Vampirisme (25% vol de vie SI ennemi saigne)\n"
                        : "Vampirisme (15% vol de vie SI ennemi saigne)\n",
                    EffetAccessoire.ChanceDrop => $"Chance du collectionneur (+{BonusChanceDrop}% drops)\n",
                    _ => "Inconnu\n"
                };
            }
            
            return stats;
        }
        
        /// <summary>
        /// Retourne le texte du bonus de classe selon le type et la rareté
        /// </summary>
        public string GetBonusClasseTexte()
        {
            if (Type == TypeEquipement.Arme)
            {
                int bonus = Rarete switch
                {
                    Rarete.Commun => 2,
                    Rarete.Rare => 3,
                    Rarete.Epique => 5,
                    Rarete.Legendaire => 8,
                    _ => 0
                };
                return $"+{bonus} ATK";
            }
            else if (Type == TypeEquipement.Armure)
            {
                int bonus = Rarete switch
                {
                    Rarete.Commun => 1,
                    Rarete.Rare => 2,
                    Rarete.Epique => 3,
                    Rarete.Legendaire => 5,
                    _ => 0
                };
                return $"+{bonus} DEF";
            }
            
            return "";
        }
        
        /// <summary>
        /// Retourne le nom de la classe correspondante à cet équipement
        /// </summary>
        public string GetClasseCorrespondante()
        {
            // Guerrier: Épées, Armures, Anneaux
            if (Nom.Contains("Épée") || Nom.Contains("Excalibur") || 
                Nom.Contains("Armure") || Nom.Contains("Anneau"))
                return "Guerrier";
            
            // Mage: Bâtons, Robes, Amulettes
            if (Nom.Contains("Bâton") || Nom.Contains("Sceptre") || 
                Nom.Contains("Robe") || Nom.Contains("Amulette"))
                return "Mage";
            
            // Assassin: Dagnes, Tuniques, Bracelets
            if (Nom.Contains("Dague") || Nom.Contains("Croc") || 
                Nom.Contains("Tunique") || Nom.Contains("Bracelet"))
                return "Assassin";
            
            // Archer: Arcs, Plastrons, Bagues
            if (Nom.Contains("Arc") || Nom.Contains("Plastron") || 
                Nom.Contains("Bague"))
                return "Archer";
            
            // Talisman: Universel (toutes classes)
            if (Nom.Contains("Talisman"))
                return "Universel";
            
            return ""; // Aucune classe spécifique
        }
    }
}
