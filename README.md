# Hotel Management System

Ứng dụng desktop quản lý khách sạn, xây dựng bằng C# WinForms và SQL Server. Project bao phủ các nghiệp vụ quản lý phòng, khách hàng, nhân viên, đặt phòng, hóa đơn và báo cáo doanh thu.

## Tính năng

- Đăng nhập và quản lý tài khoản nhân viên.
- Quản lý phòng, khách hàng và nhân viên.
- Đặt phòng, check-out, dịch vụ đi kèm và hóa đơn.
- Báo cáo doanh thu theo ngày, tháng, quý, năm, loại phòng và dịch vụ.
- Dashboard và các báo cáo RDLC.

## Công nghệ

- C# / .NET Framework 4.8 / WinForms
- SQL Server
- ADO.NET với mô hình DAO–DTO
- Guna UI2 và Microsoft ReportViewer

## Yêu cầu

- Windows 10/11
- Visual Studio 2022 Community (workload **.NET desktop development**)
- .NET Framework 4.8 Developer Pack
- SQL Server hoặc SQL Server Express

## Chạy project

1. Clone repository.
2. Mở `Hotel_Management.sln` bằng Visual Studio 2022.
3. Restore NuGet packages khi Visual Studio yêu cầu.
4. Tạo hoặc restore database `QUANLYKHACHSAN`; xem [hướng dẫn database](docs/database-setup.md).
5. Chỉnh connection string trong `Hotel_Management/App.config` cho SQL Server của bạn.
6. Build và chạy bằng `F5`.

Để build Release từ Developer PowerShell for Visual Studio:

```powershell
MSBuild .\Hotel_Management.sln /t:Build /p:Configuration=Release
```

## Bảo mật

- Không commit database backup hoặc dữ liệu thật.
- Cấu hình database trong `App.config` chỉ là mẫu; hãy dùng SQL Server của riêng bạn.
- Mật khẩu mới được lưu bằng PBKDF2; mật khẩu cũ sẽ được tự nâng cấp sau lần đăng nhập thành công.

## Ảnh giao diện

Thêm ảnh chụp màn hình vào thư mục `docs/images/` và liên kết chúng tại đây trước khi public repository.
