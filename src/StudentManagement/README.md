# StudentManagement

## Prerequisites

- .NET 8 SDK or newer LTS
- SQL Server LocalDB
- `dotnet-ef` 8.0 or compatible

## Local run

```powershell
dotnet restore
dotnet ef database update --project src/StudentManagement --startup-project src/StudentManagement
dotnet run --project src/StudentManagement
```

## Development credentials (DEV ONLY)

| Username | Password | Role |
| --- | --- | --- |
| `admin` | `Admin@12345` | Admin |
| `registrar` | `Registrar@12345` | Registrar |
| `lecturer1` | `Lecturer@12345` | Lecturer |

LocalDB is for local dev. Member 2 will replace with SQL Server on Windows Server + IIS.

See `../../docs/design/schema-spec.md` for the canonical schema contract.
