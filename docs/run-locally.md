# Run Locally

This guide is for Members 2 and 3 who need to run the Student Management System on their Windows machines.

## What you need

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server Express LocalDB](https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-2016-express-localdb)
- Git
- ASP.NET Core HTTPS development certificate
- EF Core global tool

Install the EF Core tool:

```powershell
dotnet tool install --global dotnet-ef
```

## One-time setup

1. Clone the repository:

   ```powershell
   git clone https://github.com/AbazarAdam/ccs6344-dbsec-assignment1.git
   ```

   Expected: Git reports the repository was cloned successfully.

2. Enter the repository:

   ```powershell
   cd ccs6344-dbsec-assignment1
   ```

   Expected: The terminal is in the repository root.

3. Switch to the application branch:

   ```powershell
   git checkout member1-app
   ```

   Expected: `git branch --show-current` prints `member1-app`.

4. Enter the application project:

   ```powershell
   cd src\StudentManagement
   ```

5. Restore packages:

   ```powershell
   dotnet restore
   ```

   Expected: The final restore output contains `Restore completed`.

6. Start the application:

   ```powershell
   dotnet run
   ```

   Expected: Output contains `Now listening on: https://localhost:7283`.

7. Trust the HTTPS certificate if the browser warns:

   ```powershell
   dotnet dev-certs https --trust
   ```

   Click **Yes** when Windows asks to trust the development certificate.

8. Open `https://localhost:7283` in a browser.

## Login and test

| Role | Username | Password | Accessible pages |
| --- | --- | --- | --- |
| Admin | `admin` | `Admin@12345` | Full CRUD for students, lecturers, courses, and enrollments |
| Registrar | `registrar` | `Registrar@12345` | Full CRUD for students, lecturers, courses, and enrollments |
| Lecturer | `lecturer1` | `Lecturer@12345` | Read-only courses and enrollments for assigned courses |

These are dummy development credentials only.

## Database

In Development, the application automatically creates and migrates `StudentMgmtDb` in LocalDB and seeds dummy roles, accounts, lecturers, students, courses, and enrollments.

To reset LocalDB:

```powershell
sqllocaldb stop MSSQLLocalDB
sqllocaldb delete MSSQLLocalDB
dotnet run
```

## Common problems and fixes

| Symptom | Fix |
| --- | --- |
| `dotnet` not recognized | Use `& 'C:\Program Files\dotnet\dotnet.exe' run` or reopen the terminal |
| `sqllocaldb` not recognized | Install SQL Server Express LocalDB, then restart the terminal |
| Browser says the certificate is invalid | Run `dotnet dev-certs https --trust`, then reopen the browser |
| Login fails | Make sure the URL uses `https://` rather than `http://` |
| Students list is empty | Start the app once in Development so the database seeder runs |
| Port is in use | Run `Get-Process dotnet`, note the process ID, then stop it with `Stop-Process -Id <PID>` |

## Stop the app

Press `Ctrl+C` in the terminal running the application.

## Working on your own branch without losing work

Create or switch to the branch assigned to you before changing files. Commit only your branch changes, fetch/pull regularly, and switch back to the shared branch only after saving or committing work.
