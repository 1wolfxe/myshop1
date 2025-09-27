namespace myshop.Models
{
    public class AdminCategroys
    {

        public int Id { get; set; }
        public string Name { get; set; }

        public string? Description { get; set; }
        public ICollection<AdminUser>? AdminUsers { get; set; }

    }
}
