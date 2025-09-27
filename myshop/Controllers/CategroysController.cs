using Microsoft.AspNetCore.Mvc;
using myshop.Data;
using myshop.filters;
using myshop.Models;

namespace myshop.Controllers
{
    [MyshopAttribute]
    public class CategroysController : Controller
    {
        private readonly MyshopDbContext _context;
        public CategroysController(MyshopDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            IEnumerable<Categroys> objList = _context.Categroys.ToList();
            return View(objList);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Categroys categroys)
        {


            try
            {

                if (!ModelState.IsValid)
                {

                    return View(categroys);
                }



                _context.Categroys.Add(categroys);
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
            var categorys = _context.Categroys.Find(Id);
            return View(categorys);
        }



        [HttpPost]
        public IActionResult Edit(Categroys category)
        {

            if (!ModelState.IsValid)
            {
                return View(category);
            }

            _context.Categroys.Update(category);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public IActionResult Delete(int Id)
        {

            var category = _context.Categroys.Find(Id);
            return View(category);
        }



        [HttpPost]
        public IActionResult Delete(Categroys categroys)
        {
            _context.Categroys.Remove(categroys);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }




















    }
}
