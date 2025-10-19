# Quick Setup Instructions

## 🚀 Getting Started in 5 Minutes

### Prerequisites Check
- [ ] .NET 8 SDK installed (`dotnet --version`)
- [ ] Node.js 18+ installed (`node --version`)
- [ ] MySQL 8.0+ running
- [ ] Git installed

### Step 1: Database Setup (2 minutes)

1. **Create MySQL Database**
```sql
CREATE DATABASE EmployeeManagementDB;
```

2. **Update Connection String**
   - Open `src/WebApi/appsettings.json`
   - Update the connection string:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=3306;Database=EmployeeManagementDB;User=root;Password=YOUR_PASSWORD;"
}
```

### Step 2: Backend Setup (1 minute)

```bash
# Navigate to WebApi directory
cd src/WebApi

# Restore packages and run migrations
dotnet restore
dotnet ef database update --project ../Infrastructure

# Run the API
dotnet run
```

✅ Backend running at: `http://localhost:5000`  
✅ Swagger UI: `http://localhost:5000/swagger`

### Step 3: Frontend Setup (2 minutes)

```bash
# Open a new terminal
cd client

# Install dependencies
npm install

# Start development server
npm run dev
```

✅ Frontend running at: `http://localhost:3000`

### Step 4: Test the Application

1. **Open browser**: Navigate to `http://localhost:3000`

2. **Login with default credentials**:
   - **Admin**: admin@employeemanagement.com / Admin@123
   - **HR**: hr@employeemanagement.com / HR@123
   - **Employee**: employee@employeemanagement.com / Employee@123

3. **Explore features**:
   - ✅ Dashboard with statistics
   - ✅ Add/Edit/Delete employees
   - ✅ Manage departments
   - ✅ Clock in/out attendance
   - ✅ Export reports (PDF/Excel)

---

## 🔧 Troubleshooting

### Database Connection Issues
```bash
# Check MySQL is running
sudo systemctl status mysql  # Linux
net start MySQL  # Windows

# Test connection
mysql -u root -p
```

### Port Already in Use
```bash
# Backend (5000)
# Update port in src/WebApi/Program.cs or appsettings.json

# Frontend (3000)
# Vite will automatically use next available port
```

### Migration Issues
```bash
cd src/WebApi

# Drop and recreate database
dotnet ef database drop --project ../Infrastructure
dotnet ef database update --project ../Infrastructure
```

### EF Core Tools Not Installed
```bash
dotnet tool install --global dotnet-ef
```

---

## 📦 Production Build

### Backend
```bash
cd src/WebApi
dotnet publish -c Release -o ../../publish
```

### Frontend
```bash
cd client
npm run build
# Output in: dist/
```

---

## 🧪 Testing the API with Postman

1. Import `postman_collection.json` into Postman
2. Set `baseUrl` variable to `http://localhost:5000/api`
3. Run "Login - Admin" request to get authentication token
4. Token is automatically saved and used in subsequent requests

---

## 📊 Default Data

The system automatically seeds the following data on first run:

### Users
| Role     | Email                           | Password      |
|----------|---------------------------------|---------------|
| Admin    | admin@employeemanagement.com    | Admin@123     |
| HR       | hr@employeemanagement.com       | HR@123        |
| Employee | employee@employeemanagement.com | Employee@123  |

### Departments
- Information Technology
- Human Resources
- Finance

### Sample Employees
- 3 employees with complete details

---

## 🎯 Next Steps

1. **Customize JWT Secret**
   - Update `Jwt:Secret` in `appsettings.json`
   - Use a strong, unique secret for production

2. **Configure CORS**
   - Update allowed origins in `Program.cs`
   - Add your frontend domain for production

3. **Set up Email Notifications** (Optional)
   - Add email service configuration
   - Implement notification features

4. **Deploy to Production**
   - Follow deployment guide in README.md
   - Configure environment-specific settings

---

## 💡 Tips

- Use Swagger UI for API testing: `http://localhost:5000/swagger`
- Check backend logs in the console for debugging
- Frontend errors appear in browser console (F12)
- Database schema can be viewed using MySQL Workbench or similar tools

---

## 🆘 Need Help?

1. Check the main README.md for detailed documentation
2. Review Postman collection for API examples
3. Check application logs for error messages
4. Ensure all prerequisites are properly installed

---

**Happy Coding! 🎉**

