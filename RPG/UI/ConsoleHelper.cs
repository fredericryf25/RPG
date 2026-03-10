using System;

namespace RPGConsoleV16.UI
{
    public static class ConsoleHelper
    {
        // Crée une barre de progression ASCII
        public static string CreerBarreVie(int valeur, int max, int largeur = 20)
        {
            if (max <= 0) return $"[{new string(' ', largeur)}] 0/{max}";
            
            int rempli = (int)((double)valeur / max * largeur);
            if (rempli > largeur) rempli = largeur;
            if (rempli < 0) rempli = 0;
            
            // Utiliser # pour rempli et - pour vide (caractères ASCII simples)
            string barre = "[" + new string('#', rempli) + new string('-', largeur - rempli) + "]";
            return $"{barre} {valeur}/{max}";
        }
        
        // Affiche un titre avec séparateur
        public static void AfficherTitre(string titre)
        {
            Console.WriteLine();
            Console.WriteLine($"================================================");
            Console.WriteLine($"  {titre.PadRight(42)}  ");
            Console.WriteLine($"================================================");
            Console.WriteLine();
        }
        
        // Affiche un panneau avec bordure
        public static void AfficherPanneau(string titre, string[] lignes)
        {
            int largeur = 50;
            Console.WriteLine($"+- {titre} " + new string('-', largeur - titre.Length - 4) + "+");
            
            foreach (var ligne in lignes)
            {
                Console.WriteLine($"| {ligne.PadRight(largeur - 2)} |");
            }
            
            Console.WriteLine("+" + new string('-', largeur) + "+");
        }
        
        // Affiche un tableau simple
        public static void AfficherTableau(string[] entetes, string[][] lignes)
        {
            // Calculer les largeurs de colonnes
            int[] largeurs = new int[entetes.Length];
            for (int i = 0; i < entetes.Length; i++)
            {
                largeurs[i] = entetes[i].Length;
                foreach (var ligne in lignes)
                {
                    if (i < ligne.Length && ligne[i].Length > largeurs[i])
                        largeurs[i] = ligne[i].Length;
                }
                largeurs[i] += 2; // Padding
            }
            
            // Ligne du haut
            Console.Write("+");
            for (int i = 0; i < entetes.Length; i++)
            {
                Console.Write(new string('-', largeurs[i]));
                if (i < entetes.Length - 1) Console.Write("+");
            }
            Console.WriteLine("+");
            
            // Entêtes
            Console.Write("|");
            for (int i = 0; i < entetes.Length; i++)
            {
                Console.Write(" " + entetes[i].PadRight(largeurs[i] - 1));
                Console.Write("|");
            }
            Console.WriteLine();
            
            // Séparateur
            Console.Write("+");
            for (int i = 0; i < entetes.Length; i++)
            {
                Console.Write(new string('-', largeurs[i]));
                if (i < entetes.Length - 1) Console.Write("+");
            }
            Console.WriteLine("+");
            
            // Lignes de données
            foreach (var ligne in lignes)
            {
                Console.Write("|");
                for (int i = 0; i < entetes.Length; i++)
                {
                    string valeur = i < ligne.Length ? ligne[i] : "";
                    Console.Write(" " + valeur.PadRight(largeurs[i] - 1));
                    Console.Write("|");
                }
                Console.WriteLine();
            }
            
            // Ligne du bas
            Console.Write("+");
            for (int i = 0; i < entetes.Length; i++)
            {
                Console.Write(new string('-', largeurs[i]));
                if (i < entetes.Length - 1) Console.Write("+");
            }
            Console.WriteLine("+");
        }
    }
}
