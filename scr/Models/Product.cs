using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebsiteBanLaptop.Models
{
    public class Product
    {
        [Key]
        public int ProductID { get; set; }

        public string ProductName { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public int Quantity { get; set; }
        public string ImageURL { get; set; } = "default_laptop.png";
        public string? CPU { get; set; }
        public string? RAM { get; set; }
        public string? HardDrive { get; set; }
        public string? VGA { get; set; }
        public string? ScreenSize { get; set; }
        public int CategoryID { get; set; }
    }

    // BẢNG ĐƠN HÀNG MỚI ĐỂ LƯU SỐ ĐIỆN THOẠI KHÁCH (GIỮ NGUYÊN)
    public class Order
    {
        [Key]
        public int OrderID { get; set; }
        public string CustomerPhone { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Đang chờ duyệt giao hàng";
        public string ProductDetails { get; set; } = string.Empty;
    }
}