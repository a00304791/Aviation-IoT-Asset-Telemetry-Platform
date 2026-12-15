# Aviation IoT Asset & Telemetry Platform

An Industrial Internet of Things (IoT) platform for managing aviation equipment, recording telemetry measurements, configuring alert rules, and tracking maintenance activities.

Built with C#, ASP.NET Core, Entity Framework Core, SQL Server, and Docker.

## Features

- Dashboard with device and platform statistics.
- Device asset registration and management.
- Telemetry recording for temperature, vibration, and oil pressure.
- Alert rule creation, enabling, disabling, and deletion.
- Maintenance records and maintenance history.
- REST API with Swagger documentation.
- Automated unit and integration testing.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# / .NET 10 | Application development |
| ASP.NET Core MVC | Web interface |
| ASP.NET Core Web API | REST API |
| Razor Views | User interface |
| Entity Framework Core | Database access |
| SQL Server 2022 | Relational database |
| SQLite | Integration testing |
| MSTest | Automated testing |
| Swagger | API documentation |
| Docker | Containerization |
| Docker Compose | Multi-container orchestration |

## Architecture

The solution follows a layered architecture.

- **Domain:** Entities, value objects, and business rules.
- **Application:** Interfaces and application contracts.
- **Infrastructure:** Database context, repositories, and persistence.
- **API:** REST API, MVC controllers, and Razor views.
- **UnitTests:** Domain and unit tests.
- **IntegrationTests:** API integration tests.

## Prerequisites

- Git
- Docker Desktop
- Docker Compose
- .NET 10 SDK for local development and testing

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/a00304791/Aviation-IoT-Asset-Telemetry-Platform.git
cd Aviation-IoT-Asset-Telemetry-Platform
```

### 2. Configure the environment

```bash
cp .env.example .env
```

Edit `.env` and replace the example password with a strong SQL Server password.

Keep `.env` private. Never commit database passwords to GitHub.

### 3. Start the platform

```bash
docker compose up --build -d
```

The application automatically applies pending database migrations.

### 4. Access the application

| Service | URL |
|---|---|
| Dashboard | http://localhost:8080 |
| Device Assets | http://localhost:8080/Devices |
| Telemetry | http://localhost:8080/Telemetry |
| Alert Rules | http://localhost:8080/AlertRulesPage |
| Maintenance | http://localhost:8080/Maintenance |
| Swagger | http://localhost:8080/swagger |

### 5. Check container status

```bash
docker compose ps
```

View application logs:

```bash
docker compose logs -f api
```

### 6. Stop the platform

```bash
docker compose down
```

To also remove the database volume:

```bash
docker compose down -v
```

**Warning:** Removing the volume permanently deletes the database data stored in it.

## API Endpoints

| Resource | Endpoint |
|---|---|
| Device Assets | `/api/DeviceAssets` |
| Telemetry Metrics | `/api/TelemetryMetrics` |
| Alert Rules | `/api/AlertRules` |
| Maintenance Logs | `/api/MaintenanceLogs` |

Use Swagger to explore and test API operations.

## Testing

Run the complete test suite:

```bash
dotnet test IoTPlatform.slnx
```

Build the solution:

```bash
dotnet build IoTPlatform.slnx
```

The current test suite has 73 passing tests.

Integration tests use an in-memory SQLite database.

## Database

The platform uses Microsoft SQL Server 2022. Entity Framework Core manages database access and migrations.

Docker Compose uses a persistent named volume to preserve database data between normal container restarts.

## Security and Configuration

- Database credentials are stored in a local `.env` file.
- The `.env` file is excluded from version control.
- `.env.example` provides a configuration template.
- Database credentials are supplied to the API through environment variables.

## Repository

https://github.com/a00304791/Aviation-IoT-Asset-Telemetry-Platform

Industrial IoT Asset & Telemetry Platform — Group Project.
