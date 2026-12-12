# HỆ THỐNG QUẢN LÝ RẠP CHIẾU PHIM BETA MỸ ĐÌNH

Báo cáo kết thúc môn **Lập trình .NET** — ứng dụng desktop C# WinForms (.NET Framework 4.8) theo kiến trúc 3 lớp, CSDL SQL Server.

## 1. Giới thiệu đề tài

Ứng dụng hỗ trợ vận hành một rạp chiếu phim theo mô hình Beta Cinemas Mỹ Đình:

- **Hệ thống & quản trị:** kết nối CSDL, đăng nhập, phân quyền Admin / Nhân viên, quản lý tài khoản, nhân viên, khách hàng thành viên.
- **Dữ liệu rạp phim:** phim, thể loại, loại màn hình, định dạng phim, phòng chiếu, lịch chiếu, vé theo lịch chiếu.
- **Bán vé & báo cáo:** chọn phim / suất chiếu, chọn ghế trên sơ đồ phòng chiếu, tích điểm khách hàng, thống kê và in báo cáo doanh thu.

| Thành phần | Lựa chọn |
|---|---|
| Ngôn ngữ / Framework | C# WinForms (.NET Framework 4.8) |
| CSDL | Microsoft SQL Server (thư viện `System.Data.SqlClient`) |
| Kiến trúc | 3 lớp: DTO – DAL – BUS – GUI |
| Truy cập dữ liệu | ADO.NET, stored procedure (`USP_...`) |
| Báo cáo | Microsoft ReportViewer (`Report.rdlc`) |
| IDE | Visual Studio |

## 2. Thành viên nhóm

- **Lớp:** D19QTANM1
- **Môn:** Lập trình .NET
- **Giảng viên hướng dẫn:** ThS. Cấn Đức Điệp

| STT | Họ và tên | Mã sinh viên | Phụ trách |
|---|---|---|---|
| 1 | Lê Quang Hưng | 24810320237 | Hệ thống, Nhân sự, Khách hàng & Báo cáo doanh thu |
| 2 | Cấn Văn Hiếu | 24810320127 | Dữ liệu rạp phim, Lịch chiếu & Bán vé |

## 3. Phân công công việc

### Lê Quang Hưng — Hệ thống, Nhân sự, Khách hàng & Báo cáo

- **M1 – Kết nối CSDL & đăng nhập:** cấu hình chuỗi kết nối SQL Server, đăng nhập bằng thủ tục `USP_Login`, mật khẩu lưu dạng băm, phân quyền Admin (`LoaiTK = 1`) / Nhân viên (`LoaiTK = 2`).
- **M2 – Quản lý tài khoản:** thêm / sửa / xóa tài khoản, tìm theo tên nhân viên, đặt lại mật khẩu, đổi mật khẩu của chính mình.
- **M3 – Quản lý nhân viên:** bảng `NhanVien`, thêm / sửa / xóa / tìm kiếm; xóa nhân viên kéo theo xóa tài khoản.
- **M4 – Quản lý khách hàng:** bảng `KhachHang`, thêm / sửa / xóa / tìm kiếm, điểm tích lũy.
- **M5 – Doanh thu & báo cáo:** thống kê doanh thu theo phim và khoảng ngày, in báo cáo bằng ReportViewer.
- **Việc chung:** màn hình chính `frmDashBoard`, màn hình quản trị `frmAdminNewDesign`, theme giao diện dùng chung.

### Cấn Văn Hiếu — Dữ liệu rạp phim, Lịch chiếu & Bán vé

- **M6 – Phim & thể loại:** bảng `Phim`, `TheLoai`, `PhanLoaiPhim`; lưu áp phích phim dạng ảnh.
- **M7 – Màn hình, định dạng & phòng chiếu:** bảng `LoaiManHinh`, `DinhDangPhim`, `PhongChieu` (số hàng ghế, số ghế mỗi hàng).
- **M8 – Lịch chiếu & vé:** bảng `LichChieu`, `Ve`; tạo vé tự động theo sơ đồ phòng, xóa lịch chiếu kéo theo xóa vé.
- **M9 – Bán vé:** chọn phim theo ngày, chọn suất chiếu, chọn ghế trên sơ đồ, loại vé, áp dụng khách hàng thành viên và cộng điểm.

## 4. Các file từng người đã làm

Đường dẫn tính từ thư mục `QuanLyRapChieuPhim/QuanLyRapChieuPhim/`.

### Lê Quang Hưng

| Lớp | File | Nội dung |
|---|---|---|
| DTO | `DTO/Account.cs`, `DTO/Staff.cs`, `DTO/Customer.cs` | Dữ liệu tài khoản, nhân viên, khách hàng |
| DAL | `DAL/DataProvider.cs` | Mở kết nối, chạy câu lệnh / stored procedure có tham số |
| DAL | `DAL/AccountDAL.cs`, `DAL/StaffDAL.cs`, `DAL/CustomerDAL.cs` | Tra cứu, thêm, sửa, xóa tài khoản / nhân viên / khách hàng |
| DAL | `DAL/RevenueDAL.cs` | Lấy doanh thu theo phim và khoảng ngày, dữ liệu cho báo cáo in |
| BUS | `BUS/ConnectionBUS.cs` | Kiểm tra chuỗi kết nối trước khi lưu |
| BUS | `BUS/AccountBUS.cs` | Băm mật khẩu, đăng nhập, đổi mật khẩu, quản lý tài khoản |
| BUS | `BUS/StaffBUS.cs`, `BUS/CustomerBUS.cs`, `BUS/RevenueBUS.cs` | Nghiệp vụ nhân viên (xóa kèm tài khoản), khách hàng, doanh thu |
| GUI | `GUI/frmConnectData.*` | Cấu hình kết nối SQL Server |
| GUI | `GUI/frmLogin.*`, `GUI/frmDashBoard.*`, `GUI/frmAccountSettings.*` | Đăng nhập, màn hình chính, đổi mật khẩu |
| GUI | `GUI/frmAdminNewDesign.*` | Màn hình quản trị chứa các user control |
| GUI | `GUI/frmAdminUserControls/AccountUC.*`, `StaffUC.*`, `CustomerUC.*`, `RevenueUC.*` | Quản lý tài khoản, nhân viên, khách hàng, doanh thu |
| GUI | `GUI/frmReport.*`, `Reports/Report.rdlc`, `Reports/DataRevenue.*` | In báo cáo doanh thu |
| GUI | `GUI/UI/Theme.cs`, `GUI/UI/Icons.cs` | Màu sắc, font, icon dùng chung |
| Chung | `Program.cs`, `App.config`, `QuanLyRapChieuPhim.csproj`, `../QuanLyRapChieuPhim.sln` | Khởi tạo solution, project, điểm khởi động |
| CSDL | `Database/ScriptDB_QLRP.sql` (ở thư mục gốc) | Tạo CSDL `QLRP`, bảng, stored procedure và dữ liệu mẫu |

### Cấn Văn Hiếu

| Lớp | File | Nội dung |
|---|---|---|
| DTO | `DTO/Movie.cs`, `DTO/Genre.cs`, `DTO/MovieByGenre.cs` | Dữ liệu phim, thể loại, phân loại phim |
| DTO | `DTO/ScreenType.cs`, `DTO/FormatMovie.cs`, `DTO/Cinema.cs` | Dữ liệu loại màn hình, định dạng phim, phòng chiếu |
| DTO | `DTO/ShowTimes.cs`, `DTO/Ticket.cs` | Dữ liệu lịch chiếu, vé |
| DAL | `DAL/MovieDAL.cs`, `DAL/GenreDAL.cs`, `DAL/MovieByGenreDAL.cs` | Tra cứu, thêm, sửa, xóa phim / thể loại / phân loại |
| DAL | `DAL/ScreenTypeDAL.cs`, `DAL/FormatMovieDAL.cs`, `DAL/CinemaDAL.cs` | Tra cứu, thêm, sửa, xóa màn hình / định dạng / phòng chiếu |
| DAL | `DAL/ShowTimesDAL.cs`, `DAL/TicketDAL.cs` | Lịch chiếu, tạo vé, bán vé, đếm vé đã bán |
| BUS | `BUS/MovieBUS.cs` | Chuyển áp phích ảnh ↔ byte, xóa phim kèm phân loại |
| BUS | `BUS/GenreBUS.cs`, `BUS/MovieByGenreBUS.cs`, `BUS/ScreenTypeBUS.cs`, `BUS/FormatMovieBUS.cs`, `BUS/CinemaBUS.cs` | Nghiệp vụ dữ liệu rạp phim |
| BUS | `BUS/ShowTimesBUS.cs`, `BUS/TicketBUS.cs` | Xóa lịch chiếu kèm vé, bán vé |
| GUI | `GUI/frmAdminUserControls/DataUC.*` | Khung chuyển giữa các màn hình dữ liệu |
| GUI | `GUI/frmAdminUserControls/DataUserControl/*` | Quản lý phim, thể loại, màn hình, định dạng, phòng chiếu, lịch chiếu, vé |
| GUI | `GUI/frmSeller.*` | Chọn phim và suất chiếu để bán vé |
| GUI | `GUI/frmTheatre.*`, `GUI/UI/SeatButton.cs` | Sơ đồ ghế phòng chiếu, chọn ghế, thanh toán |
| GUI | `GUI/frmCustomer.*` | Chọn khách hàng thành viên khi bán vé |

## 5. Cấu trúc thư mục dự án

```
LAP-TRINH-NET-QUAN-LY-RAP-CHIEU-PHIM-BETA-MY-DINH/
├── Database/
│   └── ScriptDB_QLRP.sql
├── docs/
│   ├── BaoCao_D19QTANM1_LeQuangHung_CanVanHieu.docx
│   └── logo.png
├── QuanLyRapChieuPhim/
│   ├── QuanLyRapChieuPhim.sln
│   └── QuanLyRapChieuPhim/
│       ├── QuanLyRapChieuPhim.csproj
│       ├── App.config
│       ├── Program.cs
│       ├── DTO/
│       ├── DAL/
│       ├── BUS/
│       ├── GUI/
│       ├── Reports/
│       ├── Properties/
│       └── Resources/
├── .gitignore
└── README.md
```

| Thư mục | Vai trò |
|---|---|
| `DTO/` | Lớp dữ liệu thuần, mỗi bảng một class (`Account`, `Movie`, `ShowTimes`...) |
| `DAL/` | Truy cập SQL Server: mở kết nối, gọi stored procedure / câu lệnh SQL |
| `BUS/` | Xử lý nghiệp vụ (băm mật khẩu, xóa dữ liệu liên quan, chuyển đổi ảnh...) rồi gọi xuống DAL; GUI chỉ gọi BUS |
| `GUI/` | Các form và user control WinForms |
| `Reports/` | DataSet và file báo cáo `Report.rdlc` |
| `Database/` | Script tạo CSDL, bảng, stored procedure và dữ liệu mẫu |
| `docs/` | Báo cáo đề tài |

## 6. Hướng dẫn cài đặt & chạy

1. **Cài đặt:** Visual Studio (workload *.NET desktop development*, có .NET Framework 4.8) và Microsoft SQL Server (bản Express hoặc Developer) kèm SQL Server Management Studio.
2. **Tạo CSDL:** mở `Database/ScriptDB_QLRP.sql` bằng SSMS và chạy toàn bộ. Script tạo CSDL `QLRP`; **nếu máy đã có CSDL tên `QLRP` thì CSDL đó sẽ bị xóa và tạo lại.**
3. **Chạy:** mở `QuanLyRapChieuPhim/QuanLyRapChieuPhim.sln` bằng Visual Studio, nhấn **F5** (gói NuGet ReportViewer được tải tự động khi build).
   - Nếu restore NuGet báo lỗi *path too long*: clone repo vào thư mục ngắn (ví dụ `D:\QLRP`) hoặc bật Long Paths của Windows.
4. **Kết nối CSDL:** ở màn hình đăng nhập bấm biểu tượng cấu hình kết nối, nhập tên server (ví dụ `.` hoặc `.\SQLEXPRESS`) và tên CSDL `QLRP`.
   - Để trống tài khoản / mật khẩu để dùng Windows Authentication.
   - Nếu dùng tài khoản SQL Server, không dùng tài khoản `sa`; tạo một login riêng chỉ có quyền trên CSDL `QLRP`.
   - Cấu hình được lưu theo từng máy (không nằm trong repo). Máy đã chạy bản cũ (tên exe `GUI.exe`) cần nhập lại một lần.

## 7. Tài khoản demo

| Tên đăng nhập | Vai trò | Ghi chú |
|---|---|---|
| `admin` | Admin | Dùng được tất cả chức năng, có nút vào màn hình quản trị |
| `user` | Nhân viên | Chỉ bán vé, không vào được màn hình quản trị |
| `user02` | Nhân viên | Như `user` |

Để đặt mật khẩu của một tài khoản về `1`, chạy trong SSMS:

```sql
USE QLRP;
EXEC USP_ResetPasswordtAccount N'admin';
```

Hoặc đăng nhập bằng Admin, vào **Tài khoản** và bấm đặt lại mật khẩu.
