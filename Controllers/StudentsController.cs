using System.Web.Mvc;
using StudentManagementSystem.Services;
using StudentManagementSystem.Services.Interfaces;
using StudentManagementSystem.Services.Repositories;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    [Authorize(Roles = "Admin, Lecturer")]
    public class StudentsController : Controller
    {
        private readonly IStudentService _service;

        public StudentsController()
        {
            // simple instantiation for skeleton; in real app use DI (Autofac/Unity/ASP.NET Core DI)
            var db = new ApplicationDbContext();
            _service = new StudentService(new StudentRepository(db));
        }

        public ActionResult Index()
        {
            var students = _service.GetAll();
            return View(students);
        }

        public ActionResult Details(int id)
        {
            var s = _service.GetById(id);
            if (s == null) return HttpNotFound();
            return View(s);
        }

        public ActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Create(Student s)
        {
            if (ModelState.IsValid)
            {
                _service.Create(s);
                return RedirectToAction("Index");
            }
            return View(s);
        }
    }
}
