# Système de Conversion des Potions en Or

## Fonctionnalité
Lorsqu'une potion est trouvée en récompense de combat mais que l'inventaire est plein, elle est automatiquement convertie en pièces d'or.

## Valeurs de Conversion
- **Potion de soin**: 10 pièces d'or
- **Potion de rage**: 20 pièces d'or

## Logique
Les potions ont une valeur de revente inférieure à leur prix d'achat:
- Potion de soin: Achat 15g → Revente 10g (66%)
- Potion de rage: Achat 30g → Revente 20g (66%)

## Exemple en Jeu
```
>>> Tu as vaincu Goblin !
>>> Une potion de soin trouvée mais ton inventaire est plein !
>>> Convertie en 10 pièces d'or
```

## Avantages
1. **Pas de perte**: Les récompenses ne sont jamais gaspillées
2. **Gestion automatique**: Pas besoin de vider l'inventaire manuellement
3. **Économie équilibrée**: La conversion rapporte moins que le prix d'achat

## Limites d'Inventaire
- **Potions de soin**: Maximum 10
- **Potions de rage**: Maximum 6

Quand ces limites sont atteintes, toute nouvelle potion trouvée est automatiquement convertie en or.
