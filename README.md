# TechDefense : Back Office (application Windows)

Application de bureau **C# WinForms** qui sert de **back office** à la boutique en ligne TechDefense (matériel technologique et de défense : drones, cyber et IA, optique…). Elle permet de gérer le catalogue, les clients, les commandes et les comptes utilisateurs, à partir d'une base **MySQL**.

Le site web de la boutique se trouve dans le dépôt `cuenca_techdefense_web`. Les deux projets partagent la même base de données.

## Fonctionnalités

| Domaine | Ce que permet l'application |
|---|---|
| Produits | Liste, ajout, modification, suppression, recherche avancée, historique des prix |
| Catégories | Liste et ajout |
| Fournisseurs | Liste et ajout |
| Clients | Liste, ajout, sélection, consultation des commandes d'un client |
| Commandes | Création, lignes de commande, gestion et suivi |
| PDF | Génération d'un récapitulatif de commande, sans bibliothèque externe |
| Utilisateurs | Connexion, inscription, liste, gestion des rôles (réservée à l'administrateur) |

### Rôles et droits

L'accès est réservé aux employés. Trois rôles existent, et les droits sont appliqués **deux fois** : dans l'interface (les boutons d'écriture sont masqués) et par le compte MySQL du rôle.

| Rôle | Droits | Compte MySQL |
|---|---|---|
| `lecteur` | Consultation et recherche seulement | `td_lecteur` (SELECT uniquement) |
| `gestionnaire` | Catalogue, clients, commandes, PDF | `td_gestionnaire` |
| `admin` | Tout, y compris la gestion des utilisateurs | `td_admin` |

À la connexion, l'application se reconnecte à MySQL avec le compte du rôle. Au premier lancement, avec un compte MySQL qui a les droits nécessaires (root en local), elle crée les comptes `td_*`, les procédures stockées, la fonction `fn_total_commande` et les triggers de la base.

## Structure du dépôt

```
.
├── cuenca_techdefense.sln          Solution Visual Studio
├── cuenca_techdefense/             Application WinForms (interface)
│   ├── Formulaires/                Fenêtres par domaine : Clients, Commandes, Fournisseurs, Produits, Utilisateurs
│   ├── Interface/                  Thème et contrôles personnalisés TechDefense
│   ├── Pdf/                        Générateur de PDF et récapitulatif de commande
│   ├── Securite/                   Session (utilisateur connecté) et Droits (adaptation de l'interface au rôle)
│   └── Program.cs                  Point d'entrée
├── GestionBD/                      Bibliothèque d'accès aux données (MySqlConnector)
│   ├── Connexion/                  Connexion MySQL et réglages
│   ├── Tables/                     Une classe de gestion par table (produits, clients, commandes…)
│   └── Serveur/                    Objets côté serveur (comptes, procédures, triggers)
├── BaseDeDonnees/
│   └── cuenca_techdefense.sql      Script de création de la base, avec des données d'exemple
├── Images/                         Logo, icônes et schéma relationnel
├── Installateur/                   Script Inno Setup, réglages de connexion et notice d'installation
└── compiler_installateur.bat       Compile en Release puis génère l'installateur
```

La base contient 7 tables : `categorie`, `fournisseur`, `produit`, `client`, `commande`, `lignedecommande` et `utilisateur`. Le schéma relationnel est dans `Images/schema_relationnel.png`.

## Installation et utilisation

### Prérequis

- Windows, avec le .NET Framework 4.7.2
- WampServer ou XAMPP (MySQL doit tourner)

### Première utilisation

1. Démarrer WampServer (ou XAMPP).
2. Importer `BaseDeDonnees/cuenca_techdefense.sql` dans phpMyAdmin : cela crée la base `cuenca_techdefense` avec des données d'exemple.
3. Lancer l'application et se connecter. Le compte administrateur d'exemple est indiqué dans `Installateur/LISEZ-MOI.txt` : **changez son mot de passe**.

### Utiliser une base sur un autre serveur

Modifier le fichier de connexion (`connexion.ini` : serveur, port, base, utilisateur, mot de passe) puis relancer l'application. Une fois installée, ce fichier est accessible depuis le menu Démarrer, dans « Réglages de connexion MySQL ».

## Compiler le projet

1. Ouvrir `cuenca_techdefense.sln` dans Visual Studio, restaurer les paquets NuGet, puis compiler.
2. Pour produire l'installateur, installer [Inno Setup 6](https://jrsoftware.org/isinfo.php) et lancer `compiler_installateur.bat`. Le résultat est `Installateur\Sortie\Setup_TechDefense.exe`.

Si MSBuild ou Inno Setup ne sont pas aux emplacements prévus, corriger les chemins en tête de `compiler_installateur.bat`.

## Technologies

C# · .NET Framework 4.7.2 · WinForms · MySQL (MySqlConnector) · Inno Setup

## Auteur

**Mathieu Cuenca** · [GitHub](https://github.com/XVI-mathieu)
