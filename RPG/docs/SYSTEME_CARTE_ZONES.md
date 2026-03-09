# SYSTÈME DE CARTE DES ZONES

## Vue d'ensemble

Le système de carte permet au joueur de voyager librement entre toutes les zones débloquées pour farmer des équipements, potions et or sans gagner d'XP.

## Fonctionnement

### Accès à la carte
- Nouvelle option "4. Carte des zones" dans le menu principal
- Disponible à tout moment, dès le début du jeu

### Zones disponibles
- Le joueur peut accéder aux zones où il a atteint le niveau requis
- **Niveau requis**: Dernier niveau de la zone précédente (ex: Zone 2 = niveau 19 requis)
- Exemple: Si le joueur est niveau 25, il peut farmer les Zones 1, 2 et 3 (mais pas la Zone 4 qui nécessite niveau 39)

### Restriction d'accès
- **Zone 1**: Niveau 9+ requis
- **Zone 2**: Niveau 19+ requis
- **Zone 3**: Niveau 29+ requis
- **Zone 4**: Niveau 39+ requis
- **Zone 5**: Niveau 49+ requis
- **Zone 6**: Niveau 59+ requis
- **Zone 7**: Niveau 69+ requis
- **Zone 8**: Niveau 79+ requis
- **Zone 9**: Niveau 89+ requis
- **Zone 10**: Niveau 99+ requis

### Sélection d'une zone
1. Le joueur choisit une zone dans la carte
2. Animation de téléportation avec changement de couleurs
3. Le joueur entre en "Mode Farm" dans cette zone
4. Menu spécial avec option "Retour à la carte"

## Mode Farm via Carte

### Caractéristiques
- **PV restaurés à 100%** avant chaque combat
- **Aucune XP gagnée** (évite la progression involontaire)
- **Drops normaux**: équipements, potions, or basés sur le niveau du joueur
- **Monstres de la zone**: Les ennemis correspondent à la zone choisie, pas au niveau du joueur

### Exemple concret
```
Joueur niveau 35, Zone actuelle: 4

Va dans la carte → Choisit Zone 2
- Monstres: Chauve-Souris, Goblin, Serpent (monstres de Zone 2)
- Force des monstres: Basée sur niveau 35 (facile à battre)
- Drops: Équipements niveau 35 (bons drops)
- XP: Aucune
- PV: Restaurés à 100% avant chaque combat

Joueur niveau 25, Zone actuelle: 3

Va dans la carte → Essaie d'accéder à Zone 4
- ❌ VERROUILLÉE: Niveau 39 requis
- ✅ Peut accéder aux Zones 1, 2, 3 (niveau 29+ atteint)
```

## Correspondance Zones/Monstres

### Zone 1 (Niveaux 1-9) - Terres des Débutants
- Slime
- Squelette
- Araignée
- **Couleur**: Vert clair (fond vert foncé, texte blanc)

### Zone 2 (Niveaux 10-19) - Forêt Sombre
- Chauve-Souris
- Goblin
- Serpent
- **Couleur**: Vert foncé (fond noir, texte vert)

### Zone 3 (Niveaux 20-29) - Montagnes Rocheuses
- Groupes de 2-5: Slime, Squelette, Araignée
- **Couleur**: Gris (fond gris foncé, texte blanc)

### Zone 4 (Niveaux 30-39) - Désert Maudit
- Groupes de 2-5: Chauve-Souris, Goblin, Serpent
- **Couleur**: Jaune/Sable (fond jaune foncé, texte noir)

### Zone 5 (Niveaux 40-49) - Crypte Hantée
- Chien-Loup
- Zombie
- Petit Démon
- **Niveau 50**: Mini-Boss (Slime Titan)
- **Couleur**: Violet sombre (fond magenta foncé, texte blanc)

### Zone 6 (Niveaux 51-59) - Volcan Ardent
- Chef des Gargouilles
- Frère Gargouilles
- Horde de Gargouilles (groupes de 3-5)
- **Couleur**: Rouge (fond rouge foncé, texte jaune)

### Zone 7 (Niveaux 60-69) - Toundra Glacée
- Minotaure
- Troll
- Méduse
- **Couleur**: Cyan/Bleu (fond cyan foncé, texte blanc)

### Zone 8 (Niveaux 70-79) - Ruines Anciennes
- Maître Occulte (+ Familier Maudit)
- Oracle Déchu
- Basilic
- **Couleur**: Bleu foncé (fond bleu foncé, texte gris)

### Zone 9 (Niveaux 80-89) - Abysses Profonds
- Cerbère
- Statue
- Alien
- **Couleur**: Noir/Rouge (fond noir, texte rouge)

### Zone 10 (Niveaux 90-99) - Royaume des Ténèbres
- Bourreau
- Invocateur
- Chevalier Noir
- **Niveau 100+**: Boss Final (Dragon)
- **Niveau 1000+**: Dieu
- **Couleur**: Noir/Blanc (fond noir, texte blanc)

## Menu en Mode Farm

```
=== MENU FARM (Niveau 35 - Zone 1: Terres des Débutants) ===
Or : 450
>>> MODE FARM : PV restaurés à chaque combat, pas d'XP

1 Combat
2 Inventaire
3 Boutique
4 Retour à la carte
5 Sauvegarder
6 Sauvegarde rapide
7 Quitter
```

## Différence avec le Mode Farm Normal

### Mode Farm Normal (via "Changer de zone")
- Activé quand le joueur atteint le niveau max de sa zone (ex: niveau 9 en Zone 1)
- Reste dans la zone actuelle
- PV restaurés, pas d'XP
- Pour progresser: doit changer de zone (monte de niveau)

### Mode Farm via Carte
- Accessible à tout moment
- Peut choisir n'importe quelle zone débloquée
- PV restaurés, pas d'XP
- Retour à la carte quand on veut
- Ne bloque pas la progression normale

## Stratégies d'utilisation

### Farm de zones faciles (Zones 1-2)
- **Avantage**: Combats très faciles, rapides
- **Inconvénient**: Drops basés sur ton niveau (pas de pénalité)
- **Utilité**: Farm rapide d'or et potions

### Farm de zones difficiles (Zone actuelle)
- **Avantage**: Monstres plus forts = meilleurs drops
- **Inconvénient**: Combats plus longs
- **Utilité**: Maximiser les chances de drops épiques/légendaires

### Farm ciblé
- Besoin d'équipement spécifique? Farm ta zone actuelle
- Besoin d'or rapide? Farm les zones faciles
- Préparation pour zone suivante? Farm ta zone actuelle

## Sauvegarde

Le système de sauvegarde enregistre:
- Zone actuelle (progression)
- ZoneFarm (null si pas en mode farm via carte)
- Toutes les stats et équipements

Quand tu charges une partie en mode farm, tu retournes automatiquement dans la zone de farm.

## Conseils

1. **Avant de changer de zone**: Farm ta zone actuelle pour obtenir le meilleur équipement
2. **Niveaux 30-40 difficiles?**: 
   - Si niveau 39+: Retourne en Zone 2 (Chauve-Souris, Goblin, Serpent) pour farmer facilement
   - Si niveau 29-38: Farm en Zone 3 avec les groupes de débutants
3. **Besoin d'or?**: Farm les zones faciles (combats rapides)
4. **Optimisation**: Les drops sont basés sur ton niveau, pas la zone = farm où tu veux (si débloquée)!
5. **Débloquer les zones**: Atteins le niveau requis de chaque zone pour pouvoir y farmer plus tard
6. **Couleurs**: Quand tu quittes le jeu, la console revient en noir et blanc automatiquement
