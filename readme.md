# TestApp - .NET 9 API with PostgreSQL, Redis, and RabbitMQ

A clean and modular API built with **.NET 8**, featuring **JWT authentication**, **Redis caching**, **RabbitMQ message queues**, and **PostgreSQL persistence**.  
The entire stack runs through **Docker Compose**, making it simple to launch all services in a single command.

---

## Technologies Used

- **.NET 8 (Web API)**
- **PostgreSQL 15**
- **Redis 7**
- **RabbitMQ 3 (Management UI)**
- **Entity Framework Core**
- **JWT Authentication**
- **Docker & Docker Compose**

---

## Project Structure
```
TesteApp/
├── Controllers/ # HTTP endpoints
├── Services/ # Business logic (e.g., ProductService)
├── Repositories/ # Data access (EF Core)
├── Messaging/ # RabbitMQ integration
├── Workers/ # Background workers (RabbitMQ consumers)
├── Data/ # DbContext and migrations
├── Entities/ # Domain models
├── DTOs/ # Data Transfer Objects
├── Program.cs # Main application setup
├── Dockerfile
├── docker-compose.yml
└── README.md
```

## Environment Configuration

### `.env` Example

Create a `.env` file at the project root:

```bash
ASPNETCORE_ENVIRONMENT=Development
ASPNETCORE_URLS=http://+:3000
DB_HOST=database
POSTGRES_USER=pguser
POSTGRES_PASSWORD=pgpassword
POSTGRES_DB=pgdb
REDIS_HOST=redis_host
REDIS_PORT=6379
RABBITMQ_HOST=rabbit_host
RABBITMQ_USER=rabbituser
RABBITMQ_PASS=rabbitpass
JWT__KEY=jwt_token
```

## Running the Project with Docker

```
# Clone the repository
git clone https://github.com/PatrickAngrezani/.NetApp.git
cd TesteApp

# Start all containers
docker compose up --build
```

## Available Services
| Service        | Local Port                      | Description                            |
| -------------- | ------------------------------- | -------------------------------------- |
| **API (.NET)** | `http://localhost:5000`         | Main application                       |
| **Swagger UI** | `http://localhost:5000/swagger` | Interactive API docs                   |
| **PostgreSQL** | `localhost:5432`                | Database                               |
| **Redis**      | `localhost:6379`                | Cache service                          |
| **RabbitMQ**   | `http://localhost:15672`        | Management UI (user/pass: guest/guest) |
| **PgAdmin**    | `http://localhost:5050`         | Web client for PostgreSQL              |


## JWT Authentication
This API uses JWT (JSON Web Tokens) for secure stateless authentication.

### Register a User
```arduino
POST /api/auth/register
{
  "username": "patrick",
  "password": "123456"
}
```

### Login
```arduino
POST /api/auth/login
{
  "username": "patrick",
  "password": "123456"
}
```

#### Response
```json
{
  "token": "eyJhbGciOiJIUzI1NiIs..."
}
```

### Main API Endpoints
| Method     | Route                | Description                                          |
| ---------- | -------------------- | ---------------------------------------------------- |
| **POST**   | `/api/auth/register` | Register a new user                                  |
| **POST**   | `/api/auth/login`    | Authenticate and return JWT                          |
| **GET**    | `/api/products`      | List all products (cached in Redis)                  |
| **POST**   | `/api/products`      | Create a new product and publish message to RabbitMQ |
| **PUT**    | `/api/products/{id}` | Update a product                                     |
| **DELETE** | `/api/products/{id}` | Delete a product                                     |


### Technical Integrations

- Redis → Caches the product list (products:all) for 60 seconds.
- RabbitMQ → Publishes “ProductCreated” events and runs a background consumer (RabbitMqConsumerService).
- PostgreSQL → Primary database, handled through Entity Framework Core with automatic migrations.
- JWT → Stateless authentication managed by the AuthController.

### Testing with Swagger
Once all containers are running:
http://localhost:5000/swagger

- You can:
Register a user,
Log in,
Copy your JWT token,
Click Authorize in Swagger,
Test all secured endpoints.