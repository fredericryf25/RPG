# Ameliorations de l'interface

## Objectif

Rendre tous les menus coherents, plus lisibles et plus professionnels avec un style simple et propre (caracteres ASCII standards uniquement).

## Systeme d'affichage standardise

### Methodes helper ajoutees

```csharp
AfficherEntete(string titre, string? sousTitre = null)
// Affiche un en-tete avec bordures
// ========================================
//   TITRE
//   Sous-titre (optionnel)
// ========================================

AfficherSeparateur()
// Affiche une ligne de separation
// ----------------------------------------

AfficherLigneFin()
// Affiche la ligne de fin
// ========================================

AfficherStats(Joueur j)
// Affiche les stats du joueur de maniere coherente
//   Or: 1,250  |  PV: 180/180
//   ATK: 95  |  DEF: 42

AfficherIndicateurQuetes(Joueur j)
// Affiche l'indicateur de progression des quetes
//   [!] Quetes Zone 3: 2/3 (1 a reclamer)
```

## Menus mis a jour

### ✅ Menus principaux
- **Menu d'accueil** (MenuJouer)
- **Menu principal** (BoucleJeu)
- **Menu Farm** (BoucleJeuFarm)
- **Boutique**
- **Inventaire**
- **Sauvegarde**
- **Charger partie**
- **Quitter**

### 📋 Menus a mettre a jour (optionnel)
- Gestion equipement
- Details equipement
- Vente equipement
- Vente en masse
- Menu quetes
- Reclamer recompenses
- Tutoriel
- Regles du jeu
- Fiche de classe
- Carte des zones

## Exemple avant/apres

### AVANT
```
=== MENU (Niveau 15 - Zone 3: Les Profondeurs) ===
Or : 1250
[!] Quetes Zone 3: 2/3 (1 a reclamer!)

1 Explorer (E)
2 Inventaire (I)
3 Boutique (B)
4 Carte des zones (C)
5 Quetes (Q)
6 Sauvegarder (S)
7 Sauvegarde rapide
8 Quitter

>>> Raccourcis: E=Explorer, I=Inventaire, B=Boutique, C=Carte, Q=Quetes, S=Sauvegarder
```

### APRES
```
========================================
  MENU - Niveau 15 - Zone 3
  Les Profondeurs
========================================
  Or: 1,250  |  PV: 180/180
  ATK: 95  |  DEF: 42
----------------------------------------
  [!] Quetes Zone 3: 2/3 (1 a reclamer)
----------------------------------------

  1. Explorer (E)
  2. Inventaire (I)
  3. Boutique (B)
  4. Carte des zones (C)
  5. Quetes (Q)
  6. Sauvegarder (S)
  7. Sauvegarde rapide
  8. Quitter

========================================
>>> Raccourcis: E=Explorer, I=Inventaire, B=Boutique, C=Carte, Q=Quetes, S=Sauvegarder
```

## Avantages

1. **Coherence visuelle** - Tous les menus suivent le meme format
2. **Meilleure lisibilite** - Separateurs clairs, espacement logique
3. **Plus professionnel** - Aspect soigne sans caracteres speciaux problematiques
4. **Facile a maintenir** - Methodes helper centralisees
5. **Hierarchie claire** - Titres, sous-titres, sections bien definies

## Notes techniques

- Utilise uniquement des caracteres ASCII standards (=, -, |)
- Compatible avec toutes les consoles Windows
- Pas de caracteres speciaux (accents remplaces dans l'affichage)
- Indentation coherente (2 espaces pour le contenu)
- Numerotation avec points (1. au lieu de 1)

## Prochaines etapes (optionnel)

1. Mettre a jour les menus secondaires restants
2. Standardiser les messages d'erreur/succes
3. Ameliorer l'affichage des combats
4. Ajouter plus d'espacement dans les listes longues
