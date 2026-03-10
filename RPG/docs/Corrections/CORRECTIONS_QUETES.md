# Corrections du Système de Quêtes

## Problèmes Corrigés

### 1. Bug Chauve-Souris ✅

**Problème**: Les kills de Chauves-Souris ne se comptabilisaient pas dans la quête de Zone 2.

**Cause**: Incohérence entre le nom du monstre dans le jeu ("Chauve Souris" avec espace) et le nom dans la quête ("Chauve-Souris" avec tiret).

**Solution**: Modifié la quête pour utiliser "Chauve Souris" (avec espace) pour correspondre au nom du monstre.

**Fichier modifié**: `Managers/QuestManager.cs` ligne 31

### 2. Récompenses de Zone Améliorées ✅

**Ancien système**:
- 1 équipement aléatoire (arme OU armure)
- Zone 10: 2 équipements
- Rareté: Zone 1 = Rare, Zones 2-5 = Épique, Zones 6-10 = Légendaire

**Nouveau système**:
- 3 équipements GARANTIS par zone: Arme + Armure + Accessoire
- Tous adaptés à la classe du joueur
- Rareté progressive:
  - Zones 1-3: Rare
  - Zones 4-6: Épique
  - Zones 7-10: Légendaire

## Détails des Nouvelles Récompenses

### Zones 1-3 (Rare)
**Exemple pour un Guerrier:**
- Épée d'acier [RARE] (+12 ATK + bonus classe)
- Armure de mailles [RARE] (+44 PV, +6 DEF + bonus classe)
- Anneau d'argent [RARE] (+8 ATK, +20 PV, +3 DEF)

### Zones 4-6 (Épique)
**Exemple pour un Mage:**
- Sceptre arcanique [ÉPIQUE] (+33 ATK + 15% crit + bonus classe)
- Robe du mage [ÉPIQUE] (+90 PV, +18 DEF + 20% réduction + bonus classe)
- Amulette du gardien [ÉPIQUE] (+18 ATK, +45 PV, +6 DEF + Régénération Magique)

### Zones 7-10 (Légendaire)
**Exemple pour un Assassin:**
- Croc de la mort [LÉGENDAIRE] (+115 ATK + 25% crit + bonus classe)
- Tunique immortelle [LÉGENDAIRE] (+300 PV, +50 DEF + 30% réduction + bonus classe)
- Bracelet éternel [LÉGENDAIRE] (+30 ATK, +75 PV, +10 DEF + Instinct du Tueur)

## Progression Complète

### Zone 1 - Terres des Débutants
- Or: 100
- Équipements: 3x Rare (Arme, Armure, Accessoire)

### Zone 2 - Forêt Sombre
- Or: 200
- Équipements: 3x Rare (Arme, Armure, Accessoire)

### Zone 3 - Montagnes Rocheuses
- Or: 300
- Équipements: 3x Rare (Arme, Armure, Accessoire)

### Zone 4 - Désert Maudit
- Or: 500
- Équipements: 3x Épique (Arme, Armure, Accessoire)

### Zone 5 - Crypte Hantée
- Or: 700
- Équipements: 3x Épique (Arme, Armure, Accessoire)

### Zone 6 - Volcan Ardent
- Or: 1000
- Équipements: 3x Épique (Arme, Armure, Accessoire)

### Zone 7 - Toundra Glacée
- Or: 1500
- Équipements: 3x Légendaire (Arme, Armure, Accessoire)

### Zone 8 - Ruines Anciennes
- Or: 2000
- Équipements: 3x Légendaire (Arme, Armure, Accessoire)

### Zone 9 - Abysses Profonds
- Or: 3000
- Équipements: 3x Légendaire (Arme, Armure, Accessoire)

### Zone 10 - Royaume des Ténèbres
- Or: 5000
- Équipements: 3x Légendaire (Arme, Armure, Accessoire)

## Récompenses Totales

En complétant toutes les quêtes du jeu, le joueur obtient:

**Or total**: 13 900 or (inchangé)

**Équipements**:
- 9 Rares (3 zones × 3 équipements)
- 9 Épiques (3 zones × 3 équipements)
- 12 Légendaires (4 zones × 3 équipements)
- **Total: 30 équipements** (au lieu de 11)

**Composition**:
- 10 Armes (3 Rares, 3 Épiques, 4 Légendaires)
- 10 Armures (3 Rares, 3 Épiques, 4 Légendaires)
- 10 Accessoires (3 Rares, 3 Épiques, 4 Légendaires)

## Avantages du Nouveau Système

1. **Équipement complet garanti**: Chaque zone donne un set complet (arme + armure + accessoire)
2. **Progression claire**: Rare → Épique → Légendaire selon les zones
3. **Accessoires garantis**: Plus besoin de farmer pour obtenir des accessoires de classe
4. **Équilibré**: Les accessoires ont leurs effets spéciaux (Rage, Régénération, etc.)
5. **Adapté à la classe**: Tous les équipements correspondent à ta classe

## Exemple de Progression

**Guerrier qui complète toutes les quêtes:**

**Zones 1-3 (Rare):**
- 3× Épée d'acier
- 3× Armure de mailles
- 3× Anneau d'argent

**Zones 4-6 (Épique):**
- 3× Lame de feu (15% crit)
- 3× Armure de plates (20% réduction)
- 3× Anneau d'or (Rage du Guerrier)

**Zones 7-10 (Légendaire):**
- 4× Excalibur (25% crit)
- 4× Armure divine (30% réduction)
- 4× Anneau unique (Rage du Guerrier)

## Notes Importantes

- Les équipements sont créés au niveau du joueur au moment de la récompense
- Les effets spéciaux des accessoires sont actifs (Rage, Régénération, Tueur, Vampirisme)
- Les bonus de classe sont appliqués automatiquement
- Le système est rétrocompatible avec les anciennes sauvegardes

## Fichiers Modifiés

- `Managers/QuestManager.cs`:
  - Correction du nom "Chauve Souris"
  - Modification de `ReclamerRecompenseZone()` pour donner 3 équipements
  - Modification de `CreerEquipementPourClasse()` pour accepter le type d'équipement
  - Ajout de la création d'accessoires avec effets spéciaux
