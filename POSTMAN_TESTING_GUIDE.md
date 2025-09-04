# Postman Testing Guide - Project Management API

This guide provides step-by-step instructions for testing the Project Management API endpoints using the provided Postman collection.

## 📁 Files Included

- `ProjectManagementAPI.postman_collection.json` - Complete API endpoint collection
- `ProjectManagementAPI.postman_environment.json` - Environment configuration

## 🚀 Quick Start

### 1. Import Collection and Environment

1. Open Postman
2. Click "Import" button
3. Drag and drop both JSON files or select "Upload Files"
4. Import the collection and environment

### 2. Configure Environment

1. Select the "Project Management API Environment" from the environment dropdown
2. Verify the `baseUrl` is set to `https://localhost:57884`
3. The `token` variable will be automatically populated after successful login

### 3. Testing Flow

#### Step 1: Authentication
1. Run **Register User** endpoint to create a new account
2. Run **Login User** endpoint to obtain JWT token
   - The token will be automatically saved to the `token` environment variable

#### Step 2: Create Project
1. Use **Create Project** endpoint with valid JWT token
2. Copy the project ID from response to `projectId` environment variable

#### Step 3: Create Tasks
1. Use **Create Task** endpoint with the `projectId`
2. Copy task ID to `taskId` environment variable for further operations

#### Step 4: User Management
1. Register additional users to get their IDs
2. Use **Add Project Member** to add users to projects
3. Use **Assign Task** to assign tasks to users

## 🔧 Environment Variables

| Variable | Description | Example |
|----------|-------------|---------|
| `baseUrl` | API base URL | `https://localhost:57884` |
| `token` | JWT authentication token | Auto-populated after login |
| `projectId` | Current project ID | Copy from create project response |
| `taskId` | Current task ID | Copy from create task response |
| `userId` | Current user ID | Copy from register/login response |
| `memberUserId` | Project member ID | Copy from register response |
| `assigneeUserId` | Task assignee ID | Copy from register response |

## 📋 Endpoint Categories

### 🔐 Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - User login

### 📊 Projects
- `GET /api/projects` - Get all projects (paginated)
- `GET /api/projects/{id}` - Get project by ID
- `GET /api/projects/user/{userId}` - Get user's projects
- `POST /api/projects` - Create new project
- `PUT /api/projects/{id}` - Update project
- `DELETE /api/projects/{id}` - Delete project
- `GET /api/projects/{id}/members` - Get project members
- `POST /api/projects/{id}/members` - Add project member
- `DELETE /api/projects/{id}/members/{userId}` - Remove project member

### ✅ Tasks
- `GET /api/tasks` - Get all tasks (paginated)
- `GET /api/tasks/{id}` - Get task by ID
- `GET /api/tasks/project/{projectId}` - Get project tasks
- `GET /api/tasks/user/{userId}` - Get user's tasks
- `GET /api/tasks/overdue` - Get overdue tasks
- `POST /api/tasks` - Create new task
- `PUT /api/tasks/{id}` - Update task
- `DELETE /api/tasks/{id}` - Delete task
- `POST /api/tasks/{id}/assign` - Assign task to user
- `PATCH /api/tasks/{id}/status` - Update task status

## 📝 Example Test Scenarios

### Scenario 1: Complete Project Lifecycle
1. Register new user
2. Login to get token
3. Create a new project
4. Add team members to project
5. Create tasks for the project
6. Assign tasks to team members
7. Update task statuses
8. Check overdue tasks

### Scenario 2: User Management
1. Register multiple users
2. Create project as one user
3. Add other users as project members
4. Test permissions and access control

### Scenario 3: Task Workflow
1. Create project and tasks
2. Assign tasks to different users
3. Update task status through workflow
4. Check task filtering and search

## ⚠️ Important Notes

- **HTTPS**: The API uses HTTPS on port 57884
- **Authorization**: All endpoints except auth require JWT token
- **Data Types**: All IDs are GUIDs (e.g., `3fa85f64-5717-4562-b3fc-2c963f66afa6`)
- **Date Format**: Use ISO 8601 format for dates (e.g., `2024-02-15`)
- **Pagination**: Default page size is 10, maximum is 100

## 🔍 Troubleshooting

### Common Issues

**401 Unauthorized**
- Ensure JWT token is valid and not expired
- Check `Authorization` header format: `Bearer {token}`

**400 Bad Request**
- Verify all required fields are provided
- Check data types and formats
- Ensure passwords match confirmation

**500 Internal Server Error**
- Verify database is running and accessible
- Check SQL Server connection string in appsettings.json

### Debug Steps
1. Test authentication endpoints first
2. Verify token is properly saved in environment
3. Check Swagger UI at `https://localhost:57884/swagger`
4. Review API logs in the terminal

## 📱 Testing Tips

- Use Postman's environment variables to store dynamic values
- Test edge cases like empty strings, invalid GUIDs, and future dates
- Verify pagination works correctly with large datasets
- Test concurrent operations with multiple users
- Check error handling with invalid inputs

## 🔄 Automation

The collection includes test scripts that automatically:
- Save JWT token after login
- Update environment variables
- Validate response structures

For full automation, consider using Postman's Collection Runner or Newman for CI/CD integration.