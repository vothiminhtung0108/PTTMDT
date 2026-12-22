# WEBSITE CỬA HÀNG PHIM – ASP.NET CORE MVC

## 1. Thông tin sinh viên

- Họ và tên: Võ Thị Minh Tùng
- MSSV: 89251020120
- Môn học: Phát triển thương mại điện tử
- Website: https://minhtung89251020120.somee.com

## 2. Giới thiệu

Website cửa hàng phim trực tuyến được xây dựng bằng ASP.NET Core MVC nhằm thực hành phát triển ứng dụng web, quản lý dữ liệu, xác thực người dùng và triển khai website trên hosting.

## 3. Công nghệ sử dụng

- ASP.NET Core MVC (.NET 10)
- C#
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- HTML, CSS, JavaScript, Bootstrap
- Somee Hosting
- Git và GitHub

## 4. Chức năng chính

- Hiển thị danh sách và thông tin chi tiết phim.
- Tìm kiếm và quản lý phim theo thể loại.
- Thêm, sửa, xóa phim.
- Tải lên và hiển thị hình ảnh phim.
- Kiểm tra tính hợp lệ của dữ liệu.
- Đăng ký, đăng nhập và đăng xuất.
- Quản lý giỏ hàng và hóa đơn.
- Gửi email.
- Giao diện hỗ trợ máy tính và điện thoại.

## 5. Cấu trúc thư mục

    ASP-CORE/
    ├── README.md
    ├── SourceCode/
    │   ├── Areas/
    │   ├── Controllers/
    │   ├── Data/
    │   ├── Extension/
    │   ├── Migrations/
    │   ├── Models/
    │   ├── Properties/
    │   ├── Validation/
    │   ├── Views/
    │   ├── wwwroot/
    │   ├── appsettings.example.json
    │   ├── appsettings.Development.json
    │   ├── Program.cs
    │   └── 89251020120_VoThiMinhTung.csproj
    └── Report/
        └── BaiTap_CaNhan_ASP_CORE_LMS.docx
      

## 6. Hướng dẫn cấu hình và chạy dự án

### Yêu cầu môi trường

- .NET SDK 10.0
- SQL Server
- Visual Studio hoặc Visual Studio Code

### Bước 1: Di chuyển vào thư mục mã nguồn

```bash
cd ASP-CORE/SourceCode
```

### Bước 2: Khôi phục các package

```bash
dotnet restore
```

### Bước 3: Cấu hình cơ sở dữ liệu và email

Sao chép file appsettings.example.json thành appsettings.json.

Thay thế các giá trị mẫu trong ConnectionStrings bằng thông tin kết nối SQL Server của người sử dụng.

Cấu hình Email.Address và Email.AppPassword nếu sử dụng chức năng gửi email.

### Bước 4: Cập nhật cơ sở dữ liệu

Cài đặt công cụ dotnet-ef nếu chưa có:

```bash
dotnet tool install --global dotnet-ef --version 10.0.0
```

Cập nhật cơ sở dữ liệu:

```bash
dotnet ef database update
```

### Bước 5: Chạy ứng dụng

```bash
dotnet run
```

Truy cập địa chỉ localhost được hiển thị trong Terminal.

## 7. Bảo mật thông tin

Thông tin đăng nhập SQL Server và Gmail App Password không được công khai trên GitHub.

File appsettings.example.json chỉ chứa cấu hình mẫu. File cấu hình thật và các thư mục build, publish được loại trừ thông qua .gitignore.

## 8. Triển khai website

Website được triển khai trên Somee Hosting:

https://minhtung89251020120.somee.com
