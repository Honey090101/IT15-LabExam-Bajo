# IT15-LabExam-Bajo

**TechCore Solutions — Employee & Payroll Management System**
IT15 Lab Exam | Bajo | ASP.NET Core MVC

---

## Tech Stack

| Layer     | Technology                          |
|-----------|-------------------------------------|
| Framework | ASP.NET Core 8 MVC                  |
| Language  | C#                                  |
| ORM       | Entity Framework Core 8             |
| Database  | MySQL via XAMPP phpMyAdmin          |
| Driver    | Pomelo.EntityFrameworkCore.MySql    |
| UI        | Razor Views + Custom CSS            |

---

## Features

### Employee Module (CRUD)
- Add, View, Edit, Delete employees
- Auto-generated Employee ID
- Fields: First Name, Last Name, Position, Department, Daily Rate

### Payroll Module (CRUD)
- Add, View, Edit, Delete payroll records
- Payroll history per employee
- Auto-computed **Gross Pay** = Days Worked × Daily Rate
- Auto-computed **Net Pay** = Gross Pay − Deduction
- Input validation (no negative values)
- Relational integrity via FK with cascade delete

---

## Setup Instructions

### 1. Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [XAMPP](https://www.apachefriends.org/) (Apache + MySQL running)
- Visual Studio 2022 or VS Code

### 2. Clone the Repository
```bash
git clone https://github.com/YOUR_USERNAME/IT15-LabExam-Bajo.git
cd IT15-LabExam-Bajo
```

### 3. Database Setup (Option A — EF Migrations)
Make sure XAMPP MySQL is running, then:
```bash
dotnet ef database update
```
This creates the `techcore_payroll` database automatically.

### 4. Database Setup (Option B — phpMyAdmin SQL)
1. Open `http://localhost/phpmyadmin`
2. Click **SQL** tab
3. Paste contents of `database_setup.sql`
4. Click **Go**

### 5. Connection String
Edit `appsettings.json` if your MySQL has a password:
```json
"DefaultConnection": "Server=localhost;Port=3306;Database=techcore_payroll;User=root;Password=YOUR_PASSWORD;"
```

### 6. Run the Application
```bash
dotnet run
```
Visit: `https://localhost:5001` or `http://localhost:5000`

---

## Project Structure

```
IT15-LabExam-Bajo/
├── Controllers/
│   ├── EmployeeController.cs      # Employee CRUD
│   └── PayrollController.cs       # Payroll CRUD + business logic
├── Data/
│   └── AppDbContext.cs            # EF Core DbContext
├── Migrations/
│   ├── 20250101000000_InitialCreate.cs
│   └── AppDbContextModelSnapshot.cs
├── Models/
│   ├── Employee.cs                # Employee entity
│   └── Payroll.cs                 # Payroll entity
├── Views/
│   ├── Employee/
│   │   ├── Index.cshtml           # Employee list
│   │   ├── Create.cshtml          # Add employee
│   │   ├── Edit.cshtml            # Edit employee
│   │   └── Delete.cshtml          # Delete confirm
│   ├── Payroll/
│   │   ├── Index.cshtml           # All payroll records
│   │   ├── ByEmployee.cshtml      # Payroll per employee
│   │   ├── Create.cshtml          # Add payroll
│   │   ├── Edit.cshtml            # Edit payroll
│   │   └── Delete.cshtml          # Delete confirm
│   └── Shared/
│       └── _Layout.cshtml         # Navigation layout
├── wwwroot/css/
│   └── site.css                   # Custom styles
├── appsettings.json               # DB connection string
├── database_setup.sql             # Manual SQL script
└── Program.cs                     # App entry point
```

---

## Business Logic

```
Gross Pay = Days Worked × Daily Rate
Net Pay   = Gross Pay − Deduction
```

Validations enforced:
- Days Worked: 0.1 to 31
- Daily Rate: must be > 0
- Deduction: cannot be negative
- Net Pay: cannot be negative (deduction cannot exceed gross)

---

*Submitted by: Bajo | IT15 Lab Exam*
