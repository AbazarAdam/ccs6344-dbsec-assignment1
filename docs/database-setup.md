# Database Setup

## Environment
- Windows Server 2022
- Microsoft SQL Server Enterprise Developer Edition (64-bit)
- SQL Server version: 17.0.1000.7
- SQL Server Management Studio
- Entity Framework Core 8.0.22

## Database Installation
1. Connect to SQL Server using Windows Authentication.
2. Execute db/sql/00_create_database.sql.
3. Select StudentMgmtDb in SSMS.
4. Execute db/sql/01_schema.sql.
5. Verify the database tables and constraints.

## Database Initialization
The schema was generated from the existing Entity Framework Core migration.
The application seeder was executed temporarily in Development mode to
initialize dummy records, user accounts and roles.

## Verification Results
- 13 database tables, including EF migration history
- 13 primary keys
- 12 foreign keys
- 2 check constraints
- 3 user accounts
- 3 roles
- 10 students
- 3 lecturers
- 5 courses
- 20 enrollments

## Database Access
The application uses Windows Authentication and encrypted SQL connections.
Execute db/sql/02_iis_permissions.sql once the IIS application pool has
been created. This script assigns a dedicated database role to the IIS
application identity without granting administrator privileges.

For local lab testing, TrustServerCertificate is enabled.
A validated server certificate is required for production deployment.
