# AldoraTravel API

A comprehensive RESTful API for a travel management system built with ASP.NET Core 8.0. This API provides endpoints for managing travel packages, destinations, user authentication, and image galleries with multilingual support (English, Russian, Turkish).

## 🚀 Features

- **User Authentication & Authorization**
  - JWT-based authentication
  - User registration and login
  - Secure password hashing using ASP.NET Identity

- **Travel Package Management**
  - CRUD operations for travel packages
  - Multilingual support (English, Russian, Turkish)
  - Image upload and management
  - Pagination support
  - Popular travel packages endpoint

- **Destination Management**
  - CRUD operations for destinations
  - Multilingual destination information
  - Country and city information
  - Popular destinations endpoint

- **Gallery Management**
  - Image upload and storage
  - Image retrieval with pagination
  - Popular images endpoint

- **Additional Features**
  - Global exception handling middleware
  - CORS support
  - Swagger/OpenAPI documentation
  - Clean Architecture pattern
  - Entity Framework Core with PostgreSQL
  - Docker support

## 🛠️ Technology Stack

- **Framework**: ASP.NET Core 8.0
- **Database**: PostgreSQL
- **ORM**: Entity Framework Core 9.0
- **Authentication**: JWT Bearer Tokens
- **Documentation**: Swagger/OpenAPI
- **Architecture**: Clean Architecture (4-layer architecture)
- **Containerization**: Docker

## 📁 Project Structure

The project follows Clean Architecture principles with the following layers:

```
backend/
├── src/
│   ├── AldoraTravel.API/              # Presentation Layer
│   │   ├── Controllers/               # API Controllers
│   │   ├── Dtos/                      # Data Transfer Objects
│   │   ├── Models/                    # Response Models
│   │   ├── Middlewares/               # Custom Middlewares
│   │   └── Program.cs                 # Application Entry Point
│   │
│   ├── AldoraTravel.Application/      # Application Layer
│   │   ├── Services/                  # Business Logic Services
│   │   └── Extensions/                # Service Extensions
│   │
│   ├── AldoraTravel.Domain/           # Domain Layer
│   │   ├── Entities/                  # Domain Entities
│   │   ├── Interfaces/                # Repository & Service Interfaces
│   │   ├── Exceptions/                # Custom Exceptions
│   │   └── Common/                    # Base Classes
│   │
│   └── AldoraTravel.Infrastructure/   # Infrastructure Layer
│       ├── Data/                      # DbContext
│       ├── Repositories/              # Repository Implementations
│       └── Extensions/                # Infrastructure Extensions
│
├── Dockerfile                         # Docker Configuration
└── README.md                          # This File
```

## 📋 Prerequisites

Before you begin, ensure you have the following installed:

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [PostgreSQL](https://www.postgresql.org/download/) (or Docker for containerized setup)
- [Docker](https://www.docker.com/get-started) (optional, for containerized deployment)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/) (recommended)

## 🔧 Installation & Setup

### 1. Clone the Repository

```bash
git clone https://github.com/yourusername/aldoratravel-backend.git
cd aldoratravel-backend
```

### 2. Configure Database Connection

Update the connection string in `src/AldoraTravel.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=aldoratravel;Username=your_username;Password=your_password"
  }
}
```

### 3. Configure JWT Settings

Add JWT configuration to `appsettings.json`:

```json
{
  "Jwt": {
    "Issuer": "AldoraTravel",
    "Audience": "AldoraTravelUsers",
    "Key": "YourSuperSecretKeyThatIsAtLeast32CharactersLong",
    "TokenValidityDays": "7"
  }
}
```

### 4. Run Database Migrations

```bash
cd src/AldoraTravel.API
dotnet ef database update --project ../AldoraTravel.Infrastructure
```

### 5. Run the Application

```bash
cd src/AldoraTravel.API
dotnet run
```

The API will be available at `https://localhost:5001` or `http://localhost:5000`

### 6. Access Swagger Documentation

Navigate to `https://localhost:5001/swagger` to view the interactive API documentation.

## 🐳 Docker Setup

### Build and Run with Docker

```bash
# Build the Docker image
docker build -t aldoratravel-api .

# Run the container
docker run -p 8080:8080 aldoratravel-api
```

### Docker Compose (Recommended)

Create a `docker-compose.yml` file:

```yaml
version: '3.8'

services:
  database:
    image: postgres:15
    environment:
      POSTGRES_DB: aldoratravel
      POSTGRES_USER: aldoratravel
      POSTGRES_PASSWORD: aldoratravel
    ports:
      - "5432:5432"
    volumes:
      - postgres_data:/var/lib/postgresql/data

  api:
    build: .
    ports:
      - "8080:8080"
    depends_on:
      - database
    environment:
      - ConnectionStrings__DefaultConnection=Host=database;Port=5432;Database=aldoratravel;Username=aldoratravel;Password=aldoratravel

volumes:
  postgres_data:
```

Run with:

```bash
docker-compose up -d
```

## 📡 API Endpoints

### Authentication

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/auth/signup` | Register a new user | No |
| POST | `/api/auth/signin` | Authenticate user and get JWT token | No |
| GET | `/api/auth/check` | Get current authenticated user | Yes |

### Travel Packages

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/travel` | Get paginated list of travel packages | No |
| GET | `/api/travel/{id}` | Get travel package by ID | No |
| POST | `/api/travel` | Create a new travel package | Yes |
| PUT | `/api/travel/{id}` | Update a travel package | Yes |
| DELETE | `/api/travel/{id}` | Delete a travel package | Yes |
| GET | `/api/travel/popular` | Get popular travel packages | No |

### Destinations

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/destination` | Get paginated list of destinations | No |
| GET | `/api/destination/{id}` | Get destination by ID | Yes |
| POST | `/api/destination` | Create a new destination | Yes |
| PUT | `/api/destination/{id}` | Update a destination | Yes |
| DELETE | `/api/destination/{id}` | Delete a destination | Yes |
| GET | `/api/destination/popular` | Get popular destinations | No |

### Gallery

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/gallery` | Get paginated list of images | No |
| GET | `/api/gallery/{id}` | Get image by ID | No |
| POST | `/api/gallery` | Upload a new image | Yes |
| DELETE | `/api/gallery/{id}` | Delete an image | Yes |
| GET | `/api/gallery/popular` | Get popular images | No |

## 🔐 Authentication

The API uses JWT (JSON Web Tokens) for authentication. To access protected endpoints:

1. Register a new user via `/api/auth/signup`
2. Sign in via `/api/auth/signin` to receive an access token
3. Include the token in the `Authorization` header:

```
Authorization: Bearer <your_access_token>
```

## 📝 Request/Response Examples

### Sign Up

**Request:**
```json
POST /api/auth/signup
{
  "email": "user@example.com",
  "rawPassword": "SecurePassword123!",
  "firstName": "John",
  "lastName": "Doe"
}
```

**Response:**
```json
{
  "user": {
    "email": "user@example.com",
    "firstName": "John",
    "lastName": "Doe"
  }
}
```

### Create Travel Package

**Request:**
```
POST /api/travel
Content-Type: multipart/form-data

Title_en: "Paris Adventure"
Title_ru: "Парижское приключение"
Title_tr: "Paris Macerası"
Description_en: "Explore the beautiful city of Paris"
Price_en: 1500.00
Image: [file]
```

## 🏗️ Architecture

This project follows **Clean Architecture** principles:

- **API Layer**: Handles HTTP requests, validation, and responses
- **Application Layer**: Contains business logic and service implementations
- **Domain Layer**: Contains entities, interfaces, and domain-specific exceptions
- **Infrastructure Layer**: Handles data access, external services, and database operations

### Key Design Patterns

- **Repository Pattern**: Abstracts data access logic
- **Dependency Injection**: Loose coupling between layers
- **Service Pattern**: Business logic encapsulation
- **DTO Pattern**: Data transfer between layers

## 🧪 Testing

To run tests (if test projects are added):

```bash
dotnet test
```

## 📦 Dependencies

### Main Packages

- `Microsoft.AspNetCore.Authentication.JwtBearer` (8.0.20)
- `Microsoft.EntityFrameworkCore` (9.0.9)
- `Npgsql.EntityFrameworkCore.PostgreSQL` (9.0.4)
- `Swashbuckle.AspNetCore` (6.6.2)

## 🐛 Error Handling

The API includes a global exception handling middleware that catches and formats exceptions:

- **400 Bad Request**: Invalid input data
- **401 Unauthorized**: Invalid credentials or missing authentication
- **403 Forbidden**: Insufficient permissions
- **404 Not Found**: Resource not found
- **409 Conflict**: Resource conflict (e.g., user already exists)
- **500 Internal Server Error**: Server-side errors

## 🔒 Security Features

- Password hashing using ASP.NET Identity Password Hasher
- JWT token-based authentication
- CORS configuration
- Input validation
- Secure file upload handling

## 📄 License

This project is licensed under the MIT License.

## 👤 Author

**Ilkin Imanov**

- GitHub: [@ilkinimanov](https://github.com/ilkinimanov)
- LinkedIn: [ilkinimanov](https://linkedin.com/in/ilkinimanov)

## 🙏 Acknowledgments

- Built with ASP.NET Core
- Uses PostgreSQL for data persistence
- Follows Clean Architecture principles

---

**Note**: Remember to update the JWT secret key and database credentials before deploying to production!
