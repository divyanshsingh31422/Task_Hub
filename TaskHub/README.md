# TaskHub

A full-stack task management application with analytics, authentication, and security features built with ASP.NET Core Web API and React.

## Features

### Authentication & Security
- JWT-based authentication with refresh tokens
- Role-based authorization (Admin/User)
- Rate limiting for login attempts (5 per minute per IP)
- Password hashing with BCrypt
- Protected API endpoints

### Task Management
- Create, read, update, and delete tasks
- Task status tracking (Pending, InProgress, Completed, Cancelled)
- Priority levels (Low, Medium, High, Critical)
- Time tracking for tasks
- Start/complete task functionality

### Analytics Dashboard
- Tasks completed today
- Weekly productivity charts
- Most productive day analysis
- Task completion trends
- Priority distribution visualization
- Interactive charts using Recharts

### Logging & Monitoring
- Comprehensive logging with Serilog
- File and console logging
- Request/response logging
- Error tracking and exception handling

## Tech Stack

### Backend
- **.NET 8** with ASP.NET Core Web API
- **SQLite** database with Entity Framework Core
- **JWT** authentication
- **Serilog** for logging
- **Clean Architecture** (Controllers, Services, Repositories)

### Frontend
- **React 18** with TypeScript
- **Vite** as build tool
- **React Router** for navigation
- **Tailwind CSS** for styling
- **Recharts** for data visualization
- **Lucide React** for icons
- **Axios** for API calls

## Project Structure

```
SecureTaskDashboard/
backend/
  Controllers/          # API Controllers
  Data/                 # Database context
  DTOs/                 # Data Transfer Objects
  Middleware/           # Custom middleware
  Models/               # Entity models
  Repositories/         # Data access layer
  Services/             # Business logic layer
  Program.cs           # Application entry point
  appsettings.json     # Configuration

frontend/
  src/
    components/        # Reusable components
    hooks/             # Custom React hooks
    pages/             # Page components
    services/          # API service layer
    types/             # TypeScript type definitions
    utils/             # Utility functions
```

## Setup Instructions

### Prerequisites
- .NET 8 SDK
- Node.js (v18 or later)
- npm or yarn

### Backend Setup

1. **Navigate to backend directory**
   ```bash
   cd backend
   ```

2. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

3. **Run the application**
   ```bash
   dotnet run
   ```

   The API will be available at `http://localhost:5000`

4. **Access Swagger UI**
   Open `http://localhost:5000/swagger` in your browser

### Frontend Setup

1. **Navigate to frontend directory**
   ```bash
   cd frontend
   ```

2. **Install dependencies**
   ```bash
   npm install
   ```

3. **Start development server**
   ```bash
   npm run dev
   ```

   The frontend will be available at `http://localhost:5173`

## Default Credentials

The application comes with a pre-configured admin user:

- **Username**: `admin`
- **Password**: `Admin123!`
- **Role**: `Admin`

## API Endpoints

### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - User login
- `GET /api/auth/me` - Get current user info
- `POST /api/auth/refresh` - Refresh JWT token

### Tasks
- `GET /api/task` - Get user tasks
- `GET /api/task/{id}` - Get specific task
- `POST /api/task` - Create new task
- `PUT /api/task/{id}` - Update task
- `DELETE /api/task/{id}` - Delete task
- `POST /api/task/{id}/start` - Start task
- `POST /api/task/{id}/complete` - Complete task

### Analytics
- `GET /api/analytics/dashboard` - Get dashboard analytics

## Sample API Requests

### Register User
```bash
curl -X POST "http://localhost:5000/api/auth/register" \
-H "Content-Type: application/json" \
-d '{
  "username": "testuser",
  "email": "test@example.com",
  "password": "Test123!"
}'
```

### Login
```bash
curl -X POST "http://localhost:5000/api/auth/login" \
-H "Content-Type: application/json" \
-d '{
  "username": "admin",
  "password": "Admin123!"
}'
```

### Create Task
```bash
curl -X POST "http://localhost:5000/api/task" \
-H "Content-Type: application/json" \
-H "Authorization: Bearer YOUR_JWT_TOKEN" \
-d '{
  "title": "Complete project documentation",
  "description": "Write comprehensive documentation for the project",
  "priority": "High"
}'
```

### Get Dashboard Analytics
```bash
curl -X GET "http://localhost:5000/api/analytics/dashboard" \
-H "Authorization: Bearer YOUR_JWT_TOKEN"
```

## Security Features

### Rate Limiting
- Login attempts are limited to 5 per minute per IP address
- Exceeding the limit returns HTTP 429 (Too Many Requests)

### JWT Authentication
- Tokens expire after 60 minutes (configurable)
- Refresh tokens support for extended sessions
- Automatic token validation and refresh

### Input Validation
- All API inputs are validated using data annotations
- SQL injection prevention through Entity Framework
- XSS protection through proper data handling

## Logging

The application uses Serilog for comprehensive logging:

### Log Levels
- **Information**: General application flow, user actions
- **Warning**: Security events, validation failures
- **Error**: Exceptions and system errors

### Log Outputs
- **Console**: Real-time logging during development
- **File**: Daily rolling log files (`logs.txt`)
- **Structured**: JSON format for easy parsing

## Development Notes

### Database
- Uses SQLite for simplicity and portability
- Database is automatically created on first run
- Seed data includes default admin user

### Environment Variables
Create a `.env` file in the frontend root:
```
VITE_API_URL=http://localhost:5000/api
```

### CORS Configuration
The backend is configured to allow requests from `http://localhost:5173`

## Production Deployment

### Backend
1. Configure production database connection string in `appsettings.Production.json`
2. Set up proper JWT secret keys
3. Configure HTTPS and security headers
4. Deploy to IIS, Docker, or cloud platform

### Frontend
1. Build for production: `npm run build`
2. Configure production API URL
3. Deploy to static hosting service

## Troubleshooting

### Common Issues

**CORS Errors**
- Ensure frontend URL is added to CORS policy in backend
- Check that API proxy is configured in `vite.config.ts`

**Authentication Issues**
- Verify JWT configuration in `appsettings.json`
- Check token expiration settings
- Ensure proper Authorization header format

**Database Issues**
- Delete `SecureTaskDashboard.db` to reset database
- Check connection string in `appsettings.json`

**Frontend Build Errors**
- Run `npm install` to ensure all dependencies are installed
- Check TypeScript configuration in `tsconfig.json`

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests for new functionality
5. Submit a pull request

## License

This project is licensed under the MIT License.
