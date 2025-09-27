using Microsoft.EntityFrameworkCore;
using myshop.Models;
namespace myshop.Data
{



    public class MyshopDbContext : DbContext
    {



        public MyshopDbContext(DbContextOptions<MyshopDbContext>options ) : base(options)
        {
            
        }


        public DbSet<Categroys> Categroys { get; set; }
        public DbSet<Products> Product { get; set; }
        public DbSet<AdminUser> AdminUsers { get; set; }
        public DbSet<Departments> Departments { get; set; }

        public DbSet<AdminCategroys> ADCC { get; set; }















    }

}
