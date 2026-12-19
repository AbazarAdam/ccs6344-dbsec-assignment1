# PROJECT README - for the full overview see ../../README.md

## Prerequisites
 - .NET 8 SDK
 - SQL Server Express LocalDB
 - `dotnet-ef` global tool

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

## Phase 2B manual test

1. Login as `registrar` / `Registrar@12345`.
2. Go to `/Students`, click Create New, add student number `TEST-2026-001`, and verify it appears in the list.
3. Click Edit on that student, change Program, save, and verify the change.
4. Click Delete, confirm, and verify the student is removed.
5. Go to `/Students`, add another student with number `TEST-2026-002`, and verify it appears.
6. Login as `lecturer1` / `Lecturer@12345`, then visit `/Students` and expect AccessDenied.
7. As lecturer1, visit `/Courses` and verify only courses assigned to lecturer1 are shown.
8. As lecturer1, visit `/Enrollments` and verify only enrollments for lecturer1's courses are shown.
9. Login as registrar and try to delete a student who has enrollments; verify the friendly existing-enrollment error.

## Phase 2C manual test

1. Login as admin and visit `/AuditLogs`; verify the admin Login entry appears.
2. Create a new Student and verify a `Create/Students` entry appears.
3. Edit the student and verify an `Update/Students` entry appears.
4. Delete the student and verify a `Delete/Students` entry appears.
5. Try deleting a seeded Student with enrollments and verify `DeleteBlocked/Students`.
6. Logout, login again, and verify Logout entries for the previous session.
7. Login as lecturer1, visit `/Students`, and get AccessDenied; then login as admin and verify `AccessDenied/Authorize`.
8. Filter Action by `Create` and verify only Create entries are shown.
9. Filter TableName by `Students` and verify only Students entries are shown.
10. Filter UserId by text containing `admin` and verify only admin entries are shown.
11. Click Details on a row and verify the full audit details page.
12. Verify the viewer shows `Total: N` and `Page 1 of X` when multiple pages exist.
