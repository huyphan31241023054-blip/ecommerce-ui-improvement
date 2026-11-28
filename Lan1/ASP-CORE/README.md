# Cửa hàng phim ASP.NET Core MVC

Phan Nhật Huy · MSSV 31241023054 · Lớp EE002.

Bài thực hành xây dựng cửa hàng phim bằng ASP.NET Core MVC trên .NET 10. Website quản lý phim, thể loại, hình ảnh và đơn hàng theo tài liệu học phần Phát triển ứng dụng TMĐT. Dữ liệu sản phẩm được soạn cho mục đích thực hành.

## Công nghệ

- ASP.NET Core MVC và Razor Views trên .NET 10.
- ASP.NET Core Identity cho tài khoản.
- Entity Framework Core 10 và SQL Server cho dữ liệu.
- Session cho giỏ hàng, Bootstrap cho bố cục thích ứng.
- SMTP Gmail khi môi trường chạy đã cấu hình tài khoản và App Password.

## Cấu trúc

```text
ASP-CORE/
  README.md
  SourceCode/
    31241023054_PhanNhatHuy/
      Controllers/
      Models/
      Data/
      Validation/
      Extension/
      Views/
      wwwroot/
  Report/
    BaiTap_CaNhan_ASP_CORE_LMS.docx
    images/
```

## Chức năng

- Quản lý phim và thể loại qua các trang danh sách, chi tiết, tạo, sửa và xóa.
- Kiểm tra tên, ngày phát hành, giá, xếp hạng và thể loại.
- Tải ảnh lên thư mục `wwwroot/images`, lưu đường dẫn trong cơ sở dữ liệu.
- Thêm sản phẩm vào giỏ, đổi số lượng, xóa và tính tổng.
- Nhập thông tin giao hàng, lưu hóa đơn cùng chi tiết và hiển thị xác nhận.

## Khôi phục và chạy

Máy chạy cần .NET 10 SDK và SQL Server 2022 LocalDB. Bản kiểm tra dùng SDK 10.0.404 và cơ sở dữ liệu `HuyFilm31241023054` tại `(localdb)\mssqllocaldb`. Cấu hình mặc định dùng Windows Authentication nên không cần mật khẩu SQL. Mở thư mục dự án trong VS Code rồi chạy các lệnh tại thư mục đó.

```powershell
dotnet --version
dotnet restore
dotnet build
dotnet tool restore
dotnet ef database update
dotnet run --launch-profile http
```

Lệnh `dotnet ef database update` áp dụng lần lượt 4 migration trong thư mục `Migrations`, đúng trình tự của tài liệu: `InitialCreate` (bảng Identity), `Movie` (Genres, Movies), `HoaDon` (HoaDons, ChiTietHoaDons) và `Shipping` (ShippingDetails). Có thể chạy HTTPS bằng `dotnet run --launch-profile https` sau khi đã chạy `dotnet dev-certs https --trust`.

Nếu dùng SQL Server khác, thiết lập `ConnectionStrings:DefaultConnection` bằng .NET User Secrets hoặc biến môi trường `ConnectionStrings__DefaultConnection`. Với Somee, lấy đúng server, tên cơ sở dữ liệu, tài khoản từ bảng điều khiển của chính bạn và bổ sung `TrustServerCertificate=True` theo tài liệu bài tập.

```powershell


# Cấu hình tùy chọn khi đổi sang SQL Server khác.
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<chuỗi kết nối SQL Server của bạn>"
dotnet ef database update
dotnet run --no-launch-profile --urls http://localhost:5288
```

Bản chạy trên máy đã kiểm tra dùng HTTP ở localhost nên không cần tin cậy chứng chỉ HTTPS. Nếu terminal chưa nhận lệnh `dotnet`, mở terminal mới sau khi cài SDK. Có thể tạm thêm `$env:LOCALAPPDATA\Microsoft\dotnet` vào PATH của terminal. Mở địa chỉ được in sau dòng `Now listening on` trong terminal. Trang sản phẩm dùng route `/Movies`, trang thể loại dùng `/Genres`.

Sau migration, có thể tạo thể loại/phim qua giao diện. File `Data/SampleCatalog.sql` khôi phục 3 thể loại và 5 phim hư cấu của bài thực hành nếu chạy bằng công cụ SQL Server trên cơ sở dữ liệu này. File chỉ chứa dữ liệu mẫu.

## Kết quả kiểm tra local

Bản Debug và Release build với 0 cảnh báo và 0 lỗi, publish thành công. Đã kiểm tra CRUD, upload, chặn ảnh sai định dạng, chặn xóa thể loại còn phim và phim đã có trong đơn, tài khoản, giỏ hàng (thêm, đổi số lượng, xóa, tính tổng) và Checkout lưu đơn trên SQL Server. Bốn migration đã được chạy thử trên cơ sở dữ liệu trống. Email xác nhận đơn hàng đã gửi thành công qua Gmail (App Password lưu bằng user-secrets).

## Triển khai

Website đã triển khai trên Somee tại http://huyfilm31241023054.somee.com, dùng cơ sở dữ liệu SQL Server 2025 Express trên Somee. Bản publish được thu gọn còn khoảng 53 MB (gói free giới hạn 150 MB): file `.csproj` chỉ giữ tài nguyên tiếng Anh, chỉ tham chiếu EF Core Design và công cụ scaffold ở cấu hình Debug, và bỏ thư viện native Linux/macOS khỏi bản publish.

## Cấu hình email

Để gửi xác nhận qua Gmail, cấu hình `Email:Address` và `Email:AppPassword` tại môi trường chạy. App Password cần được tạo bằng chính tài khoản gửi thư. Thông tin đơn hàng được lưu trước bước gửi email, vì vậy kết quả nhận email cần được kiểm tra riêng.

```powershell
dotnet user-secrets set "Email:Address" "<email gửi của bạn>"
dotnet user-secrets set "Email:AppPassword" "<App Password>"
```

## Publish

```powershell
dotnet publish -c Release -o ./publish
```

Khi đưa lên hosting IIS, nén nội dung bên trong `publish` để `web.config` nằm tại gốc ZIP. Cấu hình kết nối thật và thông tin SMTP nằm tại môi trường hosting của bạn. Chỉ đưa mã nguồn, cấu hình mẫu và minh chứng đã kiểm tra vào repository.

## Repository học phần

[Repository của Phan Nhật Huy](https://github.com/huyphan31241023054-blip/ecommerce-ui-improvement).

Bài cần đặt trong thư mục `ASP-CORE` ở repository này. Báo cáo ghi lại kết quả chạy thực tế và trạng thái triển khai tại thời điểm kiểm tra.


