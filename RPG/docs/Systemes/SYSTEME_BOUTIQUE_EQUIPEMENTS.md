# Système de Boutique d'Équipements

## Vue d'Ensemble
La boutique propose maintenant des équipements en plus des potions. Le stock d'équipements se renouvelle à chaque visite.

## Déblocage par Niveau
Les raretés d'équipements sont débloquées progressivement:
- **Commun**: Niveau 1+ (toujours disponible)
- **Rare**: Niveau 10+
- **Épique**: Niveau 30+
- **Légendaire**: Niveau 50+

## Stock de la Boutique
À chaque visite, la boutique propose:
- **Potions**: Stock fixe (8 potions de soin, 5 potions de rage)
- **Équipements**: 3-5 équipements aléatoires selon le niveau du joueur

## Système de Prix

### Formule de Prix
Prix = Prix de base + (Niveau de l'équipement × Multiplicateur de rareté)

### Prix de Base par Rareté
- **Commun**: 50g + (niveau × 5)
- **Rare**: 200g + (niveau × 10)
- **Épique**: 600g + (niveau × 20)
- **Légendaire**: 1500g + (niveau × 50)

### Exemples de Prix
**Niveau 10:**
- Commun: 50 + (10 × 5) = 100g
- Rare: 200 + (10 × 10) = 300g

**Niveau 30:**
- Commun: 50 + (30 × 5) = 200g
- Rare: 200 + (30 × 10) = 500g
- Épique: 600 + (30 × 20) = 1200g

**Niveau 50:**
- Commun: 50 + (50 × 5) = 300g
- Rare: 200 + (50 × 10) = 700g
- Épique: 600 + (50 × 20) = 1600g
- Légendaire: 1500 + (50 × 50) = 4000g

## Distribution des Raretés

### Niveau 1-9 (Débutant)
- Commun: 100%

### Niveau 10-29 (Intermédiaire)
- Commun: 65%
- Rare: 35%

### Niveau 30-49 (Avancé)
- Commun: 55%
- Rare: 30%
- Épique: 15%

### Niveau 50+ (Expert)
- Commun: 50%
- Rare: 30%
- Épique: 15%
- Légendaire: 5%

## Caractéristiques des Équipements

### Niveau des Équipements
Les équipements proposés ont un niveau entre:
- Niveau du joueur - 5
- Niveau du joueur + 5

Exemple: Joueur niveau 25 → équipements niveau 20-30

### Types d'Équipements
- **Armes**: Bonus dégâts + chance de coup critique (Épique/Légendaire)
- **Armures**: Bonus PV + défense + chance de réduction de dégâts (Épique/Légendaire)
- **Accessoires**: Bonus équilibrés + effets spéciaux par classe (Épique/Légendaire)

## Équilibre Économique

### Gains d'Or
- Combats: Variable selon le monstre
- Tous les 10 niveaux: 100g (200g pour Satan)
- Vente d'équipements: 10-200g selon la rareté

### Coût Moyen en Combats
- **Équipement Commun**: 2-5 combats
- **Équipement Rare**: 10-15 combats
- **Équipement Épique**: 25-35 combats
- **Équipement Légendaire**: 60-80 combats

## Avantages du Système
1. **Progression garantie**: Pas de dépendance totale au RNG des drops
2. **Utilité de l'or**: Diversification de l'usage de la monnaie
3. **Stratégie**: Choix entre acheter maintenant ou économiser
4. **Équilibre**: Prix élevés pour garder l'intérêt du farming

## Interface de la Boutique

```
=== BOUTIQUE ===
Or : 450

--- POTIONS ---
1. Potion soin (15 or) - Stock: 8
2. Potion rage (30 or) - Stock: 5

--- ÉQUIPEMENTS ---
3. [Commun] Épée rouillée (Niv. 28) - 190g | +9ATK
4. [Rare] Armure de mailles (Niv. 32) - 520g | +64PV | +8DEF
5. [Épique] Amulette du gardien (Niv. 30) - 1200g | +18ATK | +45PV | +6DEF | RageGuerrier

6. Quitter
```

## Notes Importantes
- Le stock d'équipements se renouvelle à chaque visite
- Les équipements achetés vont directement dans l'inventaire
- Aucun niveau requis pour acheter (contrairement aux drops)
- Les équipements de la boutique ont les mêmes stats que les drops
