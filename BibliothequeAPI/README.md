# Bibliothèque API - Gestion Intelligente d'une Bibliothèque NoSQL

Une API REST complète en C# pour la gestion d'une bibliothèque moderne utilisant MongoDB comme base de données NoSQL.

## Fonctionnalités

✅ **Authentification JWT** - Système de connexion sécurisé avec tokens JWT  
✅ **Gestion des Utilisateurs** - Inscription, profil, gestion des rôles (user, admin)  
✅ **Catalogue de Livres** - Créer, modifier, supprimer et consulter les livres  
✅ **Système d'Emprunts** - Emprunter et retourner des livres avec dates d'échéance  
✅ **Recherche Intelligente** - Rechercher par titre, auteur, description  
✅ **Gestion des Catégories** - Organiser les livres par catégorie  
✅ **Suivi des Emprunts En Retard** - Identifier les emprunts non retournés  
✅ **Contrôle d'Accès Basé sur les Rôles** - Admin vs Utilisateur normal  

## Architecture

```
BibliothequeAPI/
├── Models/              # Modèles de données (User, Book, Borrow)
├── Controllers/         # Contrôleurs API REST
├── Services/            # Logique métier
├── Repositories/        # Accès aux données MongoDB
├── Settings/            # Configuration (MongoDB, JWT)
└── Program.cs          # Configuration de l'application
```

## Configuration Requise

- .NET 10.0 ou supérieur
- MongoDB 4.0+
- Visual Studio Code ou Visual Studio

## Installation

### 1. Cloner le projet

```bash
git clone <url-du-projet>
cd BibliothequeAPI
```

### 2. Installer les dépendances

```bash
dotnet restore
```

### 3. Configurer MongoDB

Modifiez `appsettings.json`:

```json
{
  "MongoDB": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "BibliothequeDB"
  }
}
```

### 4. Configurer JWT

Changez la clé secrète dans `appsettings.json`:

```json
{
  "Jwt": {
    "SecretKey": "CHANGEZ_CETTE_CLÉ_PAR_UNE_CLÉE_TRÈS_LONGUE_DE_32_CARACTÈRES_MINIMUM!",
    "Issuer": "BibliothequeAPI",
    "Audience": "BibliothequeAPI_Users",
    "ExpirationMinutes": 60
  }
}
```

### 5. Lancer MongoDB

```bash
# Avec Docker
docker run -d -p 27017:27017 --name mongodb mongo

# Ou installer MongoDB localement
mongod
```

### 6. Lancer l'application

```bash
dotnet run
```

L'API sera disponible sur `https://localhost:5001`

## Endpoints API

### Authentification

- **POST** `/api/auth/register` - Créer un compte
- **POST** `/api/auth/login` - Se connecter

### Livres

- **GET** `/api/books` - Lister tous les livres
- **GET** `/api/books/{id}` - Obtenir un livre
- **GET** `/api/books/search?query=...` - Rechercher
- **GET** `/api/books/category/{category}` - Livres par catégorie
- **POST** `/api/books` - Créer un livre (Admin)
- **PUT** `/api/books/{id}` - Modifier un livre (Admin)
- **DELETE** `/api/books/{id}` - Supprimer un livre (Admin)

### Emprunts

- **GET** `/api/borrows/user` - Mes emprunts
- **GET** `/api/borrows/{id}` - Détail d'un emprunt
- **GET** `/api/borrows/active` - Emprunts actifs (Admin)
- **GET** `/api/borrows/overdue` - Emprunts en retard (Admin)
- **POST** `/api/borrows/borrow/{bookId}?days=14` - Emprunter un livre
- **POST** `/api/borrows/{id}/return` - Retourner un livre

### Utilisateurs

- **GET** `/api/users/profile` - Mon profil
- **PUT** `/api/users/profile` - Modifier mon profil
- **GET** `/api/users` - Lister les utilisateurs (Admin)
- **GET** `/api/users/{id}` - Détail d'un utilisateur (Admin)
- **DELETE** `/api/users/{id}` - Supprimer un utilisateur (Admin)

## Exemple d'Utilisation

### 1. Inscription

```bash
curl -X POST https://localhost:5001/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "username": "john_doe",
    "email": "john@example.com",
    "password": "SecurePassword123!",
    "fullName": "John Doe"
  }'
```

### 2. Connexion

```bash
curl -X POST https://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "username": "john_doe",
    "password": "SecurePassword123!"
  }'
```

Réponse:
```json
{
  "success": true,
  "message": "Connexion réussie",
  "token": "eyJhbGc...",
  "user": {...}
}
```

### 3. Utiliser le Token

```bash
curl https://localhost:5001/api/books \
  -H "Authorization: Bearer eyJhbGc..."
```

## Modèles de Données

### User
```csharp
{
  "id": "ObjectId",
  "username": "string",
  "email": "string",
  "fullName": "string",
  "role": "user|admin",
  "isActive": boolean,
  "createdAt": "DateTime",
  "updatedAt": "DateTime"
}
```

### Book
```csharp
{
  "id": "ObjectId",
  "title": "string",
  "author": "string",
  "isbn": "string",
  "description": "string",
  "category": "string",
  "quantity": "int",
  "availableCopies": "int",
  "publishedDate": "DateTime",
  "rating": "double",
  "createdAt": "DateTime"
}
```

### Borrow
```csharp
{
  "id": "ObjectId",
  "userId": "ObjectId",
  "bookId": "ObjectId",
  "borrowDate": "DateTime",
  "dueDate": "DateTime",
  "returnDate": "DateTime?",
  "status": "active|returned|overdue"
}
```

## Déploiement

### Production

1. Créer un fichier `appsettings.Production.json`
2. Changer la ConnectionString MongoDB vers votre serveur
3. Générer une clé secrète JWT robuste
4. Publier l'application:

```bash
dotnet publish -c Release
```

### Docker

```dockerfile
FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app
COPY bin/Release/net10.0/publish/ .
ENTRYPOINT ["dotnet", "BibliothequeAPI.dll"]
```

## Sécurité

- Les mots de passe sont hashés avec BCrypt
- Les tokens JWT expirent après 60 minutes
- HTTPS obligatoire
- CORS configuré (à adapter selon vos besoins)
- Validation des entrées utilisateur

## Support

Pour les questions ou les bugs, veuillez créer une issue.

## License

MIT License
