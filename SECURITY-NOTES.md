# Security Notes

- Do not commit secrets, connection strings with passwords, real student PII, or database backup files.
- All secrets go in User Secrets locally and environment variables on the server.
- All SQL must be parameterized. No string concatenation in queries.
