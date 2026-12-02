# 🛒 eCommerce Microservices Platform

A **comprehensive eCommerce application** built with **ASP.NET Core 10** using a microservices architecture. This project demonstrates real-world patterns for building, containerizing, orchestrating, securing, caching, and adding resilience to scalable microservices using modern .NET and DevOps tooling.

---

## 🚀 What I Will Complete

> **Learning Roadmap & Goals**

- ✅ Building a comprehensive eCommerce application with **ASP.NET Core Microservices** (Products, Users, Orders)
- ✅ Orders Microservice with **MongoDB** & **service-to-service HTTP communication**
- ✅ Implementing **fault tolerance** using **Polly** (retry strategies, circuit breakers, timeouts, fallback methods, and bulkhead isolation)
- ✅ Integrating **Redis** for distributed caching of product and user data
- ✅ Implementing an **API Gateway** using **Ocelot** with routing, rate limiting, response caching, and Polly QoS
- ✅ Unified **Angular 17 + Angular Material** front-end client
- 🔲 Managing asynchronous microservices communication with **RabbitMQ**
- 🔲 Creating and managing **Azure DevOps pipelines** for continuous integration and deployment (CI/CD)
- 🔲 Hosting and orchestrating microservices on **Kubernetes** / **Azure Kubernetes Service (AKS)**

---

## 📐 Architecture Overview

```
                      ┌──────────────────────────────────────┐
                      │       Angular 17 Front-End           │
                      │   (Products, Cart, Orders, Auth)     │
                      │           CORS: :4200                │
                      └──────────────────┬───────────────────┘
                                         │
                                         ▼
                      ┌──────────────────────────────────────┐
                      │      Ocelot API Gateway (:4000)      │
                      │   Routing · Rate Limiting · Polly    │
                      │          Response Caching            │
                      └───┬──────────────┬───────────────┬───┘
                          │              │               │
          ┌───────────────┘              │               └───────────────┐
          ▼                              ▼                               ▼
┌──────────────────┐           ┌──────────────────┐           ┌──────────────────────┐
│ Products Service │           │  Users Service   │           │   Orders Service     │
│ ASP.NET Core 10  │           │ ASP.NET Core 10  │           │   ASP.NET Core 10    │
│  Port: 8080/6000 │           │  Port: 18090/5000│           │    Port: 7000        │
│  DB: MySQL 8.0   │           │  DB: PostgreSQL  │           │    DB: MongoDB       │
└──────────────────┘           └──────────────────┘           └──────────┬───────────┘
          ▲                              ▲                               │
          │    Polly Fallback+Bulkhead   │   Polly Retry+CB+Timeout      │
          └──────────────────────────────┴───────────────────────────────┘
                                         │
                                         ▼
                              ┌────────────────────┐
                              │   Redis (:6379)    │
                              │ Distributed Cache  │
                              └────────────────────┘

      🐳 Docker / Docker Compose    ☸ Kubernetes / AKS (Planned)    🐰 RabbitMQ (Planned)
```

---

## 🗂️ Project Structure

```
Microservices/
├── .gitignore                                    # Git ignore rules
├── compose.yaml                                  # Root Docker Compose (Products + Users)
├── mysql-init/
│   └── db.sql                                    # MySQL schema initialization
├── postgres-init/
│   ├── sql1.sql                                  # PostgreSQL schema (part 1)
│   └── sql2.sql                                  # PostgreSQL schema (part 2)
├── mongodb-init/
│   └── init.js                                   # MongoDB initialization script
├── ordersdb/                                     # ⚠️ MongoDB local data (git-ignored)
├── redis-cache/                                  # Redis persistent data volume
│
├── eCommerceSolution.ProductService/             # 📦 Products Microservice
│   ├── DataAccessLayer/                          # EF Core + MySQL data access
│   │   ├── Context/                              # DbContext
│   │   ├── Entities/                             # Domain entities
│   │   ├── Repositories/                         # Repository implementations
│   │   └── RepositoryContracts/                  # Repository interfaces
│   ├── BusinessLogicLayer/                       # Business logic + AutoMapper + FluentValidation
│   │   ├── DTO/                                  # Data Transfer Objects
│   │   ├── Mappers/                              # AutoMapper profiles
│   │   ├── ServiceContract/                      # Service interfaces
│   │   ├── Services/                             # Service implementations
│   │   └── Validators/                           # FluentValidation validators
│   └── ProductMicroService.API/                  # ASP.NET Core Web API
│       ├── ProductAPIEndPoints/                  # Minimal API endpoints
│       ├── Middlewares/                          # Exception handling middleware
│       ├── Dockerfile                            # Container definition
│       └── Program.cs                           # App entry point (+ JsonStringEnumConverter)
│
├── eCommerceSolution.UsersService/               # 👤 Users & Auth Microservice
│   ├── eCommerce.Core/                           # Domain layer
│   │   ├── DTO/                                  # Auth DTOs (Login, Register, Refresh)
│   │   ├── Entities/                             # ApplicationUser, RefreshToken
│   │   ├── Mappers/                              # AutoMapper profiles
│   │   ├── RespositoryContract/                  # Repository interfaces
│   │   ├── ServicesContract/                     # Service + JWT interfaces
│   │   ├── Services/                             # UserService implementation
│   │   └── Validators/                           # Login/Register validators
│   ├── eCommerce.Infrastructure/                 # Infrastructure layer
│   │   ├── DbContext/                            # Dapper DbContext
│   │   └── Repositories/                         # User + RefreshToken repositories
│   └── eCommerce.API/                            # ASP.NET Core Web API
│       ├── Controllers/                          # AuthController, UsersController
│       ├── Services/                             # JwtTokenGenerator
│       ├── Middlewares/                          # Exception handling middleware
│       ├── Dockerfile                            # Container definition
│       └── Program.cs                           # App entry point
│
├── eCommerceSolution.OrdersService/              # 🛒 Orders, Gateway & Resilience Solution
│   ├── docker-compose.yml                        # Full stack Compose (Orders, Redis, Gateway, Products, Users)
│   ├── docker-compose.override.yml               # Local overrides
│   ├── ApiGatway/                                # 🚪 Ocelot API Gateway
│   │   ├── ocelot.json                           # Gateway routes, QoS, rate limiting & caching
│   │   ├── Dockerfile                            # Container definition
│   │   └── Program.cs                            # Ocelot + Polly registration
│   ├── DataAccessLayer/                          # MongoDB data access
│   │   ├── Entities/                             # Order, OrderItem entities
│   │   ├── Repositories/                         # OrdersRepository (MongoDB)
│   │   └── RepositoryContracts/                  # IOrdersRepository interface
│   ├── BusinessLogicLayer/                       # Business logic, Caching & Resilience
│   │   ├── DTO/                                  # Order & external service DTOs
│   │   ├── HttpClients/                          # UsersMicroserviceClient, ProductsMicroserviceClient (+ Redis cache)
│   │   ├── Policies/                             # Polly policies (Retry, CircuitBreaker, Timeout, Fallback, Bulkhead)
│   │   ├── Mappers/                              # AutoMapper profiles
│   │   ├── ServiceContracts/                     # IOrdersService interface
│   │   ├── Services/                             # OrdersService implementation
│   │   └── Validators/                           # FluentValidation validators
│   └── OrderMicroservice.API/                    # ASP.NET Core Web API
│       ├── ApiControllers/                       # OrdersController
│       ├── Middlewares/                          # Exception handling middleware
│       ├── Dockerfile                            # Container definition
│       └── Program.cs                            # App entry point + Polly HttpClient handlers
│
└── front-end/                                    # 🌐 Unified Angular 17 Front-End (`e-commerce`)
    ├── package.json                              # Angular 17 + Angular Material dependencies
    └── src/
        ├── environment.ts                        # API base URLs (Users, Products, Orders)
        └── app/
            ├── components/                       # show-case, products, new-product, edit-product,
            │                                     # delete-product, search, cart, orders, admin-orders,
            │                                     # login, register
            ├── models/                           # TypeScript DTOs/interfaces
            └── services/                         # products.service.ts, users.service.ts, cart.service.ts
```

---

## 🛠️ Tech Stack

### Backend & Gateway
| Technology | Purpose |
|---|---|
| **ASP.NET Core 10** | Microservice Web APIs & Gateway |
| **Ocelot 25.0.3** | API Gateway (routing, rate limiting, file caching) |
| **Ocelot.Provider.Polly 24.1.0** | Gateway-level QoS & retry policies |
| **Polly 8.9.1** | Fault tolerance (Retry, Circuit Breaker, Timeout, Fallback, Bulkhead) |
| **StackExchangeRedis** | Distributed caching (`IDistributedCache`) |
| **Entity Framework Core** | ORM for Products (MySQL) |
| **Dapper** | Lightweight ORM for Users (PostgreSQL) |
| **MongoDB.Driver 3.13** | MongoDB driver for Orders |
| **AutoMapper** | Object-to-object mapping |
| **FluentValidation** | Input validation |
| **JWT Bearer Auth** | Authentication & token management |
| **HttpClient** | Service-to-service HTTP communication |
| **Swashbuckle / Swagger** | API documentation |

### Databases & Caching
| Store | Version | Service / Purpose |
|---|---|---|
| **MySQL** | 8.0 | Products Microservice |
| **PostgreSQL** | 13 | Users Microservice |
| **MongoDB** | latest | Orders Microservice |
| **Redis** | latest | Distributed cache for Products & Users lookups |

### Frontend
| Technology | Purpose |
|---|---|
| **Angular 17** | Unified eCommerce Single Page Application |
| **Angular Material 17** | UI components & styling |
| **RxJS 7.8** | Reactive HTTP & state streams |

### DevOps & Infrastructure *(Current & Planned)*
| Tool | Status | Purpose |
|---|---|---|
| **Docker** | ✅ Implemented | Containerization |
| **Docker Compose** | ✅ Implemented | Local multi-service orchestration |
| **Redis** | ✅ Implemented | Distributed caching |
| **Polly** | ✅ Implemented | Fault tolerance (retry, circuit breaker, timeout, fallback, bulkhead) |
| **Ocelot API Gateway** | ✅ Implemented | Unified gateway, rate limiting & QoS |
| **RabbitMQ** | 🔲 Planned | Async messaging between services |
| **Kubernetes** | 🔲 Planned | Container orchestration |
| **Azure Kubernetes Service (AKS)** | 🔲 Planned | Cloud-hosted Kubernetes |
| **Azure DevOps** | 🔲 Planned | CI/CD pipelines |

---

## 🐳 Running with Docker Compose

### Prerequisites
- [Docker Desktop](https://www.docker.com/products/docker-desktop) installed and running
- Docker Compose (included with Docker Desktop)

### Option 1 — Full Stack (Orders + API Gateway + Redis + Products + Users)

```bash
cd eCommerceSolution.OrdersService

# Start all services, databases, Redis, and Ocelot API Gateway
docker compose up -d

# View running containers
docker compose ps

# Stop
docker compose down
```

### Option 2 — Products + Users Services Only (root compose)

```bash
# Clone the repository
git clone <your-repo-url>
cd Microservices

# Pull and start Products + Users services
docker compose up -d

# View logs
docker compose logs -f

# Stop services
docker compose down
```

### Running the Angular Front-End Locally

```bash
cd front-end
npm install
npm start
# Opens on http://localhost:4200
```

### Services & Ports

#### Full Stack (`eCommerceSolution.OrdersService/docker-compose.yml`)
| Service | Container / Service Name | Port (Host → Container) |
|---|---|---|
| **Ocelot API Gateway** | `apigateway` | `4000:8080` |
| **Orders API** | `ordermicroservice.api` | `7000:8080` |
| **MongoDB** | `mongodb-container` | `27017:27017` |
| **Redis Cache** | `redis` | `6379:6379` |
| **Products API** | `products-microservice` | `6000:8080` |
| **MySQL** | `mysql-container` | `3307:3306` |
| **Users API** | `users-microservice` | `5000:9090` |
| **PostgreSQL** | `postgres-container` | `5433:5432` |

#### Root `compose.yaml` (Products + Users)
| Service | Container Name | Port (Host → Container) |
|---|---|---|
| Products API | `products-microservice` | `8080:8080` |
| Users API | `users-microservice` | `18090:9090` |
| MySQL | `mysql-container` | `3307:3306` |
| PostgreSQL | `postgres-container` | `5432:5432` |

---

## 🚪 API Gateway (Ocelot) — `http://localhost:4000`

The **Ocelot API Gateway** (`eCommerceSolution.OrdersService/ApiGatway`) acts as the unified entry point with built-in caching, QoS, and rate limiting configured in [`ocelot.json`](eCommerceSolution.OrdersService/ApiGatway/ocelot.json):

| Upstream Gateway Path | HTTP Methods | Downstream Service | Gateway Features |
|---|---|---|---|
| `/gateway/Orders/` | `GET`, `POST`, `OPTIONS` | `ordersmicroservice.api:8080/api/Orders` | File cache (`30s`, region `orders`) |
| `/gateway/Orders/search/orderid/{orderID}/` | `GET` | `ordersmicroservice.api:8080/api/Orders/search/orderid/{orderID}` | — |
| `/gateway/Orders/search/productid/{productID}/` | `GET` | `ordersmicroservice.api:8080/api/Orders/search/productid/{productID}` | — |
| `/gateway/Orders/search/orderDate/{orderDate}/` | `GET` | `ordersmicroservice.api:8080/api/Orders/search/orderDate/{orderDate}` | — |
| `/gateway/Orders/search/userid/{userID}/` | `GET` | `ordersmicroservice.api:8080/api/Orders/search/userid/{userID}` | — |
| `/gateway/Orders/{orderID}/` | `PUT`, `DELETE`, `OPTIONS` | `ordersmicroservice.api:8080/api/Orders/{orderID}` | — |
| `/gateway/Products/` | `GET`, `POST`, `PUT`, `OPTIONS` | `products-microservice:8080/api/Products` | **QoS** (break on 3 errors, 100s break, 5s timeout), **Retry** (3x), **Rate Limit** (3 req / `1m`, HTTP 429, `Client-Id` whitelist) |
| `/gateway/Products/{productID}/` | `DELETE`, `OPTIONS` | `products-microservice:8080/api/Products/{productID}` | — |
| `/gateway/Products/search/product-id/{productID}/` | `GET` | `products-microservice:8080/api/Products/search/product-id/{productID}` | — |
| `/gateway/Products/search/{searchString}/` | `GET` | `products-microservice:8080/api/Products/search/{searchString}` | — |
| `/gateway/Users/Auth/register/` | `POST`, `Options` | `users-microservice:9090/api/Auth/register` | — |
| `/gateway/Users/Auth/login/` | `POST`, `Options` | `users-microservice:9090/api/Auth/login` | — |
| `/gateway/Users/{userID}/` | `Get` | `users-microservice:9090/api/users/{userID}` | — |

---

## 📡 Direct Service API Endpoints

### Products Service — `http://localhost:8080` *(or `:6000` in Orders compose)*

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/products` | Get all products |
| `GET` | `/api/products/search/product-id/{ProductID}` | Get product by ID |
| `GET` | `/api/products/search/{SearchString}` | Search products by name or category |
| `POST` | `/api/products` | Create a new product |
| `PUT` | `/api/products` | Update a product |
| `DELETE` | `/api/products/{ProductID}` | Delete a product |

### Users Service — `http://localhost:18090` *(or `:5000` in Orders compose)*

| Method | Endpoint | Description |
|---|---|---|
| `POST` | `/api/auth/register` | Register a new user |
| `POST` | `/api/auth/login` | Login and get JWT tokens |
| `POST` | `/api/auth/refresh-token` | Refresh JWT access token |
| `GET` | `/api/users/{userID}` | Get user by ID |

### Orders Service — `http://localhost:7000`

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/orders` | Get all orders |
| `GET` | `/api/orders/search/orderid/{orderID}` | Get order by Order ID |
| `GET` | `/api/orders/search/userid/{userID}` | Get orders by User ID |
| `GET` | `/api/orders/search/productid/{productID}` | Get orders by Product ID |
| `GET` | `/search/orderDate/{orderDate}` | Get orders by date |
| `POST` | `/api/orders` | Create a new order |
| `PUT` | `/api/orders/{orderID}` | Update an order |
| `DELETE` | `/api/orders/{orderID}` | Delete an order |

> 📖 Swagger UI available at:
> - Products: `http://localhost:8080/swagger` (or `:6000/swagger`)
> - Users: `http://localhost:18090/swagger` (or `:5000/swagger`)
> - Orders: `http://localhost:7000/swagger`

---

## 🛡️ Fault Tolerance (Polly) & Distributed Caching (Redis)

### Service-to-Service HTTP Clients
The **Orders Service** communicates with **Users** and **Products** via typed `HttpClient` services wrapped in **Polly** resilience policies and backed by **Redis** (`IDistributedCache`):

| Client | Target Endpoint | Redis Cache Strategy | Polly Resilience Policies |
|---|---|---|---|
| `UsersMicroserviceClient` | `GET /api/users/{userID}` | Key: `user:{userID}`<br>TTL: 3 min absolute | **Combined Wrap** (`UsersMicroservicePolicies`):<br>• **Retry**: 5 attempts, exponential backoff ($2^n$ sec)<br>• **Circuit Breaker**: opens after 3 failures for 2 min<br>• **Timeout**: 1500 ms<br>Returns fallback `"Temporarily Unavailable"` DTO on open circuit / timeout |
| `ProductsMicroserviceClient` | `GET /api/products/search/product-id/{productID}` | Key: `product:{productID}`<br>Absolute: 300s, Sliding: 100s | **Chained Policies** (`ProductsMicroservicePolicies`):<br>• **Fallback**: HTTP 503 dummy `ProductDTO` (`"Temporarily Unavailable (fallback)"`)<br>• **Bulkhead Isolation**: max 2 concurrent requests, queue size 40 (`BulkheadRejectedException` returns dummy DTO) |

---

## 🔐 Authentication

The **Users Service** implements **JWT (JSON Web Token)** authentication with:

- **Access Token** — short-lived token for API authorization
- **Refresh Token** — long-lived token stored in the database to issue new access tokens
- **ASP.NET Core Identity** — for password hashing and user management

### Example Login Request

```json
POST /api/auth/login
{
  "email": "user@example.com",
  "password": "YourPassword123!"
}
```

### Example Response

```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIs...",
  "refreshToken": "dGhpcyBpcyBhIHJlZnJlc2g...",
  "expiresAt": "2026-11-06T10:00:00Z"
}
```

---

## ⚙️ Configuration

### Environment Variables

#### Products Service
| Variable | Default | Description |
|---|---|---|
| `MYSQL_HOST` | `mysql-container` | MySQL hostname |
| `MYSQL_PORT` | `3306` | MySQL port |
| `MYSQL_DATABASE` | `ecommerceproductsdatabase` | Database name |
| `MYSQL_PASSWORD` | `admin` | MySQL password |

#### Users Service
| Variable | Default | Description |
|---|---|---|
| `POSTGRES_HOST` | `postgres-container` | PostgreSQL hostname |
| `POSTGRES_PORT` | `5432` | PostgreSQL port |
| `POSTGRES_DATABASE` | `eCommerceUsers` | Database name |
| `POSTGRES_PASSWORD` | `admin` | PostgreSQL password |
| `Jwt__Key` | *(required)* | JWT signing secret key |

#### Orders Service
| Variable | Default | Description |
|---|---|---|
| `MONGODB_HOST` | `mongodb-container` | MongoDB hostname |
| `MONGODB_PORT` | `27017` | MongoDB port |
| `MONGODB_DATABASE` | `OrdersDatabase` | MongoDB database name |
| `REDIS_HOST` | `redis` | Redis hostname |
| `REDIS_PORT` | `6379` | Redis port |
| `UsersMicroserviceName` | `localhost` | Users service hostname |
| `UsersMicroservicePort` | `5050` | Users service port |
| `ProductsMicroserviceName` | `products-microservice` | Products service hostname |
| `ProductsMicroservicePort` | `8080` | Products service port |

---

## 🏗️ Building Docker Images

### Products Microservice

```bash
cd eCommerceSolution.ProductService
docker build -t ms2002/ecommerce-products-microservice:v1.0 .
```

### Users Microservice

```bash
cd eCommerceSolution.UsersService
docker build -t ms2002/ecommerce-users-microservice:v1.0 .
```

### Orders Microservice & API Gateway

```bash
cd eCommerceSolution.OrdersService
docker build -f OrderMicroservice.API/Dockerfile -t ms2002/ecommerce-orders-microservice:v1.0 .
docker build -f ApiGatway/Dockerfile -t apigateway .
```

---

## 📦 NuGet Packages Used

### Products Service
| Package | Purpose |
|---|---|
| `MySql.EntityFrameworkCore` | MySQL EF Core provider |
| `AutoMapper` | Object mapping |
| `FluentValidation` | Input validation |
| `Swashbuckle.AspNetCore` | Swagger UI |

### Users Service
| Package | Purpose |
|---|---|
| `Npgsql` | PostgreSQL driver |
| `Dapper` | Micro-ORM for PostgreSQL |
| `AutoMapper` | Object mapping |
| `FluentValidation` | Input validation |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | JWT authentication |
| `Microsoft.Extensions.Identity.Core` | Password hashing |
| `Swashbuckle.AspNetCore` | Swagger UI |

### Orders Service (`OrderMicroservice.API` & `BusinessLogicLayer`)
| Package | Version | Purpose |
|---|---|---|
| `MongoDB.Driver` | 3.13.0 | MongoDB driver |
| `Polly` | 8.9.1 | Resilience & transient-fault-handling |
| `Microsoft.Extensions.Http.Polly` | 11.0.0 | HttpClient Polly integration |
| `Microsoft.Extensions.Caching.StackExchangeRedis` | 11.0.0 | Distributed Redis cache |
| `AutoMapper` | 17.0.0 | Object mapping |
| `FluentValidation` | 12.2.0 | Input validation |
| `FluentValidation.DependencyInjectionExtensions` | 12.2.0 | DI integration |
| `Swashbuckle.AspNetCore` | 11.0.1 | Swagger UI |

### API Gateway (`ApiGatway`)
| Package | Version | Purpose |
|---|---|---|
| `Ocelot` | 25.0.3 | API Gateway routing, caching & rate limiting |
| `Ocelot.Provider.Polly` | 24.1.0 | QoS & retry policies in Ocelot |

---

## 🗺️ Roadmap

### Phase 1 — Foundation ✅
- [x] Products Microservice (ASP.NET Core + MySQL + EF Core)
- [x] Users Microservice (ASP.NET Core + PostgreSQL + Dapper)
- [x] JWT Authentication with Refresh Tokens
- [x] Docker containers for all services
- [x] Docker Compose local orchestration
- [x] Unified Angular 17 + Angular Material front-end client
- [x] FluentValidation & AutoMapper integration
- [x] Orders Microservice (ASP.NET Core + MongoDB)
- [x] Service-to-service HTTP communication (Orders → Users, Orders → Products)

### Phase 2 — Messaging & Caching 🔄
- [x] Redis distributed caching for Products & Users lookups
- [ ] RabbitMQ integration for async event-driven communication

### Phase 3 — Resilience 🔄
- [x] Polly retry policies (exponential backoff)
- [x] Circuit breaker pattern
- [x] Timeout & Bulkhead isolation policies
- [x] Fallback strategies
- [ ] Health checks for all services

### Phase 4 — API Gateway 🔄
- [x] Ocelot API Gateway (`ApiGatway`)
- [x] Rate limiting (`RateLimitOptions`)
- [x] Gateway QoS & response caching (`FileCacheOptions`)
- [ ] Request aggregation
- [ ] Centralized authentication

### Phase 5 — Kubernetes & Cloud 🔲
- [ ] Kubernetes manifests (Deployments, Services, ConfigMaps)
- [ ] Azure Kubernetes Service (AKS) deployment
- [ ] Helm charts for environment management
- [ ] Kubernetes Ingress controller

### Phase 6 — CI/CD 🔲
- [ ] Azure DevOps pipeline setup
- [ ] Automated build and test pipelines
- [ ] Docker image publishing to Azure Container Registry (ACR)
- [ ] Automated AKS deployment pipeline

---

## 🤝 Contributing

Contributions, issues and feature requests are welcome! Feel free to check the [issues page](#).

---

## 📝 License

This project is for educational and demonstration purposes.

---

## 👨‍💻 Author

Built with ❤️ using **ASP.NET Core 10**, **Docker**, **Ocelot**, **Polly**, **Redis**, and modern cloud-native patterns.
