# DanaosProjectTest.MVC

Simple ASP.NET Core MVC test application for DANAOS projects. The app reads `Student` and `Grades` tables from SQL Server and exposes:

- A minimal API (JSON) for students and courses averages
- A small front-end (Razor views) with:
  - `Students` page: loads students' average grades and can export the displayed data to `.xlsx` (client-side using `xlsx` library)
  - `Courses Chart` page: displays average grade per course using Chart.js

Technologies
- .NET 10
- ASP.NET Core MVC (Razor views)
- Dapper for data access
- Microsoft.Data.SqlClient
- Chart.js (frontend via CDN)
- xlsx (SheetJS) for client-side Excel export (CDN)

Project structure (important files)
- `Program.cs` — app startup and routing
- `Api/StudentEndpoints.cs` — minimal API endpoints
- `Services/StudentService.cs` — Dapper-based data access service
- `Services/IStudentService.cs` — service interface
- `Dtos/*` — DTO types returned by the API
- `Views/Home/Students.cshtml` — students page (table + export)
- `Views/Home/CoursesChart.cshtml` — course averages chart
- `Data/DatabaseInit.sql` — SQL script to create and populate `DanaosTestDb` with sample data
- `appsettings.json` — contains `ConnectionStrings:DefaultConnection` (update before running)

Database setup
1. Open `Data/DatabaseInit.sql` in SQL Server Management Studio (SSMS) 
2. The script creates the `DanaosTestDb` database with two tables:
   - `dbo.Student` (Id int PK, Name nvarchar)
   - `dbo.Grades` (Student_Id, Course_Id composite PK, Course_Name, Grade)
   and inserts sample data for testing.

Configuration
1. Open `appsettings.json` and set `ConnectionStrings:DefaultConnection` to point to your SQL Server instance. Examples:
   - LocalDB:
     ```json
     "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=DanaosTestDb;Trusted_Connection=True;MultipleActiveResultSets=true"
     ```
   - SQL Server (Windows Auth):
     ```json
     "DefaultConnection": "Server=MYSERVER\\SQLEXPRESS;Database=DanaosTestDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
     ```
   - SQL Server (SQL Auth):
     ```json
     "DefaultConnection": "Server=sqlserver.example.com;Database=DanaosTestDb;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True;"
     ```

Build and run
1. From the project folder (where the `.csproj` is located):
   ```bash
   dotnet restore
   dotnet build
   dotnet run --project DanaosProjectTest.MVC
   ```

API endpoints
- `GET /api/students/averages` — returns JSON array of `StudentAverageDto` objects
- `GET /api/courses/averages` — returns JSON array of `CourseAverageDto` objects

Notes and considerations
- Data access uses Dapper (no Entity Framework). SQL scripts are in `Data/DatabaseInit.sql`.

Troubleshooting
- If you see connection errors, verify `DefaultConnection` in `appsettings.json` and that `DanaosTestDb` exists and the tables are present.
- If the build fails due to missing NuGet packages, run `dotnet restore` to fetch dependencies.
