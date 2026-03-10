# Améliorations Console Simples

Ce document contient des améliorations simples que tu peux faire toi-même pour améliorer l'interface console sans bibliothèque externe.

## 1. Barres de vie ASCII

**Avant :**
```
PV: 150/250
```

**Après :**
```csharp
private static string CreerBarreVie(int valeur, int max, int largeur = 20)
{
    int rempli = max > 0 ? (int)((double)valeur / max * largeur) : 0;
    string barre = "[" + new string('⬛', rempli) + new string('⬜', largeur - rempli) + "]";
    return $"{barre} {valeur}/{max}";
}

// Utilisation :
Console.WriteLine($"PV: {CreerBarreVie(j.Vie, j.VieMax)}");
```

**Résultat :**
```
PV: [████████████░░░░░░░░] 150/250
```

## 2. Tableaux ASCII pour l'inventaire

**Avant :**
```
1. [Légendaire] Excalibur
2. [Épique] Épée Runique
```

**Après :**
```
+----+-------------------+----------+-----+
| #  | Nom               | Rareté   | ATK |
+----+-------------------+----------+-----+
| 1  | Excalibur         | Légend.  | 400 |
| 2  | Épée Runique      | Épique   | 200 |
+----+-------------------+----------+-----+
```

**Code :**
```csharp
private static void AfficherTableauInventaire(List<Equipement> items)
{
    Console.WriteLine("+----+-------------------+----------+-----+");
    Console.WriteLine("| #  | Nom               | Rareté   | ATK |");
    Console.WriteLine("+----+-------------------+----------+-----+");
    
    for (int i = 0; i < items.Count; i++)
    {
        var item = items[i];
        Console.WriteLine($"| {i+1,-2} | {item.Nom,-17} | {item.Rarete,-8} | {item.BonusDegats,3} |");
    }
    
    Console.WriteLine("+----+-------------------+----------+-----+");
}
```

## 3. Émojis pour les stats

**Avant :**
```
Classe : Guerrier
Vie    : 150/250
Degats : 85
Defense: 50
```

**Après :**
```
🗡️  Classe  : Guerrier
❤️  Vie     : 150/250
⚔️  Degats  : 85
🛡️  Defense : 50
💰 Or      : 1,250
```

**Code :**
```csharp
Console.WriteLine($"🗡️  Classe  : {j.Classe}");
Console.WriteLine($"❤️  Vie     : {j.Vie}/{j.VieMax}");
Console.WriteLine($"⚔️  Degats  : {j.Degats}");
Console.WriteLine($"🛡️  Defense : {j.Defense}");
Console.WriteLine($"💰 Or      : {j.Gold:N0}");
```

## 4. Messages de combat colorés

**Avant :**
```
Tu attaques le Slime !
Le Slime perd 150 PV !
```

**Après :**
```csharp
Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("⚔️  Tu attaques le Slime !");
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("💥 Le Slime perd 150 PV !");
Console.ResetColor();
```

## 5. Effets de statut

**Code :**
```csharp
if (monstre.SaignementTours > 0)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"🩸 SAIGNEMENT ! (-{monstre.SaignementDegats} PV/tour)");
    Console.ResetColor();
}

if (monstre.Gele)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("🧊 GELÉ ! (1 tour)");
    Console.ResetColor();
}
```

## 6. Panneau de stats amélioré

**Code :**
```csharp
private static void AfficherPanneauStats(Joueur j)
{
    Console.WriteLine("╔════════════════════════════════════╗");
    Console.WriteLine("║         STATISTIQUES               ║");
    Console.WriteLine("╠════════════════════════════════════╣");
    Console.WriteLine($"║ Ennemis tués      : {j.TotalEnnemiesTues,14} ║");
    Console.WriteLine($"║ Combats gagnés    : {j.TotalCombatsGagnes,14} ║");
    Console.WriteLine($"║ Taux critique     : {(j.TotalCoupsPortes > 0 ? (double)j.TotalCoupsCritiques / j.TotalCoupsPortes * 100 : 0),11:F1}% ║");
    Console.WriteLine("╚════════════════════════════════════╝");
}
```

## Recommandation

Commence par ajouter les barres de vie (point 1) et les émojis (point 3). Ce sont les plus simples et donnent un bon résultat visuel.

Les tableaux (point 2) et les panneaux (point 6) demandent plus de travail mais rendent l'interface beaucoup plus professionnelle.
