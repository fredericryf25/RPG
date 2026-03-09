# Guide Git pour sauvegarder ton RPG sur GitHub

## Prérequis
- Git installé : https://git-scm.com/download/win
- Compte GitHub créé : https://github.com

## Étape 1 : Configuration initiale de Git (une seule fois)

Ouvre PowerShell ou Git Bash et configure ton identité :

```bash
git config --global user.name "TonNom"
git config --global user.email "ton.email@example.com"
```

## Étape 2 : Initialiser Git dans ton projet

Dans le dossier de ton projet (C:\Users\Acer\source\repos\RPG\RPG) :

```bash
# Initialiser le dépôt Git
git init

# Vérifier le statut
git status
```

## Étape 3 : Ajouter tous les fichiers

```bash
# Ajouter tous les fichiers au suivi Git
git add .

# Vérifier ce qui va être commité
git status
```

## Étape 4 : Créer ton premier commit (sauvegarde)

```bash
# Créer un commit avec un message descriptif
git commit -m "v1.0 - Version initiale du RPG Console"
```

## Étape 5 : Créer un dépôt sur GitHub

1. Va sur https://github.com
2. Clique sur le bouton "+" en haut à droite
3. Sélectionne "New repository"
4. Nomme-le (ex: "RPG-Console-CSharp")
5. Laisse-le en "Public" ou "Private" selon ton choix
6. NE COCHE PAS "Initialize with README" (tu en as déjà un)
7. Clique sur "Create repository"

## Étape 6 : Lier ton projet local à GitHub

GitHub va te donner des commandes. Utilise celles-ci :

```bash
# Ajouter le dépôt distant (remplace USERNAME et REPO par tes valeurs)
git remote add origin https://github.com/USERNAME/REPO.git

# Renommer la branche principale en "main" (standard GitHub)
git branch -M main

# Envoyer ton code sur GitHub
git push -u origin main
```

## Étape 7 : Sauvegardes futures

Chaque fois que tu veux sauvegarder tes modifications :

```bash
# 1. Voir ce qui a changé
git status

# 2. Ajouter les fichiers modifiés
git add .

# 3. Créer un commit avec un message descriptif
git commit -m "Description de tes modifications"

# 4. Envoyer sur GitHub
git push
```

## Commandes utiles

### Voir l'historique des commits
```bash
git log --oneline
```

### Créer une nouvelle version (tag)
```bash
git tag v1.0
git push --tags
```

### Revenir à une version précédente (sans perdre le code actuel)
```bash
# Voir les commits
git log --oneline

# Créer une nouvelle branche à partir d'un ancien commit
git checkout -b ancienne-version COMMIT_ID
```

### Annuler des modifications non commitées
```bash
# Annuler les modifications d'un fichier
git checkout -- nom_du_fichier

# Annuler toutes les modifications
git reset --hard
```

## Fichiers à ignorer (.gitignore)

Tu as déjà un fichier .gitignore qui ignore :
- bin/
- obj/
- *.user
- *.suo
- etc.

C'est parfait pour un projet C# !

## Bonnes pratiques

1. **Commits fréquents** : Fais un commit après chaque fonctionnalité terminée
2. **Messages clairs** : Décris ce que tu as fait (ex: "Ajout du système de quêtes")
3. **Push régulier** : Envoie sur GitHub au moins une fois par jour de travail
4. **Branches** : Pour tester de nouvelles fonctionnalités :
   ```bash
   git checkout -b nouvelle-fonctionnalite
   # Travaille sur ta branche
   git checkout main  # Retour à la branche principale
   git merge nouvelle-fonctionnalite  # Fusionner les changements
   ```

## En cas de problème

### Authentification GitHub
Si GitHub demande un mot de passe, utilise un "Personal Access Token" :
1. GitHub → Settings → Developer settings → Personal access tokens → Tokens (classic)
2. Generate new token
3. Coche "repo"
4. Copie le token et utilise-le comme mot de passe

### Conflit de fusion
Si tu travailles sur plusieurs machines :
```bash
git pull  # Récupérer les dernières modifications avant de travailler
```

## Exemple de workflow complet

```bash
# Matin : récupérer les dernières modifications
git pull

# Travailler sur ton code...

# Soir : sauvegarder
git add .
git commit -m "Ajout du système de talents"
git push

# Créer une version stable
git tag v1.1
git push --tags
```

## Ressources

- Documentation Git : https://git-scm.com/doc
- GitHub Guides : https://guides.github.com/
- Visualiser Git : https://git-school.github.io/visualizing-git/

## Aide rapide

```bash
git status          # Voir l'état actuel
git add .           # Ajouter tous les fichiers
git commit -m "msg" # Créer un commit
git push            # Envoyer sur GitHub
git pull            # Récupérer depuis GitHub
git log             # Voir l'historique
```
