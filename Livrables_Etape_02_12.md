# Projet Collaboratif — E-Sport Football Manager
**Binôme NEOMA : Hind & Ferréol**  
**Étape du 02/12/2026 : Logigramme, MCD, Tableau des tâches & CRUD Joueurs**

---

## 1. Modèle Conceptuel de Données (MCD)

Le MCD est basé sur le sujet officiel du projet et le fichier de modélisation `FMprojets.loo`.

### Diagramme Entité-Association (Mermaid)

```mermaid
erDiagram
    CLUB ||--o{ JOUEUR : "emploie (1,n)"
    POSTE ||--o{ JOUEUR : "occupe (0,n)"
    CLUB ||--o{ MATCH : "reçoit (1,n)"
    CLUB ||--o{ MATCH : "visite (1,n)"
    JOUEUR ||--o{ BLESSURE : "subit (0,n)"
    JOUEUR ||--o{ PARTICIPE : "participe (0,n)"
    MATCH ||--o{ PARTICIPE : "concerne (1,n)"
    MATCH ||--o{ BUT : "comporte (0,n)"
    JOUEUR ||--o{ BUT : "marque (0,n)"

    CLUB {
        int idClub PK
        string nom
        decimal budget
        string stade
        string ville
    }

    JOUEUR {
        int idJoueur PK
        string nom
        string prenom
        date dateNaissance
        string nationalite
        int tailleCm
        float poidsKg
        decimal salaire
        int reflexes
        int strategie
        int communication
        int endurance
        int idClub FK
        int idPoste FK
    }

    POSTE {
        int idPoste PK
        string nomPoste
        string description
        int minReflexes
        int minStrategie
        int minCommunication
        int minEndurance
        float coefReflexes
        float coefStrategie
        float coefCommunication
        float coefEndurance
        int seuilTaille
        float bonusTaille
    }

    MATCH {
        int idMatch PK
        date dateMatch
        time heure
        int journee
        string lieu
        int scoreDom
        int scoreExt
    }

    PARTICIPE {
        int idJoueur PK,FK
        int idMatch PK,FK
        float notePerformance
        bool titulaire
    }

    BLESSURE {
        int idBlessure PK
        int idJoueur FK
        string type
        date dateBlessure
        int duree
        string gravite
        int matchsRestants
    }

    BUT {
        int idBut PK
        int idMatch FK
        int idJoueur FK
        int minute
        string type
        bool penalty
    }
```

---

## 2. Logigramme de l'Application Console (Étape 02/12)

```mermaid
flowchart TD
    Start([Démarrage]) --> Data[Initialisation de la liste des 8 joueurs en mémoire]
    Data --> MenuPrinc[Menu Principal]

    MenuPrinc -->|1| Afficher[1. Afficher tous les joueurs\nTableau avec 4 compétences et moyenne] --> MenuPrinc
    MenuPrinc -->|2| Ajouter[2. Ajouter un nouveau joueur\nSaisie validée nom, prénom, stats 0-100] --> MenuPrinc
    MenuPrinc -->|3| Modifier[3. Modifier un joueur\nChoix du champ à mettre à jour] --> MenuPrinc
    MenuPrinc -->|4| Supprimer[4. Supprimer un joueur\nConfirmation O/N] --> MenuPrinc
    MenuPrinc -->|5| VerifRole[5. Vérifier les rôles compatibles\nComparaison avec les minimums requis] --> MenuPrinc
    MenuPrinc -->|0| Quitter([Quitter])
```

---

## 3. Tableau des Tâches (Binôme NEOMA)

| Tâche / Module | Responsable | Date Cible | Statut |
| :--- | :--- | :--- | :--- |
| **Initialisation Git & Dépôt commun** | Ferréol & Hind | 26/11 |  Terminé |
| **Conception MCD & Fichier Looping (.loo)** | Ferréol & Hind | 02/12 |  Terminé |
| **Logigramme de l'application** | Ferréol | 02/12 |  Terminé |
| **Modèles C# simples (Joueur, Poste)** | Ferréol | 02/12 |  Terminé |
| **Implémentation CRUD Joueurs (Console C#)** | Hind | 02/12 |  Terminé |
| **Vérification compatibilité rôles / minimums** | Ferréol | 02/12 |  Terminé |
| **Jeu de données initial (8 joueurs réels)** | Hind | 02/12 |  Terminé |
| **Démo étape : CRUD joueurs et rôles** | Hind & Ferréol | 08/12 | ⏳ À venir |
| **Brancher SQLite (cours 15-16/12)** | Ferréol & Hind | 15-16/12 | ⏳ À venir |
| **Saisie des Matchs et Blessures (périmètre janvier)** | Hind & Ferréol | 06/01 | ⏳ Prévu |

---

## 4. Architecture Simplifiée du Code C#

Le code a été épuré pour correspondre exactement aux attentes pédagogiques d'un début de projet en 1re année :
- [`Joueur.cs`](file:///C:/Users/ferre/RiderProjects/Projet_FM_Hind_Ferreol/Projet_FM_Hind_Ferreol/Models/Joueur.cs) : Classe simple contenant `Id`, `Nom`, `Prenom`, `Age`, les 4 compétences (`Reflexes`, `Strategie`, `Communication`, `Endurance`), `RoleActuel` et la méthode `CalculerMoyenne()`.
- [`Poste.cs`](file:///C:/Users/ferre/RiderProjects/Projet_FM_Hind_Ferreol/Projet_FM_Hind_Ferreol/Models/Poste.cs) : Classe représentant les rôles avec leurs 4 minimums et la méthode `EstCompatible(joueur)`.
- [`Program.cs`](file:///C:/Users/ferre/RiderProjects/Projet_FM_Hind_Ferreol/Projet_FM_Hind_Ferreol/Program.cs) : Fichier principal clair contenant la liste de 8 joueurs et le menu console simple (Afficher, Ajouter, Modifier, Supprimer, Vérifier compatibilité).
