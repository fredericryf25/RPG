using System;
using System.Collections.Generic;
using RPGConsoleV16.Models;
using RPGConsoleV16.Models.Monstres;

namespace RPGConsoleV16.Factories
{
    public class MonstreFactory
    {
        private readonly Random _rnd;

        public MonstreFactory(Random rnd)
        {
            _rnd = rnd;
        }

        public List<Monstre> Generer(Joueur j)
        {
            int n = j.Niveau;
            int d = j.Difficulte;
            int r = _rnd.Next(100);

            List<Monstre> groupe = new List<Monstre>();
            
            // Déterminer la zone à utiliser (zone de farm ou zone actuelle)
            int zone = j.ZoneFarm ?? j.Zone;

            // Zone 1 (Niveaux 1-9) : Débutant
            if (zone == 1)
            {
                groupe.Add(r switch
                {
                    < 34 => new Slime(n, d),
                    < 67 => new Squelette(n, d),
                    _ => new Araignee(n, d)
                });
            }
            // Zone 2 (Niveaux 10-19) : Intermédiaire
            else if (zone == 2)
            {
                groupe.Add(r switch
                {
                    < 34 => new ChauveSouris(n, d),
                    < 67 => new Goblin(n, d),
                    _ => new Serpent(n, d)
                });
            }
            // Zone 3 (Niveaux 20-29) : Groupes débutants
            else if (zone == 3)
            {
                int nombre = _rnd.Next(2, 5);
                for (int i = 0; i < nombre; i++)
                {
                    groupe.Add(r switch
                    {
                        < 34 => new Slime(n, d),
                        < 67 => new Squelette(n, d),
                        _ => new Araignee(n, d)
                    });
                }
            }
            // Zone 4 (Niveaux 30-39) : Groupes intermédiaires
            else if (zone == 4)
            {
                int nombre = _rnd.Next(2, 5);
                for (int i = 0; i < nombre; i++)
                {
                    groupe.Add(r switch
                    {
                        < 34 => new ChauveSouris(n, d),
                        < 67 => new Goblin(n, d),
                        _ => new Serpent(n, d)
                    });
                }
            }
            // Zone 5 (Niveaux 40-49) : Avancé
            else if (zone == 5)
            {
                groupe.Add(r switch
                {
                    < 34 => new ChienLoup(n, d),
                    < 67 => new Zombie(n, d),
                    _ => new PetitDemon(n, d)
                });
            }
            // Zone 5 spécial (Niveau 50) : MINI-BOSS
            else if (zone == 5 && n == 50)
            {
                groupe.Add(new MiniBoss(n, d));
            }
            // Zone 6 (Niveaux 51-59) : Gargouilles
            else if (zone == 6)
            {
                int nombre = _rnd.Next(1, 6);
                if (nombre == 1)
                    groupe.Add(new ChefGargouilles(n, d));
                else if (nombre == 2)
                {
                    // Les Frères Gargouilles apparaissent toujours par deux
                    groupe.Add(new FrereGargouilles(n, d));
                    groupe.Add(new FrereGargouilles(n, d));
                }
                else
                {
                    for (int i = 0; i < nombre; i++)
                    {
                        groupe.Add(new HordeGargouilles(n, d));
                    }
                }
            }
            // Zone 7 (Niveaux 60-69) : Expert
            else if (zone == 7)
            {
                groupe.Add(r switch
                {
                    < 34 => new Minotaure(n, d),
                    < 67 => new Troll(n, d),
                    _ => new Meduse(n, d)
                });
            }
            // Zone 8 (Niveaux 70-79) : Élite
            else if (zone == 8)
            {
                groupe.Add(r switch
                {
                    < 34 => new MaitreOcculte(n, d),
                    < 50 => new OracleDechu(n, d),
                    _ => new Basilic(n, d)
                });
                
                // Maître Occulte arrive avec son Familier
                if (groupe[0] is MaitreOcculte)
                {
                    groupe.Add(new FamilierMaudit(n, d));
                }
            }
            // Zone 9 (Niveaux 80-89) : Cauchemar
            else if (zone == 9)
            {
                groupe.Add(r switch
                {
                    < 34 => new Cerbere(n, d),
                    < 67 => new Statue(n, d),
                    _ => new Alien(n, d)
                });
            }
            // Zone 10 (Niveaux 90-99) : Enfer
            else if (zone == 10)
            {
                Monstre monstre = r switch
                {
                    < 34 => new Bourreau(n, d),
                    < 67 => new Invocateur(n, d),
                    _ => new ChevalierNoir(n, d)
                };
                
                groupe.Add(monstre);
                
                // Si c'est un Invocateur, ajouter 2 squelettes immédiatement
                if (monstre is Invocateur)
                {
                    groupe.Add(new Squelette(15, 5, true));
                    groupe.Add(new Squelette(15, 5, true));
                }
            }
            // Zone 10+ (Niveau 100-999) : BOSS FINAL
            else if (n >= 100 && n < 1000)
            {
                groupe.Add(new Boss(d));
            }
            // Zone 10+ (Niveau 1000+) : DIEU
            else if (n >= 1000)
            {
                groupe.Add(new Dieu());
            }

            // Appliquer le nerf de groupe
            foreach (var m in groupe)
            {
                m.AppliquerNerfGroupe(groupe.Count);
            }

            return groupe;
        }
    }
}

