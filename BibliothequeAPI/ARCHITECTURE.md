# Architecture de BibliothequeAPI

## Vue d'ensemble

BibliothequeAPI est une API REST construite avec ASP.NET Core 10.0 et MongoDB, suivant une architecture en couches.

## Structure des Fichiers

BibliothequeAPI/
├── Models/               # Modèles de données
├── Controllers/          # Contrôleurs API
├── Services/             # Logique métier
├── Repositories/         # Accès aux données
├── Settings/             # Configuration
├── Program.cs            # Point d'entrée
└── appsettings.json      # Configuration

## Patterns Utilisés

### 1. Repository Pattern
Les repositories abstraient l'accès aux données MongoDB.

### 2. Service Layer
Les services contiennent la logique métier.

### 3. Dependency Injection
Utilise le conteneur DI d'ASP.NET Core.

### 4. JWT Authentication
Authentification sécurisée avec tokens JWT.

### 5. Role-Based Authorization
Contrôle d'accès basé sur les rôles (user, admin).

## Collections MongoDB

### Users
- username (unique)
- email (unique)
- passwordHash (BCrypt)
- role (user|admin)
- createdAt, updatedAt

### Books
- title, author, isbn
- description, category
- quantity, availableCopies
- rating, language
- createdAt, updatedAt

### Borrows
- userId, bookId
- borrowDate, dueDate, returnDate
- status (active|returned|overdue)

## Endpoints Principaux

### Authentification
- POST /api/auth/register
- POST /api/auth/login

### Livres
- GET /api/books
- GET /api/books/{id}
- GET /api/books/search
- POST /api/books (Admin)
- PUT /api/books/{id} (Admin)
- DELETE /api/books/{id} (Admin)

### Emprunts
- GET /api/borrows/user
- POST /api/borrows/borrow/{bookId}
- POST /api/borrows/{id}/return
- GET /api/borrows/active (Admin)
- GET /api/borrows/overdue (Admin)

### Utilisateurs
- GET /api/users/profile
- PUT /api/users/profile
- GET /api/users (Admin)
- DELETE /api/users/{id} (Admin)

## Sécurité

- Passwords: BCrypt avec salt
- Tokens: JWT signé avec HS256
- Expiration: 60 minutes
- HTTPS obligatoire
- CORS configuré
- Validation des inputs

## Performance

Indexes MongoDB recommandés:
- users.username (unique)
- users.email (unique)
- books.title (text search)
- borrows.userId
- borrows.status

## Déploiement

Local: dotnet run
Docker: docker-compose up -d
Cloud: dotnet publish -c Release
