## Buổi 2: Bảo mật và phân quyền JWT cho Web API

### Nội dung thực hành

- Xây dựng AuthController cấp phát JWT Token.
- Cấu hình JWT Authentication và Authorization.
- Bảo vệ CategoriesController bằng thuộc tính Authorize.
- Phân quyền người dùng Admin và Cashier.
- Xây dựng giao diện đăng nhập FormLogin.
- Quản lý phiên đăng nhập bằng SessionManager.
- Đính kèm Bearer Token khi gọi API từ WinForms.

### Tài khoản kiểm thử

| Tài khoản | Mật khẩu | Quyền |
|---|---|---|
| admin | 123456 | Admin |
| cashier | 123456 | Cashier |

### Kết quả thực hành

- Chưa xác thực: 401 Unauthorized.
- Xác thực thành công: 200 OK.
- Cashier truy cập admin-dashboard: 403 Forbidden.
- Cashier truy cập staff-pos: 200 OK.
- Đăng nhập, tải dữ liệu và tìm kiếm nhóm hàng thành công trên WinForms.
- Build thành công: 0 Errors, 0 Warnings.

## 5. Tác giả

**Họ tên sinh viên:** Mai Phúc Tân  2124110147
**Tên solution:** Mini-SuperMarket-MaiPhucTan
