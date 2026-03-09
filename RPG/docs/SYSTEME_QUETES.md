# Système de Quêtes

## Résumé

Le système de quêtes a été implémenté avec succès! Il comprend 30 quêtes réparties sur les 10 zones du jeu avec des noms clairs et intuitifs.

## Fonctionnalités

### Progression des Quêtes
- **Déblocage progressif** : Il faut compléter toutes les quêtes d'une zone avant d'accéder à la zone suivante
- **Ordre flexible** : Les 3 quêtes d'une zone peuvent être faites dans n'importe quel ordre
- **Notifications automatiques** : Le joueur est informé de sa progression après chaque action pertinente
- **Accessible en mode farm** : Le menu quêtes est disponible même en mode farm

### Types de Quêtes
1. **TuerMonstre** : Tuer X monstres spécifiques
2. **AcheterPotion** : Acheter X potions (soin ou rage)
3. **GagnerCombatFarm** : Gagner X combats en mode farm dans une zone
4. **EquiperRarete** : Équiper un objet d'une rareté donnée (Rare, Épique, Légendaire)
5. **VendreEquipement** : Vendre X équipements
6. **GagnerSansMourir** : Gagner X combats consécutifs sans mourir
7. **ObtenirEquipement** : Obtenir X équipements (par drop)

### Récompenses

**Quêtes individuelles** : Donnent UNIQUEMENT de l'or

**Récompense de zone** (toutes les quêtes complétées) :
- Or (selon la zone)
- 3 équipements adaptés à ta classe : Arme + Armure + Accessoire
- Rareté progressive :
  - Zones 1-3 : Rare
  - Zones 4-6 : Épique
  - Zones 7-10 : Légendaire

### Interface

**Menu Principal**
```
=== MENU (Niveau 25 - Zone 3: Montagnes Rocheuses) ===
Or : 1250
🎯 Quêtes Zone 3: 2/3 (1 à réclamer!)

1 Explorer
2 Inventaire
3 Boutique
4 Carte des zones
5 Quêtes
...
```

**Menu Farm**
```
=== MENU FARM (Niveau 25 - Zone 2: Forêt Sombre) ===
Or : 1250
🎯 Quêtes Zone 2: 2/3

>>> MODE FARM : PV restaurés à chaque combat, pas d'XP

1 Combat
2 Inventaire
3 Boutique
4 Quêtes
5 Retour à la carte
...
```

**Menu Quêtes**
```
=== QUÊTES ===

--- ZONE 1 : TERRES DES DÉBUTANTS [COMPLÉTÉE] ---
  ✓ Tue 10 Slimes (10/10) [RÉCLAMÉE]
  ✓ Achète 1 potion de soin (1/1) [RÉCLAMÉE]
  ✓ Gagne 5 combats en farm (5/5) [RÉCLAMÉE]
  🏆 Récompense de zone réclamée!

--- ZONE 2 : FORÊT SOMBRE [EN COURS - 2/3] ---
  ✓ Tue 15 Chauves-Souris (15/15) [À RÉCLAMER!]
  ✓ Obtiens 3 équipements (3/3) [À RÉCLAMER!]
  ○ Gagne 10 combats en farm (7/10) [EN COURS]

--- ZONE 3 : MONTAGNES ROCHEUSES [VERROUILLÉE] ---
  Complète toutes les quêtes de Zone 2 pour débloquer

1. Réclamer les récompenses disponibles
2. Retour
```

## Quêtes par Zone

### Zone 1 - Terres des Débutants
1. **Tue 10 Slimes** → 30 or
2. **Achète 1 potion de soin** → 20 or
3. **Gagne 5 combats en farm** → 50 or
**Récompense Zone** : 1 Arme Rare (de ta classe) + 100 or

### Zone 2 - Forêt Sombre
1. **Tue 15 Chauves-Souris** → 50 or
2. **Obtiens 3 équipements** → 80 or
3. **Gagne 10 combats en farm** → 100 or
**Récompense Zone** : 1 Armure Rare (de ta classe) + 200 or

### Zone 3 - Montagnes Rocheuses
1. **Tue 20 Squelettes** → 100 or
2. **Gagne 5 combats sans mourir** → 120 or
3. **Équipe un objet Rare** → 80 or
**Récompense Zone** : 1 Accessoire Rare (de ta classe) + 300 or

### Zone 4 - Désert Maudit
1. **Tue 25 Goblins** → 150 or
2. **Vends 5 équipements** → 100 or
3. **Gagne 15 combats en farm** → 200 or
**Récompense Zone** : 1 Arme Épique (de ta classe) + 500 or

### Zone 5 - Crypte Hantée
1. **Tue 15 Zombies** → 200 or
2. **Tue 10 Petits Démons** → 250 or
3. **Gagne 10 combats sans mourir** → 150 or
**Récompense Zone** : 1 Armure Épique (de ta classe) + 700 or

### Zone 6 - Volcan Ardent
1. **Tue 30 Gargouilles** (tous types) → 300 or
2. **Tue 3 Chefs Gargouilles** → 400 or
3. **Équipe un objet Épique** → 250 or
**Récompense Zone** : 1 Accessoire Épique (de ta classe) + 1000 or

### Zone 7 - Toundra Glacée
1. **Tue 12 Minotaures** → 400 or
2. **Tue 12 Trolls** → 400 or
3. **Tue 8 Méduses** → 500 or
**Récompense Zone** : 1 Arme Légendaire (de ta classe) + 1500 or

### Zone 8 - Ruines Anciennes
1. **Tue 10 Maîtres Occultes** → 600 or
2. **Tue 10 Oracles Déchus** → 600 or
3. **Tue 8 Basilics** → 700 or
**Récompense Zone** : 1 Armure Légendaire (de ta classe) + 2000 or

### Zone 9 - Abysses Profonds
1. **Tue 8 Cerbères** → 800 or
2. **Tue 10 Statues** → 800 or
3. **Tue 10 Aliens** → 1000 or
**Récompense Zone** : 1 Accessoire Légendaire (de ta classe) + 3000 or

### Zone 10 - Royaume des Ténèbres
1. **Tue 8 Bourreaux** → 1200 or
2. **Tue 8 Invocateurs** → 1200 or
3. **Tue 8 Chevaliers Noirs** → 1500 or
**Récompense Zone** : 1 Arme Légendaire (de ta classe) + 5000 or

## Récompenses Totales

En complétant toutes les quêtes du jeu, le joueur obtient :
- **Or total** : 13 900 or (quêtes individuelles + zones)
- **Équipements** : 10 équipements adaptés à sa classe
  - 1 Arme Rare (Zone 1)
  - 1 Armure Rare (Zone 2)
  - 1 Accessoire Rare (Zone 3)
  - 1 Arme Épique (Zone 4)
  - 1 Armure Épique (Zone 5)
  - 1 Accessoire Épique (Zone 6)
  - 1 Arme Légendaire (Zone 7)
  - 1 Armure Légendaire (Zone 8)
  - 1 Accessoire Légendaire (Zone 9)
  - 1 Arme Légendaire (Zone 10)

## Progression par Sets

**Set Rare (Zones 1-3):**
- Zone 1: Arme
- Zone 2: Armure
- Zone 3: Accessoire
→ Set complet Rare après la Zone 3

**Set Épique (Zones 4-6):**
- Zone 4: Arme
- Zone 5: Armure
- Zone 6: Accessoire
→ Set complet Épique après la Zone 6

**Set Légendaire (Zones 7-9):**
- Zone 7: Arme
- Zone 8: Armure
- Zone 9: Accessoire
→ Set complet Légendaire après la Zone 9

**Bonus Zone 10:**
- Arme Légendaire supplémentaire

## Améliorations Apportées

✅ **Noms de quêtes intuitifs** : Les titres indiquent clairement l'objectif (ex: "Tue 10 Slimes" au lieu de "Extermination de Slimes")
✅ **Menu quêtes en mode farm** : Accessible depuis le menu farm pour suivre sa progression
✅ **Indicateur de quêtes** : Visible dans tous les menus (normal et farm)

## Sauvegarde

Toutes les données de quêtes sont sauvegardées :
- Zones de quêtes complétées
- Compteur de combats consécutifs sans mourir
- Compatible avec les anciennes sauvegardes

## Fichiers Créés/Modifiés

### Nouveaux Fichiers
- `Models/Quete.cs` : Modèle de quête
- `Managers/QuestManager.cs` : Gestionnaire de quêtes

### Fichiers Modifiés
- `Models/Joueur.cs` : Ajout propriétés quêtes
- `Managers/GameManager.cs` : Intégration QuestManager
- `Managers/CombatManager.cs` : Progression quêtes combat
- `Managers/SaveManager.cs` : Sauvegarde/chargement quêtes
- `UI/MenuManager.cs` : Menu quêtes + progressions (normal et farm)
