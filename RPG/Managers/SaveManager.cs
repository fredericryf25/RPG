using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using RPGConsoleV16.Models;
using RPGConsoleV16.Factories;

namespace RPGConsoleV16.Managers
{
    public class SaveManager
    {
        private readonly string[] _saveFiles = { "save1.txt", "save2.txt", "save3.txt", "save4.txt", "save5.txt" };
        private int _lastSaveSlot = -1;
        private readonly JoueurFactory _joueurFactory;

        public SaveManager(JoueurFactory joueurFactory)
        {
            _joueurFactory = joueurFactory;
        }

        public void AfficherSlots()
        {
            for (int i = 0; i < 5; i++)
            {
                if (File.Exists(_saveFiles[i]))
                {
                    string[] d = File.ReadAllLines(_saveFiles[i]);
                    // Vérifier le format de sauvegarde
                    int nomIndex = 13; // Nouveau format avec équipements
                    if (d.Length <= 13)
                    {
                        // Ancien format
                        nomIndex = d.Length > 11 ? 12 : 10;
                    }
                    
                    if (nomIndex < d.Length)
                        Console.WriteLine($"{i + 1}. {d[nomIndex]}");
                    else
                        Console.WriteLine($"{i + 1}. Sauvegarde corrompue");
                }
                else
                {
                    Console.WriteLine($"{i + 1}. [Vide]");
                }
            }
        }

        public Joueur Charger(int slot)
        {
            _lastSaveSlot = slot;

            if (!File.Exists(_saveFiles[slot]))
            {
                Console.WriteLine(">>> Slot vide !");
                Console.ReadKey(true);
                return null;
            }

            string[] data = File.ReadAllLines(_saveFiles[slot]);
            Joueur j = _joueurFactory.Creer(int.Parse(data[0]));
            j.Difficulte = int.Parse(data[1]);
            j.Niveau = int.Parse(data[2]);
            j.XP = int.Parse(data[3]);
            
            // Gérer les anciennes sauvegardes (sans VieMaxBase)
            if (data.Length > 11)
            {
                // Nouvelle sauvegarde avec VieMaxBase, Zone, PeutChangerZone
                j.VieMaxBase = int.Parse(data[4]);
                j.VieMax = int.Parse(data[4]);
                j.Vie = int.Parse(data[5]);
                j.DegatsBase = int.Parse(data[6]);
                j.PotionsSoin = int.Parse(data[7]);
                j.PotionsRage = int.Parse(data[8]);
                j.Gold = int.Parse(data[9]);
                j.Zone = int.Parse(data[10]);
                j.PeutChangerZone = bool.Parse(data[11]);
                
                // Charger BonusATKTemporaire si disponible
                if (data.Length > 12 && int.TryParse(data[12], out int bonusATK))
                {
                    j.BonusATKTemporaire = bonusATK;
                }
                
                // Charger les équipements si disponibles (à partir de la ligne 14)
                int nomIndex = 13;
                if (data.Length > nomIndex + 3)
                {
                    // Équipements équipés
                    j.ArmeEquipee = DeserialiserEquipement(data[nomIndex + 1]);
                    j.ArmureEquipee = DeserialiserEquipement(data[nomIndex + 2]);
                    j.AccessoireEquipe = DeserialiserEquipement(data[nomIndex + 3]);
                    
                    // Inventaire
                    if (data.Length > nomIndex + 4 && int.TryParse(data[nomIndex + 4], out int nbEquipements))
                    {
                        j.Inventaire.Clear();
                        int inventaireStartIndex = nomIndex + 5;
                        for (int i = 0; i < nbEquipements && inventaireStartIndex + i < data.Length; i++)
                        {
                            var eq = DeserialiserEquipement(data[inventaireStartIndex + i]);
                            if (eq != null)
                                j.Inventaire.Add(eq);
                        }
                        
                        // Charger les zones de quêtes complétées (si disponible)
                        int questesIndex = inventaireStartIndex + nbEquipements;
                        if (data.Length > questesIndex && int.TryParse(data[questesIndex], out int nbZonesCompletes))
                        {
                            j.ZonesQuetesCompletes.Clear();
                            for (int i = 0; i < nbZonesCompletes && questesIndex + 1 + i < data.Length; i++)
                            {
                                if (int.TryParse(data[questesIndex + 1 + i], out int zone))
                                    j.ZonesQuetesCompletes.Add(zone);
                            }
                            
                            // Charger le compteur de combats consécutifs (si disponible)
                            int combatsIndex = questesIndex + 1 + nbZonesCompletes;
                            if (data.Length > combatsIndex && int.TryParse(data[combatsIndex], out int combatsConsecutifs))
                            {
                                j.CombatsConsecutifsSansMourir = combatsConsecutifs;
                                
                                // Charger la progression des quêtes (si disponible)
                                int progressionIndex = combatsIndex + 1;
                                if (data.Length > progressionIndex && int.TryParse(data[progressionIndex], out int nbQuetes))
                                {
                                    j.ProgressionQuetes.Clear();
                                    for (int i = 0; i < nbQuetes && progressionIndex + 1 + i < data.Length; i++)
                                    {
                                        string[] parts = data[progressionIndex + 1 + i].Split('|');
                                        if (parts.Length == 4 && 
                                            int.TryParse(parts[0], out int queteId) &&
                                            int.TryParse(parts[1], out int quantite) &&
                                            bool.TryParse(parts[2], out bool complete) &&
                                            bool.TryParse(parts[3], out bool reclamee))
                                        {
                                            j.ProgressionQuetes[queteId] = (quantite, complete, reclamee);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                // Ancienne sauvegarde (sans Zone)
                j.VieMaxBase = int.Parse(data[4]);
                j.VieMax = int.Parse(data[4]);
                j.Vie = int.Parse(data[5]);
                j.DegatsBase = int.Parse(data[6]);
                j.PotionsSoin = int.Parse(data[7]);
                j.PotionsRage = int.Parse(data[8]);
                j.Gold = int.Parse(data[9]);
                j.Zone = 1; // Par défaut Zone 1
                j.PeutChangerZone = false;
            }
            
            // Recalculer les stats de base si nécessaire (pour les anciennes sauvegardes)
            RecalculerStatsBase(j);
            
            j.Recalculer();

            return j;
        }

        public void Sauvegarder(Joueur j, int slot, string nom)
        {
            _lastSaveSlot = slot;

            List<string> lignes = new List<string>
            {
                j.ClasseId.ToString(),
                j.Difficulte.ToString(),
                j.Niveau.ToString(),
                j.XP.ToString(),
                j.VieMaxBase.ToString(),
                j.Vie.ToString(),
                j.DegatsBase.ToString(),
                j.PotionsSoin.ToString(),
                j.PotionsRage.ToString(),
                j.Gold.ToString(),
                j.Zone.ToString(),
                j.PeutChangerZone.ToString(),
                j.BonusATKTemporaire.ToString(),
                nom
            };

            // Sauvegarder les équipements équipés (3 lignes)
            lignes.Add(SerialiserEquipement(j.ArmeEquipee));
            lignes.Add(SerialiserEquipement(j.ArmureEquipee));
            lignes.Add(SerialiserEquipement(j.AccessoireEquipe));

            // Sauvegarder l'inventaire
            lignes.Add(j.Inventaire.Count.ToString());
            foreach (var eq in j.Inventaire)
            {
                lignes.Add(SerialiserEquipement(eq));
            }
            
            // Sauvegarder les zones de quêtes complétées
            lignes.Add(j.ZonesQuetesCompletes.Count.ToString());
            foreach (var zone in j.ZonesQuetesCompletes)
            {
                lignes.Add(zone.ToString());
            }
            
            // Sauvegarder le compteur de combats consécutifs
            lignes.Add(j.CombatsConsecutifsSansMourir.ToString());
            
            // Sauvegarder la progression des quêtes
            lignes.Add(j.ProgressionQuetes.Count.ToString());
            foreach (var kvp in j.ProgressionQuetes)
            {
                lignes.Add($"{kvp.Key}|{kvp.Value.quantite}|{kvp.Value.complete}|{kvp.Value.reclamee}");
            }

            File.WriteAllLines(_saveFiles[slot], lignes);

            Console.WriteLine(">>> Sauvegarde réussie !");
            Console.ReadKey(true);
        }

        private string SerialiserEquipement(Equipement eq)
        {
            if (eq == null)
                return "NULL";

            return $"{eq.Nom}|{(int)eq.Type}|{(int)eq.Rarete}|{eq.BonusDegats}|{eq.BonusPV}|{eq.BonusDefense}|{eq.NiveauRequis}|{eq.ChanceCritique}|{eq.ChanceReduction}|{(int)eq.EffetSpecial}|{eq.BonusChanceDrop}";
        }

        private Equipement DeserialiserEquipement(string data)
        {
            if (data == "NULL" || string.IsNullOrEmpty(data))
                return null;

            string[] parts = data.Split('|');
            if (parts.Length < 10)
                return null;

            return new Equipement
            {
                Nom = parts[0],
                Type = (TypeEquipement)int.Parse(parts[1]),
                Rarete = (Rarete)int.Parse(parts[2]),
                BonusDegats = int.Parse(parts[3]),
                BonusPV = int.Parse(parts[4]),
                BonusDefense = int.Parse(parts[5]),
                NiveauRequis = int.Parse(parts[6]),
                ChanceCritique = int.Parse(parts[7]),
                ChanceReduction = int.Parse(parts[8]),
                EffetSpecial = (EffetAccessoire)int.Parse(parts[9]),
                BonusChanceDrop = parts.Length > 10 ? int.Parse(parts[10]) : 0  // Rétrocompatibilité
            };
        }

        public void SauvegardeRapide(Joueur j)
        {
            if (_lastSaveSlot == -1)
            {
                Console.WriteLine(">>> Aucune sauvegarde précédente !");
                Console.ReadKey();
                return;
            }

            string[] ancien = File.ReadAllLines(_saveFiles[_lastSaveSlot]);
            // Vérifier si c'est une ancienne sauvegarde (11 lignes) ou nouvelle (13+ lignes)
            int nomIndex = ancien.Length > 11 ? 13 : 10;
            string nom = nomIndex < ancien.Length ? ancien[nomIndex] : "Sauvegarde rapide";

            List<string> lignes = new List<string>
            {
                j.ClasseId.ToString(),
                j.Difficulte.ToString(),
                j.Niveau.ToString(),
                j.XP.ToString(),
                j.VieMaxBase.ToString(),
                j.Vie.ToString(),
                j.DegatsBase.ToString(),
                j.PotionsSoin.ToString(),
                j.PotionsRage.ToString(),
                j.Gold.ToString(),
                j.Zone.ToString(),
                j.PeutChangerZone.ToString(),
                j.BonusATKTemporaire.ToString(),
                nom
            };

            // Sauvegarder les équipements équipés (3 lignes)
            lignes.Add(SerialiserEquipement(j.ArmeEquipee));
            lignes.Add(SerialiserEquipement(j.ArmureEquipee));
            lignes.Add(SerialiserEquipement(j.AccessoireEquipe));

            // Sauvegarder l'inventaire
            lignes.Add(j.Inventaire.Count.ToString());
            foreach (var eq in j.Inventaire)
            {
                lignes.Add(SerialiserEquipement(eq));
            }
            
            // Sauvegarder les zones de quêtes complétées
            lignes.Add(j.ZonesQuetesCompletes.Count.ToString());
            foreach (var zone in j.ZonesQuetesCompletes)
            {
                lignes.Add(zone.ToString());
            }
            
            // Sauvegarder le compteur de combats consécutifs
            lignes.Add(j.CombatsConsecutifsSansMourir.ToString());
            
            // Sauvegarder la progression des quêtes
            lignes.Add(j.ProgressionQuetes.Count.ToString());
            foreach (var kvp in j.ProgressionQuetes)
            {
                lignes.Add($"{kvp.Key}|{kvp.Value.quantite}|{kvp.Value.complete}|{kvp.Value.reclamee}");
            }

            File.WriteAllLines(_saveFiles[_lastSaveSlot], lignes);

            Console.WriteLine($">>> Sauvegarde rapide effectuée ({nom})");
            Console.ReadKey();
        }

        private void RecalculerStatsBase(Joueur j)
        {
            // Déterminer les stats de base selon la classe
            int baseVieMax = 0;
            int baseDegats = 0;

            switch (j.ClasseId)
            {
                case 1: // Guerrier
                    baseVieMax = 250;
                    baseDegats = 28;
                    break;
                case 2: // Mage
                    baseVieMax = 140;
                    baseDegats = 28;
                    break;
                case 3: // Assassin
                    baseVieMax = 160;
                    baseDegats = 30;
                    break;
                case 4: // Archer
                    baseVieMax = 150;
                    baseDegats = 24;
                    break;
                case 5: // Satan
                    baseVieMax = 666;
                    baseDegats = 666;
                    break;
            }

            // Calculer les stats attendues avec la nouvelle progression (+15 PV, +4 ATK par niveau)
            int vieMaxAttendue = baseVieMax + (j.Niveau - 1) * 15;
            int degatsAttendus = baseDegats + (j.Niveau - 1) * 4;

            // Si les stats actuelles sont inférieures aux stats attendues, recalculer
            if (j.VieMaxBase < vieMaxAttendue || j.DegatsBase < degatsAttendus)
            {
                Console.WriteLine(">>> Recalcul des statistiques de base...");
                Console.WriteLine($">>> Ancienne VieMax: {j.VieMaxBase} → Nouvelle: {vieMaxAttendue}");
                Console.WriteLine($">>> Anciens Dégâts: {j.DegatsBase} → Nouveaux: {degatsAttendus}");
                
                j.VieMaxBase = vieMaxAttendue;
                j.DegatsBase = degatsAttendus;
                
                // Restaurer les PV à 100% après le recalcul
                j.VieMax = vieMaxAttendue;
                j.Vie = vieMaxAttendue;
                
                Console.WriteLine(">>> Statistiques mises à jour ! PV restaurés à 100%");
                Console.ReadKey(true);
            }
        }
    }
}
