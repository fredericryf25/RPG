# Système d'Accessoires par Classe

## Résumé des Modifications

Les accessoires sont maintenant liés à des classes spécifiques selon leur type. Chaque type d'accessoire correspond à une classe et donne accès à un effet spécial unique.

## 📋 Correspondances Accessoire-Classe

### Anneau → Guerrier
- **Effet spécial**: Rage du Guerrier
- **Description**: Plus de dégâts quand les PV sont bas
- **Fonctionnement**: Bonus jusqu'à +50% dégâts à 0% PV

### Amulette → Mage
- **Effet spécial**: Régénération Magique
- **Description**: Se soigne automatiquement chaque tour
- **Fonctionnement**: Récupère 5% PV max par tour

### Bracelet → Assassin
- **Effet spécial**: Instinct du Tueur
- **Description**: Gagne +2 ATK permanent à chaque kill
- **Fonctionnement**: Bonus cumulatif pendant tout le combat

### Bague → Archer
- **Effet spécial**: Vampirisme
- **Description**: Se soigne sur le saignement des ennemis
- **Fonctionnement**: Absorbe 50% des dégâts de saignement

## 🎯 Logique du Système

### Stats de Base
- **Identiques pour tous**: Les stats de base (ATK, PV, DEF) sont les mêmes pour tous les accessoires de même rareté et niveau
- **Pas de discrimination**: Un Guerrier peut équiper une Bague, un Archer peut équiper un Anneau

### Effet Spécial
- **Activation conditionnelle**: L'effet spécial ne s'active QUE si l'accessoire correspond à ta classe
- **Exemple**: 
  - Guerrier avec Anneau Épique → Rage du Guerrier activée ✅
  - Guerrier avec Bague Épique → Pas d'effet spécial ❌ (stats de base seulement)
  - Archer avec Bague Épique → Vampirisme activé ✅

### Bonus de Classe
Les accessoires bénéficient maintenant du système de bonus de classe comme les armes et armures:
- **Affichage**: "Classe: Guerrier" pour les Anneaux
- **Pas de bonus stats**: Contrairement aux armes (+ATK) et armures (+DEF), les accessoires n'ont pas de bonus stats supplémentaires
- **Bonus = Effet spécial**: Le vrai bonus est l'activation de l'effet spécial

## 📊 Liste Complète des Accessoires

### Commun (4)
1. **Anneau de cuivre** - Classe: Guerrier
2. **Amulette simple** - Classe: Mage
3. **Bracelet de fer** - Classe: Assassin
4. **Bague ternie** - Classe: Archer

### Rare (4)
5. **Anneau d'argent** - Classe: Guerrier
6. **Amulette protectrice** - Classe: Mage
7. **Bracelet runique** - Classe: Assassin
8. **Bague enchantée** - Classe: Archer

### Épique (4) + Effets Spéciaux
9. **Anneau d'or** - Classe: Guerrier + Rage
10. **Amulette du gardien** - Classe: Mage + Régénération
11. **Bracelet mystique** - Classe: Assassin + Tueur
12. **Bague du pouvoir** - Classe: Archer + Vampirisme

### Légendaire (4) + Effets Spéciaux Améliorés
13. **Anneau unique** - Classe: Guerrier + Rage (stats x5)
14. **Amulette des dieux** - Classe: Mage + Régénération (stats x5)
15. **Bracelet éternel** - Classe: Assassin + Tueur (stats x5)
16. **Bague du destin** - Classe: Archer + Vampirisme (stats x5)

## 🎮 Exemples en Jeu

### Exemple 1: Guerrier avec Anneau Épique
```
[ÉPIQUE] Anneau d'or
Type: Accessoire
Classe: Guerrier
Bonus:
  +18 Dégâts
  +45 PV Max
  +6 Défense
  >> Effet spécial: Rage du guerrier (plus de dégâts quand PV bas)
```
**Résultat**: Toutes les stats + effet spécial activé ✅

### Exemple 2: Guerrier avec Bague Épique
```
[ÉPIQUE] Bague du pouvoir
Type: Accessoire
Classe: Archer
Bonus:
  +18 Dégâts
  +45 PV Max
  +6 Défense
  >> Effet spécial: Vampirisme (soigne sur saignement ennemi)
```
**Résultat**: Stats de base uniquement, effet spécial NON activé ❌

### Exemple 3: Mage avec Amulette Légendaire
```
[LÉGENDAIRE] Amulette des dieux
Type: Accessoire
Classe: Mage
Bonus:
  +30 Dégâts
  +75 PV Max
  +10 Défense
  >> Effet spécial: Régénération magique (soigne chaque tour)
```
**Résultat**: Stats maximales + régénération activée ✅

## 💡 Stratégies

### Optimisation
- **Cherche ton accessoire**: Priorise les accessoires de ta classe pour l'effet spécial
- **Légendaire > Épique**: Un accessoire Légendaire de ta classe est le meilleur équipement possible

### Compromis
- **Stats vs Effet**: Un accessoire Légendaire d'une autre classe peut avoir de meilleures stats qu'un Épique de ta classe
- **Exemple**: Guerrier niveau 50
  - Anneau Épique (ta classe): +18 ATK, +45 PV, +6 DEF + Rage
  - Bague Légendaire (autre classe): +30 ATK, +75 PV, +10 DEF (pas d'effet)
  - **Choix**: Dépend de ton style de jeu!

### Farm Ciblé
- **Boutique**: Les accessoires en boutique sont aléatoires
- **Drops**: Chance égale pour tous les types d'accessoires
- **Quêtes**: Les récompenses de zone donnent des équipements adaptés (armes/armures), pas d'accessoires garantis

## 🔧 Fichiers Modifiés

### Factories/EquipementFactory.cs
- Mise à jour de `CreerEquipement()`: Effet basé sur le nom de l'accessoire
- Mise à jour de `DeterminerClasseEquipement()`: Ajout des accessoires

### Models/Equipement.cs
- Mise à jour de `GetClasseCorrespondante()`: Ajout des accessoires

### UI/MenuManager.cs
- Mise à jour de `CreerEquipementBoutique()`: Effet basé sur le nom
- Mise à jour de `DeterminerClasseEquipement()`: Ajout des accessoires

## ✅ Avantages du Système

1. **Clarté**: Chaque type d'accessoire = une classe
2. **Choix stratégique**: Équiper son accessoire ou prendre de meilleures stats
3. **Cohérence**: Même logique d'affichage que les armes/armures
4. **Équilibre**: Les effets spéciaux sont puissants mais pas obligatoires
5. **Rejouabilité**: Chercher l'accessoire parfait pour sa classe

## 📝 Notes Importantes

- Les accessoires Communs et Rares n'ont PAS d'effet spécial (comme avant)
- Seuls les Épiques et Légendaires ont des effets spéciaux
- L'effet spécial s'active automatiquement si l'accessoire correspond à ta classe
- Les stats de base sont toujours appliquées, peu importe la classe
- Le système est rétrocompatible avec les anciennes sauvegardes
