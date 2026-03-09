# RPG Console Game

Un jeu RPG en console développé en C# avec système de classes, quêtes, zones et équipements.

## Fonctionnalités

### Classes et Progression
- **5 Classes jouables** : Guerrier, Mage, Assassin, Archer, Satan (classe cachée)
- **Progression illimitée** : Montée en niveau jusqu'au niveau 999+
- **12 Zones** avec difficulté progressive (incluant Antre du Dragon et Domaine Divin)
- **Stats fixes par rareté** : Équipements avec statistiques cohérentes et prévisibles

### Système de Combat
- **28 types de monstres** avec IDs uniques et compétences spéciales
- **Boss épiques** : Dragon (zone 11) et Dieu (zone 12)
- **Mécaniques avancées** : Saignement, poison, pétrification, gel, invocations
- **Compétences de classe** : Chaque classe a ses propres capacités uniques

### Équipements
- **4 raretés** : Commun, Rare, Épique, Légendaire
- **Stats fixes par rareté** :
  - Armes : 50/100/200/400 ATK
  - Armures : 100-10/250-25/500-50/1000-100 PV-DEF
  - Accessoires : 30-50-5/60-100-10/120-200-20/250-400-40 ATK-PV-DEF
- **Effets spéciaux** (Épique/Légendaire uniquement) :
  - Armes : 15%/25% chance de coup critique (x2 dégâts)
  - Armures : 15%/25% chance de réduction de dégâts (25%)
  - Accessoires : Effets uniques par classe

### Système de Quêtes
- **Quêtes variées** : Tuer des monstres, obtenir équipements, gagner combats
- **Récompenses** : Or, équipements légendaires, potions
- **Progression sauvegardée** : Toutes les quêtes sont enregistrées

### Modes de Jeu
- **Mode Histoire** : Progression linéaire à travers les zones
- **Mode Farm** : Rejouer des zones débloquées pour farmer équipements et or
- **Carte des zones** : Accès rapide aux zones débloquées
- **Boutique par zone** : Acheter équipements adaptés à votre niveau

### Sauvegarde
- **5 slots de sauvegarde** avec progression complète
- **Sauvegarde automatique** : Inventaire, quêtes, équipements, statistiques

## Classes Jouables

### Guerrier
- **Spécialité** : Tank avec haute défense
- **Compétence** : Bouclier défensif (bloque toutes les attaques pendant 1 tour)
- **Accessoire** : Anneau de Rage (bonus ATK quand PV bas)
- **Stats de base** : 200 PV, 20 ATK

### Mage
- **Spécialité** : Magie et contrôle de zone
- **Compétences** : Sort de dégâts, Sort de glace zone, Sort de soin
- **Accessoire** : Amulette de Régénération (3%/5% PV par tour)
- **Stats de base** : 120 PV, 28 ATK

### Assassin
- **Spécialité** : Dégâts élevés et enchaînements
- **Compétence** : Attaque avec vol de vie + rejoue après chaque kill
- **Accessoire** : Bracelet du Tueur (+25/+50 ATK par kill)
- **Stats de base** : 140 PV, 26 ATK

### Archer
- **Spécialité** : Saignement et esquive
- **Compétences** : Tir précis (x2 dégâts + saignement), Esquive (15% par ennemi)
- **Accessoire** : Bague Vampirique (15%/25% vol de vie SI ennemi saigne)
- **Stats de base** : 150 PV, 24 ATK

### Satan (Classe Cachée)
- **Spécialité** : Puissance brute
- **Stats de base** : 666 PV, 66 ATK
- **Déblocage** : Secret à découvrir

## Zones et Progression

| Zone | Nom | Niveau Requis | Boss/Monstres Spéciaux |
|------|-----|---------------|------------------------|
| 1 | Forêt Sombre | 1 | Slime, Goblin, Loup |
| 2 | Caverne Profonde | 10 | Chauve-souris, Araignée, Serpent |
| 3 | Marais Maudit | 20 | Zombie, Squelette, Troll |
| 4 | Ruines Antiques | 30 | Statue, Méduse, Basilic |
| 5 | Donjon Oublié | 40 | Minotaure, Chevalier Noir, Bourreau |
| 6 | Temple Maudit | 50 | Invocateur, Familier Maudit, Oracle Déchu |
| 7 | Forteresse Noire | 60 | Gargouilles (Chef, Frères, Horde) |
| 8 | Abîme Infernal | 70 | Petit Démon, Cerbère, Maître Occulte |
| 9 | Portail Dimensionnel | 80 | Alien (Mini-Boss) |
| 10 | Nexus du Chaos | 90 | Slime Titan (Mini-Boss) |
| 11 | Antre du Dragon | 99 | Dragon (Boss final) |
| 12 | Domaine Divin | 999 | Dieu (Boss ultime) |

## Structure du projet

```
RPG/
├── Factories/          # Création des objets (Joueur, Monstre, Equipement)
├── Managers/           # Gestion du jeu (Combat, Quêtes, Sauvegarde)
├── Models/             # Modèles de données
│   ├── Classes/        # 5 classes jouables
│   ├── Monstres/       # 28 types de monstres
│   ├── Equipement.cs   # Système d'équipements
│   ├── Quete.cs        # Système de quêtes
│   └── MonstreId.cs    # IDs uniques des monstres
├── UI/                 # Interface utilisateur (menus)
├── docs/               # Documentation détaillée
└── Program.cs          # Point d'entrée
```

## Compilation et exécution

```bash
dotnet build
dotnet run
```

## Documentation

Voir le dossier `docs/` pour la documentation détaillée des systèmes :

### Systèmes Principaux
- **SYSTEME_ID_MONSTRES.md** : IDs uniques des 28 monstres et distribution par zone
- **SYSTEME_STATS_FIXES.md** : Stats fixes par rareté et effets spéciaux
- **SYSTEME_QUETES.md** : Types de quêtes et récompenses
- **SYSTEME_ZONES.md** : Progression et déblocage des zones
- **SYSTEME_CARTE_ZONES.md** : Navigation rapide entre zones

### Systèmes de Boutique
- **SYSTEME_BOUTIQUE_PAR_ZONE.md** : Boutiques adaptées par zone
- **SYSTEME_BOUTIQUE_EQUIPEMENTS.md** : Achat d'équipements
- **SYSTEME_DROP_PAR_ZONE.md** : Système de drop d'équipements

### Équipements et Bonus
- **EQUIPEMENTS_SPECIAUX.md** : Équipements uniques et leurs effets
- **BONUS_CLASSE_EQUIPEMENTS.md** : Bonus pour équipements de la bonne classe
- **ACCESSOIRES_PAR_CLASSE.md** : Accessoires spécifiques par classe
- **TALISMAN_UNIVERSEL.md** : Talisman utilisable par toutes les classes

### Améliorations et Corrections
- **AMELIORATIONS_INTERFACE.md** : Améliorations de l'interface utilisateur
- **AMELIORATIONS_INVENTAIRE.md** : Gestion de l'inventaire
- **AMELIORATIONS_JOUABILITE.md** : Améliorations du gameplay
- **CORRECTIONS_QUETES.md** : Corrections du système de quêtes
- **RECALCUL_STATS.md** : Système de recalcul des statistiques
- **CONVERSION_POTIONS.md** : Conversion automatique potions → or

## Guide Git

Voir **GUIDE_GIT.md** pour :
- Installation de Git
- Configuration initiale
- Commandes de base
- Workflow quotidien
- Sauvegarde sur GitHub

## Sauvegardes

Les fichiers de sauvegarde sont stockés dans `bin/Debug/net9.0/` :
- `save1.txt` à `save5.txt` : 5 slots de sauvegarde disponibles
- Sauvegarde complète : Niveau, XP, Or, Inventaire, Équipements, Quêtes, Zones débloquées

## Développement

- **Langage** : C# (.NET 9.0)
- **Architecture** : MVC-like avec séparation des responsabilités
- **Patterns** : Factory, Manager, Inheritance
- **Version** : v1.0 (Mars 2026)

## Fonctionnalités Récentes

### v1.0 (Mars 2026)
- ✅ Système d'IDs uniques pour les 28 monstres
- ✅ Stats fixes par rareté d'équipement
- ✅ Progression jusqu'au niveau 999+
- ✅ Zones 11 (Dragon) et 12 (Dieu) ajoutées
- ✅ Invocateur renforcé avec Squelettes puissants
- ✅ Dragon boss équilibré et challengeant
- ✅ Effets spéciaux d'accessoires par classe :
  - Guerrier : Rage (+1% ATK par 2% PV perdu / +1% par 1% sous 50% PV)
  - Mage : Régénération (3%/5% PV par tour)
  - Assassin : Tueur (+25/+50 ATK par kill)
  - Archer : Vampirisme (15%/25% vol de vie SI saignement)
- ✅ Talisman universel avec bonus de drop
- ✅ Conversion automatique potions → or si inventaire plein

## Prochaines Améliorations Possibles

- [ ] Plus de quêtes et récompenses
- [ ] Nouveaux monstres et boss
- [ ] Système d'enchantements
- [ ] Mode multijoueur local
- [ ] Interface graphique
- [ ] Musiques et effets sonores
