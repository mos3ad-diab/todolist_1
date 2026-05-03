using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using todolist.data;
using todolist.Models;

namespace todolist.Controllers
{
    public class HomeController : Controller
    {
        ApplicationDbContext _context = new ApplicationDbContext();
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Tasks(string? deadlineSearch,int page = 1 ) 
        {
            var tasks = _context.ListItems.AsQueryable();
            if (!string.IsNullOrEmpty(deadlineSearch))
            {
                
                if (DateTime.TryParse(deadlineSearch, out DateTime parsedDate))
                {
                    
                    tasks = tasks.Where(t => t.deadline.Date == parsedDate.Date);
                }
            }
            ViewBag.totalBages = (int)Math.Ceiling(tasks.Count() / 5.0);
            ViewBag.CurrentPage=page;
            tasks = tasks.Skip((page - 1) * 5).Take(5);
            return View(tasks.AsEnumerable());
        }
        [HttpGet]
        public IActionResult CreateTask()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CreateTask(ListItem task, IFormFile? file)
        {
            if (file != null && file.Length > 0)
            {

                var newFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);


                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads", newFileName);


                using (var stream = new FileStream(path, FileMode.Create))
                {
                    file.CopyTo(stream);
                }


                task.fileName = newFileName;
            }
            _context.ListItems.Add(task);
            _context.SaveChanges();
            return RedirectToAction("Tasks");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var task = _context.ListItems.FirstOrDefault(t => t.Id == id);
            
            return View(task);
        }
        [HttpPost]
        public IActionResult Edit(ListItem task, IFormFile? file)
        {
            var existingTask = _context.ListItems.Find(task.Id);

            if (existingTask == null)
            {
                return NotFound();
            }

         
            existingTask.title = task.title;
            existingTask.description = task.description;
            existingTask.deadline = task.deadline;

       
            if (file != null && file.Length > 0)
            {
              
                if (!string.IsNullOrEmpty(existingTask.fileName))
                {
                    var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads", existingTask.fileName);
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

             
                var newFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads", newFileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                existingTask.fileName = newFileName;
            }
            
            _context.ListItems.Update(existingTask);
            _context.SaveChanges();

            return RedirectToAction("Tasks");
        }


        [HttpPost]
        public IActionResult Delete(int id)
        {
            
            var task = _context.ListItems.Find(id);

            if (task == null)
            {
                return NotFound();
            }

            
            if (!string.IsNullOrEmpty(task.fileName))
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads", task.fileName);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }

            
            _context.ListItems.Remove(task);
            _context.SaveChanges();

          
            return RedirectToAction("Tasks");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
