using Microsoft.EntityFrameworkCore;
using WebsiteBanLaptop.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Cấu hình DbContext kết nối SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllersWithViews();

// 2. KÍCH HOẠT DỊCH VỤ COOKIE VÀ SESSION ĐỂ LÀM BẢO MẬT
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20); // Sau 20 phút không làm gì sẽ tự khóa
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Cung cấp dịch vụ truy cập HttpContext trong View để kiểm tra trạng thái đăng nhập
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

// 3. BẮT BUỘC PHẢI CHẠY SESSION TRƯỚC AUTHORIZATION
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Products}/{action=Index}/{id?}");

// ĐOẠN CODE TỰ ĐỘNG KHỞI TẠO HỆ THỐNG KHI GIÁO VIÊN MỞ WEB
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<WebsiteBanLaptop.Data.ApplicationDbContext>();

        // 1. Ép tự động tạo database và bảng nếu chưa có (bao gồm cả bảng ProductTemplates)
        context.Database.EnsureCreated();

        // 2. Tự động nạp danh mục nếu bảng Categories đang trống trơn
        if (!context.Categories.Any())
        {
            context.Categories.AddRange(
                new WebsiteBanLaptop.Models.Category { CategoryName = "Văn phòng, Học tập" },
                new WebsiteBanLaptop.Models.Category { CategoryName = "Laptop Gaming" },
                new WebsiteBanLaptop.Models.Category { CategoryName = "Đồ họa, Kỹ thuật" }
            );
            context.SaveChanges(); // Lưu 3 danh mục này xuống SQL Server
        }

        // 3. TỰ ĐỘNG NẠP MẪU LAPTOP VÀO BẢNG PRODUCTTEMPLATES NẾU ĐANG TRỐNG
        if (!context.ProductTemplates.Any())
        {
            context.ProductTemplates.AddRange(
                new WebsiteBanLaptop.Models.ProductTemplate
                {
                    TemplateName = "Mẫu ASUS ROG",
                    ProductName = "ASUS ROG Strix G16 G614JV",
                    Price = 34990000,
                    CPU = "Intel Core i7 13650HX (14 nhân, 20 luồng)",
                    RAM = "16GB DDR5 4800MHz",
                    HardDrive = "SSD 512GB PCIe 4.0 NVMe",
                    VGA = "NVIDIA GeForce RTX 4060 8GB GDDR6",
                    ScreenSize = "16.0 inch, WUXGA (1920 x 1200) IPS, 165Hz",
                    ButtonColorClass = "btn-outline-primary"
                },
                new WebsiteBanLaptop.Models.ProductTemplate
                {
                    TemplateName = "Mẫu Dell XPS",
                    ProductName = "Dell XPS 13 9340 (2024)",
                    Price = 41500000,
                    CPU = "Intel Core Ultra 7 155H (Tích hợp AI)",
                    RAM = "16GB LPDDR5x 7467MHz",
                    HardDrive = "SSD 512GB M.2 PCIe NVMe",
                    VGA = "Intel Arc Graphics (Onboard cao cấp)",
                    ScreenSize = "13.4 inch FHD+ (1920 x 1200) IPS, Anti-Glare",
                    ButtonColorClass = "btn-outline-success"
                },
                new WebsiteBanLaptop.Models.ProductTemplate
                {
                    TemplateName = "Mẫu MacBook Pro",
                    ProductName = "Apple MacBook Pro 14 inch M3",
                    Price = 39990000,
                    CPU = "Apple M3 Chip (8-core CPU)",
                    RAM = "16GB Unified Memory",
                    HardDrive = "SSD 512GB Apple Siêu tốc",
                    VGA = "10-core GPU (Xử lý đồ họa chuyên nghiệp)",
                    ScreenSize = "14.2 inch Liquid Retina XDR (3024 x 1964), 120Hz",
                    ButtonColorClass = "btn-outline-dark"
                }
            );
            context.SaveChanges(); // Lưu dữ liệu mẫu xuống SQL Server
        }
    }
    catch (Exception)
    {
        // Bỏ qua lỗi phụ nếu có để không làm sập ứng dụng
    }
}

app.Run();