# Multi-stage Dockerfile for Project Management API
# Stage 1: Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution file first for better layer caching
COPY ["ProjectManagementAPI.sln", "."]

# Copy all project files
COPY ["src/API/ProjectManagementAPI.API/ProjectManagementAPI.API.csproj", "src/API/ProjectManagementAPI.API/"]
COPY ["src/Application/ProjectManagementAPI.Application/ProjectManagementAPI.Application.csproj", "src/Application/ProjectManagementAPI.Application/"]
COPY ["src/Domain/ProjectManagementAPI.Domain/ProjectManagementAPI.Domain.csproj", "src/Domain/ProjectManagementAPI.Domain/"]
COPY ["src/Infrastructure/ProjectManagementAPI.Infrastructure/ProjectManagementAPI.Infrastructure.csproj", "src/Infrastructure/ProjectManagementAPI.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "src/API/ProjectManagementAPI.API/ProjectManagementAPI.API.csproj"

# Copy source code
COPY ["src/", "src/"]
COPY ["tests/", "tests/"]

# Build the application
WORKDIR "/src/src/API/ProjectManagementAPI.API"
RUN dotnet build "ProjectManagementAPI.API.csproj" -c Release -o /app/build

# Stage 2: Publish stage
FROM build AS publish
RUN dotnet publish "ProjectManagementAPI.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Install curl for health checks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Create non-root user for security
RUN groupadd -r appgroup && useradd -r -g appgroup appuser

# Copy published application
COPY --from=publish /app/publish .

# Change ownership to non-root user
RUN chown -R appuser:appgroup /app
USER appuser

# Expose port
EXPOSE 8080
EXPOSE 8081

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=30s --retries=3 \
  CMD curl -f http://localhost:8080/health || exit 1

# Start the application
ENTRYPOINT ["dotnet", "ProjectManagementAPI.API.dll"]