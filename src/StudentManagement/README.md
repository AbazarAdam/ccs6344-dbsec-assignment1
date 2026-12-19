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

## Phase 2A manual test

1. Open `https://localhost:7283/Account/Login`.
2. Sign in with `admin` / `Admin@12345` and verify the Admin dashboard.
3. Logout, sign in with `registrar` / `Registrar@12345`, and verify the Registrar dashboard.
4. Logout, sign in with `lecturer1` / `Lecturer@12345`, and verify the Lecturer dashboard.
5. Logout and enter a wrong password to verify an invalid-login message.
6. While logged out, open `/Home/Index` and verify redirect to `/Account/Login?ReturnUrl=/Home/Index`.
7. Try five failed logins for `admin` and verify that the account is locked for 15 minutes.
