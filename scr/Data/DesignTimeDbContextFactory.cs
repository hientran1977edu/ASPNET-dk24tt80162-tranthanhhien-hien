using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using WebsiteBanLaptop.Data;

namespace WebsiteBanLaptop.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

            // Ép thẳng chuỗi kết nối vào đây cho bộ sinh code đọc trực tiếp
            optionsBuilder.UseSqlServer("Server=.;Database=WebsiteBanLaptopDB;Trusted_Connection=True;TrustServerCertificate=True;");

            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}