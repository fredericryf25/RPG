# SYSTÈME DE ZONES

## 🎯 CONCEPT

Le jeu est divisé en 10 zones, chacune correspondant à une tranche de 10 niveaux. Le joueur progresse de zone en zone en atteignant les niveaux multiples de 10.

---

## 📍 LES 10 ZONES

### Zone 1 (Niveaux 1-10): Terres des Débutants
**Couleurs:** Fond vert foncé, texte blanc
**Description:** Les terres verdoyantes où tout aventurier commence. Des créatures faibles peuplent ces lieux paisibles.

### Zone 2 (Niveaux 11-20): Forêt Sombre
**Couleurs:** Fond noir, texte vert
**Description:** Une forêt dense et sombre où rôdent les morts-vivants. L'obscurité cache de nombreux dangers...

### Zone 3 (Niveaux 21-30): Montagnes Rocheuses
**Couleurs:** Fond gris foncé, texte blanc
**Description:** Des montagnes escarpées habitées par des créatures robustes. Le froid et la pierre sont tes seuls compagnons.

### Zone 4 (Niveaux 31-40): Désert Maudit
**Couleurs:** Fond jaune foncé, texte noir
**Description:** Un désert aride où le soleil brûle et le poison coule. Les créatures exotiques y règnent en maîtres.

### Zone 5 (Niveaux 41-50): Crypte Hantée
**Couleurs:** Fond magenta foncé, texte blanc
**Description:** Une crypte ancienne où les morts refusent de reposer. La magie noire imprègne chaque pierre...

### Zone 6 (Niveaux 51-60): Volcan Ardent
**Couleurs:** Fond rouge foncé, texte jaune
**Description:** Un volcan actif où la lave coule à flots. Les démons et créatures infernales y prospèrent.

### Zone 7 (Niveaux 61-70): Toundra Glacée
**Couleurs:** Fond cyan foncé, texte blanc
**Description:** Une toundra glacée balayée par des vents éternels. Seuls les plus forts survivent au froid mordant.

### Zone 8 (Niveaux 71-80): Ruines Anciennes
**Couleurs:** Fond bleu foncé, texte gris
**Description:** Des ruines millénaires chargées de magie ancienne. Les secrets oubliés attendent d'être découverts...

### Zone 9 (Niveaux 81-90): Abysses Profonds
**Couleurs:** Fond noir, texte rouge
**Description:** Les profondeurs abyssales où la lumière n'existe plus. Des horreurs indicibles rampent dans les ténèbres.

### Zone 10 (Niveaux 91-100+): Royaume des Ténèbres
**Couleurs:** Fond noir, texte blanc
**Description:** Le royaume des ténèbres, domaine du mal absolu. Seuls les héros légendaires osent s'y aventurer...

---

## 🎮 FONCTIONNEMENT

### Progression Normale

1. **Niveaux 1-9:** Tu combats et gagnes de l'XP normalement
2. **Niveau 10 atteint:** Message "Tu peux maintenant accéder à la Zone 2!"
3. **Menu principal:** L'option "4. Changer de zone (disponible!)" apparaît
4. **Choix du joueur:**
   - Avancer vers Zone 2
   - Rester en Zone 1 (mode farm)

### Mode Farm

Si tu choisis de rester dans une zone alors que tu as atteint le niveau max:
- ❌ **Plus d'XP gagnée** (bloquée)
- ✅ **Équipements droppent** normalement
- ✅ **Gold gagné** tous les 10 niveaux (si tu continues à monter)
- ✅ **Combats normaux** (monstres basés sur ton niveau)
- ✅ **Tu peux changer de zone quand tu veux**

### Changement de Zone

Quand tu changes de zone:
1. **Animation de transition** avec barre de chargement
2. **Changement des couleurs** de la console
3. **Écran d'entrée** avec le nom de la zone
4. **Description** de la nouvelle zone
5. **Reprise du jeu** avec gain d'XP réactivé

---

## 📊 AFFICHAGE

### Menu Principal
```
=== MENU (Niveau 15 - Zone 2: Forêt Sombre) ===
Or : 150
1 Explorer
2 Inventaire
3 Boutique
4 Changer de zone (disponible!)  ← Apparaît quand niveau multiple de 10
5 Sauvegarder
6 Sauvegarde rapide
7 Quitter
```

### En Combat (Mode Farm)
```
Des ennemis apparaissent...
[Zone 1: Terres des Débutants - MODE FARM - Pas d'XP]

===== COMBAT =====
```

### Écran de Changement de Zone
```
╔════════════════════════════════════════╗
║        CHANGEMENT DE ZONE              ║
╚════════════════════════════════════════╝

Zone actuelle: Zone 1 - Terres des Débutants
Niveaux: 1-10

Zone suivante: Zone 2 - Forêt Sombre
Niveaux: 11-20

>>> ATTENTION:
• Si tu avances: Les ennemis seront plus forts!
• Si tu restes: Tu ne gagneras plus d'XP (farm uniquement)

1. Avancer vers la zone suivante
2. Rester dans cette zone (mode farm)
3. Annuler
```

### Animation de Transition
```
          Changement de zone...
          ▓▓▓▓▓▓▓▓▓▓

[Changement de couleurs]

╔════════════════════════════════════════════════════╗
║                                                    ║
║          ZONE 2: FORÊT SOMBRE                     ║
║                                                    ║
╚════════════════════════════════════════════════════╝

  Une forêt dense et sombre où rôdent les morts-vivants.
  L'obscurité cache de nombreux dangers...

>>> Appuie pour continuer ton aventure...
```

---

## 💾 SAUVEGARDE

Le système de zones est sauvegardé:
- `Zone` actuelle (1-10)
- `PeutChangerZone` (true/false)

Quand tu charges une partie, les couleurs de ta zone sont automatiquement appliquées.

---

## ⚙️ DÉTAILS TECHNIQUES

### Ce qui change:
- Affichage de la zone dans le menu
- Couleurs de la console selon la zone
- Blocage de l'XP si niveau ≥ zone × 10
- Option "Changer de zone" dans le menu

### Ce qui NE change PAS:
- **MonstreFactory reste identique**
- Les monstres apparaissent selon ton niveau (pas la zone)
- La logique de combat reste la même
- Les drops d'équipement restent identiques

---

## 🎯 STRATÉGIES

### Avancer rapidement
- Change de zone dès que possible
- Progression rapide vers le niveau 100
- Moins de temps pour farmer

### Farmer avant d'avancer
- Reste dans une zone pour obtenir des équipements
- Utile pour obtenir des Légendaires
- Prépare-toi mieux pour la zone suivante

### Équilibré
- Change de zone tous les 2-3 niveaux au-dessus du minimum
- Exemple: Atteins niveau 13 en Zone 1, puis passe en Zone 2
- Bon compromis entre progression et farm

---

## 💡 CONSEILS

1. **Ne reste pas trop longtemps en mode farm** - Les monstres deviennent trop faciles
2. **Change de zone quand tu te sens prêt** - Pas d'obligation
3. **Les couleurs changent l'ambiance** - Profite de l'immersion!
4. **Sauvegarde avant de changer de zone** - Au cas où
5. **Tu peux toujours revenir** - Le système est flexible

---

## 🎨 PALETTE DE COULEURS

| Zone | Fond | Texte | Ambiance |
|------|------|-------|----------|
| 1 | Vert foncé | Blanc | Nature, débutant |
| 2 | Noir | Vert | Forêt sombre, mystère |
| 3 | Gris foncé | Blanc | Montagne, froid |
| 4 | Jaune foncé | Noir | Désert, chaleur |
| 5 | Magenta foncé | Blanc | Crypte, magie noire |
| 6 | Rouge foncé | Jaune | Volcan, feu |
| 7 | Cyan foncé | Blanc | Glace, froid extrême |
| 8 | Bleu foncé | Gris | Ruines, ancien |
| 9 | Noir | Rouge | Abysses, horreur |
| 10 | Noir | Blanc | Ténèbres, final |

---

## ✅ AVANTAGES DU SYSTÈME

1. **Progression claire** - Tu sais toujours où tu en es
2. **Choix stratégique** - Avancer ou farmer
3. **Immersion visuelle** - Couleurs différentes par zone
4. **Flexibilité** - Change de zone quand tu veux
5. **Rejouabilité** - Différentes stratégies possibles
6. **Objectifs clairs** - Atteindre niveau 10, 20, 30...
7. **Farming intelligent** - Reste dans une zone pour équipement
8. **Ambiance** - Chaque zone a son identité

Le système de zones ajoute une couche de progression et d'immersion sans changer la mécanique de base du jeu!
