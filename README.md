# CCS6344 T2630 Assignment 1 — Student Management System

## Group 1

- Member 1: [Name] [Student ID] — Frontend/backend development + application implementation
- Member 2: [Name] [Student ID] — SQL database + Windows Server + IIS + database configuration
- Member 3: [Name] [Student ID] — Database security implementation + diagrams + STRIDE/DREAD + PDPA

## Stack

ASP.NET Core 8 MVC (C#) + SQL Server + Windows Server + IIS

## Shared Report Doc

[PASTE LINK]

## YouTube Presentation Link

[PASTE LINK]

## Branches

| Branch | Purpose |
| --- | --- |
| `main` | Integration only |
| `member1-app` | Member 1 application work |
| `member2-db` | Member 2 database work |
| `member3-security-docs` | Member 3 security documentation work |

## Rules

- Dummy data only. No real student PII anywhere in the repo.
- Never commit secrets, connection strings with passwords, or `*.bak` files.
- Screenshot naming: `task{N}_{short-description}.png`

## Prerequisites
- .NET 8 SDK: https://dotnet.microsoft.com/download/dotnet/8.0
- SQL Server Express LocalDB
- .NET EF global tool: `dotnet tool install --global dotnet-ef`

Install commands:

```powershell
winget install Microsoft.DotNet.SDK.8
dotnet tool install --global dotnet-ef
```

## Local Run

From the repository root:

```powershell
git checkout member1-app
cd src\StudentManagement
dotnet restore
dotnet dev-certs https --trust
dotnet run
```

Open `https://localhost:7283`. See [docs/run-locally.md](docs/run-locally.md) for the full guide.

## Database Setup

The development database is SQL Server Express LocalDB. The application creates and migrates `StudentMgmtDb`, then seeds dummy development data on first run in Development.

## IIS Deployment

LocalDB is for development only. Member 2 will configure SQL Server on Windows Server and deploy the application through IIS.

## Testing

Use the manual test checklists below. The application does not yet include a separate automated test project.

## Development Credentials

> DEV ONLY / DUMMY DATA — These credentials are for local development only.

| Role | Username | Password |
| --- | --- | --- |
| Admin | `admin` | `Admin@12345` |
| Registrar | `registrar` | `Registrar@12345` |
| Lecturer | `lecturer1` | `Lecturer@12345` |

## Manual Test Checklist

- Login with each role over HTTPS.
- Registrar: create, edit, and delete Student records.
- Lecturer: verify course and enrollment views are filtered to the lecturer's assigned courses.
- Lecturer: verify `/Students` redirects to AccessDenied.
- Verify deleting a student with existing enrollments shows the friendly foreign-key blocked message.
- Submit POST forms and confirm ASP.NET Core anti-forgery validation.
- Open `https://localhost:7283` and confirm the HTTPS padlock.

## Screenshot Inventory

| Screenshot | Purpose |
| --- | --- |
| [01_login_page.png](screenshots/task2/01_login_page.png) | Login page |
| [02_registrar_dashboard.png](screenshots/task2/02_registrar_dashboard.png) | Registrar dashboard |
| [03_students_index.png](screenshots/task2/03_students_index.png) | Student list |
| [04_create_student_form.png](screenshots/task2/04_create_student_form.png) | Create student form |
| [05_student_created.png](screenshots/task2/05_student_created.png) | Student created |
| [06_delete_confirm.png](screenshots/task2/06_delete_confirm.png) | Delete confirmation |
| [07_student_deleted.png](screenshots/task2/07_student_deleted.png) | Student deleted |
| [08_second_student_created.png](screenshots/task2/08_second_student_created.png) | Second student created |
| [09_student_edited.png](screenshots/task2/09_student_edited.png) | Student edited |
| [10_lecturer_dashboard.png](screenshots/task2/10_lecturer_dashboard.png) | Lecturer dashboard |
| [11_lecturer_nav_hidden.png](screenshots/task2/11_lecturer_nav_hidden.png) | Lecturer navigation restrictions |
| [12_access_denied.png](screenshots/task2/12_access_denied.png) | Role access denied |
| [13_lecturer_own_courses.png](screenshots/task2/13_lecturer_own_courses.png) | Lecturer filtered courses |
| [14_lecturer_own_enrollments.png](screenshots/task2/14_lecturer_own_enrollments.png) | Lecturer filtered enrollments |
| [15_wrong_password.png](screenshots/task2/15_wrong_password.png) | Invalid password |
| [16_admin_dashboard.png](screenshots/task2/16_admin_dashboard.png) | Admin dashboard |
| [17_https_padlock.png](screenshots/task2/17_https_padlock.png) | HTTPS padlock |
| [18_antiforgery_token.png](screenshots/task2/18_antiforgery_token.png) | Anti-forgery token |
| [19_delete_blocked_fk.png](screenshots/task2/19_delete_blocked_fk.png) | Foreign-key delete blocked |

Detailed descriptions are in [docs/screenshot-inventory.md](docs/screenshot-inventory.md).

## Documentation Index

- [Canonical schema specification](docs/design/schema-spec.md)
- [Security notes](SECURITY-NOTES.md)
- [Contributing guide](CONTRIBUTING.md)
- [Run locally guide](docs/run-locally.md)

## Known Limitations

- The AuditLogService and AuditLogsController are pending for Phase 2C.
- Encryption at rest is not implemented yet; Task 5 covers the remaining security recommendations.
- LocalDB is development-only. Member 2 will replace it with SQL Server on Windows Server + IIS.
