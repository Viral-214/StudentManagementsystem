using Microsoft.AspNetCore.Mvc;
using StudentManagement.Models;
using StudentManagement.Services;

namespace StudentManagement.Controllers
{
    public class StudentsController : Controller
    {
        private readonly IStudentService _service;
        public StudentsController(IStudentService service) => _service = service;

        public IActionResult Index()
        {
            var students = _service.GetAll();
            return View(students);
        }

        public IActionResult Details(int id)
        {
            var s = _service.GetById(id);
            if (s == null) return NotFound();
            return View(s);
        }

        public IActionResult Create() => View(new Student());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            if (!ModelState.IsValid) return View(student);
            _service.Create(student);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var s = _service.GetById(id);
            if (s == null) return NotFound();
            return View(s);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Student student)
        {
            if (!ModelState.IsValid) return View(student);
            if (!_service.Update(student)) return NotFound();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var s = _service.GetById(id);
            if (s == null) return NotFound();
            return View(s);
        }

        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _service.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
