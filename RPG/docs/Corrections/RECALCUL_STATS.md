# Système de Recalcul des Statistiques

## Problème
Les anciennes sauvegardes utilisaient l'ancienne progression (+12 PV, +3 ATK par niveau).
Avec la nouvelle progression (+15 PV, +4 ATK par niveau), les joueurs qui chargent une ancienne sauvegarde sont désavantagés.

## Solution Implémentée
Recalcul automatique des statistiques de base lors du chargement d'une sauvegarde.

## Fonctionnement

### Stats de Base par Classe
- **Guerrier**: 250 PV, 28 ATK
- **Mage**: 140 PV, 28 ATK
- **Assassin**: 160 PV, 30 ATK
- **Archer**: 150 PV, 24 ATK
- **Satan**: 666 PV, 666 ATK

### Formules de Progression
- **VieMaxBase** = Stats de base + (Niveau - 1) × 15
- **DegatsBase** = Stats de base + (Niveau - 1) × 4

### Processus de Recalcul
1. Lors du chargement d'une sauvegarde, le système calcule les stats attendues selon le niveau actuel
2. Si les stats actuelles sont inférieures aux stats attendues, elles sont recalculées
3. Les PV sont restaurés à 100% après le recalcul
4. Un message informe le joueur des changements

### Exemple
**Guerrier niveau 30 avec ancienne sauvegarde:**
- Ancienne VieMaxBase: 250 + (29 × 12) = 598 PV
- Nouvelle VieMaxBase: 250 + (29 × 15) = 685 PV
- Gain: +87 PV

- Anciens DegatsBase: 28 + (29 × 3) = 115 ATK
- Nouveaux DegatsBase: 28 + (29 × 4) = 144 ATK
- Gain: +29 ATK

## Fichiers Modifiés
- `Managers/SaveManager.cs`: Ajout de la méthode `RecalculerStatsBase()`

## Avantages
- Compatibilité totale avec les anciennes sauvegardes
- Mise à niveau automatique sans intervention du joueur
- PV restaurés à 100% après recalcul
- Aucun impact sur les nouvelles sauvegardes
