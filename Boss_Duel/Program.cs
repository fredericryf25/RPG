using System;
using System.Collections.Generic;

namespace RaidConsoleClean
{
    class Program
    {
        static void Main()
        {
            Joueur joueur = new Joueur();
            Boss boss = new Boss();

            while (joueur.EstVivant && boss.EstVivant)
            {
                AfficherEtat(joueur, boss);

                if (joueur.Vitesse >= boss.Vitesse)
                {
                    joueur.JouerTour(boss);
                    if (boss.EstVivant)
                        boss.JouerTour(joueur);
                }
                else
                {
                    boss.JouerTour(joueur);
                    if (joueur.EstVivant)
                        joueur.JouerTour(boss);
                }

                joueur.ReduceCooldowns();
                boss.ReduceCooldowns();
            }

            Console.Clear();
            Console.WriteLine(joueur.EstVivant ? "VICTOIRE" : "DEFAITE");
        }

        static void AfficherEtat(Joueur j, Boss b)
        {
            Console.Clear();
            Console.WriteLine("Joueur : " + j.Vie + "/" + j.VieMax);
            Console.WriteLine("Boss   : " + b.Vie + "/" + b.VieMax);
            Console.WriteLine();
        }
    }

    abstract class Personnage
    {
        public int Vie { get; protected set; }
        public int VieMax { get; protected set; }
        public int Attaque { get; protected set; }
        public int Defense { get; protected set; }
        public int Vitesse { get; protected set; }

        public bool EstVivant => Vie > 0;

        public void SubirDegats(int degats)
        {
            degats -= Defense;
            if (degats < 0) degats = 0;
            Vie -= degats;
            if (Vie < 0) Vie = 0;
        }
    }

    class Competence
    {
        public string Nom;
        public int Puissance;
        public int Cooldown;
        public int CD;

        public Competence(string nom, int puissance, int cooldown)
        {
            Nom = nom;
            Puissance = puissance;
            Cooldown = cooldown;
            CD = 0;
        }

        public bool Disponible => CD == 0;

        public void Activer()
        {
            CD = Cooldown;
        }

        public void Reduce()
        {
            if (CD > 0) CD--;
        }
    }

    class Joueur : Personnage
    {
        public List<Competence> Skills = new();

        public Joueur()
        {
            VieMax = 350;
            Vie = VieMax;
            Attaque = 35;
            Defense = 5;
            Vitesse = 15;

            Skills.Add(new Competence("Attaque", 30, 0));
            Skills.Add(new Competence("Frappe", 90, 2));
            Skills.Add(new Competence("Soin", -80, 3));
        }

        public void JouerTour(Boss boss)
        {
            Console.WriteLine("Votre tour");
            AfficherSkills();

            int choix = int.Parse(Console.ReadLine()) - 1;
            Competence c = Skills[choix];

            if (!c.Disponible)
                return;

            if (c.Puissance >= 0)
                boss.SubirDegats(c.Puissance + Attaque);
            else
            {
                Vie -= c.Puissance;
                if (Vie > VieMax) Vie = VieMax;
            }

            c.Activer();
        }

        void AfficherSkills()
        {
            for (int i = 0; i < Skills.Count; i++)
            {
                var s = Skills[i];
                string cd = s.Disponible ? "" : " (CD " + s.CD + ")";
                Console.WriteLine((i + 1) + " " + s.Nom + cd);
            }
        }

        public void ReduceCooldowns()
        {
            foreach (var s in Skills)
                s.Reduce();
        }
    }

    class Boss : Personnage
    {
        List<Competence> Skills = new();
        int tour = 0;

        public Boss()
        {
            VieMax = 1500;
            Vie = VieMax;
            Attaque = 45;
            Defense = 12;
            Vitesse = 12;

            Skills.Add(new Competence("Frappe sombre", 60, 0));
            Skills.Add(new Competence("Destruction", 140, 3));
        }

        public void JouerTour(Joueur joueur)
        {
            tour++;

            if (tour % 3 == 0 && Skills[1].Disponible)
            {
                joueur.SubirDegats(Skills[1].Puissance);
                Skills[1].Activer();
            }
            else
            {
                joueur.SubirDegats(Skills[0].Puissance);
            }
        }

        public void ReduceCooldowns()
        {
            foreach (var s in Skills)
                s.Reduce();
        }
    }
}
