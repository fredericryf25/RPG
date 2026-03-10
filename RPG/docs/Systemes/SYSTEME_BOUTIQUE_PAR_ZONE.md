# Systeme de boutique par zone

## Principe

Chaque zone possede sa propre boutique independante avec des equipements adaptes au niveau de la zone et des prix variables.

## Fonctionnement

### Boutiques independantes
- **10 boutiques** (une par zone)
- Chaque boutique a son propre stock et son propre timer
- Le stock se renouvelle toutes les **1 heure** (temps reel)
- **4 equipements** par boutique
- Quand tu achetes un equipement, il disparait jusqu'au prochain renouvellement

### Niveau des equipements par zone

| Zone | Nom | Niveau equipements |
|------|-----|-------------------|
| 1 | Terres des Debutants | 1-10 |
| 2 | Foret Sombre | 8-18 |
| 3 | Montagnes Rocheuses | 16-26 |
| 4 | Desert Maudit | 24-34 |
| 5 | Crypte Hantee | 32-42 |
| 6 | Volcan Ardent | 40-50 |
| 7 | Toundra Glacee | 48-58 |
| 8 | Ruines Anciennes | 56-66 |
| 9 | Abysses Profonds | 64-74 |
| 10 | Royaume des Tenebres | 72+ |

### Raretes par zone

| Zone | Commun | Rare | Epique | Legendaire |
|------|--------|------|--------|------------|
| 1 | 70% | 25% | 4% | 1% |
| 2 | 60% | 28% | 10% | 2% |
| 3 | 50% | 30% | 15% | 5% |
| 4 | 45% | 30% | 18% | 7% |
| 5 | 40% | 30% | 20% | 10% |
| 6 | 35% | 30% | 23% | 12% |
| 7 | 30% | 30% | 25% | 15% |
| 8 | 25% | 30% | 28% | 17% |
| 9 | 20% | 28% | 30% | 22% |
| 10 | 15% | 25% | 35% | 25% |

### Systeme de prix

**Formule de prix d'achat :**
```
Prix = (Niveau × 10 + BonusStats × 5) × MultiplicateurRarete × MultiplicateurZone

Multiplicateur Rarete:
- Commun: 1.0
- Rare: 2.5
- Epique: 5.0
- Legendaire: 10.0

Multiplicateur Zone:
- Zone 1: 0.6 (tres bon marche)
- Zone 2: 0.8
- Zone 3: 1.0 (prix normal)
- Zone 4: 1.2
- Zone 5: 1.4
- Zone 6: 1.6
- Zone 7: 1.8
- Zone 8: 2.0
- Zone 9: 2.3
- Zone 10: 2.5 (tres cher)
```

**Prix de revente :**
- 30% du prix d'achat estime
- Calcule automatiquement selon le niveau et la rarete de l'equipement

### Potions
- **Prix fixe** dans toutes les zones
- Potion soin : 15 or
- Potion rage : 30 or
- Stock illimite (se recharge a chaque visite)

## Avantages du systeme

1. **Progression claire** : Chaque zone offre des equipements adaptes
2. **Pas de limite de niveau** : Tu peux acheter n'importe quel equipement si tu as l'or
3. **Stock persistant** : Les equipements restent 1 heure, pas besoin de se depecher
4. **Boutiques independantes** : Tu peux visiter plusieurs zones pour comparer
5. **Prix equilibres** : Zone 1 bon marche, Zone 10 tres cher
6. **Revente rentable** : 30% du prix d'achat (au lieu de prix fixes ridicules)

## Exemples de prix

### Zone 1 (Multiplicateur 0.6)
- Epee commune niveau 5 : ~45 or
- Epee rare niveau 8 : ~180 or
- Epee epique niveau 10 : ~450 or

### Zone 5 (Multiplicateur 1.4)
- Epee commune niveau 35 : ~350 or
- Epee rare niveau 40 : ~1,750 or
- Epee epique niveau 42 : ~4,900 or

### Zone 10 (Multiplicateur 2.5)
- Epee commune niveau 75 : ~1,875 or
- Epee rare niveau 80 : ~10,000 or
- Epee legendaire niveau 85 : ~42,500 or

## Strategie recommandee

1. **Debut de jeu** : Achete en zone 1-2 (bon marche)
2. **Milieu de jeu** : Farm de l'or et achete en zone 4-6
3. **Fin de jeu** : Achete des legendaires en zone 9-10
4. **Revente** : Vends tes vieux equipements pour financer les nouveaux
5. **Timer** : Visite plusieurs boutiques pour trouver les meilleurs equipements

## Notes techniques

- Le timer est en temps reel (pas de triche en rechargeant)
- Les donnees de boutique sont sauvegardees avec le joueur
- Compatible avec le mode farm (utilise la zone de farm)
- Les anciennes sauvegardes fonctionnent (boutiques vides au debut)
