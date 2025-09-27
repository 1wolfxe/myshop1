using System.ComponentModel.DataAnnotations;

namespace myshop.Models
{
    public class Categroys
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
       public ICollection<Products>? Products { get; set; }

    }
}
