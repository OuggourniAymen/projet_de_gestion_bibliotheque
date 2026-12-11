# Guide d'installation pas à pas – Application de gestion de bibliothèque (C# / Windows Forms / SQL Server)

Ce dossier contient tout le projet. Il reprend la logique de votre TP (connexion puis accueil, et chaque bouton ou menu ouvre un autre formulaire), avec en plus les 5 tables du cahier des charges, les fonctionnalités F1 à F10, les règles de gestion, une architecture en 3 couches et un thème visuel « académique » (bleu marine, or, bordeaux, fond ivoire, titres en Georgia).

---

## 0. Contenu du dossier

```
ProjetBibliotheque/
├── GestionBibliotheque.slnx          ← la solution (double-clic pour l'ouvrir dans Visual Studio)
├── GUIDE_INSTALLATION.md             ← ce guide
├── SQL/
│   └── BibliothequeGI2.sql           ← script de création de la base + jeu de test
└── GestionBibliotheque/              ← le projet C#
    ├── GestionBibliotheque.csproj
    ├── Program.cs                    ← point d'entrée (ouvre l'écran de connexion)
    ├── Parametres.cs                 ← chaîne de connexion + paramètres (3 emprunts max, 14 jours)
    ├── Modeles/                      ← les classes « objets » (POO)
    │   ├── Membre.cs  Auteur.cs  Categorie.cs  Livre.cs  Emprunt.cs
    ├── DAL/                          ← couche ACCÈS AUX DONNÉES (requêtes SQL paramétrées)
    │   ├── BaseDonnees.cs            ← connexion + méthodes communes
    │   ├── UtilisateurDAL.cs  MembreDAL.cs  AuteurDAL.cs  CategorieDAL.cs
    │   ├── LivreDAL.cs  EmpruntDAL.cs  StatistiqueDAL.cs
    ├── BLL/                          ← couche MÉTIER (règles de gestion, contrôles de saisie)
    │   ├── IGestion.cs  RegleMetierException.cs  Validation.cs
    │   ├── UtilisateurBLL.cs  MembreBLL.cs  AuteurBLL.cs  CategorieBLL.cs
    │   ├── LivreBLL.cs  EmpruntBLL.cs  StatistiqueBLL.cs
    └── Presentation/                 ← couche PRÉSENTATION (les formulaires)
        ├── Theme.cs                  ← couleurs, polices, boutons, grilles (+ classe Boite pour les messages)
        ├── FormBase.cs               ← formulaire parent : bandeau bleu + liseré doré
        ├── FormConnexion.cs          ← F1
        ├── FormAccueil.cs            ← menu + tuiles
        ├── FormTableauBord.cs        ← F9
        ├── FormMembres.cs  FormHistoriqueMembre.cs   ← F2
        ├── FormAuteurs.cs            ← F3
        ├── FormCategories.cs         ← F4
        ├── FormLivres.cs             ← F5
        ├── FormNouvelEmprunt.cs      ← F6
        ├── FormRetour.cs             ← F7
        └── FormSuiviEmprunts.cs      ← F8 + F10 (export CSV)
```

**Navigation (comme dans le TP)** :
`FormConnexion` → (connexion OK) → `FormAccueil` → un clic sur une tuile ou un menu ouvre le formulaire du module (`ShowDialog()`), puis on revient à l'accueil en le fermant. « Déconnexion » ramène à l'écran de connexion.

---

## 1. Prérequis

- **Le même Visual Studio que pour votre TP** (Visual Studio 2026, ou 2022 à jour), avec la charge de travail « Développement .NET Desktop ». Votre TP utilise déjà .NET 10 et un fichier `.slnx`, donc votre installation convient.
- **SDK .NET 10** (installé avec Visual Studio récent ; c'est la version LTS actuelle, la même que dans votre TP : `net10.0-windows`).
- **SQL Server** (Express, Developer ou LocalDB) et **SQL Server Management Studio (SSMS)**.

---

## 2. Créer la base de données dans SSMS

1. Ouvrez **SSMS** et connectez-vous à votre serveur.
   **Notez le « Nom du serveur »** affiché dans la fenêtre de connexion (dans votre TP c'était `localhost\DS2`). Vous en aurez besoin à l'étape 4.
2. Menu **Fichier > Ouvrir > Fichier...** et choisissez `SQL/BibliothequeGI2.sql`.
3. Cliquez sur **Exécuter** (ou **F5**).
4. En bas, l'onglet « Résultats » doit afficher :

   | table_ | nb |
   |---|---|
   | Categories | 6 |
   | Auteurs | 10 |
   | Livres | 30 |
   | Membres | 15 |
   | Emprunts | 40 |
   | Emprunts en retard | 5 |

5. Dans l'Explorateur d'objets, clic droit sur **Bases de données > Actualiser** : la base **BibliothequeGI2** apparaît avec 6 tables.

> La base s'appelle `BibliothequeGI2` (et pas `Gestion_Bibliotheque` comme dans le TP) pour **ne pas écraser la base de votre TP**. Attention : si vous ré-exécutez le script, la base `BibliothequeGI2` est supprimée puis recréée (les données ajoutées à la main sont perdues).

Les dates des emprunts sont calculées par rapport au jour d'exécution du script, il y aura donc toujours des emprunts en cours et des emprunts en retard pour la démonstration.

---

## 3. Ouvrir le projet dans Visual Studio

Vous avez deux façons de faire. **La méthode A est la plus rapide et la plus sûre.**

### Méthode A – Ouvrir directement la solution fournie (recommandé)

1. Copiez tout le dossier `ProjetBibliotheque` sur votre PC (par exemple dans `Documents\Projets\`).
2. Double-cliquez sur **`GestionBibliotheque.slnx`** (ou dans Visual Studio : **Fichier > Ouvrir > Projet/Solution**).
3. Visual Studio restaure automatiquement le package NuGet `Microsoft.Data.SqlClient` (il faut être connecté à Internet la première fois).
4. Passez à l'étape 4.

### Méthode B – Créer le projet vous-même et ajouter les fichiers un par un

Utile si vous voulez comprendre où va chaque fichier.

1. **Fichier > Nouveau > Projet** → choisissez **« Application Windows Forms »** (C#, *pas* « .NET Framework »).
2. Nom du projet : **`GestionBibliotheque`** (important : c'est aussi le nom de l'espace de noms utilisé dans tout le code). Framework : **.NET 10.0**.
3. Supprimez **`Form1.cs`** (clic droit > Supprimer).
4. Installez le package SQL : clic droit sur le projet > **Gérer les packages NuGet** > onglet **Parcourir** > cherchez **`Microsoft.Data.SqlClient`** > **Installer** (comme dans le TP).
5. Créez les 4 dossiers : clic droit sur le projet > **Ajouter > Nouveau dossier** → `Modeles`, `DAL`, `BLL`, `Presentation`.
6. Pour **chaque fichier .cs** de la liste du paragraphe 0 :
   - clic droit sur le bon dossier > **Ajouter > Classe...** ;
   - donnez **exactement le même nom** (ex. `FormMembres.cs`) ;
   - **sélectionnez tout le contenu généré (Ctrl+A) et remplacez-le** par le contenu du fichier fourni.
   - `Program.cs` et `Parametres.cs` vont à la racine du projet (remplacez le `Program.cs` existant).
7. Ouvrez le `.csproj` (double-clic sur le nom du projet) et vérifiez qu'il contient `<Nullable>disable</Nullable>` (sinon remplacez-le par celui fourni).

> **Pourquoi « Ajouter > Classe » et pas « Ajouter > Formulaire » ?**
> Les formulaires sont construits **directement en code** (comme votre `ConnexionCcs.cs` du TP, qui crée ses Label/TextBox/Button dans `InitializeComponent`). Il n'y a donc **pas de fichier `.Designer.cs`**. Chaque formulaire porte l'attribut `[DesignerCategory("Code")]` : un double-clic l'ouvre dans l'éditeur de code et non dans le concepteur graphique. Cela évite les conflits du concepteur et permet de partager le thème entre tous les écrans (`FormBase` + `Theme`).

---

## 4. Adapter la chaîne de connexion (UNE seule ligne à changer)

Ouvrez **`Parametres.cs`** :

```csharp
public const string ChaineConnexion =
    @"Server=localhost\DS2;Database=BibliothequeGI2;Integrated Security=True;TrustServerCertificate=True;";
```

Remplacez `localhost\DS2` par **le nom de serveur noté à l'étape 2** :

| Votre installation | Valeur de `Server=` |
|---|---|
| Comme dans votre TP | `localhost\DS2` |
| SQL Server Express par défaut | `localhost\SQLEXPRESS` ou `.\SQLEXPRESS` |
| Instance par défaut | `localhost` |
| LocalDB | `(localdb)\MSSQLLocalDB` |

C'est le seul endroit du code où apparaît la chaîne de connexion (dans le TP elle était recopiée dans chaque formulaire).

---

## 5. Lancer l'application

1. **Générer > Régénérer la solution** : doit afficher « 0 erreur ».
2. **F5** (ou bouton ▶ Démarrer).
3. Écran de connexion : **identifiant `admin`**, **mot de passe `admin123`**.

---

## 6. Scénario de test (pour vérifier F1 à F10 et préparer la démo)

| # | Action | Résultat attendu |
|---|---|---|
| F1 | Se connecter avec un mauvais mot de passe 3 fois | Message « Tentative x sur 3 », puis fermeture |
| F1 | `admin` / `admin123` | Ouverture de l'accueil |
| F9 | Tuile **Tableau de bord** (Ctrl+T) | 4 chiffres, top 5, graphique en barres |
| F2 | **Membres** : taper « tazi » dans la recherche | La liste est filtrée |
| F2 | Ajouter un membre avec l'email `test` | Refus : email invalide (règle 6) |
| F2 | Ajouter un membre avec un email déjà utilisé | Refus : email unique (règle 6) |
| F2 | Cliquer un membre puis **Historique des emprunts** | Liste de ses emprunts, retards en rouge |
| F2 | Supprimer un membre qui a des emprunts | Refus avec message explicite (règle 7) |
| F3 | **Auteurs** : colonne « Nombre de livres » | Affichée ; suppression d'un auteur avec livres refusée |
| F4 | **Catégories** : supprimer « Roman » | Refus : la catégorie contient des livres |
| F5 | **Livres** : rechercher auteur = Orwell, cocher « Disponibles uniquement » | Filtrage multicritère |
| F6 | **Nouvel emprunt** : choisir Nour Fassi | « ... en retard ! » ; l'enregistrement est refusé (règle 3) |
| F6 | Choisir Yassine El Amrani + un livre | Date de retour = date + 14 jours (règle 4), stock - 1 (règle 1) |
| F6 | Faire emprunter un 4e livre au même membre | Refus : maximum 3 (règle 2) |
| F7 | **Retour** : sélectionner un emprunt en rouge | Message « rendu avec X jour(s) de retard », stock + 1 |
| F8 | **Suivi & export** : onglets En cours / En retard / Historique, filtre période et membre | Les retards sont en rouge |
| F10 | **Exporter les retards (CSV)** | Fichier `.csv` lisible dans Excel |

**Raccourcis clavier** : Ctrl+T, Ctrl+M, Ctrl+U, Ctrl+K, Ctrl+L, Ctrl+E, Ctrl+R, Ctrl+S depuis l'accueil ; Alt + lettre soulignée sur les boutons (Alt+A Ajouter, Alt+M Modifier, Alt+S Supprimer, Alt+N Nouveau) ; Entrée pour valider la connexion ; Échap pour fermer une fenêtre.

---

## 7. Architecture (à reprendre dans le rapport)

```
 Présentation (Presentation/Form*.cs)      ← affiche, lit les champs, montre les messages
        │  appelle
        ▼
 Métier (BLL/*BLL.cs)                        ← contrôles de saisie + règles de gestion 1 à 8
        │  appelle                              lève RegleMetierException si une règle est violée
        ▼
 Accès aux données (DAL/*DAL.cs)             ← requêtes SQL paramétrées (ADO.NET)
        │
        ▼
 SQL Server (BibliothequeGI2)
```

- **POO** : classes `Membre`, `Auteur`, `Categorie`, `Livre`, `Emprunt` (propriétés, encapsulation, propriété calculée `EstEnRetard`), **héritage** (`FormBase` → tous les formulaires), **interface** générique `IGestion<T>` implémentée par `MembreBLL`, `AuteurBLL`, `CategorieBLL`, `LivreBLL`, **exception personnalisée** `RegleMetierException`.
- **Collections génériques et LINQ** : `List<Emprunt>` + `enCours.Any(e => e.EstEnRetard)` et `enCours.Count(e => e.EstEnRetard)` dans `EmpruntBLL`.
- **Transactions** : l'emprunt (insertion + stock - 1) et le retour (date + stock + 1) sont faits « tout ou rien » dans `EmpruntDAL`.
- **Sécurité** : toutes les requêtes sont paramétrées ; le mot de passe est stocké haché en SHA-256.
- **Contrôles Windows Forms utilisés** : DataGridView, ComboBox, DateTimePicker, NumericUpDown, CheckBox, TabControl, MenuStrip, GroupBox.

Où se trouvent les règles de gestion :

| Règle | Fichier / méthode |
|---|---|
| 1. Stock > 0, -1 à l'emprunt, +1 au retour | `EmpruntBLL.Enregistrer`, `EmpruntDAL.Enregistrer` / `EnregistrerRetour` |
| 2. Max 3 emprunts en cours (paramétrable) | `EmpruntBLL.Enregistrer` + `Parametres.MaxEmpruntsEnCours` |
| 3. Pas d'emprunt si un retard | `EmpruntBLL.Enregistrer` (LINQ `Any`) |
| 4. Retour prévu = emprunt + 14 j | `EmpruntBLL.CalculerDateRetourPrevue` + `Parametres.DureeEmpruntJours` |
| 5. Définition du retard | `Emprunt.EstEnRetard` (C#) et colonne `statut` (SQL, `EmpruntDAL`) |
| 6. Email valide et unique | `MembreBLL.Valider`, `Validation.EmailValide` + contrainte `UNIQUE` en base |
| 7. Suppression interdite si référencé | `Supprimer` de chaque classe BLL |
| 8. Champs obligatoires, formats, négatifs | `Validation.cs` + `Valider` de chaque BLL + contraintes `CHECK` en base |

---

## 8. Hypothèses et choix faits

1. **Table de connexion (hypothèse)** : le cahier des charges ne prévoit pas de table pour F1. On a ajouté une 6e table **`Utilisateurs (id_utilisateur, login, mot_de_passe_hash, nom_complet)`**. Le mot de passe est stocké sous forme d'empreinte **SHA-256** (64 caractères hexadécimaux), calculée par `HASHBYTES('SHA2_256', ...)` dans SQL Server et par `UtilisateurBLL.Hacher` en C# (même résultat). Simplification assumée pour un projet étudiant : pas de « sel ».
   Pour ajouter un bibliothécaire dans SSMS :
   ```sql
   USE BibliothequeGI2;
   INSERT INTO Utilisateurs (login, mot_de_passe_hash, nom_complet)
   VALUES ('aymen', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'MonMotDePasse'), 2), N'Aymen');
   ```
2. **`nb_exemplaires`** = nombre d'exemplaires **disponibles en rayon** (il baisse à chaque emprunt et remonte au retour, comme le demande la règle 1).
3. **« Nombre de livres »** du tableau de bord = nombre de titres au catalogue.
4. **Historique (F8)** = tous les emprunts (rendus ou non) ; « Rendu en retard » apparaît en orange.
5. **Graphique (F9)** dessiné à la main en GDI+ (aucun package supplémentaire à installer, car le contrôle Chart n'existe plus en .NET 10).
6. **Export (F10)** en **CSV** (séparateur `;` et encodage UTF-8 pour Excel en français).
7. Valeurs paramétrables (3 emprunts, 14 jours) regroupées dans `Parametres.cs`.

---

## 9. Problèmes fréquents

| Message | Solution |
|---|---|
| « A network-related or instance-specific error... » / « Le serveur est introuvable » | Mauvais nom de serveur dans `Parametres.cs` (étape 4), ou service SQL Server arrêté (Gestionnaire de configuration SQL Server). |
| « Cannot open database "BibliothequeGI2" » | Le script SQL n'a pas été exécuté (étape 2). |
| « The certificate chain was issued by an authority that is not trusted » | Vérifiez que `TrustServerCertificate=True;` est bien dans la chaîne de connexion. |
| `Microsoft.Data.SqlClient` introuvable | Clic droit sur la solution > **Restaurer les packages NuGet**, ou réinstallez le package (étape 3B-4). |
| Erreurs « le nom ... n'existe pas dans le contexte actuel » (méthode B) | Un fichier n'a pas été ajouté, ou le projet ne s'appelle pas `GestionBibliotheque` : tous les fichiers utilisent `namespace GestionBibliotheque`. |
| Avertissements jaunes « nullable » (méthode B) | Mettez `<Nullable>disable</Nullable>` dans le `.csproj`. |
| Un double-clic sur un formulaire ouvre une fenêtre grise du concepteur | Fermez-la et faites clic droit > **Afficher le code** (F7). Les écrans sont construits en code. |
| Login `admin` refusé | Ré-exécutez le script SQL (il recrée le compte `admin` / `admin123`). |
