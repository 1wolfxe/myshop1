using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using myshop.Data;
using myshop.filters;
using myshop.Models;

namespace myshop.Controllers
{
    [MyshopAttribute]
    public class AdminCategroyscll : Controller
    {
        

        private readonly MyshopDbContext _context;
        public AdminCategroyscll(MyshopDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            IEnumerable<AdminCategroys> Admincat = _context.ADCC.ToList();
            return View(Admincat);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(AdminCategroys Admincat)
        {


            try
            {

                if (!ModelState.IsValid)
                {

                    return View(Admincat);
                }



                _context.ADCC.Add(Admincat);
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
        public IActionResult Edit(AdminCategroys Admincat)
        {

            if (!ModelState.IsValid)
            {
                return View(Admincat);
            }

            _context.ADCC.Update(Admincat);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public IActionResult Delete(int Id)
        {

            var Admincat = _context.ADCC.Find(Id);
            return View(Admincat);
        }



        [HttpPost]
        public IActionResult Delete(AdminCategroys Admincat)
        {
            _context.ADCC.Remove(Admincat);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }










    }
}
