# Task 2 Screenshot Inventory

| Screenshot | What it proves |
| --- | --- |
| [01_login_page.png](../screenshots/task2/01_login_page.png) | The HTTPS login page is available and accepts Identity credentials. |
| [02_registrar_dashboard.png](../screenshots/task2/02_registrar_dashboard.png) | The Registrar dashboard displays the registrar role and relevant counts. |
| [03_students_index.png](../screenshots/task2/03_students_index.png) | The Students list and Registrar CRUD controls are rendered. |
| [04_create_student_form.png](../screenshots/task2/04_create_student_form.png) | The create Student form accepts dummy student fields. |
| [05_student_created.png](../screenshots/task2/05_student_created.png) | Creating a dummy student produces a success result and list entry. |
| [06_delete_confirm.png](../screenshots/task2/06_delete_confirm.png) | The delete Student confirmation page warns before removal. |
| [07_student_deleted.png](../screenshots/task2/07_student_deleted.png) | The dummy student is deleted and a success message is shown. |
| [08_second_student_created.png](../screenshots/task2/08_second_student_created.png) | A second dummy student is created successfully. |
| [09_student_edited.png](../screenshots/task2/09_student_edited.png) | Editing a Student updates its displayed fields. |
| [10_lecturer_dashboard.png](../screenshots/task2/10_lecturer_dashboard.png) | The Lecturer dashboard shows lecturer-only course and enrollment information. |
| [11_lecturer_nav_hidden.png](../screenshots/task2/11_lecturer_nav_hidden.png) | Lecturer navigation hides Students and Lecturers from the Lecturer role. |
| [12_access_denied.png](../screenshots/task2/12_access_denied.png) | Direct access to a Student/Registrar-only area returns AccessDenied. |
| [13_lecturer_own_courses.png](../screenshots/task2/13_lecturer_own_courses.png) | The Lecturer Courses view is restricted to assigned courses. |
| [14_lecturer_own_enrollments.png](../screenshots/task2/14_lecturer_own_enrollments.png) | The Lecturer Enrollments view is restricted to assigned-course enrollments. |
| [15_wrong_password.png](../screenshots/task2/15_wrong_password.png) | An incorrect password displays a safe invalid-login message. |
| [16_admin_dashboard.png](../screenshots/task2/16_admin_dashboard.png) | The Admin dashboard shows all system record counts. |
| [17_https_padlock.png](../screenshots/task2/17_https_padlock.png) | The application loads over HTTPS with a trusted development certificate. |
| [18_antiforgery_token.png](../screenshots/task2/18_antiforgery_token.png) | POST forms include ASP.NET Core anti-forgery protection. |
| [19_delete_blocked_fk.png](../screenshots/task2/19_delete_blocked_fk.png) | Deleting a student with enrollments is blocked with a friendly FK explanation. |

## Task 5 - Security measures implementation (pending capture)

| File | What it proves |
| --- | --- |
| `screenshots/task5/01_sql_injection_search.png` | Search with `' OR '1'='1` returns empty rather than bypassing filters. |
| `screenshots/task5/02_parameterized_query_console.png` | EF Core logging shows a parameterized `@__search_0` query. |
| `screenshots/task5/03_lockout_warning.png` | Five wrong passwords show the 15-minute account-lockout warning. |
| `screenshots/task5/04_lockout_db_state.png` | The Identity row shows a future LockoutEnd and AccessFailedCount of 5. |
| `screenshots/task5/05_antiforgery_missing_token_400.png` | A POST missing the anti-forgery token returns HTTP 400. |
| `screenshots/task5/06_access_denied_lecturer.png` | A lecturer visiting `/Students` receives AccessDenied. |
| `screenshots/task5/07_audit_logs_index.png` | The Admin Audit Logs page shows audit entries. |
| `screenshots/task5/08_audit_logs_filtered_login.png` | Filtering Action=Login shows only Login entries. |
| `screenshots/task5/09_audit_log_details.png` | The AuditLog Details page shows the complete entry. |
| `screenshots/task5/10_audit_after_create_student.png` | Creating a Student creates a Create/Students audit entry. |
| `screenshots/task5/11_audit_after_access_denied.png` | A blocked authorization attempt creates an AccessDenied entry. |
| `screenshots/task5/12_audit_after_delete_blocked.png` | A blocked FK deletion creates a DeleteBlocked/Students entry. |
| `screenshots/task5/13_https_padlock.png` | A browser shows HTTPS and the trusted padlock. |
| `screenshots/task5/14_cookie_httponly_devtools.png` | Browser cookies show the Identity cookie with HttpOnly and Secure flags. |
