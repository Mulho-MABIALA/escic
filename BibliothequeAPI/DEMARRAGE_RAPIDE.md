# 📚 BibliothequeAPI - Guide de Démarrage Rapide

Bienvenue! Ce guide vous explique comment utiliser le projet **BibliothequeAPI** que vous venez de recevoir.

---

## 🎯 Qu'est-ce que c'est?

**BibliothequeAPI** est une **API REST complète** pour gérer une bibliothèque en ligne avec:
- ✅ Authentification des utilisateurs (JWT + BCrypt)
- ✅ Gestion de catalogue de livres
- ✅ Système d'emprunts et de retours
- ✅ Gestion des profils utilisateurs
- ✅ Base de données NoSQL (MongoDB)
- ✅ 20 endpoints API fonctionnels

**Technologie:** ASP.NET Core 10.0 + MongoDB

---

## 🚀 DÉMARRAGE EN 5 MINUTES

### **Étape 1: Prérequis**

Assurez-vous d'avoir:
- ✅ .NET 10.0 SDK installé
- ✅ MongoDB installé et démarré
- ✅ Visual Studio Code ou Visual Studio (optionnel)

### **Étape 2: Démarrer MongoDB**

**Ouvrir un terminal et lancer MongoDB:**
```bash
# Créer le dossier de données s'il n'existe pas
mkdir C:\data\db

# Lancer MongoDB
mongod --dbpath C:\data\db
```

### **Étape 3: Lancer l'API**

**Ouvrir un second terminal:**
```bash
cd C:\escic\BibliothequeAPI
dotnet run
```

**Vous devez voir:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5555
```

### **Étape 4: Vérifier que ça fonctionne**

**Ouvrir votre navigateur et aller à:**
```
http://localhost:5555/api/books
```

**Vous devez voir la liste des livres (JSON)** ✅

---

## 🔐 Comptes de Test Disponibles

L'API est pré-remplie avec 2 utilisateurs de test:

### **Utilisateur Normal**
```
Username: john_doe
Email: john@example.com
Password: SecurePass123!
Rôle: user
```

### **Utilisateur Admin**
```
Username: admin_user
Email: admin@example.com
Password: AdminPass123!
Rôle: admin
```

---

## 📚 10 Livres de Test Disponibles

L'API contient déjà 10 livres prêts à être empruntés:
1. 1984 - George Orwell
2. Le Seigneur des Anneaux - J.R.R. Tolkien
3. Harry Potter et la Pierre Philosophale - J.K. Rowling
4. Le Comte de Monte-Cristo - Alexandre Dumas
5. Les Misérables - Victor Hugo
6. Dune - Frank Herbert
7. Orgueil et Préjugés - Jane Austen
8. Le Hobbit - J.R.R. Tolkien
9. Fondation - Isaac Asimov
10. Jane Eyre - Charlotte Brontë

---

## 🔗 ENDPOINTS API PRINCIPAUX

### **1. Authentification (3 endpoints)**

**Créer un compte:**
```bash
POST /api/auth/register
Content-Type: application/json

{
  "username": "nouveau_user",
  "email": "email@test.com",
  "password": "Password123!"
}
```

**Se connecter:**
```bash
POST /api/auth/login
Content-Type: application/json

{
  "username": "john_doe",
  "password": "SecurePass123!"
}
```

**Réponse (JWT Token):**
```json
{
  "success": true,
  "message": "Connexion réussie",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": { ... }
}
```

---

### **2. Gestion des Livres (7 endpoints)**

**Récupérer tous les livres:**
```bash
GET /api/books
```

**Chercher un livre:**
```bash
GET /api/books/search?query=1984
```

**Filtrer par catégorie:**
```bash
GET /api/books/category/Science-Fiction
```

**Ajouter un livre (Admin uniquement):**
```bash
POST /api/books
Authorization: Bearer {JWT_TOKEN}
Content-Type: application/json

{
  "title": "Mon Livre",
  "author": "Auteur",
  "isbn": "978-XXXX",
  "quantity": 2,
  "category": "Aventure",
  "language": "French"
}
```

**Supprimer un livre (Admin uniquement):**
```bash
DELETE /api/books/{bookId}
Authorization: Bearer {JWT_TOKEN}
```

---

### **3. Système d'Emprunts (5 endpoints)**

**Emprunter un livre:**
```bash
POST /api/borrows/borrow/{bookId}?days=14
Authorization: Bearer {JWT_TOKEN}
```

**Retourner un livre:**
```bash
POST /api/borrows/{borrowId}/return
Authorization: Bearer {JWT_TOKEN}
```

**Voir mes emprunts:**
```bash
GET /api/borrows/user
Authorization: Bearer {JWT_TOKEN}
```

---

### **4. Gestion du Profil (2 endpoints)**

**Voir mon profil:**
```bash
GET /api/users/profile
Authorization: Bearer {JWT_TOKEN}
```

**Mettre à jour mon profil:**
```bash
PUT /api/users/profile
Authorization: Bearer {JWT_TOKEN}
Content-Type: application/json

{
  "fullName": "John Doe"
}
```

---

## 🧪 TESTER AVEC CURL

### **Exemple 1: Connexion et Récupération du Token**

```bash
curl -X POST "http://localhost:5555/api/auth/login" ^
  -H "Content-Type: application/json" ^
  -d "{\"username\":\"john_doe\",\"password\":\"SecurePass123!\"}"
```

### **Exemple 2: Emprunter un Livre**

```bash
# D'abord, récupérez le token en vous connectant
# Puis utilisez-le pour emprunter un livre

curl -X POST "http://localhost:5555/api/borrows/borrow/691c8f237956e1ff4315ead3" ^
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

### **Exemple 3: Voir Mes Emprunts**

```bash
curl -X GET "http://localhost:5555/api/borrows/user" ^
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

---

## 🧠 UTILISER AVEC POSTMAN (Recommandé)

1. **Télécharger Postman**: https://www.postman.com/downloads/
2. **Créer une nouvelle collection**
3. **Ajouter ces variables globales:**
   - `base_url`: `http://localhost:5555`
   - `token`: (sera rempli automatiquement)

### **Workflow Postman Recommandé:**

**1. Connexion (POST)**
```
URL: {{base_url}}/api/auth/login
Body:
{
  "username": "john_doe",
  "password": "SecurePass123!"
}
```
Copier le `token` de la réponse dans les variables globales.

**2. Récupérer les Livres (GET)**
```
URL: {{base_url}}/api/books
```

**3. Emprunter un Livre (POST)**
```
URL: {{base_url}}/api/borrows/borrow/{BOOK_ID}?days=14
Headers: Authorization: Bearer {{token}}
```

**4. Voir Mes Emprunts (GET)**
```
URL: {{base_url}}/api/borrows/user
Headers: Authorization: Bearer {{token}}
```

---

## 📁 Structure du Projet

```
BibliothequeAPI/
├── Controllers/          # Points d'entrée API
│   ├── AuthController.cs
│   ├── BooksController.cs
│   ├── BorrowsController.cs
│   ├── UsersController.cs
│   └── DevController.cs  # Endpoints de développement
├── Models/              # Modèles de données
│   ├── User.cs
│   ├── Book.cs
│   └── Borrow.cs
├── Services/            # Logique métier
│   ├── AuthService.cs
│   ├── BookService.cs
│   └── BorrowService.cs
├── Repositories/        # Accès aux données
│   ├── UserRepository.cs
│   ├── BookRepository.cs
│   └── BorrowRepository.cs
├── appsettings.json     # Configuration
└── Program.cs           # Point d'entrée
```

---

## ⚙️ CONFIGURATION

### **appsettings.json**

```json
{
  "MongoDB": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "BibliothequeDB",
    "UsersCollectionName": "users",
    "BooksCollectionName": "books",
    "BorrowsCollectionName": "borrows"
  },
  "Jwt": {
    "SecretKey": "votre_clé_secrète_très_longue_et_sécurisée_de_minimum_32_caractères!",
    "Issuer": "BibliothequeAPI",
    "Audience": "BibliothequeAPI_Users",
    "ExpirationMinutes": 60
  }
}
```

### **Pour Changer le Port (optionnel)**

Éditer `Properties/launchSettings.json`:
```json
"applicationUrl": "http://localhost:5555"  // Changer 5555 par un autre port
```

---

## 🔧 COMMANDES UTILES

**Compiler le projet:**
```bash
dotnet build
```

**Lancer en mode debug:**
```bash
dotnet run
```

**Lancer sans recompiler:**
```bash
dotnet run --no-build
```

**Nettoyer et reconstruire:**
```bash
dotnet clean
dotnet build
```

---

## 📊 RÉSUMÉ DES 20 ENDPOINTS

### **Authentification (3)**
- ✅ POST `/api/auth/register` - Créer un compte
- ✅ POST `/api/auth/login` - Se connecter
- ✅ Génération JWT automatique

### **Livres (7)**
- ✅ GET `/api/books` - Tous les livres
- ✅ GET `/api/books/{id}` - Livre spécifique
- ✅ GET `/api/books/search?query=...` - Recherche
- ✅ GET `/api/books/category/{category}` - Par catégorie
- ✅ POST `/api/books` - Créer (Admin)
- ✅ PUT `/api/books/{id}` - Modifier (Admin)
- ✅ DELETE `/api/books/{id}` - Supprimer (Admin)

### **Emprunts (6)**
- ✅ POST `/api/borrows/borrow/{bookId}` - Emprunter
- ✅ POST `/api/borrows/{id}/return` - Retourner
- ✅ GET `/api/borrows/user` - Mes emprunts
- ✅ GET `/api/borrows/{id}` - Détail emprunt
- ✅ GET `/api/borrows/active` - Actifs (Admin)
- ✅ GET `/api/borrows/overdue` - En retard (Admin)

### **Utilisateurs (4)**
- ✅ GET `/api/users/profile` - Mon profil
- ✅ PUT `/api/users/profile` - Modifier profil
- ✅ GET `/api/users` - Tous (Admin)
- ✅ DELETE `/api/users/{id}` - Supprimer (Admin)

---

## 🛡️ Sécurité

L'API utilise:
- ✅ **JWT Bearer Tokens** pour l'authentification
- ✅ **BCrypt** pour le hachage des mots de passe
- ✅ **Role-Based Access Control (RBAC)** pour les droits
- ✅ **CORS** pour les requêtes cross-origin
- ✅ **Validation des inputs** sur tous les endpoints

### **Comment Utiliser le Token JWT**

Après la connexion, vous recevez un token. À chaque requête protégée, envoyez:

```
Authorization: Bearer YOUR_JWT_TOKEN
```

Exemple avec curl:
```bash
curl -H "Authorization: Bearer eyJhbGci..." http://localhost:5555/api/books
```

---

## ❓ DÉPANNAGE

### **"MongoDB connection failed"**
- Vérifiez que MongoDB est démarré: `mongod --dbpath C:\data\db`
- Vérifiez la chaîne de connexion dans `appsettings.json`

### **"Port 5555 already in use"**
- Changez le port dans `launchSettings.json`
- Ou arrêtez l'autre processus: `taskkill /F /IM dotnet.exe`

### **"Token expired"**
- Reconnectez-vous avec `/api/auth/login`
- Expiration défaut: 60 minutes

### **"403 Forbidden"**
- Vous avez besoin des droits admin
- Utilisez `admin_user` pour les opérations admin

### **"404 Book not found"**
- Vérifiez l'ID du livre
- Utilisez `GET /api/books` pour voir les IDs disponibles

---

## 📞 Support

Pour toute question:
1. Vérifiez la documentation dans les fichiers `.md`
2. Consultez les exemples dans `API_EXAMPLES.md`
3. Lisez l'architecture dans `ARCHITECTURE.md`

---

## ✨ Fonctionnalités Bonus

### **Endpoint de Développement (DevController)**

**Ajouter 10 livres de test:**
```bash
POST /api/dev/seed-data
```

**Promouvoir un utilisateur en admin:**
```bash
POST /api/dev/promote-admin/{username}
```

---

## 🎯 Prochaines Étapes

1. ✅ Démarrer MongoDB
2. ✅ Lancer l'API (`dotnet run`)
3. ✅ Tester avec Postman ou curl
4. ✅ Créer des comptes utilisateurs
5. ✅ Emprunter et retourner des livres
6. ✅ Ajouter vos propres livres
7. ✅ Déployer en production

---

## 📄 Autres Fichiers de Documentation

- `README.md` - Vue d'ensemble générale
- `SETUP.md` - Installation détaillée
- `QUICKSTART.md` - Démarrage rapide
- `API_EXAMPLES.md` - 19 exemples de requêtes
- `ARCHITECTURE.md` - Design patterns et architecture
- `CHECKLIST.md` - Checklist de complétion
- `PROJECT_SUMMARY.md` - Résumé du projet

---

**Bon développement! 🚀**
