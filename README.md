# Quản lý đặt sân cầu lông

Ứng dụng WinForms dùng ASP.NET Core Web API, EF Core và SQL Server để quản lý lịch chơi, khách hàng, dịch vụ và thanh toán. Lễ tân có thể xem lịch theo ngày, đặt sân, đổi giờ, hủy lịch và tra cứu theo số điện thoại.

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
5. Trong Solution Explorer, nhấp phải `MiniSupermarket.WinForms` rồi chọn **Debug → Start New Instance**. Trong Development, tài khoản demo `admin` và `cashier` dùng mật khẩu `123456`. Tài khoản được quản lý bởi hệ thống đăng nhập của bản thực hành.
6. Chọn ngày **20/12/2026** để xem lịch mẫu. Các tab **Sân**, **Khách hàng** và **Dịch vụ** hiển thị danh mục. Chọn một lịch rồi bấm **Dịch vụ và thanh toán** để xem hai bảng phát sinh liên quan đến lịch đó.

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

Trong Swagger, gọi `POST /api/auth/login` và dán `Bearer <token>` vào **Authorize**. Ví dụ tạo lịch cho ngày có dữ liệu mẫu:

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
