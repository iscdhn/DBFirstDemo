using DBFirstDemo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DBFirstDemo.Controllers
{
    public class StudentController : Controller
    {
        private readonly DbfirstContext context;

        public StudentController(DbfirstContext context)
        {
            this.context = context;
        }

        public IActionResult Index()
        {
            var students = context.Students.ToList();
            return View(students);
        }
        public IActionResult Create()
        {
            Student student = new Student();
            return View(student);
        }
        [HttpPost]
        public IActionResult Create(Student student)
        {
            if(ModelState.IsValid)
            {
                context.Students.Add(student);
                context.SaveChanges();
                TempData["Message"] = "Student Sucessfully Added...";
                return RedirectToAction("Index");
            }
            return View(student);   
        }
        public IActionResult Details(int? id)
        {
            var student = context.Students.FirstOrDefault(item => item.StuId == id);
            if (student != null)
            {
                return View(student);
            }
            TempData["Message"] = "Student not found for Id:" + id;
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int? id)
        {
            var student = context.Students.FirstOrDefault(item => item.StuId == id);
            if (student != null)
            {
                return View(student);
            }
            TempData["Message"] = "Student not found for Id:" + id;
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Edit(Student student)
        {
            context.Students.Update(student);
            context.SaveChanges();
            TempData["Message"] = "Student Details Sucessfully Updated...";
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int? id)
        {
            var student=context.Students.FirstOrDefault(item=>item.StuId==id);
            if(student!=null)
            {
                return View(student);
            }
            TempData["Message"] = "Student not found for Id:" + id;
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Delete(Student student)
        {
            context.Students.Remove(student);
            context.SaveChanges();
            TempData["Message"] = "Student Sucessfully Deleted...";
            return RedirectToAction("Index");
        }
    }
}
