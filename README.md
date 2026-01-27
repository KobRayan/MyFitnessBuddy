# MyFitnessBuddy - Application de Suivi Nutritionnel

**Auteurs :** Kobrossly Rayan et Lucas Audin
**Contexte :** Projet IHM - Polytech Nancy (4A IA2R)

## Description du Projet

MyFitnessBuddy est une application WPF développée selon l'architecture MVVM (Model-View-ViewModel). Elle a pour objectif de permettre à un utilisateur de suivre sa consommation quotidienne de calories et de macronutriments (protéines, glucides, lipides) afin d'atteindre des objectifs diététiques précis.

L'application permet de gérer une base de données d'aliments, de constituer un journal de repas journalier et de visualiser en temps réel la progression par rapport aux objectifs fixés.

## Architecture Technique

La solution respecte strictement la séparation des responsabilités imposée par le sujet, découpée en trois projets distincts ciblant le framework .NET 9.0 :

1. **MyFitnessBuddy.Data** : Bibliothèque de classes contenant les entités métier et la couche d'accès aux données (Entity Framework Core avec SQLite). Ce projet ne possède aucune dépendance vers l'interface graphique.
2. **MyFitnessBuddy.ViewModel** : Bibliothèque contenant la logique applicative. Elle implémente le pattern MVVM via l'interface `INotifyPropertyChanged` et l'utilisation de commandes (`RelayCommand`). Elle fait le lien entre les données et la vue sans dépendre de WPF.
3. **MyFitnessBuddy** : Application WPF (Vue) contenant uniquement le code XAML et le code-behind minimal nécessaire à l'initialisation des contextes de données.

## Modèle de Données

La persistance est assurée par une base de données SQLite locale (`carnet.db`) gérée via Entity Framework Core. Le modèle s'articule autour de trois entités principales :

* **Aliment** : Représente un produit alimentaire référencé en base (Nom, Calories, Protéines, Glucides, Lipides pour une portion standard).
* **AlimentConsomme** : Représente une entrée dans le journal journalier. Cette entité est liée à un `Aliment` (Relation 1-N) et contient des informations contextuelles (Date, Type de repas, Poids réellement consommé).
* **Objectifs** : Stocke les objectifs nutritionnels de l'utilisateur. Cette entité unique permet la persistance des préférences entre les sessions.

## Fonctionnalités Réalisées

### Gestion du Journal Alimentaire
* Consultation des aliments consommés sur la journée en cours.
* Calcul automatique des totaux caloriques et des macronutriments consommés.
* Ajout d'un aliment au journal avec sélection du repas (Petit-déjeuner, Déjeuner, Dîner, etc.) et calcul proportionnel selon la quantité saisie.
* Suppression d'une entrée du journal.

### Gestion de la Base d'Aliments (CRUD)
* Création de nouveaux aliments avec leurs valeurs nutritionnelles.
* Modification des valeurs d'un aliment existant.
* Suppression définitive d'un aliment de la base de données.

### Gestion des Objectifs
* Définition des objectifs cibles en grammes pour les protéines, glucides et lipides.
* Calcul automatique de l'objectif calorique total basé sur les valeurs saisies.
* Sauvegarde persistante des objectifs.

## Interface Utilisateur et Extensions

L'interface graphique a fait l'objet d'un travail d'harmonisation pour offrir une expérience utilisateur fluide et moderne, sans recours à des bibliothèques externes.

* **Design System** : Utilisation de styles XAML globaux pour uniformiser les contrôles (boutons, champs de saisie, listes).
* **Feedback Visuel** : Intégration de barres de progression pour le suivi des macronutriments et indicateurs visuels de consommation.
* **Ergonomie** : Fenêtres modales adaptatives (`SizeToContent`) et centrées sur l'interface parente.

## Instructions de Compilation

1. Ouvrir le fichier solution `MyFitnessBuddy.slnx` (ou `.sln`) avec Visual Studio 2022.
2. S'assurer que la charge de travail ".NET Desktop Development" est installée.
3. Restaurer les packages NuGet (les dépendances Entity Framework Core devraient se charger automatiquement).
4. Compiler et exécuter le projet de démarrage `MyFitnessBuddy` (Projet WPF).
5. La base de données `carnet.db` sera générée automatiquement à la racine du dossier de sortie lors du premier lancement.