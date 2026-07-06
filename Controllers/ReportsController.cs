using System.IO;
using System.Linq;
using System.Web.Mvc;
using iTextSharp.text;
using iTextSharp.text.pdf;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    [Authorize(Roles = "Admin, Lecturer, Student")]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        // GET: Reports/Transcript/5
        public ActionResult Transcript(int id)
        {
            var student = db.Students.Include("Enrollments.Course").FirstOrDefault(s => s.StudentId == id);
            if (student == null) return HttpNotFound();

            using (var ms = new MemoryStream())
            {
                var doc = new Document(PageSize.A4, 36, 36, 36, 36);
                var writer = PdfWriter.GetInstance(doc, ms);
                doc.Open();
                doc.Add(new Paragraph($"Transcript for {student.FirstName} {student.LastName} (Reg: {student.RegistrationNumber})"));
                doc.Add(new Paragraph(" "));
                var table = new PdfPTable(3) { WidthPercentage = 100 };
                table.AddCell("Course"); table.AddCell("Semester"); table.AddCell("Year");
                foreach (var e in student.Enrollments ?? new System.Collections.Generic.List<Enrollment>())
                {
                    table.AddCell(e.Course?.Title ?? "-");
                    table.AddCell(e.Semester);
                    table.AddCell(e.Year.ToString());
                }
                doc.Add(table);
                doc.Close();
                var bytes = ms.ToArray();
                return File(bytes, "application/pdf", $"Transcript_{student.RegistrationNumber}.pdf");
            }
        }
    }
}
