using Microsoft.AspNetCore.Mvc;
using myshop.Data;
using myshop.filters;
using myshop.Models;

namespace myshop.Controllers
{
    [MyshopAttribute]
    public class DepartmentsController : Controller
    {
        private readonly MyshopDbContext _context;
        public DepartmentsController(MyshopDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Index()
        {
            IEnumerable<Departments> objList = _context.Departments.ToList();
            return View(objList);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Departments departments)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(departments);
                }
                _context.Departments.Add(departments);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Content("حدث  خطا غير متوقع يرجي الاتصال بالدعم الفني.");
            }
        }
        [HttpGet]
        public IActionResult Edit(int Id)
        {
            var department = _context.Departments.Find(Id);
            return View(department);
        }
        [HttpPost]
        public IActionResult Edit(Departments departments)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(departments);
                }
                _context.Departments.Update(departments);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Content("حدث  خطا غير متوقع يرجي الاتصال بالدعم الفني.");
            }
        }

        [HttpGet]
        public IActionResult Delete(int Id)
        {

            var department = _context.Departments.Find(Id);
            return View(department);


        }
        [HttpPost]
        public IActionResult Delete(Departments departments) 
        {
            _context.Departments.Remove(departments);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));

        }



    }
}
