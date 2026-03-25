# Global Medicare - Patient Management System

A comprehensive healthcare management system built with ASP.NET Core MVC for managing patient records, medical histories, appointments, and healthcare professionals.

## 🎯 Features

### 1. **Patient Management**
- ✅ Add, update, delete patient records
- ✅ Store comprehensive patient information (name, age, contact details, medical history)
- ✅ Track blood type and allergies
- ✅ Emergency contact information
- ✅ Search and filter patients

### 2. **Doctor Management**
- ✅ Manage doctor profiles
- ✅ Track specialization and qualifications
- ✅ License number management
- ✅ Availability status
- ✅ Experience tracking

### 3. **Appointment System**
- ✅ Book, reschedule, and cancel appointments
- ✅ Check doctor availability
- ✅ Appointment status tracking (Scheduled, Completed, Cancelled)
- ✅ Calendar view support
- ✅ Appointment notes and reasons

### 4. **Medical Records**
- ✅ Store diagnosis and prescriptions
- ✅ Lab results and test reports
- ✅ Treatment history
- ✅ Symptoms and notes
- ✅ Document storage capability
- ✅ Confidentiality flags

### 5. **Authentication & Authorization**
- ✅ User registration and login
- ✅ ASP.NET Identity integration
- ✅ Role-based access control:
  - **Admin**: Full system access
  - **Doctor**: Patient records and appointment management
  - **Receptionist**: Appointment and patient data management
  - **Patient**: View own records and appointments

### 6. **Search & Filter**
- ✅ Patient search by name, ID, or contact
- ✅ Doctor search by specialization
- ✅ Appointment filtering by date and status
- ✅ Medical record filtering by type

## 🏗️ Tech Stack

- **Backend**: C#, ASP.NET Core 8.0 (MVC)
- **Frontend**: HTML5, CSS3, JavaScript
- **Database**: SQL Server
- **ORM**: Entity Framework Core
- **Authentication**: ASP.NET Identity
- **Architecture**: MVC with Layered Architecture (Controllers, Services, Models, Data)

## 📋 Project Structure

```
GlobalMedicare/
├── Controllers/
│   ├── HomeController.cs
│   ├── PatientsController.cs
│   ├── DoctorsController.cs
│   ├── AppointmentsController.cs
│   ├── MedicalRecordsController.cs
│   └── AccountController.cs
├── Models/
│   ├── ApplicationUser.cs
│   ├── Patient.cs
│   ├── Doctor.cs
│   ├── Appointment.cs
│   └── MedicalRecord.cs
├── Views/
│   ├── Home/
│   ├── Patients/
│   ├── Doctors/
│   ├── Appointments/
│   ├── MedicalRecords/
│   ├── Account/
│   └── Shared/
│       └── _Layout.cshtml
├── Services/
│   ├── PatientService.cs
│   ├── DoctorService.cs
│   ├── AppointmentService.cs
│   └── MedicalRecordService.cs
├── Data/
│   └── ApplicationDbContext.cs
├── wwwroot/
│   ├── css/
│   │   └── styles.css
│   ├── js/
│   │   └── main.js
│   └── images/
├── appsettings.json
├── Program.cs
└── GlobalMedicare.csproj
```

## 🗄️ Database Schema

### Tables

#### Users (AspNetUsers)
- UserName, Email, PasswordHash
- FirstName, LastName, PhoneNumber
- Address, IsActive

#### Patients
- Id, FirstName, LastName, Age, Gender
- DateOfBirth, BloodType, Allergies
- Email, PhoneNumber, Address, City, PostalCode
- PatientId (unique identifier)
- EmergencyContactName, EmergencyContactPhone
- UserId (FK to AspNetUsers)

#### Doctors
- Id, FirstName, LastName, Specialization
- LicenseNumber, Qualification
- Email, PhoneNumber
- ExperienceYears, Bio, ProfileImage
- OfficeAddress, OfficePhone
- IsActive, IsAvailable
- UserId (FK to AspNetUsers)

#### Appointments
- Id, PatientId (FK), DoctorId (FK)
- AppointmentDate, AppointmentTime
- Status (Scheduled, Completed, Cancelled)
- Reason, Notes
- IsRescheduled, RescheduleDate, RescheduleReason

#### MedicalRecords
- Id, PatientId (FK), DoctorId (FK)
- AppointmentId (FK, nullable)
- RecordType, Diagnosis, Prescription
- LabTests, Symptoms, Treatment, Notes
- RecordDate, DocumentFileUrl
- IsConfidential

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK
- SQL Server (LocalDB or full version)
- Visual Studio 2022 or VS Code with C# extension

### Installation

1. **Clone or download the repository**
   ```bash
   cd d:\global medicare
   ```

2. **Update Database Connection**
   Edit `appsettings.json` and update the connection string if needed:
   ```json
   "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=GlobalMedicareDB;Trusted_Connection=true;"
   }
   ```

3. **Restore NuGet Packages**
   ```bash
   dotnet restore
   ```

4. **Apply Database Migrations**
   ```bash
   dotnet ef database update
   ```

5. **Run the Application**
   ```bash
   dotnet run
   ```

6. **Access the Application**
   Open your browser and navigate to `https://localhost:5001` or `http://localhost:5000`

### Default Admin Credentials
- **Email**: admin@globalmedicare.com
- **Password**: Admin@123456

## 📱 User Roles & Permissions

### Admin
- Manage all users and roles
- Create/edit/delete patients, doctors
- View all appointments and medical records
- System configuration

### Doctor
- View assigned patients
- Create and update medical records
- Manage own appointments
- View prescription history

### Receptionist
- Create and manage patient records
- Schedule and reschedule appointments
- View appointment calendar
- Patient check-in/check-out

### Patient
- View own profile and medical history
- View appointments
- Access own medical records
- Update personal information

## 🔐 Security Features

- **Password Requirements**: Minimum 8 characters, uppercase, lowercase, digit
- **Role-Based Access Control**: Fine-grained permissions
- **SQL Injection Prevention**: Entity Framework Core parameterized queries
- **CSRF Protection**: Anti-forgery tokens in forms
- **Data Encryption**: Support for encrypted sensitive data
- **Session Management**: Secure cookie-based authentication

## 📊 API Endpoints

### Patients
- `GET /Patients` - List all patients
- `GET /Patients/Details/{id}` - View patient details
- `POST /Patients/Create` - Create new patient
- `POST /Patients/Edit/{id}` - Update patient
- `POST /Patients/Delete/{id}` - Delete patient

### Doctors
- `GET /Doctors` - List all doctors
- `GET /Doctors/Details/{id}` - View doctor details
- `POST /Doctors/Create` - Create new doctor
- `POST /Doctors/Edit/{id}` - Update doctor

### Appointments
- `GET /Appointments` - List appointments
- `POST /Appointments/Create` - Book appointment
- `POST /Appointments/Reschedule/{id}` - Reschedule appointment
- `POST /Appointments/Cancel/{id}` - Cancel appointment

### Medical Records
- `GET /MedicalRecords` - List records
- `POST /MedicalRecords/Create` - Create record
- `POST /MedicalRecords/Edit/{id}` - Update record

## 🎨 UI Components

### Shared Components
- Responsive Navigation Bar
- Alert Messages (Success, Error, Warning)
- Pagination
- Search Bar
- Filter Panel
- Dashboard Statistics

### Forms
- Patient Registration/Edit
- Doctor Profile Management
- Appointment Booking
- Medical Record Entry
- Account Management

## 📈 Future Enhancements

- [ ] Appointment SMS/Email notifications
- [ ] Prescription management system
- [ ] Telemedicine/Video consultation
- [ ] Mobile app (React Native/Flutter)
- [ ] Advanced reporting and analytics
- [ ] Integration with hospital management systems
- [ ] Document/Image upload and storage
- [ ] Payment gateway integration
- [ ] Insurance claim management
- [ ] Inventory management

## 🐛 Known Issues

None currently reported. Please create an issue if you find any bugs.

## 📝 License

This project is provided as-is for educational and healthcare management purposes.

## 👥 Contributing

Contributions are welcome! Please feel free to submit pull requests or open issues for bugs and feature requests.

## 📧 Support

For support or questions, please contact the development team or check the project documentation.

## 🔄 Version History

### Version 1.0.0 (Current)
- Initial release
- Core patient management
- Doctor management
- Appointment scheduling
- Medical records system
- User authentication and authorization

---

**Last Updated**: March 24, 2026
**Status**: Production Ready
