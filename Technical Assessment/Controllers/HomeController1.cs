using Microsoft.AspNetCore.Mvc;
using Technical_Assessment.Data;
using Technical_Assessment.Models;

namespace Technical_Assessment.Controllers
{
    public class HomeController1 : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController1(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(TaskDetailed task)
        {
            DbSet<TaskDetailed> taskDetaileds = _context.TaskDetaileds;
            taskDetaileds.Add(task); 

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}