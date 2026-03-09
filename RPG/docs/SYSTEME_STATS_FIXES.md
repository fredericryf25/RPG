# Système de Stats Fixes par Rareté

## Vue d'ensemble

Le système d'équipement utilise maintenant des **stats fixes par rareté**, ce qui simplifie grandement l'équilibrage et la compréhension du jeu.

## Principe

Chaque rareté a des stats identiques, peu importe le niveau du joueur ou la zone. Seul le **nom** de l'équipement change selon la classe.

## Stats par type et rareté

### ARMES

| Rareté     | ATK | Critique |
|------------|-----|----------|
| Commun     | 50  | 0%       |
| Rare       | 100 | 0%       |
| Épique     | 200 | 15%      |
| Légendaire | 400 | 25%      |

### ARMURES

| Rareté     | PV   | DEF | Réduction |
|------------|------|-----|-----------|
| Commun     | 100  | 10  | 0%        |
| Rare       | 250  | 25  | 0%        |
| Épique     | 500  | 50  | 15%       |
| Légendaire | 1000 | 100 | 25%       |

### ACCESSOIRES

| Rareté     | ATK | PV  | DEF | Effet spécial |
|------------|-----|-----|-----|---------------|
| Commun     | 30  | 50  | 5   | Non           |
| Rare       | 60  | 100 | 10  | Non           |
| Épique     | 120 | 200 | 20  | Oui           |
| Légendaire | 250 | 400 | 40  | Oui           |

## Effets spéciaux des accessoires

Les effets spéciaux sont **uniquement disponibles sur les accessoires Épiques et Légendaires**.

### Guerrier - Anneau - Rage

**Épique** :
- +1% dégâts pour chaque 2% PV perdus
- Maximum : +50% dégâts à 0% PV

**Légendaire** :
- +1% dégâts pour chaque 1% PV perdus **sous 50% PV max**
- Maximum : +50% dégâts à 0% PV
- Plus puissant mais nécessite d'être sous 50% PV

**Exemple** :
- Guerrier avec 1000 PV max, actuellement à 400 PV (60% PV)
  - Épique : 40% PV perdus → +20% dégâts
  - Légendaire : Pas d'effet (au-dessus de 50%)
- Guerrier avec 1000 PV max, actuellement à 200 PV (20% PV)
  - Épique : 80% PV perdus → +40% dégâts
  - Légendaire : 30% sous 50% → +30% dégâts

### Mage - Amulette - Régénération

**Épique** :
- Régénère 3% PV max par tour

**Légendaire** :
- Régénère 5% PV max par tour

**Exemple** :
- Mage avec 2000 PV max
  - Épique : +60 PV par tour
  - Légendaire : +100 PV par tour

### Assassin - Bracelet - Tueur

**Épique** :
- +25 ATK par ennemi tué
- Réinitialisé à la fin du combat

**Légendaire** :
- +50 ATK par ennemi tué
- Réinitialisé à la fin du combat

**Exemple** :
- Combat contre 4 ennemis, 3 tués
  - Épique : +75 ATK temporaire
  - Légendaire : +150 ATK temporaire

### Archer - Bague - Vampirisme

**Épique** :
- Vole 15% des dégâts infligés
- **Uniquement si l'ennemi saigne**

**Légendaire** :
- Vole 25% des dégâts infligés
- **Uniquement si l'ennemi saigne**

**Exemple** :
- Archer inflige 500 dégâts à un ennemi qui saigne
  - Épique : +75 PV
  - Légendaire : +125 PV
- Archer inflige 500 dégâts à un ennemi qui ne saigne pas
  - Aucun effet (pas de vol de vie)

### Universel - Talisman - Chance de Drop

**Épique** :
- +10% chance de drop d'équipement

**Légendaire** :
- +15% chance de drop d'équipement

## Avantages du système

### Pour le joueur
- **Clarté totale** : Une arme légendaire = toujours 400 ATK
- **Pas de confusion** : Pas besoin de comparer des stats variables
- **Objectif clair** : "Je cherche une arme légendaire"
- **Pas d'obsolescence bizarre** : Une légendaire niveau 10 = légendaire niveau 90

### Pour l'équilibrage
- **Simplicité** : 4 valeurs à ajuster par type d'équipement
- **Prévisibilité** : On sait exactement la puissance de chaque rareté
- **Facilité de test** : Pas de formules complexes à déboguer
- **Cohérence** : Tous les joueurs ont la même expérience

## Comparaison avec l'ancien système

### Ancien système (stats variables)
```
Arme légendaire niveau 10 : 50 ATK
Arme légendaire niveau 50 : 150 ATK
Arme légendaire niveau 90 : 250 ATK
→ Confusion et obsolescence
```

### Nouveau système (stats fixes)
```
Arme légendaire : 400 ATK (toujours)
→ Clarté et cohérence
```

## Notes importantes

- Le **niveau requis** reste égal au niveau du joueur (pour la progression)
- Les **noms** des équipements varient selon la classe (Épée, Bâton, Dague, Arc)
- Les **effets spéciaux** sont exclusifs aux accessoires Épiques/Légendaires
- Les **chances de drop** par zone restent inchangées
- Le **prix** en boutique est calculé selon la rareté et la zone

## Impact sur le gameplay

### Farming
- Plus besoin de farmer pour avoir "la bonne version" d'un équipement
- On farm pour obtenir la **rareté** souhaitée, pas le niveau

### Progression
- La progression se fait par l'obtention de raretés supérieures
- Commun → Rare → Épique → Légendaire

### Stratégie
- Les effets spéciaux deviennent cruciaux en fin de jeu
- Le choix entre Épique et Légendaire dépend de l'effet (pas juste des stats)

## Exemples de builds

### Guerrier Tank (niveau 50)
- Arme légendaire : 400 ATK, 25% critique
- Armure légendaire : 1000 PV, 100 DEF, 25% réduction
- Anneau légendaire : 250 ATK, 400 PV, 40 DEF + Rage
- **Total** : 650 ATK, 1400 PV, 140 DEF

### Mage Régénération (niveau 50)
- Bâton légendaire : 400 ATK, 25% critique
- Robe légendaire : 1000 PV, 100 DEF, 25% réduction
- Amulette légendaire : 250 ATK, 400 PV, 40 DEF + Régénération 5%
- **Total** : 650 ATK, 1400 PV, 140 DEF + 70 PV/tour

### Assassin Tueur (niveau 50)
- Dague légendaire : 400 ATK, 25% critique
- Tunique légendaire : 1000 PV, 100 DEF, 25% réduction
- Bracelet légendaire : 250 ATK, 400 PV, 40 DEF + Tueur +50/kill
- **Total** : 650 ATK, 1400 PV, 140 DEF + bonus kills

### Archer Vampirique (niveau 50)
- Arc légendaire : 400 ATK, 25% critique
- Plastron légendaire : 1000 PV, 100 DEF, 25% réduction
- Bague légendaire : 250 ATK, 400 PV, 40 DEF + Vampirisme 25%
- **Total** : 650 ATK, 1400 PV, 140 DEF + vol de vie
