# Système d'ID des Monstres

## Vue d'ensemble

Chaque monstre possède maintenant un ID unique (MonstreId) qui permet d'éviter les problèmes de correspondance de noms dans les quêtes.

## Avantages du système

- Plus de problèmes de noms mal orthographiés dans les quêtes
- Identification précise et fiable des monstres
- Facilite l'ajout de nouveaux monstres
- Permet de renommer les monstres sans casser les quêtes

## Liste complète des monstres et leurs IDs

### Zone 1 - Terres des Débutants (Niveaux 1-9)
| ID | Nom du monstre | Classe C# | Apparition |
|----|----------------|-----------|------------|
| 1  | Slime          | Slime     | 33%        |
| 5  | Squelette      | Squelette | 33%        |
| 3  | Araignée       | Araignee  | 34%        |

### Zone 2 - Forêt Sombre (Niveaux 10-19)
| ID | Nom du monstre  | Classe C#     | Apparition |
|----|-----------------|---------------|------------|
| 2  | Chauve Souris   | ChauveSouris  | 33%        |
| 7  | Goblin          | Goblin        | 33%        |
| 6  | Serpent         | Serpent       | 34%        |

### Zone 3 - Montagnes Rocheuses (Niveaux 20-29)
Groupes de 2-4 monstres :
| ID | Nom du monstre | Classe C#  | Apparition |
|----|----------------|------------|------------|
| 1  | Slime          | Slime      | 33%        |
| 5  | Squelette      | Squelette  | 33%        |
| 3  | Araignée       | Araignee   | 34%        |

### Zone 4 - Désert Maudit (Niveaux 30-39)
Groupes de 2-4 monstres :
| ID | Nom du monstre  | Classe C#     | Apparition |
|----|-----------------|---------------|------------|
| 2  | Chauve Souris   | ChauveSouris  | 33%        |
| 7  | Goblin          | Goblin        | 33%        |
| 6  | Serpent         | Serpent       | 34%        |

### Zone 5 - Crypte Hantée (Niveaux 40-49)
| ID | Nom du monstre    | Classe C#       | Apparition |
|----|-------------------|-----------------|------------|
| 4  | Chien Loup        | ChienLoup       | 33%        |
| 8  | Zombie            | Zombie          | 33%        |
| 9  | Petit Démon       | PetitDemon      | 34%        |

**Niveau 50 spécial** :
| ID | Nom du monstre | Classe C# | Apparition |
|----|----------------|-----------|------------|
| 26 | Slime Titan    | MiniBoss  | 100%       |

### Zone 6 - Volcan Ardent (Niveaux 51-59)
Groupes variables :
| ID | Nom du monstre         | Classe C#          | Apparition      |
|----|------------------------|--------------------|-----------------|
| 13 | Chef des Gargouilles   | ChefGargouilles    | 20% (seul)      |
| 12 | Frère Gargouille       | FrereGargouilles   | 20% (par 2)     |
| 11 | Gargouille             | HordeGargouilles   | 60% (1-5)       |

### Zone 7 - Toundra Glacée (Niveaux 60-69)
| ID | Nom du monstre | Classe C#  | Apparition |
|----|----------------|------------|------------|
| 14 | Minotaure      | Minotaure  | 33%        |
| 15 | Troll          | Troll      | 33%        |
| 16 | Méduse         | Meduse     | 34%        |

### Zone 8 - Ruines Anciennes (Niveaux 70-79)
| ID | Nom du monstre      | Classe C#      | Apparition | Notes                    |
|----|---------------------|----------------|------------|--------------------------|
| 17 | Maître Occulte      | MaitreOcculte  | 33%        | Arrive avec Familier (10)|
| 18 | Oracle Déchu        | OracleDechu    | 17%        |                          |
| 19 | Basilic Venimeux    | Basilic        | 50%        |                          |
| 10 | Familier Maudit     | FamilierMaudit | -          | Invoqué par Maître       |

### Zone 9 - Abysses Profonds (Niveaux 80-89)
| ID | Nom du monstre          | Classe C# | Apparition |
|----|-------------------------|-----------|------------|
| 20 | Cerbère                 | Cerbere   | 33%        |
| 21 | Statue machiavélique    | Statue    | 33%        |
| 22 | Alien                   | Alien     | 34%        |

### Zone 10 - Royaume des Ténèbres (Niveaux 90-99)
| ID | Nom du monstre   | Classe C#      | Apparition | Notes                      |
|----|------------------|----------------|------------|----------------------------|
| 23 | Bourreau         | Bourreau       | 33%        |                            |
| 24 | Invocateur       | Invocateur     | 33%        | Arrive avec 2 Squelettes (5)|
| 25 | Chevalier Noir   | ChevalierNoir  | 34%        |                            |
| 5  | Squelette        | Squelette      | -          | Invoqué par Invocateur     |

### Zone 11 - Antre du Dragon (Niveau 100+)
| ID | Nom du monstre | Classe C# | Description                    |
|----|----------------|-----------|--------------------------------|
| 27 | Dragon         | Boss      | Boss final - 3 phases          |

### Zone 12 - Domaine Divin (Niveau 1000+)
| ID | Nom du monstre | Classe C# | Description                    |
|----|----------------|-----------|--------------------------------|
| 28 | Dieu           | Dieu      | Boss secret ultra-puissant     |

## Groupes de monstres

Certaines quêtes acceptent plusieurs types de monstres via des groupes :

### GroupeMonstre.TousGargouilles
Accepte les IDs suivants :
- 11 (Gargouille)
- 12 (Frère Gargouille)
- 13 (Chef des Gargouilles)

## Implémentation technique

### Enum TypeMonstre
```csharp
public enum TypeMonstre
{
    Slime = 1,
    ChauveSouris = 2,
    Araignee = 3,
    ChienLoup = 4,
    Squelette = 5,
    Serpent = 6,
    Goblin = 7,
    Zombie = 8,
    PetitDemon = 9,
    FamilierMaudit = 10,
    Gargouille = 11,
    FrereGargouilles = 12,
    ChefGargouilles = 13,
    Minotaure = 14,
    Troll = 15,
    Meduse = 16,
    MaitreOcculte = 17,
    OracleDechu = 18,
    Basilic = 19,
    Cerbere = 20,
    Statue = 21,
    Alien = 22,
    Bourreau = 23,
    Invocateur = 24,
    ChevalierNoir = 25,
    MiniBoss = 26,
    Boss = 27,
    Dieu = 28
}
```

### Propriété dans la classe Monstre
```csharp
public int MonstreId { get; set; }
```

### Utilisation dans les quêtes
Les quêtes utilisent maintenant `MonstreIdCible` au lieu de `ObjectifCible` pour les quêtes de type TuerMonstre.

### Vérification de progression
Le système vérifie l'ID du monstre tué contre l'ID requis par la quête, éliminant tout risque d'erreur de nom.

## Notes importantes

- Les IDs sont permanents et ne doivent jamais être modifiés
- Chaque nouveau monstre doit recevoir un ID unique
- Les IDs 1-28 sont actuellement utilisés
- Les prochains monstres devraient commencer à l'ID 29
- Certains monstres n'apparaissent que dans des conditions spéciales (invocations, niveau 50, etc.)

