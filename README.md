# 🚗 TP3 — ASP.NET Core Web API

## 📌 Présentation du projet

Ce projet est réalisé dans le cadre du TP3 de développement Web à l'ENET'Com.

L'objectif est de développer une API REST pour la gestion d'une application de location de voitures, en réutilisant la couche de données du TP2.

## 🎯 Objectifs

- Développer une API REST avec ASP.NET Core.
- Utiliser Entity Framework Core.
- Appliquer le Repository Pattern.
- Gérer les voitures et leurs catégories.
- Implémenter les opérations CRUD.
- Documenter et tester l'API avec Swagger.
- Vérifier le fonctionnement des requêtes HTTP avec Postman.

## 🛠️ Technologies utilisées

- C#
- ASP.NET Core Web API (.NET 10)
- Entity Framework Core 10.0.15
- SQL Server LocalDB
- Swagger / OpenAPI
- Postman
- Visual Studio
- Git et GitHub

## 📁 Architecture du projet

```text
LocationVoitures.Api/
├── Controllers/
│   ├── CategoriesController.cs
│   ├── VoituresController.cs
│   └── WeatherForecastController.cs
├── Data/
│   └── ApplicationDbContext.cs
├── Models/
│   ├── CategoryVoiture.cs
│   └── Voiture.cs
├── Repositories/
│   ├── ICategoryVoitureRepository.cs
│   ├── CategoryVoitureRepository.cs
│   ├── IVoitureRepository.cs
│   └── VoitureRepository.cs
├── Migrations/
├── Properties/
├── WeatherForecast.cs
├── appsettings.json
└── Program.cs
```

## 🗄️ Base de données

La base de données `LocationVoituresApiDb` contient deux tables principales :

- `CategoriesVoitures` : gestion des catégories.
- `Voitures` : gestion des véhicules.

Une relation de type **One-to-Many (1:N)** est établie entre les catégories et les voitures.

## 🌐 Endpoints de l'API

### Gestion des catégories

| Méthode | Endpoint | Description |
|---|---|---|
| GET | `/api/Categories` | Afficher toutes les catégories |
| GET | `/api/Categories/{id}` | Rechercher une catégorie |
| POST | `/api/Categories` | Ajouter une catégorie |
| PUT | `/api/Categories/{id}` | Modifier une catégorie |
| DELETE | `/api/Categories/{id}` | Supprimer une catégorie |

### Gestion des voitures

| Méthode | Endpoint | Description |
|---|---|---|
| GET | `/api/Voitures` | Afficher toutes les voitures |
| GET | `/api/Voitures/{id}` | Rechercher une voiture |
| GET | `/api/Voitures/category/{categoryId}` | Filtrer par catégorie |
| POST | `/api/Voitures` | Ajouter une voiture |
| PUT | `/api/Voitures/{id}` | Modifier une voiture |
| DELETE | `/api/Voitures/{id}` | Supprimer une voiture |

## ✅ Tests et validation

### Tests avec Swagger

Toutes les opérations CRUD des catégories et des voitures ont été testées et validées avec succès.

| Opération | Code HTTP | Résultat |
|---|---|---|
| GET | 200 OK | ✅ Validé |
| POST | 201 Created | ✅ Validé |
| PUT | 204 No Content | ✅ Validé |
| DELETE | 204 No Content | ✅ Validé |
| Ressource inexistante | 404 Not Found | ✅ Validé |

### Tests avec Postman

J'ai également utilisé Postman pour tester les requêtes HTTP de mon API et vérifier son bon fonctionnement.

Les tests effectués ont été vérifiés avec succès, avec des réponses HTTP conformes aux résultats attendus.

Ces tests ont permis de confirmer la communication entre Postman, l'API ASP.NET Core et la base de données SQL Server.

## 🚀 Installation et exécution

### 1. Cloner le dépôt

```bash
git clone https://github.com/rahmasmaoui/TP3_LocationVoitures_API.git
```

### 2. Ouvrir la solution dans Visual Studio

Ouvrir le fichier `LocationVoitures.Api.slnx`.

### 3. Initialiser la base de données

Dans la console du gestionnaire de packages NuGet :

```powershell
Update-Database
```

### 4. Exécuter le projet

Lancer l'application avec `Ctrl + F5`.

### 5. Accéder à Swagger

```text
https://localhost:7255/swagger/index.html
```

## 📝 Conclusion

Ce TP m'a permis de mettre en pratique les concepts des API REST, d'Entity Framework Core, du Repository Pattern et des opérations CRUD.

Les fonctionnalités développées ont été validées avec Swagger, et des tests complémentaires ont été réalisés et vérifiés avec Postman.

## 👩‍💻 Réalisé par

**Rahma Smaoui**

**Établissement :** ENET'Com

**Module :** Développement Web

**Année universitaire :** 2026/2027
