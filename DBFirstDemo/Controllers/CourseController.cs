using DBFirstDemo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DBFirstDemo.Controllers
{
    public class CourseController : Controller
    {
        public readonly DbfirstContext context;

        public CourseController(DbfirstContext context)
        {
            this.context = context;
        }

        public IActionResult Index()
        {
            var courses = context.Courses.ToList();
            return View(courses);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Course course)
        {
            if(ModelState.IsValid)
            {
                context.Courses.Add(course);
                context.SaveChanges();
                TempData["Message"] = "Course Sucessfully Added";
                return RedirectToAction("Index");
            }
            return View();
        }
        public IActionResult Details(int? id)
        {
            var course = context.Courses.FirstOrDefault(item => item.CourseId == id);
            if(course!=null)
            {
                return View(course);
            }
            TempData["Message"] = "Course Not Found for Id:"+id;
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int? id)
        {
            var course = context.Courses.FirstOrDefault(item => item.CourseId == id);
            if(course!=null)
            {
                return View(course);
            }
            TempData["Message"] = "Course Not Found for Id:" + id;
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Edit(Course course)
        {
            if(ModelState.IsValid)
            {
                context.Courses.Update(course);
                context.SaveChanges();
               
            }
            TempData["Message"] = "Course Updated Sucessfully";
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int? id) 
        {
            var course = context.Courses.FirstOrDefault(item => item.CourseId == id);
            if (course != null)
            {
                return View(course);
            }
            TempData["Message"] = "Course Not Found for Id:" + id;
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Delete(Course course)
        {
            context.Courses.Remove(course);
            context.SaveChanges();
            TempData["Message"] = "Course Deleted Successfully";
            return RedirectToAction("Index");
        }

    }
}
