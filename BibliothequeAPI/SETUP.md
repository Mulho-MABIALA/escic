# Guide de Configuration et Déploiement

## Prérequis

- .NET 10.0 SDK
- MongoDB 4.0+ (local ou Docker)
- Git
- Postman ou cURL (pour tester les API)

## Installation Locale

### Étape 1: Cloner le projet

```bash
git clone <repository-url>
cd BibliothequeAPI
```

### Étape 2: Restaurer les dépendances

```bash
dotnet restore
```

### Étape 3: Configurer MongoDB

**Option A: Avec Docker (Recommandé)**

```bash
docker run -d \
  --name bibliothequapi_mongodb \
  -p 27017:27017 \
  -e MONGO_INITDB_ROOT_USERNAME=admin \
  -e MONGO_INITDB_ROOT_PASSWORD=password \
  mongo:latest
```

**Option B: Installation locale**

1. Télécharger MongoDB depuis https://www.mongodb.com/try/download/community
2. Installer et lancer le service mongod

### Étape 4: Configurer l'application

1. Copier `.env.example` en `.env`
2. Modifier les valeurs selon vos paramètres:

```bash
cp .env.example .env
```

3. Modifier `appsettings.json`:

```json
{
  "MongoDB": {
    "ConnectionString": "mongodb://admin:password@localhost:27017",
    "DatabaseName": "BibliothequeDB"
  },
  "Jwt": {
    "SecretKey": "VOTRE_CLE_SECRETE_TRES_LONGUE_DE_32_CARACTERES_MINIMUM!",
    "Issuer": "BibliothequeAPI",
    "Audience": "BibliothequeAPI_Users",
    "ExpirationMinutes": 60
  }
}
```

### Étape 5: Lancer l'application

```bash
dotnet run
```

L'API sera disponible sur:
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001

## Avec Docker Compose

### Installation

```bash
# Démarrer tous les services
docker-compose up -d

# Vérifier les logs
docker-compose logs -f

# Arrêter les services
docker-compose down
```

L'API sera disponible sur `https://localhost:5001`

## Configuration MongoDB

### Connexion MongoDB CLI

```bash
# Sans authentification
mongosh mongodb://localhost:27017

# Avec authentification
mongosh mongodb://admin:password@localhost:27017 --authenticationDatabase admin
```

### Créer des Index (Optionnel)

```javascript
use BibliothequeDB

// Index pour recherche rapide
db.books.createIndex({ title: "text", author: "text", description: "text" })
db.books.createIndex({ category: 1 })
db.users.createIndex({ username: 1 }, { unique: true })
db.users.createIndex({ email: 1 }, { unique: true })
db.borrows.createIndex({ userId: 1 })
db.borrows.createIndex({ bookId: 1 })
db.borrows.createIndex({ status: 1 })
```

## Tests API

### 1. Créer un compte utilisateur

```bash
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "username": "test_user",
    "email": "test@example.com",
    "password": "TestPassword123!",
    "fullName": "Test User"
  }'
```

Réponse:
```json
{
  "success": true,
  "message": "Inscription réussie",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {
    "id": "673f1234567890abcdef1234",
    "username": "test_user",
    "email": "test@example.com",
    "fullName": "Test User",
    "role": "user"
  }
}
```

### 2. Se connecter

```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "username": "test_user",
    "password": "TestPassword123!"
  }'
```

### 3. Obtenir le profil (Authentifié)

Remplacez `YOUR_TOKEN` par le token reçu:

```bash
curl http://localhost:5000/api/users/profile \
  -H "Authorization: Bearer YOUR_TOKEN"
```

### 4. Lister les livres

```bash
curl http://localhost:5000/api/books \
  -H "Authorization: Bearer YOUR_TOKEN"
```

## Configuration Production

### 1. Générer une clé secrète JWT robuste

```bash
# Avec OpenSSL
openssl rand -base64 64

# Ou en ligne: https://www.uuidgenerator.net/
```

### 2. Créer `appsettings.Production.json`

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning"
    }
  },
  "MongoDB": {
    "ConnectionString": "mongodb+srv://username:password@cluster.mongodb.net/BibliothequeDB?retryWrites=true&w=majority",
    "DatabaseName": "BibliothequeDB"
  },
  "Jwt": {
    "SecretKey": "VOTRE_CLE_SECRETE_TRÈS_LONGUE_GÉNÉRÉE",
    "Issuer": "BibliothequeAPI",
    "Audience": "BibliothequeAPI_Users",
    "ExpirationMinutes": 120
  }
}
```

### 3. Publier l'application

```bash
dotnet publish -c Release -o ./publish
```

### 4. Déployer sur Azure/AWS/Heroku

Pour Azure:
```bash
az webapp up --name bibliothequapi --resource-group myResourceGroup
```

Pour Docker Hub:
```bash
docker build -t votre_username/bibliothequapi:1.0 .
docker push votre_username/bibliothequapi:1.0
```

## Dépannage

### MongoDB ne se connecte pas

```bash
# Vérifier si MongoDB est en cours d'exécution
mongosh mongodb://localhost:27017

# Si avec Docker:
docker ps | grep mongodb
docker logs bibliothequapi_mongodb
```

### Erreur JWT

- Vérifier que la clé secrète est identique dans tous les fichiers de configuration
- Vérifier que le token n'a pas expiré
- Vérifier l'en-tête `Authorization: Bearer <token>`

### Port déjà utilisé

```bash
# Trouver le processus utilisant le port
# Windows:
netstat -ano | findstr :5000

# Linux/Mac:
lsof -i :5000

# Libérer le port
# Windows:
taskkill /PID <PID> /F

# Linux/Mac:
kill -9 <PID>
```

## Variables d'Environnement

```
ASPNETCORE_ENVIRONMENT=Development|Production
ASPNETCORE_URLS=http://localhost:5000;https://localhost:5001
MongoDB__ConnectionString=mongodb://localhost:27017
MongoDB__DatabaseName=BibliothequeDB
Jwt__SecretKey=<YOUR_SECRET_KEY>
Jwt__ExpirationMinutes=60
```

## Support

Pour plus d'informations:
- Documentation .NET: https://docs.microsoft.com/en-us/dotnet/
- MongoDB: https://docs.mongodb.com/
- JWT: https://jwt.io/

