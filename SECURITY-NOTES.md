# Security Notes

- Do not commit secrets, connection strings with passwords, real student PII, or database backup files.
- All secrets go in User Secrets locally and environment variables on the server.
- All SQL must be parameterized. No string concatenation in queries.

## Implemented security controls (Phases 1-2B)

- ASP.NET Core Identity with PBKDF2 password hashing.
- Account lockout: 5 failed attempts → 15 min (tested).
- Cookie: HttpOnly, SameSite=Lax, SecurePolicy=Always in production.
- Anti-forgery token on all POST forms.
- Role-based authorization through `[Authorize(Roles=...)]` per controller.
- Overposting prevention through `[Bind]` whitelists.
- Parameterized queries through EF Core; no raw SQL anywhere.
- Server-side validation and ModelState checks.
- HTTPS development certificate, `UseHttpsRedirection`, and `UseHsts` in production.
- Foreign-key integrity uses restrict behavior to prevent orphan deletions (tested).
- Unique constraints for `StudentNumber`, `CourseCode`, and the `(StudentId, CourseId, Semester)` composite key.
- The `AuditLogs` table structure is ready; population is Phase 2C.

## Audit logging (Phase 2C)

- Every state-changing operation (create/update/delete) is logged with user, IP, timestamp, table, and record ID.
- Login success, failure, lockout, logout, and AccessDenied events are logged.
- DeleteBlocked events are logged when foreign-key integrity prevents deletion.
- Audit logs are viewable only by the Admin role through `/AuditLogs`.
- Passwords, full IC numbers, and sensitive PII are never written to audit log Details.
