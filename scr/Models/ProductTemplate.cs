using System.ComponentModel.DataAnnotations;

namespace WebsiteBanLaptop.Models
{
    public class ProductTemplate
    {
        [Key]
        public int TemplateID { get; set; }

        [Required]
        [StringLength(100)]
        public string TemplateName { get; set; } = string.Empty; // Ví dụ: "Mẫu ASUS ROG"

        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string CPU { get; set; } = string.Empty;
        public string RAM { get; set; } = string.Empty;
        public string HardDrive { get; set; } = string.Empty;
        public string VGA { get; set; } = string.Empty;
        public string ScreenSize { get; set; } = string.Empty;
        public string ButtonColorClass { get; set; } = "btn-outline-primary"; // Lưu màu sắc nút (primary, success, dark, danger...)
    }
}