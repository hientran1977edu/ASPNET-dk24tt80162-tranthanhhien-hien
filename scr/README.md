# ĐỒ ÁN WEBSITE BÁN LAPTOP (ASP.NET CORE MVC)
Dự án của em tuân thủ đúng yêu cầu sử dụng hệ quản trị cơ sở dữ liệu Microsoft SQL Server. Để thuận tiện cho Thầy/Cô khi chấm bài không phải cài đặt cấu hình database thủ công, em đã cấu hình dự án chạy trên phân vùng SQL Server Express LocalDB (tích hợp sẵn trong Visual Studio). Cơ sở dữ liệu và dữ liệu mẫu sẽ tự động sinh trực tiếp vào SQL Server của máy Thầy/Cô khi bấm chạy dự án.
## Hướng dẫn
1. **Mở dự án:** Thầy/Cô chỉ cần tải file ZIP về, giải nén và mở file `WebsiteBanLaptop.sln` bằng Visual Studio.
2. **Khởi chạy:** Nhấn `Ctrl + F5` để chạy dự án. Hệ thống sử dụng chuỗi kết nối `(localdb)\\mssqllocaldb` kết hợp tính năng `EnsureCreated()`, cơ sở dữ liệu động cùng dữ liệu mẫu (Danh mục, bộ nút nhập nhanh Template) sẽ tự động được khởi tạo hoàn toàn tự động trong SQL Server Local của Thầy/Cô.
3. **Tài khoản Admin đăng nhập:** `admin` / Mật khẩu: `123456`.