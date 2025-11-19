# Démarrage Rapide - BibliothequeAPI

Vous avez créé une API complète de gestion de bibliothèque! Voici comment la démarrer.

## Ce qui a été créé

✅ **API REST complète** en C# avec ASP.NET Core 10.0
✅ **MongoDB** comme base de données NoSQL
✅ **Authentification JWT** sécurisée
✅ **4 Contrôleurs** (Auth, Books, Borrows, Users)
✅ **Repositories Pattern** pour l'accès aux données
✅ **Services métier** pour la logique
✅ **Docker & Docker Compose** pour faciliter le déploiement
✅ **Documentation complète** (README, SETUP, ARCHITECTURE, API_EXAMPLES)

## Fichiers Configuration à Connaître

1. **appsettings.json** - Configuration principale
   - MongoDB ConnectionString
   - JWT Secret Key
   - Issuer/Audience

2. **Program.cs** - Configuration de l'application
   - Injection de dépendances
   - Authentification JWT
   - CORS

3. **docker-compose.yml** - Lancer MongoDB et l'API
   ```bash
   docker-compose up -d
   ```

## Démarrage Option A: Local (Rapide)

### 1. Lancer MongoDB avec Docker

```bash
docker run -d -p 27017:27017 --name mongodb mongo:latest
```

### 2. Lancer l'API

```bash
cd BibliothequeAPI
dotnet run
```

**L'API est prête** sur `https://localhost:5001`

## Démarrage Option B: Docker Compose (Recommandé)

```bash
cd BibliothequeAPI
docker-compose up -d
```

**L'API et MongoDB sont lancés**

Vérifier que tout fonctionne:
```bash
curl http://localhost:5000/api/books
```

## Premiers Pas - Tester l'API

### 1. S'inscrire

```bash
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "username": "test",
    "email": "test@example.com",
    "password": "Test123!",
    "fullName": "Test User"
  }'
```

Vous recevrez un token JWT.

### 2. Garder le Token

```bash
TOKEN="<copiez le token reçu>"
```

### 3. Tester une requête protégée

```bash
curl http://localhost:5000/api/users/profile \
  -H "Authorization: Bearer $TOKEN"
```

### 4. Créer un livre (Admin) - À configurer d'abord!

**Note**: Pour des droits admin, modifiez directement dans MongoDB:

```bash
mongosh mongodb://localhost:27017
use BibliothequeDB
db.users.updateOne(
  { username: "test" },
  { $set: { role: "admin" } }
)
```

Puis:
```bash
curl -X POST http://localhost:5000/api/books \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "title": "Mon Premier Livre",
    "author": "Auteur",
    "isbn": "123-456",
    "description": "Description",
    "category": "Fiction",
    "quantity": 5,
    "pages": 300,
    "publishedDate": "2024-01-01T00:00:00Z"
  }'
```

## Structure du Projet

```
BibliothequeAPI/
├── Models/              # User, Book, Borrow
├── Controllers/         # Endpoints API
├── Services/            # Logique métier
├── Repositories/        # Accès MongoDB
├── Settings/            # Configuration
├── Program.cs
├── appsettings.json
├── docker-compose.yml
└── Documentation (README, SETUP, etc.)
```

## Clés à Retenir

### Configuration Essentielles

**appsettings.json:**
```json
{
  "MongoDB": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "BibliothequeDB"
  },
  "Jwt": {
    "SecretKey": "CLÉE_DE_32_CARACTÈRES_MINIMUM!",
    "ExpirationMinutes": 60
  }
}
```

### Endpoints Principaux

**Authentification:**
- `POST /api/auth/register` - Créer compte
- `POST /api/auth/login` - Se connecter

**Livres:**
- `GET /api/books` - Lister
- `POST /api/books` - Créer (Admin)
- `PUT /api/books/{id}` - Modifier (Admin)
- `DELETE /api/books/{id}` - Supprimer (Admin)

**Emprunts:**
- `POST /api/borrows/borrow/{bookId}` - Emprunter
- `POST /api/borrows/{id}/return` - Retourner
- `GET /api/borrows/user` - Mes emprunts

**Utilisateurs:**
- `GET /api/users/profile` - Mon profil
- `PUT /api/users/profile` - Modifier profil

## Prochaines Étapes

1. ✅ Installer MongoDB si vous ne l'avez pas
2. ✅ Lancer `docker-compose up -d`
3. ✅ Tester les endpoints avec curl ou Postman
4. ✅ Créer des livres et des emprunts
5. ✅ Implémenter des tests unitaires
6. ✅ Ajouter plus de fonctionnalités (pagination, caching, etc.)

## Fichiers Importants à Lire

1. **README.md** - Documentation complète
2. **SETUP.md** - Installation détaillée
3. **API_EXAMPLES.md** - Exemples de requêtes
4. **ARCHITECTURE.md** - Architecture technique
5. **.env.example** - Variables d'environnement

## Problèmes Courants

**MongoDB ne se connecte pas?**
```bash
# Vérifier que MongoDB est lancé
docker ps | grep mongo

# Ou installer localement depuis https://www.mongodb.com/try/download/community
```

**Port 5000/5001 déjà utilisé?**
```bash
# Modifier appsettings.json:
"ASPNETCORE_URLS": "http://localhost:3000;https://localhost:3001"
```

**Problème d'authentification?**
- Vérifier la JWT Secret Key dans appsettings.json
- Vérifier l'en-tête `Authorization: Bearer <token>`

## Support

- Voir README.md pour la documentation
- Voir API_EXAMPLES.md pour des exemples
- Voir SETUP.md pour l'installation détaillée

**Bon développement! 🚀**
