# Student Management Schema Specification

Source of truth for SQL Server schema. Member 2 use this to write /db/sql/01_create_schema.sql. Member 3 use this for ERD/DFD/data dictionary.

## Table: Students

| Column | SQL type | Nullable | Default | Constraints |
| --- | --- | --- | --- | --- |
| StudentId | int | No | Identity | Primary key |
| StudentNumber | nvarchar(20) | No | None | Unique |
| FullName | nvarchar(150) | No | None | |
| IC_Passport | nvarchar(20) | No | None | |
| Email | nvarchar(100) | No | None | |
| Phone | nvarchar(20) | Yes | None | |
| Program | nvarchar(100) | No | None | |
| YearOfStudy | int | No | None | 1 through 5 |
| Status | nvarchar(20) | No | `Active` | |
| CreatedAt | datetime2 | No | UTC current time | |
| CreatedByUserId | nvarchar(450) | Yes | None | Foreign key to AspNetUsers.Id |

Primary key: `PK_Students` on `StudentId`.

Foreign key: `CreatedByUserId -> AspNetUsers(Id)`, delete set null.

Indexes: unique index on `StudentNumber`.

## Table: Lecturers

| Column | SQL type | Nullable | Default | Constraints |
| --- | --- | --- | --- | --- |
| LecturerId | int | No | Identity | Primary key |
| FullName | nvarchar(150) | No | None | |
| Email | nvarchar(100) | No | None | |
| Department | nvarchar(100) | Yes | None | |
| UserId | nvarchar(450) | Yes | None | Foreign key to AspNetUsers.Id |

Primary key: `PK_Lecturers` on `LecturerId`.

Foreign key: `UserId -> AspNetUsers(Id)`, delete set null.

Indexes: none beyond the primary key.

## Table: Courses

| Column | SQL type | Nullable | Default | Constraints |
| --- | --- | --- | --- | --- |
| CourseId | int | No | Identity | Primary key |
| CourseCode | nvarchar(20) | No | None | Unique |
| CourseName | nvarchar(150) | No | None | |
| Credits | int | No | None | 1 through 6 |
| LecturerId | int | Yes | None | Foreign key to Lecturers.LecturerId |

Primary key: `PK_Courses` on `CourseId`.

Foreign key: `LecturerId -> Lecturers(LecturerId)`, delete restrict.

Indexes: unique index on `CourseCode`.

## Table: Enrollments

| Column | SQL type | Nullable | Default | Constraints |
| --- | --- | --- | --- | --- |
| EnrollmentId | int | No | Identity | Primary key |
| StudentId | int | No | None | Foreign key to Students.StudentId |
| CourseId | int | No | None | Foreign key to Courses.CourseId |
| Semester | nvarchar(20) | No | None | |
| Grade | nvarchar(2) | Yes | None | |
| Status | nvarchar(20) | No | `Enrolled` | |
| EnrolledAt | datetime2 | No | UTC current time | |

Primary key: `PK_Enrollments` on `EnrollmentId`.

Foreign keys:

- `StudentId -> Students(StudentId)`, delete restrict.
- `CourseId -> Courses(CourseId)`, delete restrict.

Indexes: unique composite index on `(StudentId, CourseId, Semester)`.

## Table: AuditLogs

| Column | SQL type | Nullable | Default | Constraints |
| --- | --- | --- | --- | --- |
| LogId | bigint | No | Identity | Primary key |
| UserId | nvarchar(450) | Yes | None | Foreign key to AspNetUsers.Id |
| Action | nvarchar(50) | Yes | None | Expected values: Login, Logout, Create, Update, Delete, AccessDenied |
| TableName | nvarchar(50) | Yes | None | |
| RecordId | nvarchar(50) | Yes | None | |
| Timestamp | datetime2 | No | UTC current time | |
| IPAddress | nvarchar(45) | Yes | None | |
| Details | nvarchar(500) | Yes | None | |

Primary key: `PK_AuditLogs` on `LogId`.

Foreign key: `UserId -> AspNetUsers(Id)`, delete set null.

Indexes: none beyond the primary key.

## Identity tables

ASP.NET Core Identity keeps its framework table names and defaults:

- `AspNetUsers`: `Id` nvarchar(450) primary key, `UserName`, `NormalizedUserName`, `Email`, `NormalizedEmail`, `EmailConfirmed`, `PasswordHash`, `SecurityStamp`, `ConcurrencyStamp`, `PhoneNumber`, `PhoneNumberConfirmed`, `TwoFactorEnabled`, `LockoutEnd`, `LockoutEnabled`, `AccessFailedCount`, plus application fields `FullName`, `IsActive`, and `CreatedAt`.
- `AspNetRoles`: `Id` nvarchar(450) primary key, `Name`, `NormalizedName`, `ConcurrencyStamp`.
- `AspNetUserRoles`: `UserId` and `RoleId`, with a composite primary key and foreign keys to `AspNetUsers` and `AspNetRoles`.
- `AspNetRoleClaims`: role-based claims; framework primary key, `RoleId` foreign key.
- `AspNetUserClaims`: user-based claims; framework primary key, `UserId` foreign key.
- `AspNetUserLogins`: provider login key plus `UserId` foreign key.
- `AspNetUserTokens`: `UserId`, `LoginProvider`, `Name`, and `Value`, with a composite primary key.

## Sensitive columns

Member 3 should treat these columns as sensitive:

- `Students.IC_Passport`: strong candidate for encryption at rest and strict masking.
- `Students.Email`: personal contact data; restrict access and consider masking.
- `Students.Phone`: personal contact data; restrict access and consider masking.
- `AspNetUsers.PasswordHash`: never store plaintext; rely on Identity hashing and restrict database access.

Additional recommendations:

- Use least-privilege SQL accounts and Windows-integrated authentication where feasible.
- Mask the values in logs and application audit details.
- Encrypt backups and transport separately, and avoid storing real PII in sample data.

## Roles

- `Admin`: manage application users and roles, configure system settings, and access administrative audit information.
- `Registrar`: manage students, courses, lecturers, and enrollment records.
- `Lecturer`: view assigned courses and relevant student/enrollment information.

## Assignment mapping

Assignment originally said Receptionist/Doctor. We mapped to Registrar/Lecturer.

## Migration rule

Match the EF Core migration exactly. If there is any difference, the migration wins.
