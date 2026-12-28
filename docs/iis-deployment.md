# IIS Deployment Guide

## Requirements
- Windows Server 2022
- Internet Information Services (IIS 10)
- .NET SDK 8.0.428
- ASP.NET Core Hosting Bundle 8.0.34
- Microsoft SQL Server

## Deployment Procedure
1. Install IIS with its management tools.
2. Install the ASP.NET Core Hosting Bundle.
3. Restart IIS using iisreset.
4. Publish the ASP.NET Core application in Release mode.
5. Create the StudentManagementPool application pool.
6. Set the application pool to No Managed Code.
7. Create the StudentManagement website.
8. Configure the IIS application identity's database permissions.
9. Grant the application pool read and execute access to the published files.
10. Configure the production database connection.
11. Restart the application pool.

## Website Configuration

| Setting | Value |
|---|---|
| Website name | StudentManagement |
| Application pool | StudentManagementPool |
| Physical path | C:\inetpub\StudentManagement |
| IP address | 127.0.0.1 |
| Port | 8080 |
| Environment | Production |
| Database | StudentMgmtDb |

## Database Connection
Windows integrated authentication is used to avoid storing database passwords.
The IIS application identity receives permissions through the dedicated
StudentManagementAppRole database role.

## Deployment Verification
The website was accessed successfully at http://127.0.0.1:8080.
Administrator authentication was successful and the dashboard displayed
10 students, 5 courses and 20 enrollments retrieved from SQL Server.

## Security Considerations
The website is restricted to localhost for academic testing with dummy data.
A real production deployment requires HTTPS, trusted certificates,
supported software versions and secure account provisioning.
