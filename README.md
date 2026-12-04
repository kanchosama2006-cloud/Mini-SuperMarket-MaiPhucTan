# Mini-SuperMarket-MaiPhucTan

Sinh viên: MaiPhucTan. Bài thực hành chương 1 – Lập trình Ứng dụng .NET Core.

## Phạm vi

Solution C# gồm hai project .NET 8:
- `MiniSupermarket.API`: ASP.NET Core Web API dùng Controllers, LINQ, Swagger và danh sách In-Memory.
- `MiniSupermarket.WinForms`: Windows Forms gọi API bằng HttpClient và System.Net.Http.Json.

Nhóm hàng: hiển thị, thêm, cập nhật, xóa, tìm theo tên. Khách hàng: hiển thị, thêm, cập nhật, xóa, tìm theo tên hoặc số điện thoại; kiểm tra trùng số điện thoại. Khách hàng có địa chỉ, điểm tích lũy và hạng Chuẩn/Bạc/Vàng/Bạch Kim. Điểm và hạng được nhập trực tiếp, không tự tính. Mỗi phân hệ có 5 bản ghi mẫu theo bài thực hành. Không có cơ sở dữ liệu; dữ liệu trở về mẫu sau khi khởi động lại API.

## Môi trường

Windows 10/11, .NET 8 SDK; Visual Studio 2022 có workload **ASP.NET and web development** và **.NET desktop development**. Cần Internet khi restore NuGet lần đầu.

API dùng gói Swashbuckle.AspNetCore 6.6.2. System.Net.Http.Json đã có sẵn trong .NET 8 nên WinForms không cần cài thêm gói này.

## Chạy bằng Visual Studio

1. Giải nén ZIP, mở `Mini-SuperMarket-MaiPhucTan.sln`.
2. Build Solution để khôi phục gói và biên dịch.
3. Đặt API làm Startup Project, chọn profile `http`, chạy bằng F5. Mở `http://localhost:5216/swagger` và kiểm tra API trước.
4. Giữ API đang chạy, nhấp phải WinForms → Debug → Start New Instance.
5. Chọn Quản lý nhóm hàng hoặc Quản lý khách hàng. Bấm một dòng để đưa dữ liệu vào ô nhập trước khi sửa/xóa. Mã tự cấp, ô mã chỉ đọc. Tìm kiếm rỗng hoặc Tải lại sẽ hiện toàn bộ danh sách.

Cũng có thể đặt cả hai project thành Start trong Solution → Configure Startup Projects, xếp API trước WinForms. Nếu API chưa khởi động kịp, chờ API chạy rồi bấm Tải lại.

## Chạy bằng dòng lệnh

Tại thư mục chứa solution:
```powershell
dotnet restore Mini-SuperMarket-MaiPhucTan.sln
dotnet build Mini-SuperMarket-MaiPhucTan.sln -c Release
dotnet run --project MiniSupermarket.API --launch-profile http
```
Mở cửa sổ lệnh khác tại cùng thư mục:
```powershell
dotnet run --project MiniSupermarket.WinForms
```

Địa chỉ API là `http://localhost:5216/api/`, khai báo tại `MiniSupermarket.WinForms/ApiClient.cs`. Nếu đổi cổng, sửa đồng thời `applicationUrl` trong `MiniSupermarket.API/Properties/launchSettings.json`. Profile HTTP phục vụ chạy bài thực hành trên máy cục bộ.

## Endpoint

Với `resource` là `categories` hoặc `customers`:

| Phương thức | Đường dẫn | Kết quả |
|---|---|---|
| GET | `/api/{resource}` | 200 và danh sách |
| GET | `/api/{resource}/{id}` | 200 hoặc 404 |
| GET | `/api/{resource}/search?keyword=...` | 200 và danh sách, 400 khi từ khóa rỗng |
| POST | `/api/{resource}` | 201, Location và bản ghi mới |
| PUT | `/api/{resource}/{id}` | 204 hoặc 404 |
| DELETE | `/api/{resource}/{id}` | 204 hoặc 404 |

POST/PUT trả 400 nếu tên bắt buộc bị trống; Customer yêu cầu cả số điện thoại. Số điện thoại được bỏ khoảng trắng ở đầu/cuối; trùng với khách hàng khác trả 409 khi thêm hoặc sửa. PUT lấy ID từ URL. Xóa/sửa ID không tồn tại trả 404.

## Kiểm tra bằng Swagger UI và WinForms

Trên Swagger, mở từng endpoint → Try it out → nhập dữ liệu → Execute. Thử GET danh sách/chi tiết, POST, PUT, tìm kiếm và DELETE cho cả hai phân hệ. POST không cần tự nhập mã.

Category mẫu để thêm:
```json
{"categoryName":"Đồ dùng gia đình","description":"Vật dụng sinh hoạt"}
```
Customer mẫu để thêm:
```json
{"customerName":"Mai Phúc Tân","phoneNumber":"0901234567","address":"TP. HCM","rewardPoints":0,"membershipRank":"Chuẩn"}
```
Thêm lại Customer có số điện thoại trên phải nhận 409; thử số `0901122334` cũng phải nhận 409. Sửa khách hàng giữ nguyên số của chính mình phải thành công. Thử tên rỗng, số điện thoại rỗng, ID không tồn tại và từ khóa không có kết quả.

Trên mỗi form, kiểm tra tải 5 dòng mẫu → thêm → chọn dòng và sửa → tìm kiếm → xóa và xác nhận. Customer tìm cả tên và số điện thoại, thử thêm/sửa số trùng. Thử tắt API rồi thao tác để kiểm tra thông báo lỗi kết nối. Mở Swagger kiểm tra thay đổi từ WinForms và bấm Tải lại trên WinForms sau khi thay đổi từ Swagger.

## Kết quả kiểm tra thực tế

Xem `KIEM_THU.md` để phân biệt các kiểm tra đã chạy và phần chưa thực hiện. Chưa đăng GitHub; có thể tạo repository và đẩy solution theo yêu cầu giảng viên sau khi xác định tài khoản và đích nhận.
