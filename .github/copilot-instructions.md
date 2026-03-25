# Global Medicare - Copilot Instructions

This document provides setup and development guidance for the Global Medicare Patient Management System.

## ✅ Project Setup Checklist

- [x] Project structure created
- [x] Entity Framework Core models configured
- [x] Database context configured
- [x] Services layer implemented
- [x] Controllers created with CRUD operations
- [x] Views with Bootstrap-like styling
- [x] Authentication infrastructure set up
- [x] CSS and JavaScript files created
- [x] README documentation complete

## 🔧 Setup Instructions

### 1. Prerequisites
- .NET 8.0 SDK
- SQL Server (LocalDB or Express Edition)
- Visual Studio Code or Visual Studio 2022

### 2. Database Configuration

Edit `appsettings.json` to connect to your SQL Server instance:

```json
"ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=GlobalMedicareDB;Trusted_Connection=true;TrustServerCertificate=true;"
}
```

### 3. Database Migration

Run the following command in the Package Manager Console or terminal:

```bash
dotnet ef database update
```

This will create all necessary tables and seed the default admin user.

### 4. Running the Application

```bash
dotnet run
```

The application will be available at `https://localhost:5001`

## 👤 Default Credentials

- **Email**: admin@globalmedicare.com
- **Password**: Admin@123456

## 📚 Architecture Overview

### Models
- **ApplicationUser**: Extended Identity user with additional properties
- **Patient**: Patient information and medical history
- **Doctor**: Healthcare professional details
- **Appointment**: Scheduling and appointment management
- **MedicalRecord**: Patient medical records, diagnosis, prescriptions

### Services
- **PatientService**: CRUD operations for patients
- **DoctorService**: Doctor management
- **AppointmentService**: Appointment scheduling and management
- **MedicalRecordService**: Medical record management

### Controllers
- **HomeController**: Dashboard and navigation
- **PatientsController**: Patient management endpoints
- **DoctorsController**: Doctor management endpoints
- **AppointmentsController**: Appointment management
- **MedicalRecordsController**: Medical records management
- **AccountController**: Authentication and user management

### Views
All views are located in the `Views` folder and use ASP.NET Razor syntax with a responsive design.

## 🔐 Security Features

- Role-based authorization (Admin, Doctor, Receptionist, Patient)
- Password requirements enforced (minimum 8 chars, uppercase, lowercase, digit)
- CSRF protection with [ValidateAntiForgeryToken]
- Secure cookie-based authentication
- SQL injection prevention via Entity Framework

## 🚀 Development Guidelines

### Adding a New Feature

1. **Create the Model** in `Models/` folder
2. **Add DbSet** to `ApplicationDbContext`
3. **Create Service** in `Services/` folder with CRUD operations
4. **Register Service** in `Program.cs`
5. **Create Controller** in `Controllers/` with action methods
6. **Create Views** in `Views/[ControllerName]/` folder

### Database Migrations

To add a migration after model changes:

```bash
dotnet ef migrations add MigrationName
dotnet ef database update
```

### Styling

All styling is in `wwwroot/css/styles.css`. Feel free to customize colors and layout:

```css
:root {
  --primary-color: #0d47a1;
  --secondary-color: #1976d2;
  /* ... more colors ... */
}
```

### JavaScript

Client-side functionality in `wwwroot/js/main.js` includes:
- Form validation
- Alert handlers
- Confirmation dialogs
- Search utilities
- Export functions

## 🐛 Troubleshooting

### Database Connection Issues
- Check SQL Server is running: `SELECT @@VERSION` in SQL Server
- Verify connection string in `appsettings.json`
- Clear existing migrations and run database update again

### Port Already in Use
If port 5001 is in use, change it in:
- `Properties/launchSettings.json` (change port in applicationUrl)

### EF Core Issues
- Clear bin/obj folders and rebuild
- Delete `Migrations` folder if needed and recreate migrations

## 📈 Future Development

Consider implementing:
- API versioning for REST endpoints
- Logging and monitoring
- Unit and integration tests
- Email notifications for appointments
- SMS notifications
- Advanced search with Lucene.Net
- Report generation (PDF export)
- Multi-tenancy for multiple hospitals

## 📞 Support

For issues or questions within development:
1. Check the README.md for feature documentation
2. Review model relationships in ApplicationDbContext
3. Check service layer for business logic

## 🔄 Updates & Maintenance

The application is designed to be scalable and maintainable. When updating:
- Always create a new migration for model changes
- Test locally before deploying
- Keep dependencies up to date
- Run regular security audits

---

**Project**: Global Medicare v1.0.0  
**Last Updated**: March 24, 2026  
**Status**: Ready for further development
