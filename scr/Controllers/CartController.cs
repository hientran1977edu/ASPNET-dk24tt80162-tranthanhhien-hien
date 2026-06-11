using Microsoft.AspNetCore.Mvc;
using WebsiteBanLaptop.Data;
using WebsiteBanLaptop.Models;
using WebsiteBanLaptop.Helpers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace WebsiteBanLaptop.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. XEM GIỎ HÀNG
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
            ViewBag.Total = cart.Sum(item => item.Price * item.Quantity);
            return View(cart);
        }

        // 2. THÊM VÀO GIỎ
        public IActionResult AddToCart(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
            var cartItem = cart.FirstOrDefault(p => p.ProductID == id);

            if (cartItem == null)
            {
                cart.Add(new CartItem { ProductID = product.ProductID, ProductName = product.ProductName, Price = product.Price, ImageURL = product.ImageURL, Quantity = 1 });
            }
            else
            {
                cartItem.Quantity++;
            }

            HttpContext.Session.SetObjectAsJson("Cart", cart);
            return RedirectToAction("Index");
        }

        // 3. CẬP NHẬT SỐ LƯỢNG
        public IActionResult UpdateQuantity(int id, int quantity)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
            var cartItem = cart.FirstOrDefault(p => p.ProductID == id);
            if (cartItem != null)
            {
                if (quantity <= 0) cart.Remove(cartItem);
                else cartItem.Quantity = quantity;
            }
            HttpContext.Session.SetObjectAsJson("Cart", cart);
            return RedirectToAction("Index");
        }

        // 4. XÓA KHỎI GIỎ
        public IActionResult RemoveFromCart(int id)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
            var cartItem = cart.FirstOrDefault(p => p.ProductID == id);
            if (cartItem != null)
            {
                cart.Remove(cartItem);
            }
            HttpContext.Session.SetObjectAsJson("Cart", cart);
            return RedirectToAction("Index");
        }

        // 5. XÓA SẠCH TOÀN BỘ GIỎ HÀNG (RESET)
        public IActionResult ClearCart()
        {
            HttpContext.Session.Remove("Cart");
            return RedirectToAction("Index");
        }

        // 6. XỬ LÝ ĐẶT HÀNG VÀ LƯU VÀO DATABASE
        [HttpPost]
        public async Task<IActionResult> Checkout(string phoneNumber)
        {
            if (string.IsNullOrEmpty(phoneNumber))
            {
                TempData["Error"] = "Vui lòng nhập số điện thoại để nhận hàng!";
                return RedirectToAction("Index");
            }

            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
            if (!cart.Any()) return RedirectToAction("Index");

            string details = string.Join(", ", cart.Select(c => $"{c.ProductName} (SL: {c.Quantity})"));
            decimal total = cart.Sum(item => item.Price * item.Quantity);

            var order = new Order
            {
                CustomerPhone = phoneNumber,
                OrderDate = DateTime.Now,
                TotalAmount = total,
                Status = "Đang chờ duyệt giao hàng",
                ProductDetails = details
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            HttpContext.Session.SetString("LastPhone", phoneNumber);
            HttpContext.Session.Remove("Cart");

            return RedirectToAction("OrderSuccess");
        }

        // 7. TRANG CHÚC MỪNG ĐẶT HÀNG THÀNH CÔNG
        public IActionResult OrderSuccess()
        {
            ViewBag.Phone = HttpContext.Session.GetString("LastPhone") ?? "Chưa rõ";
            return View();
        }

        // 8. TRANG ADMIN XEM DANH SÁCH ĐƠN HÀNG
        public async Task<IActionResult> ManageOrders()
        {
            if (HttpContext.Session.GetString("AdminRole") != "IsAdmin") return RedirectToAction("LoginAdmin", "Products");

            var orders = await _context.Orders.OrderByDescending(o => o.OrderDate).ToListAsync();
            return View(orders);
        }

        // 9. THÊM MỚI: XÁC NHẬN ĐÃ GIAO HÀNG THÀNH CÔNG
        public async Task<IActionResult> CompleteOrder(int id)
        {
            if (HttpContext.Session.GetString("AdminRole") != "IsAdmin") return RedirectToAction("LoginAdmin", "Products");

            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                order.Status = "Giao hàng thành công";
                _context.Orders.Update(order);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(ManageOrders));
        }

        // 10. THÊM MỚI: XÓA ĐƠN HÀNG VĨNH VIỄN KHỎI DATABASE
        public async Task<IActionResult> DeleteOrder(int id)
        {
            if (HttpContext.Session.GetString("AdminRole") != "IsAdmin") return RedirectToAction("LoginAdmin", "Products");

            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(ManageOrders));
        }
    }

    public class CartItem
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImageURL { get; set; } = "default_laptop.png";
        public int Quantity { get; set; }
    }
}