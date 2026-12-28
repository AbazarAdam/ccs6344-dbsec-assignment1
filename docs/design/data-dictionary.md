# Student Management System - Data Dictionary

Database: StudentMgmtDb

## Abbreviations
- PK: Primary Key
- FK: Foreign Key
- UQ: Unique index
- NN: Not Null
- IDENTITY: Automatically generated numeric identifier

## Students

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| StudentId | INT | PK, IDENTITY, NN | Internal student identifier |
| StudentNumber | NVARCHAR(20) | UQ, NN | Unique student registration number |
| FullName | NVARCHAR(150) | NN | Student full name |
| IC_Passport | NVARCHAR(20) | NN | Identity or passport number |
| Email | NVARCHAR(100) | NN | Student email |
| Phone | NVARCHAR(20) | Nullable | Contact number |
| Program | NVARCHAR(100) | NN | Academic programme |
| YearOfStudy | INT | NN, CHECK 1-5 | Current year of study |
| Status | NVARCHAR(20) | NN, Default Active | Student status |
| CreatedAt | DATETIME2 | NN, Default GETUTCDATE() | Record creation time |
| CreatedByUserId | NVARCHAR(450) | FK, Nullable | User who created the record |

## Lecturers

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| LecturerId | INT | PK, IDENTITY, NN | Lecturer identifier |
| FullName | NVARCHAR(150) | NN | Lecturer full name |
| Email | NVARCHAR(100) | NN | Lecturer email |
| Department | NVARCHAR(100) | Nullable | Academic department |
| UserId | NVARCHAR(450) | FK, Nullable | Associated user account |

## Courses

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| CourseId | INT | PK, IDENTITY, NN | Course identifier |
| CourseCode | NVARCHAR(20) | UQ, NN | Unique course code |
| CourseName | NVARCHAR(150) | NN | Course title |
| Credits | INT | NN, CHECK 1-6 | Course credit hours |
| LecturerId | INT | FK, Nullable | Assigned lecturer |

## Enrollments

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| EnrollmentId | INT | PK, IDENTITY, NN | Enrollment identifier |
| StudentId | INT | FK, NN | Associated student |
| CourseId | INT | FK, NN | Associated course |
| Semester | NVARCHAR(20) | NN | Academic semester |
| Grade | NVARCHAR(2) | Nullable | Student grade |
| Status | NVARCHAR(20) | NN, Default Enrolled | Enrollment status |
| EnrolledAt | DATETIME2 | NN, Default GETUTCDATE() | Enrollment timestamp |

A unique composite index on StudentId, CourseId and Semester prevents
duplicate enrollment in the same course and semester.

## AuditLogs

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| LogId | BIGINT | PK, IDENTITY, NN | Audit record identifier |
| UserId | NVARCHAR(450) | FK, Nullable | User performing the action |
| Action | NVARCHAR(50) | NN | Action performed |
| TableName | NVARCHAR(50) | NN | Affected table |
| RecordId | NVARCHAR(50) | NN | Affected record |
| Timestamp | DATETIME2 | NN, Default GETUTCDATE() | Event timestamp |
| IPAddress | NVARCHAR(45) | NN | Source IP address |
| Details | NVARCHAR(500) | Nullable | Additional event information |

## AspNetUsers

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| Id | NVARCHAR(450) | PK, NN | User account identifier |
| FullName | NVARCHAR(150) | NN | User full name |
| IsActive | BIT | NN, Default 1 | Account activation status |
| CreatedAt | DATETIME2 | NN, Default GETUTCDATE() | Account creation time |
| UserName | NVARCHAR(256) | Nullable | Login username |
| NormalizedUserName | NVARCHAR(256) | UQ, Nullable | Normalized username |
| Email | NVARCHAR(256) | Nullable | Account email |
| NormalizedEmail | NVARCHAR(256) | Nullable | Normalized email |
| EmailConfirmed | BIT | NN | Email verification status |
| PasswordHash | NVARCHAR(MAX) | Nullable | Hashed password |
| SecurityStamp | NVARCHAR(MAX) | Nullable | Security state identifier |
| ConcurrencyStamp | NVARCHAR(MAX) | Nullable | Concurrency control value |
| PhoneNumber | NVARCHAR(MAX) | Nullable | User phone number |
| PhoneNumberConfirmed | BIT | NN | Phone verification status |
| TwoFactorEnabled | BIT | NN | Two-factor authentication status |
| LockoutEnd | DATETIMEOFFSET | Nullable | Account lockout expiry |
| LockoutEnabled | BIT | NN | Account lockout setting |
| AccessFailedCount | INT | NN | Failed login attempts |

## AspNetRoles

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| Id | NVARCHAR(450) | PK, NN | Role identifier |
| Name | NVARCHAR(256) | Nullable | Role name |
| NormalizedName | NVARCHAR(256) | UQ, Nullable | Normalized role name |
| ConcurrencyStamp | NVARCHAR(MAX) | Nullable | Concurrency control value |

## AspNetUserRoles

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| UserId | NVARCHAR(450) | Composite PK, FK, NN | Assigned user |
| RoleId | NVARCHAR(450) | Composite PK, FK, NN | Assigned role |

## AspNetUserClaims

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| Id | INT | PK, IDENTITY, NN | User claim identifier |
| UserId | NVARCHAR(450) | FK, NN | Associated user |
| ClaimType | NVARCHAR(MAX) | Nullable | Claim category |
| ClaimValue | NVARCHAR(MAX) | Nullable | Claim value |

## AspNetRoleClaims

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| Id | INT | PK, IDENTITY, NN | Role claim identifier |
| RoleId | NVARCHAR(450) | FK, NN | Associated role |
| ClaimType | NVARCHAR(MAX) | Nullable | Claim category |
| ClaimValue | NVARCHAR(MAX) | Nullable | Claim value |

## AspNetUserLogins

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| LoginProvider | NVARCHAR(450) | Composite PK, NN | External login provider |
| ProviderKey | NVARCHAR(450) | Composite PK, NN | Provider account identifier |
| ProviderDisplayName | NVARCHAR(MAX) | Nullable | Provider display name |
| UserId | NVARCHAR(450) | FK, NN | Associated user |

## AspNetUserTokens

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| UserId | NVARCHAR(450) | Composite PK, FK, NN | Token owner |
| LoginProvider | NVARCHAR(450) | Composite PK, NN | Token provider |
| Name | NVARCHAR(450) | Composite PK, NN | Token name |
| Value | NVARCHAR(MAX) | Nullable | Token value |

## __EFMigrationsHistory

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| MigrationId | NVARCHAR(150) | PK, NN | Applied migration identifier |
| ProductVersion | NVARCHAR(32) | NN | Entity Framework version |

## Foreign Key Relationships

| Foreign Key | Referenced Key | Delete Action |
|---|---|---|
| Students.CreatedByUserId | AspNetUsers.Id | SET NULL |
| Lecturers.UserId | AspNetUsers.Id | SET NULL |
| Courses.LecturerId | Lecturers.LecturerId | NO ACTION |
| Enrollments.StudentId | Students.StudentId | NO ACTION |
| Enrollments.CourseId | Courses.CourseId | NO ACTION |
| AuditLogs.UserId | AspNetUsers.Id | SET NULL |
| AspNetUserRoles.UserId | AspNetUsers.Id | CASCADE |
| AspNetUserRoles.RoleId | AspNetRoles.Id | CASCADE |
| AspNetUserClaims.UserId | AspNetUsers.Id | CASCADE |
| AspNetRoleClaims.RoleId | AspNetRoles.Id | CASCADE |
| AspNetUserLogins.UserId | AspNetUsers.Id | CASCADE |
| AspNetUserTokens.UserId | AspNetUsers.Id | CASCADE |

Source: Entity Framework Core InitialCreate migration and implemented
SQL Server database schema.
