# ?? WebApp Habitudes - API de Gestion d'Habitudes

Une API REST complète développée avec **ASP.NET Core 8** pour la gestion et le suivi d'habitudes personnelles, utilisant **Entity Framework Core** avec **SQLite** et une architecture en couches.

## ?? Fonctionnalités

- ? **CRUD complet** pour la gestion des habitudes
- ??? **Base de données SQLite** avec Entity Framework Core
- ??? **Architecture en couches** avec séparation des responsabilités
- ?? **Données d'exemple** préchargées automatiquement (5 habitudes)
- ?? **Documentation Swagger** intégrée
- ?? **Validation métier** avancée
- ?? **Logging** complet des opérations
- ??? **Gestion d'erreurs** robuste

## ??? Architecture du Projet

```
WebAppHabitudesModeAgent/
??? Controllers/           # Contrôleurs API REST
?   ??? HabitudesController.cs
??? Services/             # Couche de logique métier
?   ??? IHabitudesService.cs
?   ??? HabitudesService.cs
??? Data/                 # Contexte Entity Framework
?   ??? HabitudesContext.cs
??? Models/               # Modèles de données
?   ??? Habitude.cs
??? Migrations/           # Migrations Entity Framework
??? Program.cs           # Configuration de l'application
```

## ??? Modèle de Données

### Classe `Habitude`

```csharp
public class Habitude
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Frequence { get; set; } = string.Empty;
    public DateTime? DerniereSaisie { get; set; }
    public string Notes { get; set; } = string.Empty;
}
```

**Propriétés :**
- `Id` : Identifiant unique (clé primaire auto-incrémentée)
- `Nom` : Nom de l'habitude (requis, 3-200 caractères, unique)
- `Frequence` : Fréquence ("Quotidien", "Hebdomadaire", "Mensuel", "Occasionnel")
- `DerniereSaisie` : Date et heure de la dernière pratique
- `Notes` : Notes personnelles (max 1000 caractères)

## ?? Endpoints API

### Base URL: `/api/habitudes`

| Méthode | Endpoint | Description | Corps de requête |
|---------|----------|-------------|------------------|
| `GET` | `/api/habitudes` | Récupérer toutes les habitudes | - |
| `GET` | `/api/habitudes/{id}` | Récupérer une habitude par ID | - |
| `POST` | `/api/habitudes` | Créer une nouvelle habitude | `Habitude` |
| `PUT` | `/api/habitudes/{id}` | Mettre à jour une habitude | `Habitude` |
| `DELETE` | `/api/habitudes/{id}` | Supprimer une habitude | - |
| `PATCH` | `/api/habitudes/{id}/saisie` | Mettre à jour la dernière saisie | - |

### ?? Exemples de requêtes

#### Créer une habitude
```http
POST /api/habitudes
Content-Type: application/json

{
  "nom": "Méditation quotidienne",
  "frequence": "Quotidien",
  "notes": "10 minutes chaque matin"
}
```

#### Réponse de création (201 Created)
```json
{
  "id": 6,
  "nom": "Méditation quotidienne",
  "frequence": "Quotidien",
  "derniereSaisie": null,
  "notes": "10 minutes chaque matin"
}
```

## ??? Technologies Utilisées

- **Framework** : ASP.NET Core 8.0
- **Base de données** : SQLite
- **ORM** : Entity Framework Core 8.0
- **Documentation** : Swagger/OpenAPI
- **Logging** : ILogger intégré
- **Architecture** : Service Layer Pattern

## ?? Packages NuGet

```xml
<PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="8.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="8.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="8.0.0" />
<PackageReference Include="Swashbuckle.AspNetCore" Version="6.6.2" />
```

## ?? Installation et Démarrage

### Prérequis
- **.NET 8.0 SDK**
- Un éditeur de code (Visual Studio, VS Code, etc.)

### Étapes d'installation

1. **Cloner le repository**
```bash
git clone [URL_DU_REPO]
cd WebAppHabitudesModeAgent
```

2. **Restaurer les packages**
```bash
dotnet restore
```

3. **Démarrer l'application**
```bash
dotnet run
```

4. **Accéder à l'API**
- **API** : `https://localhost:7xxx` ou `http://localhost:5xxx`
- **Swagger UI** : `https://localhost:7xxx/swagger`

## ?? Données d'Exemple

**5 habitudes** sont automatiquement créées au premier démarrage :

1. **Faire du sport** (Quotidien) - "30 minutes d'exercice minimum"
2. **Méditation** (Quotidien) - "10 minutes de méditation le matin"
3. **Lecture** (Quotidien) - "Lire au moins 20 pages par jour"
4. **Boire de l'eau** (Quotidien) - "8 verres d'eau par jour"
5. **Apprendre une langue** (Hebdomadaire) - "Pratiquer 30 minutes de français"

## ?? Validations Métier

### Règles implémentées dans `HabitudesService` :

1. **Unicité du nom** : Chaque habitude doit avoir un nom unique
2. **Fréquences valides** : Seules ces valeurs sont acceptées :
   - "Quotidien"
   - "Hebdomadaire"
   - "Mensuel" 
   - "Occasionnel"
3. **Longueur du nom** : Minimum 3 caractères, maximum 200
4. **Longueur des notes** : Maximum 1000 caractères

## ??? Couche de Service

### Interface `IHabitudesService`
```csharp
public interface IHabitudesService
{
    Task<IEnumerable<Habitude>> GetAllHabitudesAsync();
    Task<Habitude?> GetHabitudeByIdAsync(int id);
    Task<Habitude> CreateHabitudeAsync(Habitude habitude);
    Task<bool> UpdateHabitudeAsync(int id, Habitude habitude);
    Task<bool> DeleteHabitudeAsync(int id);
    Task<bool> UpdateDerniereSaisieAsync(int id);
    Task<bool> HabitudeExistsAsync(int id);
}
```

### Avantages de l'architecture en couches :
- **Séparation des responsabilités**
- **Testabilité** améliorée
- **Réutilisabilité** du code
- **Validation centralisée**

## ??? Gestion d'Erreurs

### Codes de réponse HTTP

| Code | Description | Utilisation |
|------|-------------|-------------|
| `200` | OK | Récupération réussie |
| `201` | Created | Création réussie |
| `204` | No Content | Mise à jour/suppression réussie |
| `400` | Bad Request | Données invalides |
| `404` | Not Found | Ressource non trouvée |
| `409` | Conflict | Violation de règle métier |
| `500` | Internal Server Error | Erreur serveur |

### Format des erreurs
```json
{
  "message": "Description de l'erreur"
}
```

## ??? Base de Données

### Configuration SQLite
- **Fichier** : `habitudes.db` (créé automatiquement)
- **Initialisation** : Automatique avec `EnsureCreated()`
- **Migrations** : Générées automatiquement

### Chaîne de connexion (appsettings.json)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=habitudes.db"
  }
}
```

## ?? Tests avec Swagger

1. Démarrer l'application : `dotnet run`
2. Ouvrir Swagger UI : `https://localhost:7xxx/swagger`
3. Tester tous les endpoints directement dans l'interface

### Exemples avec curl

```bash
# Récupérer toutes les habitudes
curl -X GET "https://localhost:7xxx/api/habitudes"

# Créer une nouvelle habitude
curl -X POST "https://localhost:7xxx/api/habitudes" \
  -H "Content-Type: application/json" \
  -d '{"nom": "Course", "frequence": "Quotidien", "notes": "30 min"}'

# Mettre à jour la dernière saisie
curl -X PATCH "https://localhost:7xxx/api/habitudes/1/saisie"
```

## ?? Logging

Toutes les opérations sont loggées avec des niveaux appropriés :
- `Information` : Opérations normales
- `Warning` : Violations de règles métier  
- `Error` : Erreurs techniques

## ?? Fonctionnalités Spéciales

### Endpoint de mise à jour de saisie
- **PATCH `/api/habitudes/{id}/saisie`** : Met à jour uniquement la `DerniereSaisie` avec l'heure actuelle
- Utile pour marquer qu'une habitude a été pratiquée

### Validation en temps réel
- Vérification de l'unicité lors de la création/modification
- Validation des fréquences autorisées
- Messages d'erreur détaillés

## ?? Actions Réalisées

### 1. Architecture de base
- ? Création du modèle `Habitude`
- ? Configuration Entity Framework avec SQLite
- ? Mise en place du contexte `HabitudesContext`

### 2. Couche de service
- ? Interface `IHabitudesService`
- ? Implémentation `HabitudesService` avec logique métier
- ? Injection de dépendances dans `Program.cs`

### 3. Contrôleur API
- ? `HabitudesController` avec tous les endpoints CRUD
- ? Gestion d'erreurs spécialisée
- ? Refactorisation pour utiliser le service

### 4. Base de données
- ? Migrations Entity Framework
- ? Initialisation automatique
- ? Données d'exemple pré-chargées

### 5. Fonctionnalités avancées
- ? Validation métier complète
- ? Logging détaillé
- ? Documentation Swagger
- ? Gestion des erreurs HTTP appropriées

## ?? Structure des Fichiers Créés/Modifiés

```
?? WebAppHabitudesModeAgent/
??? ?? Program.cs (?? modifié)
??? ?? WebAppHabitudesModeAgent.csproj (?? modifié)
??? ?? README.md (?? créé)
??? ?? Models/
?   ??? ?? Habitude.cs (?? créé)
??? ?? Data/
?   ??? ?? HabitudesContext.cs (?? créé)
??? ?? Services/
?   ??? ?? IHabitudesService.cs (?? créé)
?   ??? ?? HabitudesService.cs (?? créé)
??? ?? Controllers/
?   ??? ?? HabitudesController.cs (?? refactorisé)
??? ?? Migrations/
    ??? ?? [Timestamp]_InitialCreate.cs (?? généré)
    ??? ?? [Timestamp]_InitialCreate.Designer.cs (?? généré)
    ??? ?? HabitudesContextModelSnapshot.cs (?? généré)
```

---

**Développé avec ?? et ASP.NET Core 8**  
*Prêt pour GitHub et production !* ??