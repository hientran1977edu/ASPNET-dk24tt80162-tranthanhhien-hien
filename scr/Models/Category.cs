using System.ComponentModel.DataAnnotations;

namespace WebsiteBanLaptop.Models
{
    public class Category
    {
        [Key]
        public int CategoryID { get; set; }
        [Required]
        public string CategoryName { get; set; }
        public string? Description { get; set; }
        // Một danh mục có nhiều sản phẩm
        public ICollection<Product>? Products { get; set; }
    }
}