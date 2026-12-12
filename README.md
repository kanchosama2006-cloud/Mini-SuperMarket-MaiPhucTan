# Mini-SuperMarket-MaiPhucTan — Buổi 3

Sinh viên: **Mai Phúc Tân**. Chủ đề: **Organic Farm**. Nhánh thực hành: `Buoi3`.

## Phạm vi

Thay danh sách RAM của Categories và Customers bằng SQL Server qua EF Core Code-First, truy vấn LINQ bất đồng bộ. Giữ nguyên .NET 8, JWT và toàn bộ giao diện WinForms Buổi 2. Product chỉ là thực thể cùng quan hệ khóa ngoại phục vụ bài Buổi 3; chưa có API hoặc màn hình quản lý sản phẩm của buổi tiếp theo.

## Công nghệ và dữ liệu

- ASP.NET Core Web API `net8.0`, Windows Forms `net8.0-windows`.
- EF Core SqlServer, Tools và Design `8.0.22`.
- SQL Server: `.\SQLEXPRESS`, database: `MaiPhucTanOrganicFarmDb`, Windows Authentication.
- Bảng Categories: khóa chính IDENTITY, tên `nvarchar(100)`, mô tả `nvarchar(255)`.
- Bảng Products: IDENTITY, Barcode `nvarchar(50)`, ProductName `nvarchar(150)`, Price `decimal(18,2)`, StockQuantity, CategoryId. Quan hệ Categories 1–N Products; chặn xóa danh mục đang có sản phẩm.
- Bảng Customers: IDENTITY, CustomerName `nvarchar(100)`, PhoneNumber `varchar(15)` bắt buộc và duy nhất, Address `nvarchar(200)` tùy chọn, RewardPoints mặc định `0`, MembershipRank `nvarchar(50)` mặc định `Chuẩn`.

15 danh mục mẫu: Rau ăn lá hữu cơ; Rau ăn củ hữu cơ; Rau ăn quả hữu cơ; Trái cây hữu cơ; Nấm sạch; Gạo hữu cơ; Ngũ cốc và các loại đậu; Hạt dinh dưỡng; Thịt sạch; Gia cầm và trứng; Thủy hải sản; Sữa và sản phẩm từ sữa; Gia vị hữu cơ; Dầu ăn và mật ong; Đồ uống hữu cơ.

| Khách hàng | Số điện thoại | Hạng | Điểm |
| --- | --- | --- | ---: |
| Nguyễn Văn A | 0901122334 | Vàng | 150 |
| Trần Thị B | 0918877665 | Bạc | 50 |
| Lê Văn C | 0983344556 | Chuẩn | 10 |

## Migration và cách chạy

Chuỗi kết nối trong `MiniSupermarket.API/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=MaiPhucTanOrganicFarmDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

SQL Express phải đang chạy và tài khoản Windows chạy API/migration phải có quyền truy cập database (và tạo database ở lần đầu). Không cần tài khoản SQL `sa`.

Hai migration đã có sẵn trong mã nguồn, chạy đúng thứ tự:

1. `20261212023849_InitialCreateDatabase`: Categories, Products và 15 danh mục Organic Farm.
2. `20261212023947_AddCustomersTable`: Customers, giá trị mặc định, unique index điện thoại và 3 khách hàng.

Từ thư mục gốc dự án, với .NET 8 SDK trở lên:

```powershell
dotnet restore .\Mini-SuperMarket-MaiPhucTan.sln
dotnet build .\Mini-SuperMarket-MaiPhucTan.sln --configuration Release
```

Trong Visual Studio, mở `.sln`, chọn **MiniSupermarket.API** làm Default project của Package Manager Console rồi chạy:

```powershell
Update-Database
```

Hoặc dùng CLI (nếu chưa cài `dotnet-ef`, cài công cụ phiên bản tương ứng):

```powershell
dotnet tool install --global dotnet-ef --version 8.0.22
dotnet ef database update --project .\MiniSupermarket.API
dotnet ef migrations list --project .\MiniSupermarket.API
dotnet run --project .\MiniSupermarket.API --launch-profile http
```

Không tạo lại migration đã có khi chỉ cần chạy ứng dụng. Tệp `.slnx` cũng chứa đủ hai project và có thể build bằng SDK hỗ trợ định dạng này; `.sln` dùng được với Visual Studio 2022/.NET 8.

API và Swagger: `http://localhost:5000/swagger`. Địa chỉ WinForms trong `ApiClient.cs` vẫn là `http://localhost:5000/api/`.

Giữ API chạy, mở client:

```powershell
dotnet run --project .\MiniSupermarket.WinForms
```

## JWT và phân quyền

Tài khoản mẫu Buổi 2 được giữ nguyên: `admin / 123456` (Admin), `cashier / 123456` (Cashier). Đăng nhập tại `POST /api/auth/login`, lấy `token`, bấm **Authorize** trong Swagger và nhập JWT.

| Chức năng | Admin | Cashier |
| --- | --- | --- |
| Đọc và tìm Categories | Có | Có |
| Thêm/sửa/xóa Categories | Có | Không; API trả 403, WinForms khóa nút |
| `categories/admin-dashboard` | Có | Không; 403 |
| `categories/staff-pos` | Có | Có |
| CRUD và tìm Customers | Có | Có |

Categories và Customers yêu cầu JWT; thiếu hoặc sai token trả 401. Cơ chế phát JWT và tài khoản mẫu trong AuthController không thay đổi. API áp dụng quyền ghi Categories tương ứng với các nút đã khóa cho Cashier trong giao diện Buổi 2.

## Các endpoint

Áp dụng cho cả `/api/categories` và `/api/customers`:

- `GET /`: lấy danh sách từ SQL Server.
- `GET /{id}`: lấy chi tiết, không có trả 404.
- `GET /search?keyword=...`: tìm theo tên danh mục; khách hàng tìm theo tên hoặc điện thoại. Từ khóa rỗng trả 400.
- `POST /`: thêm mới, SQL Server tự sinh ID, trả 201 và Location.
- `PUT /{id}`: cập nhật, trả 204; không có trả 404.
- `DELETE /{id}`: xóa, trả 204; không có trả 404.

Dữ liệu bắt buộc trống, vượt độ dài hoặc điểm âm trả 400. Điện thoại khách hàng trùng trả 409; unique index bảo vệ cả khi có yêu cầu đồng thời. Danh mục đang có sản phẩm trả 409 khi xóa.

## Kiểm thử thực tế ngày 12/12/2026

- Build solution Release: **0 lỗi, 0 cảnh báo**, gồm API và WinForms.
- Chạy migration thành công trên `.\SQLEXPRESS` bằng Windows Authentication. Có đúng hai dòng trong `__EFMigrationsHistory`; model khớp snapshot.
- **44 kiểm tra tự động đạt** trên API đang chạy và SQL Server thật: dữ liệu mẫu, bảng Products, JWT, đăng nhập sai, quyền Admin/Cashier, CRUD hai phân hệ, IDENTITY, tìm tên tiếng Việt/điện thoại, validation, trùng điện thoại, đối chiếu SQL trực tiếp và tồn tại dữ liệu sau restart API.
- Kiểm thử trực tiếp các form WinForms gốc bằng tài khoản Admin: tải dữ liệu, thêm, chọn dòng, cập nhật, tìm kiếm, xóa có xác nhận và tải lại đều thành công cho Categories và Customers.
- Đã tắt cả client và API, mở lại và xác nhận danh mục/khách hàng vừa tạo cùng nội dung cập nhật vẫn còn.
- Phiên Cashier: form Categories tải được dữ liệu; ba nút Thêm/Cập nhật/Xóa bị vô hiệu hóa. API cũng trả 403 cho ba thao tác ghi.
- Phiên kiểm thử giao diện dùng một test fixture ngoài repository, gọi dịch vụ đăng nhập sẵn có rồi mở nguyên các form. Không tự động nhập vào hộp đăng nhập; bước bấm đăng nhập trên màn hình FormLogin chưa được kiểm thử trực tiếp.
- Đã xóa các bản ghi thử nghiệm; giữ lại **15 Categories, 3 Customers, 0 Products**. ID tiếp theo có thể lớn hơn 16/4 vì SQL IDENTITY đã cấp mã cho các bản ghi thử rồi xóa.

Bài thực hành Buổi 3 được thực hiện trên nhánh `Buoi3`; giữ nguyên các nhánh `master` và `Buoi2`.

## Tác giả

**Họ tên sinh viên:** Mai Phúc Tân  Mssv 2124110147
**Tên solution:** Mini-SuperMarket-MaiPhucTan
