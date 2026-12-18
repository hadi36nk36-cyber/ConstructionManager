ConstructionManager

ConstructionManager is a full-stack construction management system built with .NET 10, ASP.NET Core Web API, and Avalonia UI. It is designed to manage construction projects, customers, employees, invoices, and financial operations through a structured and maintainable architecture.

Features

- Customer management
- Construction project management
- Employee management
- Invoice and financial management
- CRUD operations for 12 entities
- JWT-based authentication
- Access Token and Refresh Token
- Password hashing using BCrypt
- Role-Based Authorization (Admin/User)
- Global and endpoint-specific Rate Limiting
- IP-based request limiting
- Centralized exception handling
- Custom exceptions and defensive programming
- Automatic database migration
- Automatic data seeding
- Automated unit tests (52 tests)
- Docker and Docker Compose support
- Avalonia UI frontend

Tech Stack

Backend

- Language: C#
- Framework: .NET 10 / ASP.NET Core Web API
- ORM: Entity Framework Core
- Database: PostgreSQL 17
- Authentication: JWT Bearer
- Password Hashing: BCrypt
- Authorization: Role-Based Authorization
- Rate Limiting: ASP.NET Core Rate Limiting
- Logging: Serilog
- API Documentation: Scalar / OpenAPI

Frontend

- Framework: Avalonia UI

Testing & Deployment

- Testing: xUnit / Moq
- Unit Tests: 52
- Containerization: Docker
- Orchestration: Docker Compose

Architecture

The project follows a practical Clean Architecture approach, separating business logic, infrastructure concerns, and presentation responsibilities.

ConstructionManager
│
├── Domain
│   ├── Entities
│   ├── Enums
│   ├── ValueObjects
│   └── Exceptions
│
├── Application
│   ├── Services
│   ├── DTOs
│   ├── Interfaces
│   └── Mappings
│
├── Infrastructure
│   ├── Database
│   ├── Repositories
│   ├── JWT Services
│   └── External Tools
│
└── Presentation
    ├── Controllers
    ├── Middlewares
    └── Validators

Architectural Responsibilities

- Domain: Contains core entities, enums, value objects, and custom exceptions.
- Application: Handles business logic, services, DTOs, interfaces, and object mappings.
- Infrastructure: Implements database access, repositories, JWT services, and supporting external tools.
- Presentation: Exposes REST API endpoints through controllers and handles middleware and request validation.

The architecture promotes separation of concerns, maintainability, and testability.

Frontend – Avalonia UI

The project includes a desktop frontend built with Avalonia UI.

The frontend provides a graphical interface for interacting with the construction management system, while the backend exposes business functionality through REST API endpoints.

Authentication & Security

The application implements JWT-based authentication with a custom authentication flow.

Implemented security features:

- User authentication
- JWT Access Token generation
- Refresh Token mechanism
- Password hashing using BCrypt
- Role-Based Authorization
- Admin and User roles
- Protected API endpoints

Rate Limiting

The application uses ASP.NET Core Rate Limiting to control incoming API requests.

Implemented features:

- Global Rate Limiting
- Endpoint-specific Rate Limiting
- IP-based request limiting

These mechanisms help control excessive requests and protect API availability.

Exception Handling

The application uses custom exceptions and centralized exception handling through a global Exception Middleware.

Implemented features:

- Custom application exceptions
- Centralized exception processing
- Consistent HTTP error responses
- Defensive programming practices

Database Management

The application uses PostgreSQL 17 with Entity Framework Core.

Implemented database features:

- Automatic database migration on application startup
- Automatic data seeding
- Entity Framework Core-based data access

Docker & Containerization

The project supports containerized execution using Docker and Docker Compose.

The backend API and PostgreSQL database can be started together without requiring separate local installations of .NET or PostgreSQL.

Getting Started with Docker

Prerequisites

- Docker
- Docker Compose

Installation

Clone the repository:

git clone https://github.com/YOUR_USERNAME/ConstructionManager.git

Navigate to the project root:

cd ConstructionManager

Build and start the containers:

docker-compose up -d --build

The API documentation will be available at:

http://localhost:7000/scalar/v1

Default Admin Account

The application seeds a default administrator account during startup:

Field| Value
Username| admin
Password| 123

Security note: The default credentials are intended for development purposes only. Change them before using the application in any real environment.

Testing

The solution includes a dedicated test project using xUnit and Moq.

- 52 automated unit tests
- Tests covering selected business logic and application components

Run the tests using:

dotnet test

Project Status

<details>
<summary>Development progress</summary>Core Development

- [x] Core domain entities
- [x] Application services and business logic
- [x] Repository implementations
- [x] REST API controllers
- [x] Database integration
- [x] CRUD operations for 12 entities

Frontend

- [x] Avalonia UI frontend

Authentication & Security

- [x] JWT authentication
- [x] Access Token and Refresh Token
- [x] BCrypt password hashing
- [x] Role-Based Authorization
- [x] Global Rate Limiting
- [x] Endpoint-specific Rate Limiting
- [x] IP-based request limiting
- [x] Centralized exception handling

Quality & Automation

- [x] Automated unit testing
- [x] 52 unit tests

Infrastructure

- [x] PostgreSQL integration
- [x] Automatic database migration
- [x] Automatic data seeding
- [x] Docker configuration
- [x] Docker Compose

</details>Purpose

This project was developed to practice and demonstrate full-stack software engineering concepts, including Clean Architecture, REST API development, desktop application development, database design, authentication, authorization, defensive programming, automated testing, and containerization.

---

Acknowledgment

This README was edited with the assistance of AI.
