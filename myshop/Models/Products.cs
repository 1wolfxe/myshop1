using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace myshop.Models
{
    public class Products
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string Price { get; set; }
        [ForeignKey("Categroys")]
        public int? CategroyId { get; set; }
        public Categroys? Categroy { get; set; }


    }
}
