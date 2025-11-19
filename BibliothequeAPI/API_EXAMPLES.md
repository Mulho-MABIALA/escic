# Exemples de Requêtes API

Ce document fournit des exemples complets pour tester tous les endpoints.

## Configuration préalable

1. Démarrer l'application: `dotnet run`
2. La base URL est: `http://localhost:5000` ou `https://localhost:5001`
3. Toutes les requêtes sensibles nécessitent un token JWT

## Authentification

### 1. Inscription (Register)

```bash
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "username": "jean_dupont",
    "email": "jean@example.com",
    "password": "SecurePassword123!",
    "fullName": "Jean Dupont"
  }'
```

**Réponse (201):**
```json
{
  "success": true,
  "message": "Inscription réussie",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxMjM0NTY3ODkwIn0...",
  "user": {
    "id": "65a4c9e1d0e7f8c9e8d7c6b5",
    "username": "jean_dupont",
    "email": "jean@example.com",
    "fullName": "Jean Dupont",
    "role": "user",
    "isActive": true,
    "createdAt": "2024-01-15T10:30:00Z"
  }
}
```

### 2. Connexion (Login)

```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "username": "jean_dupont",
    "password": "SecurePassword123!"
  }'
```

**Réponse (200):**
```json
{
  "success": true,
  "message": "Connexion réussie",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {...}
}
```

**Sauvegardez le token pour les requêtes suivantes:**
```bash
TOKEN="eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

## Gestion des Livres

### 3. Créer un livre (Admin)

```bash
curl -X POST http://localhost:5000/api/books \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "title": "Le Seigneur des Anneaux",
    "author": "J.R.R. Tolkien",
    "isbn": "978-2-07-061789-7",
    "description": "Une épopée fantastique mettant en scène un hobbit et un anneau magique",
    "publishedDate": "1954-07-29T00:00:00Z",
    "publisher": "Allen & Unwin",
    "pages": 1178,
    "category": "Fantasy",
    "language": "French",
    "quantity": 5,
    "coverUrl": "https://example.com/cover.jpg",
    "rating": 4.8
  }'
```

**Réponse (201):**
```json
{
  "id": "65a4d1f0e0e7f8c9e8d7c6b6"
}
```

### 4. Lister tous les livres

```bash
curl -X GET http://localhost:5000/api/books \
  -H "Authorization: Bearer $TOKEN"
```

**Réponse (200):**
```json
[
  {
    "id": "65a4d1f0e0e7f8c9e8d7c6b6",
    "title": "Le Seigneur des Anneaux",
    "author": "J.R.R. Tolkien",
    "isbn": "978-2-07-061789-7",
    "description": "Une épopée fantastique...",
    "quantity": 5,
    "availableCopies": 5,
    "category": "Fantasy",
    "rating": 4.8,
    "publishedDate": "1954-07-29T00:00:00Z"
  }
]
```

### 5. Obtenir un livre spécifique

```bash
curl -X GET http://localhost:5000/api/books/65a4d1f0e0e7f8c9e8d7c6b6 \
  -H "Authorization: Bearer $TOKEN"
```

### 6. Rechercher des livres

```bash
curl -X GET "http://localhost:5000/api/books/search?query=Seigneur" \
  -H "Authorization: Bearer $TOKEN"
```

### 7. Livres par catégorie

```bash
curl -X GET http://localhost:5000/api/books/category/Fantasy \
  -H "Authorization: Bearer $TOKEN"
```

### 8. Modifier un livre (Admin)

```bash
curl -X PUT http://localhost:5000/api/books/65a4d1f0e0e7f8c9e8d7c6b6 \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "title": "Le Seigneur des Anneaux - Édition Illustrée",
    "author": "J.R.R. Tolkien",
    "isbn": "978-2-07-061789-7",
    "description": "Une épopée fantastique - édition illustrée",
    "publishedDate": "1954-07-29T00:00:00Z",
    "publisher": "Allen & Unwin",
    "pages": 1178,
    "category": "Fantasy",
    "language": "French",
    "quantity": 8,
    "coverUrl": "https://example.com/cover-illustrated.jpg",
    "rating": 4.9
  }'
```

**Réponse (200):**
```json
{
  "message": "Livre mis à jour avec succès"
}
```

### 9. Supprimer un livre (Admin)

```bash
curl -X DELETE http://localhost:5000/api/books/65a4d1f0e0e7f8c9e8d7c6b6 \
  -H "Authorization: Bearer $TOKEN"
```

**Réponse (200):**
```json
{
  "message": "Livre supprimé avec succès"
}
```

## Gestion des Emprunts

### 10. Emprunter un livre

```bash
curl -X POST "http://localhost:5000/api/borrows/borrow/65a4d1f0e0e7f8c9e8d7c6b6?days=14" \
  -H "Authorization: Bearer $TOKEN"
```

**Réponse (200):**
```json
{
  "id": "65a4d2a1f1e8f9d0e9e8d7c7",
  "message": "Livre emprunté avec succès"
}
```

### 11. Consulter mes emprunts

```bash
curl -X GET http://localhost:5000/api/borrows/user \
  -H "Authorization: Bearer $TOKEN"
```

**Réponse (200):**
```json
[
  {
    "id": "65a4d2a1f1e8f9d0e9e8d7c7",
    "userId": "65a4c9e1d0e7f8c9e8d7c6b5",
    "bookId": "65a4d1f0e0e7f8c9e8d7c6b6",
    "borrowDate": "2024-01-15T10:30:00Z",
    "dueDate": "2024-01-29T10:30:00Z",
    "returnDate": null,
    "status": "active"
  }
]
```

### 12. Retourner un livre

```bash
curl -X POST http://localhost:5000/api/borrows/65a4d2a1f1e8f9d0e9e8d7c7/return \
  -H "Authorization: Bearer $TOKEN"
```

**Réponse (200):**
```json
{
  "message": "Livre retourné avec succès"
}
```

### 13. Emprunts actifs (Admin)

```bash
curl -X GET http://localhost:5000/api/borrows/active \
  -H "Authorization: Bearer $TOKEN"
```

### 14. Emprunts en retard (Admin)

```bash
curl -X GET http://localhost:5000/api/borrows/overdue \
  -H "Authorization: Bearer $TOKEN"
```

## Gestion des Utilisateurs

### 15. Consulter mon profil

```bash
curl -X GET http://localhost:5000/api/users/profile \
  -H "Authorization: Bearer $TOKEN"
```

**Réponse (200):**
```json
{
  "id": "65a4c9e1d0e7f8c9e8d7c6b5",
  "username": "jean_dupont",
  "email": "jean@example.com",
  "fullName": "Jean Dupont",
  "role": "user",
  "isActive": true,
  "createdAt": "2024-01-15T10:30:00Z",
  "updatedAt": "2024-01-15T10:30:00Z"
}
```

### 16. Mettre à jour mon profil

```bash
curl -X PUT http://localhost:5000/api/users/profile \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "fullName": "Jean Dupont (Maj)",
    "email": "jean.dupont@example.com",
    "username": "jean_dupont",
    "role": "user",
    "isActive": true
  }'
```

### 17. Lister tous les utilisateurs (Admin)

```bash
curl -X GET http://localhost:5000/api/users \
  -H "Authorization: Bearer $ADMIN_TOKEN"
```

### 18. Obtenir un utilisateur (Admin)

```bash
curl -X GET http://localhost:5000/api/users/65a4c9e1d0e7f8c9e8d7c6b5 \
  -H "Authorization: Bearer $ADMIN_TOKEN"
```

### 19. Supprimer un utilisateur (Admin)

```bash
curl -X DELETE http://localhost:5000/api/users/65a4c9e1d0e7f8c9e8d7c6b5 \
  -H "Authorization: Bearer $ADMIN_TOKEN"
```

## Codes de Réponse

- **200 OK** - Requête réussie
- **201 Created** - Ressource créée avec succès
- **400 Bad Request** - Données invalides
- **401 Unauthorized** - Token manquant ou invalide
- **403 Forbidden** - Accès refusé (rôle insuffisant)
- **404 Not Found** - Ressource non trouvée
- **500 Internal Server Error** - Erreur serveur

## Erreurs Courantes

### Erreur: "Token Expired"
Solution: Vous reconnecter pour obtenir un nouveau token

### Erreur: "Unauthorized"
Solution: Vérifier que vous avez bien inclus le header `Authorization: Bearer <token>`

### Erreur: "Forbidden" 
Solution: Vérifier que votre compte a le rôle requis (admin pour les opérations d'administration)

### Erreur: "Book not available"
Solution: Le livre n'a pas de copies disponibles. Attendre qu'une soit retournée.
