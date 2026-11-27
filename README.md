# Grading System

A small full stack app for managing students and their exam marks. You can add and edit students, enter Term 1 and Term 2 marks for each subject, and see the grades along with how many students passed and failed.

I built it for the Xlab full stack assignment.

**Stack:** .NET [9.0.102] Web API, SQL Server with EF Core (Code First), Angular [17.3.12], Bootstrap 5.

## What it does

**Students page**
- Add, edit and delete students (deleting asks for confirmation first)
- One search box that looks at name, national ID, academic year and grade
- "View Grades" shows the student's subjects, totals and overall grade

**Grading page**
- Pick a subject and see every student's Term 1 and Term 2 marks, the total and the grade
- Edit a student's marks
- Shows how many students passed and failed in the selected subject

Everything is validated twice: the Angular forms catch mistakes straight away, and the API checks the same rules again, so bad data is rejected even if someone calls the API directly.

## Project structure

```
GradingSystem.sln
GradingSystem/   the Web API project (GradingSystem.API): controllers, Program.cs, error handling middleware
BLL/             services, DTOs, interfaces (the grading rules live here)
DAL/             entities, DbContext, migrations
grading-system/  Angular app
```

Dependencies go one way: API -> BLL -> DAL. The services use `AppDbContext` directly. I skipped a repository layer because EF Core already works like one and it would only have added extra code for this size of project.

## Running it

You need the .NET SDK [8], SQL Server (LocalDB is enough), Node.js 18 or newer and the Angular CLI (`npm install -g @angular/cli`).

### 1. Database and API

Check the connection string in `GradingSystem/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=GradingSystemDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Change `Server` if you use a different SQL Server instance. Then, from the solution folder:

```bash
dotnet tool install --global dotnet-ef
dotnet ef database update --project DAL --startup-project GradingSystem
dotnet run --project GradingSystem --launch-profile https
```

(`dotnet tool install` is only needed once. In Visual Studio you can instead run `Update-Database` in the Package Manager Console, with the DAL project as the default project and the API project as the startup project.)

The migrations are already in the repo. The update command creates the database and seeds six academic years (1st to 6th Primary) and four subjects (Arabic, Science, Math, English). No students are seeded, so add a few from the Students page.

Swagger is at `https://localhost:7171/swagger`.

### 2. Frontend

```bash
cd grading-system
npm install
ng serve
```

Then open `http://localhost:4200`.

The API address is set in `grading-system/src/environments/environment.ts` (and `environment.development.ts`). It points to `https://localhost:7171/api`. If your API runs on a different port, change `apiUrl` in both files. The API only accepts requests from `http://localhost:4200` (CORS), so keep the frontend on that port.

## Grading rules

A subject total is Term 1 + Term 2, out of 60.

| Grade | Percentage |
|-------|-----------|
| A | 90% or more |
| B | 75% or more |
| C | 65% or more |
| D | 50% or more |
| F | below 50% |

These rules are all in `GradeCalculator` (BLL), and the rest of the code goes through it.

## Validation rules

- **Name:** required, up to 100 characters, letters (Arabic or English), spaces, dots, hyphens and apostrophes only
- **National ID:** required, exactly 14 digits (0-9), and unique
- **Academic year:** required
- **Marks:** each term is between 0 and 30, with at

## What I'd do with more time

- Unit tests for GradeCalculator and the services
- A grade filter next to the search box
- Sorting and paging in the students table, and moving search to the server for large lists
- Login (JWT) and roles, since the assignment didn't ask for them