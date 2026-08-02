# Thiết lập cơ sở dữ liệu

Project dùng SQL Server với database tên mặc định `QUANLYKHACHSAN`.

1. Tạo database rỗng hoặc restore một backup **đã làm sạch dữ liệu cá nhân** trên SQL Server của bạn.
2. Mở `Hotel_Management/App.config`.
3. Cập nhật giá trị `HotelDB` cho instance SQL Server cục bộ. Ví dụ:

```xml
<add name="HotelDB"
     connectionString="Data Source=.\\SQLEXPRESS;Initial Catalog=QUANLYKHACHSAN;Integrated Security=True"
     providerName="System.Data.SqlClient" />
```

Bạn cũng có thể đặt biến môi trường `HOTEL_DB_CONNECTION`; khi có giá trị, ứng dụng ưu tiên biến này hơn `App.config`. Điều này phù hợp khi dùng nhiều máy hoặc CI và tránh commit cấu hình máy cá nhân.

Không đưa `.bak`, `.mdf`, `.ldf` hoặc dữ liệu khách hàng/nhân viên thật vào GitHub.

## Migration mật khẩu

Mật khẩu mới được lưu bằng chuỗi PBKDF2 dài hơn mật khẩu plaintext cũ. Trước khi tạo hoặc đăng nhập tài khoản sau khi cập nhật ứng dụng, hãy bảo đảm cột `MatKhau` có sức chứa ít nhất 256 ký tự. Chạy script [password-migration.sql](password-migration.sql) một lần trên database development của bạn.
