using Microsoft.AspNetCore.Mvc;
using myshop.Data;
using myshop.Dtos;

namespace myshop.Controllers
{
    public class AccountController : Controller
    {

        private readonly MyshopDbContext _context;
        public AccountController(MyshopDbContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(AdminDto adminDto)
        {
            var adminUser = _context.AdminUsers
                .FirstOrDefault(u => u.Email == adminDto.Email && u.Password == adminDto.Password);
            if (adminUser != null)
            {
                HttpContext.Session.SetString("Email", adminUser.Email);
                return RedirectToAction("Index", "Home");
            }
                return View();
        }
    }
}
