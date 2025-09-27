using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using myshop.Data;
using myshop.filters;
using myshop.Models;

namespace myshop.Controllers
{
    [MyshopAttribute]
    public class AdminController : Controller
    {

        private readonly MyshopDbContext _context;
        public AdminController(MyshopDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            IEnumerable<AdminUser> users = _context.AdminUsers
                .Include(u =>u.Department)
                .Include(u =>u.AdminCategroy)
                .ToList();
            return View(users);
        }

        private void CreateDepartment(int selected = 0)
        {
            IEnumerable<Departments> departments = _context.Departments.ToList();
            SelectList selectListItems = new SelectList(departments, "Id", "Name", selected);
            ViewBag.departments = selectListItems;
        }
        private void CreateAdmincat(int selected = 0)
        {
            IEnumerable<AdminCategroys> Admincat = _context.ADCC.ToList();
            SelectList selectListItems = new SelectList(Admincat, "Id", "Name", selected);
            ViewBag.Admincat = selectListItems;
        }

        [HttpGet]
        public IActionResult Create()
        {
            CreateAdmincat();
            CreateDepartment();
            return View();
        }

        [HttpPost]
        public IActionResult Create(AdminUser adminUser)
        {


            try
            {

                if (!ModelState.IsValid)
                {

                    return View(adminUser);
                }



                _context.AdminUsers.Add(adminUser);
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
            CreateAdmincat();
            CreateDepartment();
            var admin = _context.AdminUsers.Find(Id);
            return View(admin);
        }



        [HttpPost]
        public IActionResult Edit(AdminUser admin)
        {

            if (!ModelState.IsValid)
            {
                return View(admin);
            }

            _context.AdminUsers.Update(admin);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int Id)
        {
            CreateAdmincat();
            CreateDepartment();
          var admin = _context.AdminUsers.Find(Id);
            return View(admin);
        }



        [HttpPost]
        public IActionResult Delete(AdminUser admin)
        {
            _context.AdminUsers.Remove(admin);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }










    }
}
