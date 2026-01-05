# 📦 SYSTÈME DE GESTION D'INVENTAIRE - Architecture 3-Tiers avec ADO.Net

## 🎯 Description du Projet

Système complet de gestion d'inventaire développé en **C# .NET** avec **architecture 3-tiers**, utilisant **ADO.Net** pour l'accès aux données et **SQL Server** comme SGBD.

Ce projet implémente les concepts vus en cours :
- ✅ **Architecture Client-Serveur 3-tiers**
- ✅ **Séparation des couches** : Présentation | Logique Métier | Accès Données
- ✅ **ADO.Net** : SqlConnection, SqlCommand, SqlDataReader, SqlDataAdapter
- ✅ **SGBDR** : SQL Server avec vues, triggers, procédures stockées
- ✅ **CRUD complet** pour toutes les entités
- ✅ **Gestion automatique des stocks** via triggers
- ✅ **Validation métier** dans la couche BLL
- ✅ **Interface Windows Forms** professionnelle

---

## 📐 ARCHITECTURE DU PROJET

```
InventoryManagementSystem/
│
├── 📁 DataAccessLayer (DLL)           → Couche 3 : Accès aux données
│   ├── DatabaseConfig.cs              → Configuration connexion
│   ├── Entities.cs                    → Entités (modèles)
│   ├── CategorieDAL.cs                → DAL Catégories
│   ├── FournisseurDAL.cs              → DAL Fournisseurs
│   ├── ProduitDAL.cs                  → DAL Produits
│   ├── MouvementDAL.cs                → DAL Mouvements (stocks)
│   └── UtilisateurDAL.cs              → DAL Utilisateurs
│
├── 📁 BusinessLogicLayer (DLL)        → Couche 2 : Logique métier
│   ├── CategorieBLL.cs                → BLL Catégories
│   ├── FournisseurBLL.cs              → BLL Fournisseurs
│   ├── ProduitBLL.cs                  → BLL Produits
│   ├── MouvementBLL.cs                → BLL Mouvements
│   └── UtilisateurBLL.cs              → BLL Utilisateurs
│
└── 📁 PresentationLayer (WinForms)    → Couche 1 : Interface utilisateur
    ├── FormLogin.cs                   → Écran de connexion
    ├── FormMain.cs                    → Menu principal
    ├── FormCategories.cs              → Gestion catégories
    ├── FormFournisseurs.cs            → Gestion fournisseurs
    ├── FormProduits.cs                → Gestion produits
    ├── FormMouvements.cs              → Gestion stocks
    └── FormUtilisateurs.cs            → Gestion utilisateurs
```

---

## 🗃️ MODÈLE DE BASE DE DONNÉES

### Tables principales

**Utilisateurs**
- id_utilisateur, username, password_hash, nom, prenom, email, role, actif
- Rôles : Admin | Gestionnaire | Utilisateur

**Categories**
- id_categorie, nom, description, actif

**Fournisseurs**
- id_fournisseur, nom, contact_nom, telephone, email, adresse, ville, code_postal, pays, actif

**Produits**
- id_produit, reference, nom, description, prix_unitaire, quantite_stock, seuil_alerte
- Relations : id_categorie, id_fournisseur

**Mouvements** (Historique des stocks)
- id_mouvement, type_mouvement (Entrée/Sortie/Ajustement), quantite, date_mouvement
- Relations : id_produit, id_utilisateur

### Éléments avancés

**Vues**
- `VW_ProduitsComplets` : Produits avec catégorie, fournisseur, statut stock
- `VW_HistoriqueMouvements` : Historique enrichi des mouvements

**Trigger**
- `TRG_Mouvements_UpdateStock` : Mise à jour automatique du stock lors d'un mouvement

**Procédures stockées**
- `SP_ValiderStockDisponible` : Vérification stock avant sortie
- `SP_ProduitsEnAlerte` : Liste des produits en rupture/alerte

**Index**
- Sur les clés étrangères et colonnes fréquemment recherchées

**Contraintes CRUDE**
- **C**olonne : Type et caractéristiques
- **R**éférence : Intégrité référentielle (FK)
- **U**tilisateur : Règles de gestion métier
- **D**omaine : Analyse sémantique (CHECK constraints)
- **E**ntité : Cascade et propagation

---

## 🚀 INSTALLATION

### Prérequis

1. **Visual Studio 2019/2022** (Community ou supérieur)
2. **SQL Server 2019+** ou **SQL Server Express** (gratuit)
3. **SQL Server Management Studio (SSMS)** (recommandé)
4. **.NET Framework 4.7.2+** ou **.NET 6/7/8**

### Étapes d'installation

#### 1️⃣ Installation de SQL Server Express (si nécessaire)

```
1. Télécharger SQL Server Express :
   https://www.microsoft.com/fr-fr/sql-server/sql-server-downloads

2. Durant l'installation, choisir :
   - Type : "Basic" ou "Custom"
   - Instance : Nommer l'instance "SQLEXPRESS"
   - Authentification : "Mixed Mode" (Windows + SQL)

3. Noter le nom de l'instance : .\SQLEXPRESS ou localhost\SQLEXPRESS
```

#### 2️⃣ Création de la base de données

**Option A : Avec SSMS (recommandé)**

```sql
1. Ouvrir SQL Server Management Studio (SSMS)
2. Se connecter à : .\SQLEXPRESS (Authentification Windows)
3. Fichier > Ouvrir > Fichier : Sélectionner "InventoryDB_Creation.sql"
4. Cliquer sur "Exécuter" (F5)
5. Vérifier dans l'Explorateur d'objets : Bases de données > InventoryDB
```

**Option B : En ligne de commande**

```bash
sqlcmd -S .\SQLEXPRESS -E -i "InventoryDB_Creation.sql"
```

#### 3️⃣ Configuration de Visual Studio

**Créer la solution (3 projets)**

```
1. Ouvrir Visual Studio
2. Créer une nouvelle solution : "InventoryManagementSystem"

3. Ajouter Projet 1 : DataAccessLayer
   - Type : Bibliothèque de classes (.NET Framework)
   - Ajouter référence : System.Configuration
   - Copier les fichiers DAL

4. Ajouter Projet 2 : BusinessLogicLayer
   - Type : Bibliothèque de classes (.NET Framework)
   - Ajouter référence au projet : DataAccessLayer
   - Copier les fichiers BLL

5. Ajouter Projet 3 : PresentationLayer
   - Type : Application Windows Forms (.NET Framework)
   - Ajouter références aux projets : DataAccessLayer + BusinessLogicLayer
   - Copier les fichiers Forms
   - Définir comme "Projet de démarrage"
```

#### 4️⃣ Configuration de la chaîne de connexion

**Dans DataAccessLayer/DatabaseConfig.cs :**

```csharp
public static string ConnectionString
{
    get
    {
        // Modifier selon votre configuration SQL Server
        return @"Data Source=.\SQLEXPRESS;
                 Initial Catalog=InventoryDB;
                 Integrated Security=True;
                 TrustServerCertificate=True";
    }
}
```

**OU dans App.config du projet PresentationLayer :**

```xml
<connectionStrings>
  <add name="InventoryDB" 
       connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=InventoryDB;Integrated Security=True;TrustServerCertificate=True" 
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

---

## 🔐 CONNEXION AU SYSTÈME

### Comptes de test pré-créés

| Username       | Mot de passe | Rôle         | Permissions                              |
|----------------|--------------|--------------|------------------------------------------|
| `admin`        | `admin123`   | Admin        | Accès complet + gestion utilisateurs     |
| `gestionnaire1`| `admin123`   | Gestionnaire | Gestion produits, stocks, fournisseurs   |
| `user1`        | `admin123`   | Utilisateur  | Consultation uniquement                  |

**Note** : Les mots de passe sont hashés en MD5 dans la base de données.

---

## 📱 FONCTIONNALITÉS PAR MODULE

### 1️⃣ Gestion des Catégories

**Opérations CRUD :**
- ✅ Ajouter une catégorie (nom, description)
- ✅ Modifier une catégorie
- ✅ Supprimer une catégorie (vérification : pas de produits associés)
- ✅ Rechercher des catégories
- ✅ Voir le nombre de produits par catégorie

**Validation métier :**
- Nom obligatoire (2-100 caractères)
- Nom unique
- Description optionnelle (max 500 caractères)

### 2️⃣ Gestion des Fournisseurs

**Opérations CRUD :**
- ✅ Ajouter un fournisseur (coordonnées complètes)
- ✅ Modifier un fournisseur
- ✅ Supprimer un fournisseur (vérification : pas de produits liés)
- ✅ Rechercher des fournisseurs

**Validation métier :**
- Nom obligatoire (2-150 caractères)
- Email valide (si fourni)
- Téléphone max 20 caractères

### 3️⃣ Gestion des Produits

**Opérations CRUD :**
- ✅ Ajouter un produit (référence, nom, prix, stock initial, etc.)
- ✅ Modifier un produit
- ✅ Supprimer un produit (désactivation logique)
- ✅ Rechercher des produits
- ✅ Filtrer par catégorie
- ✅ Afficher les produits en alerte/rupture

**Informations affichées :**
- Référence, nom, catégorie, fournisseur
- Prix unitaire, stock actuel, seuil d'alerte
- Statut : Normal | Alerte | Rupture

**Validation métier :**
- Référence unique (2-50 caractères)
- Nom obligatoire (2-150 caractères)
- Prix ≥ 0
- Stock ≥ 0
- Seuil alerte ≥ 0
- Catégorie et fournisseur obligatoires

### 4️⃣ Gestion des Mouvements (Stocks)

**Types de mouvements :**

**A. Entrée de stock**
- Augmente le stock
- Enregistre le prix d'achat (optionnel)
- Exemples : réception commande fournisseur, retour client

**B. Sortie de stock**
- Diminue le stock
- Vérification : stock disponible suffisant
- Exemples : vente, utilisation interne, perte

**C. Ajustement de stock**
- Définit une nouvelle quantité absolue
- Exemples : inventaire physique, correction d'erreur

**Historique complet :**
- ✅ Voir tous les mouvements
- ✅ Filtrer par produit
- ✅ Filtrer par période (date début - date fin)
- ✅ Filtrer par type (Entrée/Sortie/Ajustement)
- ✅ Statistiques par type de mouvement

**Mise à jour automatique :**
- Le trigger `TRG_Mouvements_UpdateStock` met à jour le stock automatiquement
- Pas besoin de calcul manuel

### 5️⃣ Gestion des Utilisateurs (Admin uniquement)

**Opérations :**
- ✅ Ajouter un utilisateur (username, mot de passe, rôle)
- ✅ Modifier un utilisateur
- ✅ Désactiver un utilisateur
- ✅ Réinitialiser le mot de passe
- ✅ Changer son propre mot de passe

**Rôles disponibles :**
- **Admin** : Accès complet (gestion utilisateurs incluse)
- **Gestionnaire** : Gestion des produits, stocks, fournisseurs
- **Utilisateur** : Consultation uniquement

---

## 🔧 UTILISATION DES COUCHES (Pour les développeurs)

### Couche DAL (Data Access Layer)

**Responsabilités :**
- Connexion à la base de données
- Exécution des requêtes SQL
- Mapping SqlDataReader → Objets entités
- Gestion des paramètres SQL (prévention injection SQL)

**Exemple d'utilisation :**

```csharp
using DataAccessLayer.DAL;
using DataAccessLayer.Entities;

// Instancier le DAL
CategorieDAL categorieDAL = new CategorieDAL();

// Récupérer toutes les catégories
List<Categorie> categories = categorieDAL.GetAllCategories();

// Ajouter une catégorie
Categorie nouvelleCategorie = new Categorie
{
    Nom = "Électronique",
    Description = "Produits électroniques",
    Actif = true
};
int newId = categorieDAL.AddCategorie(nouvelleCategorie);
```

### Couche BLL (Business Logic Layer)

**Responsabilités :**
- Validation des données (règles métier)
- Logique métier complexe
- Appel aux méthodes DAL
- Gestion des exceptions avec messages clairs

**Exemple d'utilisation :**

```csharp
using BusinessLogicLayer;
using DataAccessLayer.Entities;

// Instancier le BLL
CategorieBLL categorieBLL = new CategorieBLL();

try
{
    // Ajouter avec validation automatique
    Categorie categorie = new Categorie
    {
        Nom = "Informatique",
        Description = "Matériel informatique",
        Actif = true
    };
    
    int newId = categorieBLL.AddCategorie(categorie);
    MessageBox.Show($"Catégorie ajoutée avec succès ! ID: {newId}");
}
catch (ArgumentException ex)
{
    // Erreur de validation
    MessageBox.Show($"Erreur de validation : {ex.Message}", "Erreur", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
catch (InvalidOperationException ex)
{
    // Erreur métier (ex: doublon)
    MessageBox.Show($"Erreur : {ex.Message}", "Erreur", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
}
catch (Exception ex)
{
    // Erreur technique
    MessageBox.Show($"Erreur technique : {ex.Message}", "Erreur", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
}
```

### Couche Présentation (Windows Forms)

**Responsabilités :**
- Interface graphique utilisateur
- Capture des événements (clics, saisies)
- Affichage des données (DataGridView)
- Appel aux méthodes BLL uniquement (jamais DAL directement)

**Exemple : Charger un DataGridView**

```csharp
private void LoadProduits()
{
    try
    {
        ProduitBLL produitBLL = new ProduitBLL();
        List<Produit> produits = produitBLL.GetAllProduits();
        
        dgvProduits.DataSource = produits;
        
        // Personnaliser les colonnes
        dgvProduits.Columns["IdProduit"].Visible = false;
        dgvProduits.Columns["Reference"].HeaderText = "Référence";
        dgvProduits.Columns["Nom"].HeaderText = "Nom du produit";
        dgvProduits.Columns["PrixUnitaire"].DefaultCellStyle.Format = "C2"; // Format monétaire
        dgvProduits.Columns["QuantiteStock"].HeaderText = "Stock";
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Erreur lors du chargement : {ex.Message}", "Erreur",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
```

---

## 📊 CONCEPTS ADO.NET UTILISÉS

### 1. SqlConnection
```csharp
using (SqlConnection conn = new SqlConnection(connectionString))
{
    conn.Open();
    // Opérations...
}
// Fermeture automatique avec using
```

### 2. SqlCommand
```csharp
string query = "SELECT * FROM Produits WHERE id_categorie = @CategorieId";
using (SqlCommand cmd = new SqlCommand(query, conn))
{
    cmd.Parameters.AddWithValue("@CategorieId", categorieId); // Paramètre sécurisé
    // Exécution...
}
```

### 3. SqlDataReader
```csharp
using (SqlDataReader reader = cmd.ExecuteReader())
{
    while (reader.Read())
    {
        Produit produit = new Produit
        {
            IdProduit = reader.GetInt32(reader.GetOrdinal("id_produit")),
            Nom = reader.GetString(reader.GetOrdinal("nom"))
        };
    }
}
```

### 4. ExecuteScalar / ExecuteNonQuery
```csharp
// ExecuteScalar : pour une valeur unique
int count = (int)cmd.ExecuteScalar();

// ExecuteNonQuery : pour INSERT/UPDATE/DELETE
int rowsAffected = cmd.ExecuteNonQuery();
```

---

## 🔒 SÉCURITÉ

### Prévention injection SQL
✅ Utilisation de **paramètres SQL** (@Parametre) dans toutes les requêtes
❌ Jamais de concaténation de chaînes

### Gestion des mots de passe
✅ Hashage MD5 (pour le projet académique)
⚠️ **Production** : Utiliser bcrypt, Argon2 ou PBKDF2

### Authentification
✅ Vérification username + password hashé
✅ Mise à jour de la dernière connexion
✅ Gestion des rôles et permissions

---

## 🎓 CONCEPTS DU COURS APPLIQUÉS

| Concept cours | Implémentation projet |
|---------------|----------------------|
| Architecture 3-tiers | DataAccessLayer, BusinessLogicLayer, PresentationLayer |
| Client-Serveur | Windows Forms (client) ↔ SQL Server (serveur) |
| SGBDR | SQL Server avec tables, vues, triggers, procédures |
| SQL | Requêtes SELECT, INSERT, UPDATE, DELETE avec ADO.Net |
| CRUDE | Contraintes CHECK, FK, triggers, validation domaine |
| Middleware (API) | ADO.Net = couche d'abstraction entre app et SGBD |
| Séparation présentation/logique/données | 3 projets distincts avec références unidirectionnelles |

---

## 📝 COMPTES RENDUS GÉNÉRÉS AUTOMATIQUEMENT

Le système peut générer :
- 📊 Liste des produits en alerte/rupture
- 📈 Statistiques des mouvements par période
- 📋 Inventaire complet avec valorisation
- 📄 Historique des mouvements par produit

---

## 🐛 DÉPANNAGE

### Erreur de connexion SQL Server

```
Erreur : "A network-related or instance-specific error occurred..."

Solutions :
1. Vérifier que SQL Server est démarré :
   - Ouvrir "Services" Windows
   - Chercher "SQL Server (SQLEXPRESS)"
   - Démarrer si arrêté

2. Vérifier le nom de l'instance dans DatabaseConfig.cs :
   - Tester : "localhost\SQLEXPRESS", ".\SQLEXPRESS", "(local)\SQLEXPRESS"

3. Activer TCP/IP dans SQL Server Configuration Manager
```

### Base de données introuvable

```
Erreur : "Cannot open database 'InventoryDB'..."

Solution :
- Réexécuter le script InventoryDB_Creation.sql dans SSMS
```

### Erreur de référence entre projets

```
Erreur : "Le type ou l'espace de noms n'a pas pu être trouvé..."

Solution :
1. Clic droit sur PresentationLayer > Ajouter > Référence
2. Cocher DataAccessLayer ET BusinessLogicLayer
3. Rebuild Solution (Ctrl + Shift + B)
```

---

## 👥 ÉQUIPE & CONTRIBUTIONS

**Projet réalisé en trinôme pour le cours d'Architecture Client-Serveur**

Chaque membre peut contribuer à :
- Interface Windows Forms (formulaires, contrôles)
- Logique métier (BLL - validation)
- Documentation et tests
- Rapports et présentation

---

## 📚 RESSOURCES COMPLÉMENTAIRES

**Documentation Microsoft :**
- [ADO.NET Overview](https://docs.microsoft.com/fr-fr/dotnet/framework/data/adonet/)
- [SqlConnection Class](https://docs.microsoft.com/fr-fr/dotnet/api/system.data.sqlclient.sqlconnection)
- [Windows Forms](https://docs.microsoft.com/fr-fr/dotnet/desktop/winforms/)

**SQL Server :**
- [T-SQL Reference](https://docs.microsoft.com/fr-fr/sql/t-sql/language-reference)
- [Triggers](https://docs.microsoft.com/fr-fr/sql/t-sql/statements/create-trigger-transact-sql)

---

## ✅ CHECKLIST DE LIVRAISON

- [x] Base de données créée et alimentée
- [x] Architecture 3-tiers respectée
- [x] ADO.Net utilisé (SqlConnection, SqlCommand, SqlDataReader)
- [x] CRUD complet pour toutes les entités
- [x] Validation métier dans BLL
- [x] Interface Windows Forms fonctionnelle
- [x] Gestion automatique des stocks (trigger)
- [x] Système d'authentification
- [x] Documentation README complète
- [ ] Tests unitaires (bonus)
- [ ] Rapport de projet (à rédiger)
- [ ] Présentation PowerPoint (à préparer)

---

## 📅 DATE DE RENDU : 02/01/2026

**Bon courage pour votre projet ! 🚀**

Pour toute question, référez-vous au code commenté ou aux concepts du cours.
