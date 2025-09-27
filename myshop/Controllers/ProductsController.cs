using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using myshop.Data;
using myshop.filters;
using myshop.Models;
namespace myshop.Controllers
{
    [MyshopAttribute]
    public class ProductsController : Controller
    {

        private readonly MyshopDbContext _context;
        public ProductsController(MyshopDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public IActionResult Index()
        {
            IEnumerable<Products> objList = _context.Product
                .Include(o => o.Categroy)
                .ToList();
            return View(objList);
        }

        private void Createcategroy(int selected = 0)
        {
            IEnumerable<Categroys> categroys = _context.Categroys.ToList();
            SelectList selectListItems = new SelectList(categroys, "Id", "Name", selected);
            ViewBag.categroys = selectListItems;
        }
        [HttpGet]
        public IActionResult Create()
        {
            Createcategroy();
            return View();
        }


        [HttpPost]
        public IActionResult Create(Products products)
        {


            try
            {

                if (!ModelState.IsValid)
                {

                    return View(products);
                }



                _context.Product.Add(products);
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
           
            Createcategroy();
            var Products = _context.Product.Find(Id);
            return View(Products);
        }



        [HttpPost]
        public IActionResult Edit(Products Product)
        {

            if (!ModelState.IsValid)
            {
                return View(Product);
            }

            _context.Product.Update(Product);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public IActionResult Delete(int Id)
        {

            Createcategroy();
            var Products = _context.Product.Find(Id);
            return View(Products);
        }



        [HttpPost]
        public IActionResult Delete(Products Product)
        {
            _context.Product.Remove(Product);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }









    }
}
