# ?? Examples - MatchDayHub

Ejemplos prácticos de cómo usar la API.

## ?? Ejemplos Básicos

### 1. Crear un Jugador

```bash
curl -X POST "http://localhost:5000/api/footballplayers" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Cristiano Ronaldo",
    "shirtNumber": 7,
    "position": "Forward",
    "popularity": 10
  }'
```

**Response** (201 Created):
```json
{
  "id": 1,
  "name": "Cristiano Ronaldo",
  "shirtNumber": 7,
  "position": "Forward",
  "popularity": 10
}
```

---

### 2. Obtener Todos los Jugadores

```bash
curl -X GET "http://localhost:5000/api/footballplayers" \
  -H "Content-Type: application/json"
```

**Response** (200 OK):
```json
[
  {
    "id": 1,
    "name": "Cristiano Ronaldo",
    "shirtNumber": 7,
    "position": "Forward",
    "popularity": 10
  },
  {
    "id": 2,
    "name": "Lionel Messi",
    "shirtNumber": 10,
    "position": "Forward",
    "popularity": 10
  }
]
```

---

### 3. Obtener un Jugador Específico

```bash
curl -X GET "http://localhost:5000/api/footballplayers/1" \
  -H "Content-Type: application/json"
```

**Response** (200 OK):
```json
{
  "id": 1,
  "name": "Cristiano Ronaldo",
  "shirtNumber": 7,
  "position": "Forward",
  "popularity": 10
}
```

---

### 4. Actualizar un Jugador

```bash
curl -X PUT "http://localhost:5000/api/footballplayers/1" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Cristiano Ronaldo",
    "shirtNumber": 7,
    "position": "Forward",
    "popularity": 9
  }'
```

**Response** (204 No Content):
```
(sin body)
```

---

### 5. Eliminar un Jugador

```bash
curl -X DELETE "http://localhost:5000/api/footballplayers/1"
```

**Response** (204 No Content):
```
(sin body)
```

---

## ??? Ejemplos con Productos

### 1. Crear un Producto

```bash
curl -X POST "http://localhost:5000/api/products" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Camiseta CR7",
    "price": 99.99,
    "footballPlayerId": 1
  }'
```

**Response** (201 Created):
```json
{
  "id": 1,
  "name": "Camiseta CR7",
  "price": 99.99,
  "footballPlayerId": 1,
  "playerName": "Cristiano Ronaldo"
}
```

---

### 2. Obtener Productos de un Jugador

```bash
curl -X GET "http://localhost:5000/api/products/player/1" \
  -H "Content-Type: application/json"
```

**Response** (200 OK):
```json
[
  {
    "id": 1,
    "name": "Camiseta CR7",
    "price": 99.99,
    "footballPlayerId": 1,
    "playerName": "Cristiano Ronaldo"
  },
  {
    "id": 2,
    "name": "Botas CR7",
    "price": 149.99,
    "footballPlayerId": 1,
    "playerName": "Cristiano Ronaldo"
  }
]
```

---

### 3. Obtener Todos los Productos

```bash
curl -X GET "http://localhost:5000/api/products"
```

**Response** (200 OK):
```json
[
  {
    "id": 1,
    "name": "Camiseta CR7",
    "price": 99.99,
    "footballPlayerId": 1,
    "playerName": "Cristiano Ronaldo"
  },
  {
    "id": 2,
    "name": "Camiseta Messi",
    "price": 89.99,
    "footballPlayerId": 2,
    "playerName": "Lionel Messi"
  }
]
```

---

## ? Ejemplos con Partidos

### 1. Crear un Partido

```bash
curl -X POST "http://localhost:5000/api/matches" \
  -H "Content-Type: application/json" \
  -d '{
    "homeTeam": "Real Madrid",
    "awayTeam": "Barcelona",
    "date": "2024-12-28T20:00:00",
    "stadium": "Santiago Bernabéu",
    "homeGoals": 2,
    "awayGoals": 1
  }'
```

**Response** (201 Created):
```json
{
  "id": 1,
  "homeTeam": "Real Madrid",
  "awayTeam": "Barcelona",
  "date": "2024-12-28T20:00:00",
  "stadium": "Santiago Bernabéu",
  "homeGoals": 2,
  "awayGoals": 1
}
```

---

### 2. Obtener Todos los Partidos

```bash
curl -X GET "http://localhost:5000/api/matches"
```

**Response** (200 OK):
```json
[
  {
    "id": 1,
    "homeTeam": "Real Madrid",
    "awayTeam": "Barcelona",
    "date": "2024-12-28T20:00:00",
    "stadium": "Santiago Bernabéu",
    "homeGoals": 2,
    "awayGoals": 1
  }
]
```

---

## ?? Ejemplos con Postman

### Importar Colección

```json
{
  "info": {
    "name": "MatchDayHub API",
    "schema": "https://schema.getpostman.com/json/collection/v2.1.0/collection.json"
  },
  "item": [
    {
      "name": "Football Players",
      "item": [
        {
          "name": "Create Player",
          "request": {
            "method": "POST",
            "header": [
              {
                "key": "Content-Type",
                "value": "application/json"
              }
            ],
            "body": {
              "mode": "raw",
              "raw": "{\n  \"name\": \"Cristiano Ronaldo\",\n  \"shirtNumber\": 7,\n  \"position\": \"Forward\",\n  \"popularity\": 10\n}"
            },
            "url": {
              "raw": "http://localhost:5000/api/footballplayers",
              "protocol": "http",
              "host": ["localhost"],
              "port": "5000",
              "path": ["api", "footballplayers"]
            }
          }
        }
      ]
    }
  ]
}
```

---

## ?? Escenarios Completos

### Escenario 1: Crear Tienda de Merchandising

```bash
# 1. Crear jugador
curl -X POST "http://localhost:5000/api/footballplayers" \
  -H "Content-Type: application/json" \
  -d '{"name":"Cristiano","shirtNumber":7,"position":"Forward","popularity":10}'

# Response: {"id":1, ...}

# 2. Crear productos para el jugador
curl -X POST "http://localhost:5000/api/products" \
  -H "Content-Type: application/json" \
  -d '{"name":"Camiseta","price":99.99,"footballPlayerId":1}'

curl -X POST "http://localhost:5000/api/products" \
  -H "Content-Type: application/json" \
  -d '{"name":"Botas","price":149.99,"footballPlayerId":1}'

# 3. Obtener todos los productos del jugador
curl -X GET "http://localhost:5000/api/products/player/1"

# Response: [{"id":1, "name":"Camiseta", ...}, {"id":2, "name":"Botas", ...}]
```

---

### Escenario 2: Gestionar Partidos

```bash
# 1. Crear partido
curl -X POST "http://localhost:5000/api/matches" \
  -H "Content-Type: application/json" \
  -d '{
    "homeTeam":"Real Madrid",
    "awayTeam":"Barcelona",
    "date":"2024-12-28T20:00:00",
    "stadium":"Santiago Bernabéu",
    "homeGoals":0,
    "awayGoals":0
  }'

# Response: {"id":1, "homeGoals":0, ...}

# 2. Actualizar resultado del partido
curl -X PUT "http://localhost:5000/api/matches/1" \
  -H "Content-Type: application/json" \
  -d '{
    "homeTeam":"Real Madrid",
    "awayTeam":"Barcelona",
    "date":"2024-12-28T20:00:00",
    "stadium":"Santiago Bernabéu",
    "homeGoals":2,
    "awayGoals":1
  }'

# 3. Obtener resultado final
curl -X GET "http://localhost:5000/api/matches/1"

# Response: {"id":1, "homeGoals":2, "awayGoals":1, ...}
```

---

## ?? Manejo de Errores

### Ejemplos de Errores Comunes

#### 1. Jugador No Encontrado

```bash
curl -X GET "http://localhost:5000/api/footballplayers/999"
```

**Response** (404 Not Found):
```json
null
```

---

#### 2. ID Inválido

```bash
curl -X GET "http://localhost:5000/api/footballplayers/invalid"
```

**Response** (400 Bad Request):
```
Error de validación
```

---

#### 3. Datos Incompletos

```bash
curl -X POST "http://localhost:5000/api/footballplayers" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Ronaldo"
    // Falta shirtNumber, position, popularity
  }'
```

**Response** (400 Bad Request):
```
Faltan campos requeridos
```

---

## ?? Scripts de Testing

### Script PowerShell para Testear

```powershell
# Test crear jugador
$player = @{
    name = "Cristiano Ronaldo"
    shirtNumber = 7
    position = "Forward"
    popularity = 10
} | ConvertTo-Json

Invoke-WebRequest -Uri "http://localhost:5000/api/footballplayers" `
  -Method POST `
  -Headers @{"Content-Type"="application/json"} `
  -Body $player

# Test obtener jugadores
Invoke-WebRequest -Uri "http://localhost:5000/api/footballplayers" `
  -Method GET
```

---

## ?? Más Ejemplos

Para más ejemplos y casos de uso, consulta:
- [02_API_REFERENCE.md](02_API_REFERENCE.md) - Referencia completa de endpoints
- [03_DATA_MODELS.md](03_DATA_MODELS.md) - Estructura de datos
- Scalar UI: `http://localhost:5000/scalar/v1`

---

**¡Tip**: Usa Scalar UI para una experiencia interactiva de prueba de API.
