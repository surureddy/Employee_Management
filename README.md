# Employee Management System

A production-ready Employee Management System built with **Clean Architecture** principles, featuring a complete backend API (ASP.NET Core 8) and a modern frontend (React + TypeScript).

## 🚀 Features

### Authentication & Authorization
- JWT-based authentication with refresh tokens
- Role-based access control (Admin, HR, Employee)
- Secure password hashing with BCrypt

### Employee Management
- Full CRUD operations for employees
- Bulk operations (create, update, delete)
- Search and filtering capabilities
- Pagination support
- Export to PDF and Excel

### Attendance Management
- Clock in/out functionality
- Manual attendance corrections (HR/Admin only)
- Daily and periodic attendance summaries
- Attendance reports (PDF/Excel)

### Reports & Analytics
- Employee directory reports
- Attendance logs
- Department listings
- Export capabilities (PDF/Excel)

### UI/UX
- Responsive design (Bootstrap 5)
- Clean and modern interface
- Client-side and server-side validation
- User-friendly error messages
- Toast notifications

## 📁 Project Structure

```
├── src/                          # Backend (ASP.NET Core 8)
│   ├── Core/                     # Domain layer
│   │   ├── Entities/
│   │   ├── Enums/
│   │   └── Exceptions/
│   ├── Application/              # Application layer
│   │   ├── Contracts/
│   │   ├── DTOs/
│   │   ├── Services/
│   │   └── Validators/
│   ├── Infrastructure/           # Infrastructure layer
│   │   ├── Persistence/
│   │   ├── Auth/
│   │   └── Reporting/
│   └── WebApi/                   # Presentation layer
│       ├── Controllers/
│       ├── Middlewares/
│       └── Program.cs
└── client/                       # Frontend (React + TypeScript)
    ├── src/
    │   ├── api/
    │   ├── components/
    │   ├── context/
    │   ├── pages/
    │   ├── styles/
    │   └── types/
    └── package.json
```

## 🛠️ Tech Stack

### Backend
- **Framework**: ASP.NET Core 8 Web API
- **Language**: C#
- **Architecture**: Clean Architecture
- **Database**: MySQL (via Pomelo.EntityFrameworkCore.MySql)
- **Authentication**: JWT + Refresh Tokens
- **Password Hashing**: BCrypt.Net
- **PDF Generation**: QuestPDF
- **Excel Generation**: ClosedXML
- **Validation**: FluentValidation

### Frontend
- **Framework**: React 18
- **Language**: TypeScript
- **Routing**: React Router v6
- **Forms**: React Hook Form
- **Styling**: Bootstrap 5
- **HTTP Client**: Fetch API
- **Build Tool**: Vite

## 📋 Prerequisites

- .NET 8 SDK
- Node.js 18+ and npm
- MySQL 8.0+
- Git

## ⚙️ Installation & Setup

### 1. Clone the Repository

```bash
git clone <repository-url>
cd task
```

### 2. Backend Setup

#### Configure Database

1. Update the connection string in `src/WebApi/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=EmployeeManagementDB;User=root;Password=yourpassword;"
  }
}
```

2. Update JWT settings if needed:

```json
{
  "Jwt": {
    "Secret": "YourSuperSecretKeyForJWTTokenGeneration12345678",
    "Issuer": "EmployeeManagementSystem",
    "Audience": "EmployeeManagementClient"
  }
}
```

#### Create Database

```bash
# Navigate to WebApi project
cd src/WebApi

# Install EF Core tools (if not already installed)
dotnet tool install --global dotnet-ef

# Create initial migration
dotnet ef migrations add InitialCreate --project ../Infrastructure --startup-project .

# Update database
dotnet ef database update --project ../Infrastructure --startup-project .
```

#### Run Backend

**Important:** If opening the solution in Visual Studio, make sure **WebApi** is set as the startup project:
- Right-click on **WebApi** project → **"Set as Startup Project"**

```bash
# From src/WebApi directory
dotnet run

# Or with hot reload
dotnet watch run
```

The API will be available at `http://localhost:5000`  
Swagger UI: `http://localhost:5000/swagger`

### 3. Frontend Setup

```bash
# Navigate to client directory
cd client

# Install dependencies
npm install

# Start development server
npm run dev
```

The frontend will be available at `http://localhost:3000`

## 👤 Default Login Credentials

The system comes with pre-seeded users for testing:

| Role     | Email                           | Password      |
|----------|---------------------------------|---------------|
| Admin    | admin@employeemanagement.com    | Admin@123     |
| HR       | hr@employeemanagement.com       | HR@123        |
| Employee | employee@employeemanagement.com | Employee@123  |

## 🔑 API Endpoints

### Authentication
- `POST /api/auth/login` - User login
- `POST /api/auth/refresh` - Refresh access token
- `POST /api/auth/register` - Register new user (Admin only)

### Employees
- `GET /api/employees` - Get all employees (paginated)
- `GET /api/employees/{id}` - Get employee by ID
- `POST /api/employees` - Create employee
- `PUT /api/employees/{id}` - Update employee
- `DELETE /api/employees/{id}` - Delete employee
- `POST /api/employees/bulk` - Bulk operations
- `GET /api/employees/export` - Export employees (PDF/Excel)

### Departments
- `GET /api/departments` - Get all departments
- `GET /api/departments/{id}` - Get department by ID
- `POST /api/departments` - Create department
- `PUT /api/departments/{id}` - Update department
- `DELETE /api/departments/{id}` - Delete department

### Attendance
- `POST /api/attendance/clock` - Clock in/out
- `GET /api/attendance` - Get attendance records (paginated)
- `POST /api/attendance/manual` - Manual attendance entry (HR/Admin)
- `GET /api/attendance/export` - Export attendance (PDF/Excel)

### Salaries
- `GET /api/salaries` - Get salary records
- `POST /api/salaries/generate` - Generate salary for a month
- `GET /api/salaries/export` - Export salaries (Excel)

## 📊 Database Schema

### Tables
- **Users** - System users with roles and authentication data
- **Departments** - Organization departments
- **Employees** - Employee information
- **Attendance** - Daily attendance records
- **SalaryRecords** - Monthly salary records
- **AuditLogs** - System activity logs (optional)

## 🧪 Testing

### Backend Tests
```bash
cd src
dotnet test
```

### Frontend Tests
```bash
cd client
npm test
```

## 📦 Building for Production

### Backend
```bash
cd src/WebApi
dotnet publish -c Release -o ../../publish
```

### Frontend
```bash
cd client
npm run build
```

The build output will be in `client/dist/`

## 🔒 Security Features

- JWT authentication with refresh tokens
- Password hashing with BCrypt
- Role-based authorization
- CORS configuration
- Global exception handling
- Validation at multiple layers
- SQL injection prevention via EF Core

## 🚀 Deployment

### Backend Deployment
1. Publish the application
2. Configure environment variables
3. Set up MySQL database
4. Deploy to your hosting platform (IIS, Azure, AWS, etc.)

### Frontend Deployment
1. Build the application
2. Configure API base URL
3. Deploy to static hosting (Netlify, Vercel, AWS S3, etc.)

## 📝 Environment Variables

### Backend (.env or appsettings.json)
- `ConnectionStrings:DefaultConnection` - MySQL connection string
- `Jwt:Secret` - JWT signing secret
- `Jwt:Issuer` - JWT issuer
- `Jwt:Audience` - JWT audience

### Frontend (.env)
- `VITE_API_BASE_URL` - Backend API base URL

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Create a Pull Request

## 📄 License

This project is licensed under the MIT License.

## 👥 Support

For issues and questions, please open an issue on GitHub.

## 🎯 Roadmap

- [ ] Salary management with automatic calculation
- [ ] Advanced analytics dashboard
- [ ] Email notifications
- [ ] Document management
- [ ] Performance reviews
- [ ] Leave management
- [ ] Mobile app (React Native)

## 🏆 Acknowledgments

- Clean Architecture principles by Robert C. Martin
- ASP.NET Core documentation
- React documentation
- Bootstrap team

---

Built with ❤️ using Clean Architecture principles

