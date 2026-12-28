USE master;
GO

CREATE LOGIN [IIS APPPOOL\StudentManagementPool]
FROM WINDOWS;
GO

USE StudentMgmtDb;
GO

CREATE USER [IIS APPPOOL\StudentManagementPool]
FOR LOGIN [IIS APPPOOL\StudentManagementPool];
GO

CREATE ROLE StudentManagementAppRole;
GO

GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.Students TO StudentManagementAppRole;
GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.Lecturers TO StudentManagementAppRole;
GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.Courses TO StudentManagementAppRole;
GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.Enrollments TO StudentManagementAppRole;

GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.AspNetUsers TO StudentManagementAppRole;
GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.AspNetRoles TO StudentManagementAppRole;
GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.AspNetUserRoles TO StudentManagementAppRole;
GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.AspNetUserClaims TO StudentManagementAppRole;
GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.AspNetRoleClaims TO StudentManagementAppRole;
GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.AspNetUserLogins TO StudentManagementAppRole;
GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.AspNetUserTokens TO StudentManagementAppRole;

GRANT SELECT, INSERT ON dbo.AuditLogs TO StudentManagementAppRole;
GO

ALTER ROLE StudentManagementAppRole
ADD MEMBER [IIS APPPOOL\StudentManagementPool];
GO