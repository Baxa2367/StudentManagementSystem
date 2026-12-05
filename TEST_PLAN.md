# Test plan

Run these scenarios in a clean environment with an administrator and at least six student accounts. Record the actual result, date, and tester after each run.

| ID | Scenario | Steps | Expected result |
|---|---|---|---|
| T01 | Registration | Register with valid, unused credentials. | Account is created and the user can sign in. |
| T02 | Failed login | Sign in with an existing email and wrong password. | Access is denied; no authenticated session is created. |
| T03 | Role restriction | Sign in as a Student and open `/Admin`. | Access is denied. |
| T04 | Admin edit | As Admin, edit a student's name, phone, and specialty. | Changes persist after refresh. |
| T05 | Search | Search by first name, last name, then specialty. | Only matching student records appear. |
| T06 | Empty search | Search for a value that does not exist. | “Студенты не найдены” and reset action are shown. |
| T07 | Pagination | With 6+ students, open page 2 and then page 1. | At most 5 rows per page and the search/sort values remain in links. |
| T08 | Valid image upload | Upload a JPEG and a PNG under 2 MB. | Each upload succeeds and the avatar is displayed. |
| T09 | Invalid extension | Upload a `.gif`, `.svg`, or executable renamed to `.jpg`. | Form reports an error; the student record and upload folder are unchanged. |
| T10 | Oversize upload | Upload an image larger than 2 MB. | Form reports the size error; no file is saved. |
| T11 | Lock/unlock | Lock a student, then unlock the same account. | Login is blocked while locked and allowed after unlock. |
| T12 | Release smoke test | Publish Release, set production connection string, run in a clean environment. | Home page and database-backed student list load; production errors do not reveal a stack trace. |
