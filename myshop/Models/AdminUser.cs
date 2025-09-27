using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace myshop.Models
{
    public class AdminUser
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string User { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }

        [ForeignKey("Departments")]
        public int? DepartmentId { get; set; }
        public Departments? Department { get; set; }

        [ForeignKey("AdminCategroys")]
        public int? AdminCategroyId { get; set; }
        public AdminCategroys? AdminCategroy { get; set; }
    }
}
