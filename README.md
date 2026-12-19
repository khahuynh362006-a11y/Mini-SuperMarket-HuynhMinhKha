# Quản lý đặt sân cầu lông

Ứng dụng WinForms dùng ASP.NET Core Web API, EF Core và SQL Server để quản lý lịch chơi, khách hàng, dịch vụ và thanh toán. Lễ tân có thể xem lịch theo ngày, đặt sân, đổi giờ, hủy lịch và tra cứu theo số điện thoại.

## Buổi 4 · Giao diện và phân quyền

`FormLogin` mở `FormMainShell` sau khi API xác thực thành công. Sidebar đổi theo vai trò, nút đang chọn được tô xanh và phần đầu hiển thị tài khoản đăng nhập. Lịch đặt sân, chi tiết dịch vụ và thanh toán, các danh mục, tài khoản và báo cáo đều mở trong cùng vùng làm việc. Đăng xuất xóa phiên và trở về màn hình đăng nhập.

| Vai trò | Màn hình mặc định | Quyền trên giao diện |
|---|---|---|
| Admin | Lịch đặt sân | Đặt sân, đổi/hủy lịch, thu/hoàn tiền, quản lý sân, dịch vụ, khách hàng, tài khoản và báo cáo |
| Lễ tân (`Cashier`) | Lịch đặt sân | Đặt sân, đổi/hủy lịch, thêm dịch vụ vào lịch, thu/hoàn tiền, xem/thêm/sửa khách hàng |
| Vận hành sân (`Operations`) | Quản lý sân | Xem/thêm/sửa sân và dịch vụ, cập nhật đơn giá và trạng thái hoạt động |

Chỉ Admin được xóa khách hàng, quản trị tài khoản và xem báo cáo. API áp dụng quyền tương ứng cho từng nghiệp vụ. Lễ tân được đọc danh sách sân và dịch vụ qua API để chọn trong lịch đặt.

Tài khoản thử nghiệm hoạt động trong môi trường Development. Các tài khoản mẫu đều dùng mật khẩu `123456`.

| Vai trò | Tài khoản Buổi 4 |
|---|---|
| Admin | `admin01`, `admin02`, `admin_backup`, `supervisor` |
| Lễ tân | `cashier01` đến `cashier06` |
| Vận hành sân | `court01` đến `court05` |

Bản Buổi 4 tiếp tục nhận hai tài khoản thử từ bản trước là `admin` và `cashier`.

### Báo cáo doanh thu

Báo cáo đọc giao dịch từ SQL Server qua `GET /api/reports/revenue?from=2026-12-20&to=2026-12-20`. Khoản thu và hoàn được gom theo ngày ghi nhận tại Việt Nam. Thu ròng bằng tổng tiền thu trừ tổng tiền đã hoàn. Số lượt đặt theo sân tính theo ngày chơi và hiển thị riêng lịch còn hiệu lực, lịch đã hủy. Có thể lọc bảng giao dịch theo khách, sân, mã lịch hoặc loại giao dịch rồi xuất CSV. Tìm kiếm trong bảng áp dụng cho danh sách giao dịch và tệp xuất.

## Cơ sở dữ liệu và dữ liệu mẫu

Migration `InitialBadminton` tạo CSDL `BadmintonBookingDb` và nạp đúng **20 bản ghi mỗi bảng**, tổng cộng **120 bản ghi** trên CSDL vừa tạo. Các lịch mẫu nằm vào ngày **20/12/2026**.

| Bảng | Nội dung | Số dòng mẫu |
|---|---|---:|
| `Courts` | Tên sân, đơn giá một giờ, trạng thái hoạt động | 20 |
| `Customers` | Tên và số điện thoại khách hàng | 20 |
| `Services` | Dịch vụ bán kèm, đơn giá và trạng thái hoạt động | 20 |
| `Bookings` | Sân, khách, ngày, giờ bắt đầu, đơn giá lúc đặt và trạng thái hủy | 20 |
| `Payments` | Khoản thu hoặc hoàn tiền, hình thức và thời điểm ghi nhận | 20 |
| `BookingServices` | Dịch vụ, số lượng và đơn giá được ghi nhận theo lịch | 20 |

Mỗi lượt đặt chiếm một khung giờ. Chỉ mục duy nhất của SQL Server trên sân, ngày và giờ áp dụng cho lịch chưa hủy. Hủy lịch giải phóng khung giờ và giữ lịch sử thu, hoàn tiền. Giá sân và dịch vụ được lưu theo thời điểm đặt để các lần đổi giá danh mục vẫn giữ được số tiền của lịch cũ.

## Chạy trên Visual Studio

1. Cài .NET 8 SDK và chuẩn bị SQL Server hoặc SQL Server Express LocalDB. Mở `Mini-SuperMarket-HuynhMinhKha.sln`.
2. Trong `MiniSupermarket.API/appsettings.json`, sửa `ConnectionStrings:DefaultConnection` nếu máy dùng SQL Server của trường. Để dùng LocalDB, giữ `Server=(localdb)\\MSSQLLocalDB` trong JSON. Chọn CSDL `BadmintonBookingDb` hoặc tên riêng được cấp. Với xác thực SQL Server, lưu chuỗi có mật khẩu bằng **Manage User Secrets** của project API.
3. Mở **Tools → NuGet Package Manager → Package Manager Console** và chạy:

   ```powershell
   Update-Database -Project MiniSupermarket.API -StartupProject MiniSupermarket.API -Args '--environment Development'
   ```

4. Chạy `MiniSupermarket.API` với profile `https`. Mở [Swagger](https://localhost:7174/swagger).
5. Trong Solution Explorer, nhấp phải `MiniSupermarket.WinForms` rồi chọn **Debug → Start New Instance**. Đăng nhập bằng `admin01`, `cashier01` hoặc `court01` để thử từng vai trò.
6. Chọn ngày **20/12/2026** để xem lịch mẫu. Chọn một lịch rồi bấm **Dịch vụ và thanh toán** để xem thông tin thanh toán trong khung chính. Với Admin, mở **Báo cáo doanh thu** và chọn cùng ngày để xem giao dịch mẫu.

## Kiểm tra sáu bảng trong SSMS

Chọn CSDL `BadmintonBookingDb` rồi chạy truy vấn sau trước khi tạo dữ liệu kiểm thử. Mỗi dòng kết quả phải có giá trị `20`.

```sql
SELECT 'Courts' AS TableName, COUNT(*) AS RowCount FROM dbo.Courts
UNION ALL SELECT 'Customers', COUNT(*) FROM dbo.Customers
UNION ALL SELECT 'Services', COUNT(*) FROM dbo.Services
UNION ALL SELECT 'Bookings', COUNT(*) FROM dbo.Bookings
UNION ALL SELECT 'Payments', COUNT(*) FROM dbo.Payments
UNION ALL SELECT 'BookingServices', COUNT(*) FROM dbo.BookingServices;
```

## Kiểm thử nghiệp vụ

Đăng xuất rồi đăng nhập lần lượt bằng `admin01`, `cashier01` và `court01`. Sidebar cần hiển thị lần lượt 6, 2 và 2 mục. Trong Swagger, gọi `POST /api/auth/login` và dán `Bearer <token>` vào **Authorize**. Khi dùng token Lễ tân hoặc Vận hành sân, gọi báo cáo phải nhận `403 Forbidden`. Token Lễ tân vẫn đọc được danh mục sân và dịch vụ phục vụ đặt lịch. Ví dụ tạo lịch cho ngày có dữ liệu mẫu:

```json
{ "courtId": 1, "customerId": 1, "playDate": "2026-12-20", "startHour": 18, "notes": "Kiểm thử đặt sân" }
```

| Ca thử | Thao tác | Kết quả mong đợi |
|---|---|---|
| Xem lịch | `GET /api/bookings?date=2026-12-20` | Danh sách có 20 lịch khi mới áp dụng migration. |
| Đặt sân | `POST /api/bookings` với JSON trên | `201 Created`. Ghi lại `booking.id`. |
| Đặt trùng | Gửi lại cùng sân, ngày, giờ | `409 Conflict`. |
| Đổi giờ | `PUT /api/bookings/{id}` với cùng nội dung nhưng giờ bắt đầu là `19` | `204 No Content`. Lịch xuất hiện ở khung 19:00–20:00. |
| Thêm dịch vụ | `PUT /api/bookings/{id}/services/1` với `{"quantity":2}` | `204`. Xem chi tiết để kiểm tra số lượng và tổng tiền. |
| Thu tiền | `POST /api/bookings/{id}/payments` với `{"amount":30000,"method":"Cash","isRefund":false}` | `201`. Đã thu tăng 30.000 đ. |
| Hủy và đặt lại | `PUT /api/bookings/{id}/cancel`, rồi tạo lượt mới cùng sân, ngày và giờ của lịch đã hủy | Hủy trả `204`, lượt mới trả `201`. |
| Hoàn tiền lịch đã hủy | Gửi yêu cầu thanh toán với `{"amount":30000,"method":"Cash","isRefund":true}` và ID cũ | `201`. Đã thu ròng về 0 đ và cả hai giao dịch xuất hiện trong lịch sử. |
| Kiểm tra lưu trữ | Tắt và mở lại API, đăng nhập và tải ngày vừa thử trên WinForms | Lịch mới và lịch đã hủy vẫn hiển thị cùng dịch vụ và giao dịch đã ghi nhận. |
