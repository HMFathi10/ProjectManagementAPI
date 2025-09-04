# Project Management API

A comprehensive project management system built with Clean Architecture principles using .NET 8.0, featuring JWT authentication, real-time updates with SignalR, and CQRS patterns.

## Architecture Overview

This project follows Clean Architecture principles with the following layers:

- **Domain Layer**: Core business entities and interfaces
- **Application Layer**: Business logic, CQRS commands/queries, and validation
- **Infrastructure Layer**: Data access and external services
- **API Layer**: RESTful endpoints and SignalR hubs
- **Tests**: Unit and integration tests

## Features

- **User Management**: JWT-based authentication and authorization
- **Project Management**: Create, update, delete, and manage projects
- **Task Management**: Full CRUD operations for tasks with status tracking
- **Team Collaboration**: Add/remove project members
- **Real-time Updates**: SignalR integration for live notifications
- **Data Validation**: FluentValidation for input validation
- **Background Services**: Automated overdue task notifications
- **Pagination & Filtering**: Advanced query capabilities

## Technology Stack

- **.NET 8.0** - Latest LTS version
- **ASP.NET Core** - Web API framework
- **Entity Framework Core** - ORM with SQL Server
- **ASP.NET Core Identity** - User management and authentication
- **MediatR** - CQRS pattern implementation
- **AutoMapper** - Object-to-object mapping
- **FluentValidation** - Input validation
- **SignalR** - Real-time web functionality
- **JWT** - Token-based authentication
- **Swagger/OpenAPI** - API documentation

## Project Structure

```
ProjectManagementAPI/
├── src/
│   ├── API/
│   │   └── ProjectManagementAPI.API/
│   │       ├── Controllers/          # REST API endpoints
│   │       ├── Hubs/                 # SignalR hubs
│   │       ├── Services/             # Background services
│   │       └── Program.cs            # Application entry point
│   ├── Application/
│   │   └── ProjectManagementAPI.Application/
│   │       ├── Commands/             # CQRS commands
│   │       ├── Queries/              # CQRS queries
│   │       ├── Handlers/             # Command/query handlers
│   │       ├── Validators/           # FluentValidation rules
│   │       └── DTOs/                 # Data transfer objects
│   ├── Domain/
│   │   └── ProjectManagementAPI.Domain/
│   │       ├── Entities/             # Domain entities
│   │       ├── Interfaces/           # Repository interfaces
│   │       └── Enums/                # Enumeration types
│   └── Infrastructure/
│       └── ProjectManagementAPI.Infrastructure/
│           ├── Data/                 # DbContext and configurations
│           └── Repositories/         # Repository implementations
├── tests/
│   └── ProjectManagementAPI.Tests/
│       ├── Unit/                     # Unit tests
│       └── Integration/              # Integration tests
└── ProjectManagementAPI.sln          # Solution file
```

## Getting Started

### Prerequisites

- .NET 8.0 SDK
- SQL Server (or SQL Server Express)
- Visual Studio 2022 or VS Code

### Setup Instructions

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd ProjectManagementAPI
   ```

2. **Configure the database**
   - Update connection string in `appsettings.json`
   - Default connection string points to local SQL Server

3. **Apply database migrations**
   ```bash
   cd src/API/ProjectManagementAPI.API
   dotnet ef database update
   ```

4. **Configure JWT settings**
   - Update JWT settings in `appsettings.json`
   - Generate a secure secret key for JWT signing

5. **Run the application**
   ```bash
   dotnet run --project src/API/ProjectManagementAPI.API
   ```

6. **Access Swagger UI**
   - Navigate to `https://localhost:5001/swagger` (or the configured port)

### Configuration

#### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ProjectManagementDB;Trusted_Connection=true;TrustServerCertificate=true"
  },
  "JwtSettings": {
    "SecretKey": "your-very-secure-secret-key-at-least-32-characters-long",
    "Issuer": "ProjectManagementAPI",
    "Audience": "ProjectManagementAPI",
    "ExpirationHours": 24
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

### API Endpoints

#### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - User login

#### Projects
- `GET /api/projects` - Get paginated projects
- `GET /api/projects/{id}` - Get project by ID
- `POST /api/projects` - Create new project
- `PUT /api/projects/{id}` - Update project
- `DELETE /api/projects/{id}` - Delete project
- `POST /api/projects/{id}/members` - Add project member
- `DELETE /api/projects/{id}/members/{userId}` - Remove project member

#### Tasks
- `GET /api/tasks` - Get paginated tasks with filtering
- `GET /api/tasks/{id}` - Get task by ID
- `POST /api/tasks` - Create new task
- `PUT /api/tasks/{id}` - Update task
- `DELETE /api/tasks/{id}` - Delete task
- `PUT /api/tasks/{id}/assign` - Assign task to user
- `PUT /api/tasks/{id}/status` - Update task status
- `GET /api/tasks/overdue` - Get overdue tasks

### Real-time Features

The API includes SignalR hubs for real-time updates:

- **ProjectHub**: Handles project-related real-time notifications
- **Notifications**: Task assignments, updates, overdue alerts
- **Group Management**: Users can join/leave project groups for targeted updates

### Testing

Run the test suite:

```bash
# Run all tests
dotnet test

# Run unit tests only
dotnet test --filter Category=Unit

# Run integration tests only
dotnet test --filter Category=Integration
```

### Development Guidelines

1. **Code Style**: Follow C# coding conventions
2. **Testing**: Write unit tests for business logic
3. **Validation**: Use FluentValidation for all input validation
4. **Error Handling**: Implement proper error handling and logging
5. **Documentation**: Document public APIs with XML comments
6. **Security**: Never commit sensitive configuration values

### Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests for new functionality
5. Ensure all tests pass
6. Submit a pull request

### License

This project is licensed under the MIT License - see the LICENSE file for details.

### Support

For support, please open an issue on GitHub or contact the development team.