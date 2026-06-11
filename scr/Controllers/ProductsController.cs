using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebsiteBanLaptop.Data;
using WebsiteBanLaptop.Models;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace WebsiteBanLaptop.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductsController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // 1. TRANG CHỦ
        public IActionResult Index(string searchString, int? categoryId, string priceRange, string brand)
        {
            // 1. Lấy toàn bộ danh sách sản phẩm từ CSDL lên trước
            var products = _context.Products.AsQueryable();

            // 2. LỌC THEO HÃNG SẢN XUẤT (Brand) - Tách từ chữ đầu tiên của ProductName
            if (!string.IsNullOrEmpty(brand))
            {
                products = products.Where(p => p.ProductName.StartsWith(brand));
            }

            // 3. Lọc theo từ khóa tìm kiếm bổ sung (nếu có nhập)
            if (!string.IsNullOrEmpty(searchString))
            {
                products = products.Where(p => p.ProductName.Contains(searchString));
            }

            // 4. Lọc theo Nhóm nhu cầu sử dụng (CategoryID)
            if (categoryId.HasValue)
            {
                products = products.Where(p => p.CategoryID == categoryId.Value);
            }

            // 5. Lọc theo Mức giá ngân sách
            if (!string.IsNullOrEmpty(priceRange))
            {
                switch (priceRange)
                {
                    case "Duoi15":
                        products = products.Where(p => p.Price < 15000000);
                        break;
                    case "15To25":
                        products = products.Where(p => p.Price >= 15000000 && p.Price <= 25000000);
                        break;
                    case "Tren25":
                        products = products.Where(p => p.Price > 25000000);
                        break;
                }
            }

            // Gửi danh sách Danh mục sang View
            ViewBag.Categories = _context.Categories.ToList();

            // TỰ ĐỘNG QUÉT TOÀN BỘ DATA ĐỂ TRÍCH XUẤT RA DANH SÁCH CÁC HÃNG ĐANG CÓ
            var allProducts = _context.Products.ToList();
            var brandList = allProducts
                .Select(p => p.ProductName.Split(' ')[0]) // Lấy chữ đầu tiên (Ví dụ: "ASUS", "Dell")
                .Distinct() // Loại bỏ các tên trùng lặp
                .Where(b => !string.IsNullOrEmpty(b))
                .ToList();

            ViewBag.Brands = brandList;

            return View(products.ToList());
        }

        // 2. CHI TIẾT
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var product = await _context.Products.FirstOrDefaultAsync(m => m.ProductID == id);
            if (product == null) return NotFound();
            return View(product);
        }

        // 3. ĐĂNG NHẬP ADMIN
        [HttpGet] public IActionResult LoginAdmin() => View();
        [HttpPost]
        public IActionResult LoginAdmin(string username, string password)
        {
            if (username == "admin" && password == "123456")
            {
                HttpContext.Session.SetString("AdminRole", "IsAdmin");
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Error = "Sai tài khoản hoặc mật khẩu!";
            return View();
        }
        public IActionResult LogoutAdmin() { HttpContext.Session.Remove("AdminRole"); return RedirectToAction(nameof(Index)); }

        // 4. THÊM MỚI (ĐÃ ĐỘNG HÓA BỘ MẪU CẤU HÌNH)
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("AdminRole") != "IsAdmin") return RedirectToAction(nameof(LoginAdmin));

            // ĐỘNG HÓA: Bốc toàn bộ các bộ nút nhập nhanh từ SQL Server lên để nạp ra View
            ViewBag.Templates = _context.ProductTemplates.ToList();

            ViewBag.CategoryID = new SelectList(_context.Categories, "CategoryID", "CategoryName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile imageFile)
        {
            if (imageFile != null && imageFile.Length > 0)
            {
                string imagesFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(imageFile.FileName);
                string filePath = Path.Combine(imagesFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create)) { await imageFile.CopyToAsync(fileStream); }
                product.ImageURL = uniqueFileName;
            }
            else { product.ImageURL = "default_laptop.png"; }

            _context.Add(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // 5. GIAO DIỆN SỬA (GET)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        // 6. XỬ LÝ SỬA (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product, IFormFile imageFile, string currentImage)
        {
            if (id != product.ProductID) return NotFound();

            try
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    string imagesFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(imageFile.FileName);
                    string filePath = Path.Combine(imagesFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create)) { await imageFile.CopyToAsync(fileStream); }
                    product.ImageURL = uniqueFileName;
                }
                else
                {
                    product.ImageURL = currentImage;
                }

                _context.Entry(product).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Products.Any(e => e.ProductID == product.ProductID)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }

        // 7. XÓA
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var product = await _context.Products.FirstOrDefaultAsync(m => m.ProductID == id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null) _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}