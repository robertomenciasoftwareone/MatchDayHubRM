# ?? API Reference - MatchDayHub

Referencia completa de todos los endpoints de la API.

## ?? Base URL

```
http://localhost:5000/api
```

## ?? Matches (Partidos) - `/api/matches`

### GET - Obtener todos los partidos

```http
GET /api/matches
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

### GET - Obtener un partido por ID

```http
GET /api/matches/{id}
```

**Parameters**:
| Name | Type | Required | Description |
|------|------|----------|-------------|
| id | integer | ? | ID del partido |

**Response** (200 OK):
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

**Response** (404 Not Found):
```json
null
```

### POST - Crear un nuevo partido

```http
POST /api/matches
Content-Type: application/json

{
  "homeTeam": "Real Madrid",
  "awayTeam": "Barcelona",
  "date": "2024-12-28T20:00:00",
  "stadium": "Santiago Bernabéu",
  "homeGoals": 2,
  "awayGoals": 1
}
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

### PUT - Actualizar un partido

```http
PUT /api/matches/{id}
Content-Type: application/json

{
  "homeTeam": "Real Madrid",
  "awayTeam": "Barcelona",
  "date": "2024-12-28T20:00:00",
  "stadium": "Santiago Bernabéu",
  "homeGoals": 3,
  "awayGoals": 1
}
```

**Response** (204 No Content):
```
(sin body)
```

### DELETE - Eliminar un partido

```http
DELETE /api/matches/{id}
```

**Response** (204 No Content):
```
(sin body)
```

---

## ?? Football Players (Jugadores) - `/api/footballplayers`

### GET - Obtener todos los jugadores

```http
GET /api/footballplayers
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
  }
]
```

### GET - Obtener un jugador por ID

```http
GET /api/footballplayers/{id}
```

**Parameters**:
| Name | Type | Required | Description |
|------|------|----------|-------------|
| id | integer | ? | ID del jugador |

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

### POST - Crear un nuevo jugador

```http
POST /api/footballplayers
Content-Type: application/json

{
  "name": "Cristiano Ronaldo",
  "shirtNumber": 7,
  "position": "Forward",
  "popularity": 10
}
```

**Request Body**:
| Field | Type | Required | Description |
|-------|------|----------|-------------|
| name | string | ? | Nombre del jugador |
| shirtNumber | integer | ? | Número de camiseta (1-99) |
| position | string | ? | Posición (Forward, Midfielder, Defender, Goalkeeper) |
| popularity | integer | ? | Popularidad (1-10) |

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

### PUT - Actualizar un jugador

```http
PUT /api/footballplayers/{id}
Content-Type: application/json

{
  "name": "Cristiano Ronaldo",
  "shirtNumber": 7,
  "position": "Forward",
  "popularity": 9
}
```

**Response** (204 No Content):
```
(sin body)
```

### DELETE - Eliminar un jugador

```http
DELETE /api/footballplayers/{id}
```

**Response** (204 No Content):
```
(sin body)
```

---

## ??? Products (Productos) - `/api/products`

### GET - Obtener todos los productos

```http
GET /api/products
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
  }
]
```

### GET - Obtener un producto por ID

```http
GET /api/products/{id}
```

**Response** (200 OK):
```json
{
  "id": 1,
  "name": "Camiseta CR7",
  "price": 99.99,
  "footballPlayerId": 1,
  "playerName": "Cristiano Ronaldo"
}
```

### GET - Obtener productos de un jugador ?

```http
GET /api/products/player/{playerId}
```

**Parameters**:
| Name | Type | Required | Description |
|------|------|----------|-------------|
| playerId | integer | ? | ID del jugador |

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

### POST - Crear un nuevo producto

```http
POST /api/products
Content-Type: application/json

{
  "name": "Camiseta CR7",
  "price": 99.99,
  "footballPlayerId": 1
}
```

**Request Body**:
| Field | Type | Required | Description |
|-------|------|----------|-------------|
| name | string | ? | Nombre del producto |
| price | number | ? | Precio (>= 0) |
| footballPlayerId | integer | ? | ID del jugador |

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

### PUT - Actualizar un producto

```http
PUT /api/products/{id}
Content-Type: application/json

{
  "name": "Camiseta CR7",
  "price": 89.99,
  "footballPlayerId": 1
}
```

**Response** (204 No Content):
```
(sin body)
```

### DELETE - Eliminar un producto

```http
DELETE /api/products/{id}
```

**Response** (204 No Content):
```
(sin body)
```

---

## ?? Códigos de Respuesta

| Code | Meaning | Uso |
|------|---------|-----|
| 200 | OK | GET exitoso |
| 201 | Created | POST exitoso |
| 204 | No Content | PUT/DELETE exitoso |
| 400 | Bad Request | Request inválido |
| 404 | Not Found | Recurso no encontrado |
| 500 | Server Error | Error interno del servidor |

## ?? Headers Requeridos

### Para todas las requests con body:
```
Content-Type: application/json
```

## ? Rate Limiting

Actualmente no hay límite de tasa. En producción se recomienda implementar.

## ?? Filtrado y Paginación

Actualmente no disponibles. Planeado para versiones futuras.

## ?? Quick Reference

| Entidad | GET | GET by ID | POST | PUT | DELETE |
|---------|-----|-----------|------|-----|--------|
| Matches | ? | ? | ? | ? | ? |
| Players | ? | ? | ? | ? | ? |
| Products | ? | ? | ? | ? | ? |
| **Special** | Players | Player/ID | - | - | - |
| | Products | By Player | - | - | - |

---

Para más ejemplos, consulta [04_EXAMPLES.md](04_EXAMPLES.md)
