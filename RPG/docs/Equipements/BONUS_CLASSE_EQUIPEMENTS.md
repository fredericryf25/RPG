# Système de Bonus de Classe pour Équipements

## Résumé des Modifications

### 1. Affichage de la Classe Correspondante

Chaque équipement affiche maintenant la classe à laquelle il correspond :

#### Dans l'Inventaire Principal
```
ÉQUIPEMENT ACTUEL:
Arme      : [RARE] Épée d'acier (Classe: Guerrier)
Armure    : [ÉPIQUE] Robe du mage (Classe: Mage)
Accessoire: [COMMUN] Anneau de cuivre
```

#### Dans la Gestion d'Équipement
```
--- ARMES ---
1. [RARE] Épée d'acier | Classe: Guerrier | +12ATK [ÉQUIPÉ]
2. [COMMUN] Dague acérée | Classe: Assassin | +6ATK

--- ARMURES ---
3. [ÉPIQUE] Robe du mage | Classe: Mage | +45PV | +9DEF
4. [RARE] Tunique renforcée | Classe: Assassin | +20PV | +4DEF

--- ACCESSOIRES ---
5. [COMMUN] Anneau de cuivre | +4ATK | +10PV | +2DEF
```

### 2. Correspondances Classe-Équipement

#### Guerrier
- **Armes** : Épées, Excalibur
- **Armures** : Armures, Plastrons

#### Mage
- **Armes** : Bâtons, Sceptres
- **Armures** : Robes

#### Assassin
- **Armes** : Dagnes, Crocs
- **Armures** : Tuniques

#### Archer
- **Armes** : Arcs

### 3. Bonus de Classe par Rareté

Lorsqu'un joueur équipe un équipement correspondant à sa classe, il reçoit des bonus additionnels :

#### Pour les Armes (Bonus ATK)
- **Commun** : +2 ATK
- **Rare** : +3 ATK
- **Épique** : +5 ATK
- **Légendaire** : +8 ATK

#### Pour les Armures (Bonus DEF)
- **Commun** : +1 DEF
- **Rare** : +2 DEF
- **Épique** : +3 DEF
- **Légendaire** : +5 DEF

### 4. Exemple Concret

Un **Guerrier** niveau 20 trouve une **Épée d'acier [RARE]** :
- Stats de base : +12 ATK (selon niveau et rareté)
- Bonus de classe : +3 ATK (car Rare + Guerrier)
- **Total : +15 ATK**

Un **Mage** niveau 20 trouve la même **Épée d'acier [RARE]** :
- Stats de base : +12 ATK
- Bonus de classe : 0 (pas un Guerrier)
- **Total : +12 ATK**

## Fichiers Modifiés

1. **Models/Equipement.cs**
   - Ajout de la méthode `GetClasseCorrespondante()`
   - Mise à jour de `AfficherStats()` pour afficher la classe

2. **Factories/EquipementFactory.cs**
   - Ajout de la méthode `DeterminerClasseEquipement()`
   - Calcul des bonus de classe dans `CreerEquipement()`

3. **UI/MenuManager.cs**
   - Mise à jour de `AfficherInventaire()` pour afficher la classe des équipements équipés
   - Mise à jour de `GererEquipement()` pour afficher la classe dans la liste d'équipements
   - Mise à jour de `CreerEquipementBoutique()` pour appliquer les bonus de classe

## Notes Importantes

- Les accessoires n'ont généralement pas de classe spécifique (sauf exceptions)
- Les bonus de classe sont automatiquement appliqués lors de l'équipement
- Les stats affichées dans l'inventaire incluent déjà les bonus de classe
- Le système fonctionne aussi bien pour les équipements trouvés que ceux achetés en boutique
