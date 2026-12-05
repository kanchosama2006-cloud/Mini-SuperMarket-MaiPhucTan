# Mini-SuperMarket-MaiPhucTan

**Môn học:** Lập trình Ứng dụng .NET Core  
**Bài thực hành:** Buổi 1 – Xây dựng Web API và kết nối WinForms  
**Sinh viên:** Mai Phúc Tân

## 1. Mô hình hệ thống

Ứng dụng quản lý siêu thị mini được xây dựng theo mô hình Client – Server, gồm hai project:

- **MiniSupermarket.API:** Cung cấp Web API quản lý nhóm hàng và khách hàng.
- **MiniSupermarket.WinForms:** Giao diện Windows Forms, sử dụng HttpClient để gửi và nhận dữ liệu JSON từ API.

Dữ liệu được lưu tạm trong bộ nhớ bằng danh sách In-Memory. Khi khởi động lại API, dữ liệu trở về danh sách mẫu ban đầu.

## 2. Công nghệ sử dụng

- Ngôn ngữ C#.
- .NET 8.0.
- ASP.NET Core Web API và Controllers.
- Windows Forms.
- HttpClient và System.Net.Http.Json.
- LINQ để tìm kiếm dữ liệu.
- Swagger UI để kiểm thử API.
- Visual Studio 2022.

## 3. Cấu trúc và chức năng

```text
Mini-SuperMarket-MaiPhucTan/
├── Mini-SuperMarket-MaiPhucTan.sln
├── MiniSupermarket.API/
│   ├── Models/
│   │   ├── Category.cs
│   │   └── Customer.cs
│   ├── Controllers/
│   │   ├── CategoriesController.cs
│   │   └── CustomersController.cs
│   ├── Properties/
│   │   └── launchSettings.json
│   └── Program.cs
├── MiniSupermarket.WinForms/
│   ├── Models/
│   │   ├── CategoryDto.cs
│   │   └── CustomerDto.cs
│   ├── ApiClient.cs
│   ├── Form1.cs
│   ├── FormCategoryManagement.cs
│   ├── FormCategoryManagement.Designer.cs
│   ├── FormCustomerManagement.cs
│   ├── FormCustomerManagement.Designer.cs
│   └── Program.cs
└── README.md
```

### Quản lý nhóm hàng

- Hiển thị danh sách nhóm hàng.
- Thêm nhóm hàng.
- Cập nhật tên và mô tả nhóm hàng.
- Xóa nhóm hàng có xác nhận.
- Tìm kiếm theo tên nhóm hàng.
- Kiểm tra tên nhóm hàng không được để trống.

### Quản lý khách hàng

- Hiển thị danh sách khách hàng.
- Thêm, cập nhật và xóa khách hàng.
- Tìm kiếm theo tên hoặc số điện thoại.
- Kiểm tra tên và số điện thoại không được để trống.
- Kiểm tra số điện thoại trùng.
- Quản lý địa chỉ, điểm tích lũy và hạng thành viên: Chuẩn, Bạc, Vàng, Bạch Kim.

## 4. Hướng dẫn chạy và kiểm thử

### Chuẩn bị

Cài .NET 8 SDK và Visual Studio 2022 với hai workload:

- ASP.NET and web development.
- .NET desktop development.

### Chạy chương trình

1. Mở `Mini-SuperMarket-MaiPhucTan.sln`.
2. Chọn **Build → Build Solution** để khôi phục các gói và biên dịch.
3. Đặt **MiniSupermarket.API** làm Startup Project rồi nhấn **F5**.
4. Xem địa chỉ API tại dòng **Now listening on** trong cửa sổ chạy.
5. Mở Swagger. Với cấu hình hiện tại, địa chỉ là:

```text
http://localhost:5000/swagger
```

6. Kiểm tra `BaseAddress` trong `MiniSupermarket.WinForms/ApiClient.cs` khớp với cổng API:

```csharp
BaseAddress = new Uri("http://localhost:5000/api/"),
```

7. Giữ API đang chạy, nhấp phải **MiniSupermarket.WinForms → Debug → Start New Instance**.
8. Chọn **Quản lý nhóm hàng** hoặc **Quản lý khách hàng**.

Nếu API chạy ở cổng khác, thay số cổng trong `BaseAddress` cho phù hợp.

### Kiểm thử API bằng Swagger

Chọn endpoint, nhấn **Try it out**, nhập dữ liệu và nhấn **Execute**.

Thực hiện cho cả Categories và Customers:

- GET: lấy danh sách và chi tiết theo mã.
- POST: thêm bản ghi mới.
- PUT: cập nhật bản ghi.
- DELETE: xóa bản ghi.
- GET `/search`: tìm kiếm theo từ khóa.

Kiểm tra thêm khách hàng trùng số điện thoại phải nhận **409 Conflict**; dữ liệu bắt buộc bị trống trả **400 Bad Request**; mã không tồn tại trả **404 Not Found**.

### Kiểm thử giao diện WinForms

- Mở form và kiểm tra dữ liệu hiển thị trên bảng.
- Nhập thông tin rồi nhấn **Thêm**.
- Chọn một dòng, thay đổi thông tin rồi nhấn **Cập nhật**.
- Chọn dòng, nhấn **Xóa** và xác nhận.
- Nhập từ khóa rồi nhấn **Tìm kiếm**.
- Nhấn **Tải lại** để hiển thị toàn bộ danh sách.
- Thử thêm khách hàng trùng số điện thoại để kiểm tra thông báo lỗi.

## 5. Tác giả

**Họ tên sinh viên:** Mai Phúc Tân  Mssv 2124110147
**Tên solution:** Mini-SuperMarket-MaiPhucTan
