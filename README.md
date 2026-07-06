# Student Management System - Full Feature Skeleton

What's included:
- Models, Services, Repositories and Controllers (Students example wired to service)
- ReportsController generating PDF transcripts (iTextSharp)
- Unit test example using MSTest + Moq
- GitHub Actions CI workflow for Windows

How to run:
1. Open `StudentManagementSystem.sln` in Visual Studio 2019/2022.
2. Restore NuGet packages (Visual Studio will do this automatically for PackageReference).
3. Build and run. Database connection uses LocalDB as configured in Web.config.
4. To apply EF migrations (if using code-based migrations), open Package Manager Console and run `Update-Database`.

Notes:
- This is a scaffold to speed up development. It may need namespace adjustments and DI setup for production.
- The unit test uses Moq; adjust paths and test project settings in Visual Studio as needed.
