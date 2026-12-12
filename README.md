# Mini-SuperMarket-HuynhMinhKha

- **Môn học:** Lập trình Ứng dụng .NET Core
- **Môi trường:** .NET 8.0, Visual Studio 2022

## Các buổi thực hành

Chọn một buổi để mở mã nguồn và README hướng dẫn chạy của buổi đó.

| Buổi | Nội dung | Dữ liệu |
|---|---|---|
| [Buổi 1](https://github.com/khahuynh362006-a11y/Mini-SuperMarket-HuynhMinhKha/tree/buoi-1) | Thêm, xem, sửa, xóa và tìm kiếm nhóm hàng, khách hàng qua Web API và WinForms. | Dữ liệu mẫu được nạp vào bộ nhớ khi API khởi động. |
| [Buổi 2](https://github.com/khahuynh362006-a11y/Mini-SuperMarket-HuynhMinhKha/tree/buoi-2) | Đăng nhập bằng JWT, phân quyền Admin/Cashier và quản lý tài khoản. | Nhóm hàng, khách hàng và tài khoản được lưu trong bộ nhớ. |
| [Buổi 3](https://github.com/khahuynh362006-a11y/Mini-SuperMarket-HuynhMinhKha/tree/buoi-3) | Tích hợp SQL Server và EF Core Code-First, thêm hai migration. | Nhóm hàng và khách hàng được lưu trong SQL Server và còn sau khi khởi động lại ứng dụng. |

## 1. Cấu trúc Solution

```text
Mini-SuperMarket-HuynhMinhKha/
├── Mini-SuperMarket-HuynhMinhKha.sln
├── MiniSupermarket.API/                  # ASP.NET Core Web API (.NET 8.0) + Swagger
│   ├── Models/
│   │   ├── Category.cs                   # Thực thể Nhóm hàng
│   │   ├── Customer.cs                   # Thực thể Khách hàng
│   │   └── Product.cs                    # Thực thể Sản phẩm có khóa ngoại đến Nhóm hàng
│   ├── Data/SupermarketDbContext.cs      # Ánh xạ bảng và khai báo dữ liệu mẫu
│   ├── Migrations/                      # Tạo lược đồ SQL Server theo hai bước
│   ├── Controllers/
│   │   ├── AuthController.cs             # Đăng nhập và cấp token JWT
│   │   ├── CategoriesController.cs       # CRUD & Tìm kiếm Nhóm hàng
│   │   ├── CustomersController.cs        # CRUD, Tìm kiếm & Chặn trùng SĐT Khách hàng
│   │   └── UsersController.cs            # API quản lý tài khoản cho Admin
│   ├── Properties/launchSettings.json    # Profile https: https://localhost:7174
│   └── Program.cs                        # Cấu hình EF Core, JWT và Swagger UI
├── MiniSupermarket.WinForms/             # Windows Forms (.NET 8.0) + System.Net.Http.Json
│   ├── FormLogin.cs                      # Màn hình đăng nhập
│   ├── SessionManager.cs                 # Giữ token và vai trò trong bộ nhớ
│   ├── ApiClientService.cs               # Gửi yêu cầu kèm Bearer token
│   ├── FormCategoryManagement.cs         # Quản lý Nhóm hàng
│   ├── FormCustomerManagement.cs         # Quản lý Khách hàng
│   └── FormUserManagement.cs             # Quản lý Người dùng cho Admin
├── .gitignore
└── README.md
```

## 2. Hướng dẫn chạy nhanh để chấm bài

1. Mở `Mini-SuperMarket-HuynhMinhKha.sln` bằng Visual Studio 2022 trên Windows có .NET 8 SDK, workload ASP.NET và .NET Desktop. Cài SQL Server Express LocalDB hoặc kết nối tới SQL Server đang chạy.
2. Chạy `Update-Database` theo hướng dẫn ở mục **Cơ sở dữ liệu Buổi 3** trước lần chạy API đầu tiên.
3. Nếu Windows chưa tin cậy chứng chỉ HTTPS phát triển, chạy `dotnet dev-certs https --trust` trong terminal và xác nhận hộp thoại.
4. Chọn `MiniSupermarket.API` làm project khởi động, chọn profile **`https`** và nhấn `F5`.
5. Khi Swagger đã mở, giữ API chạy và mở `MiniSupermarket.WinForms` qua **Debug → Start New Instance** trong Solution Explorer.
   - **Swagger UI:** mở trình duyệt tại `https://localhost:7174/swagger`
   - **WinForms:** `FormLogin` mở trước. Đăng nhập thành công sẽ mở danh sách Nhóm hàng.
   - **Mở form Khách hàng:** trên `FormCategoryManagement`, bấm nút **`Khách hàng`** ở thanh công cụ phía trên để mở `FormCustomerManagement`.

## 3. Đăng nhập và phân quyền Buổi 2

Hai tài khoản demo từ bài giảng dùng mật khẩu `123456`. Chạy API với profile `https` để bật môi trường Development.

| Tài khoản | Quyền trên Nhóm hàng và Khách hàng | Endpoint kiểm tra vai trò |
|---|---|---|
| `cashier` | Xem, tìm kiếm, thêm và sửa. Nút Xóa bị khóa. | Gọi được `staff-pos`. |
| `admin` | Xem, tìm kiếm, thêm, sửa và xóa. | Gọi được `staff-pos` và `admin-dashboard`. |

Trên Swagger, chạy `POST /api/auth/login`, sao chép trường `token` và bấm **Authorize**. Dán theo dạng `Bearer <token>`. Khi thử tài khoản khác, lấy token mới rồi thay giá trị trong **Authorize**. Trên WinForms, dùng nút **Đăng xuất** để đổi tài khoản.

| Ca kiểm thử Buổi 2 | Kết quả mong đợi |
|---|---|
| Gọi `GET /api/categories` hoặc `GET /api/customers` khi chưa đăng nhập | `401 Unauthorized` |
| Cashier gọi `GET /api/categories/staff-pos` | `200 OK` |
| Cashier gọi `GET /api/categories/admin-dashboard` | `403 Forbidden` |
| Admin gọi `GET /api/categories/admin-dashboard` | `200 OK` |
| Gửi số điện thoại sai định dạng hoặc điểm ngoài 0–1.000.000 | `400 Bad Request` với lỗi theo trường |
| Cashier gọi `DELETE /api/categories/{id}` hoặc `DELETE /api/customers/{id}` | `403 Forbidden`. Nút Xóa bị khóa trên cả hai form |
| Admin xóa một nhóm hàng hoặc khách hàng tồn tại | `204 No Content` |

Token có hạn hai giờ. Trong Development, API tạo khóa ký tạm trong bộ nhớ nếu chưa cấu hình `JwtSettings__Secret`. Sau khi khởi động lại API, đăng nhập lại để lấy token mới. Ngoài Development, khóa ký cần được cấp qua cấu hình riêng và tài khoản demo bị tắt.

## 4. Quản lý người dùng

Đăng nhập Admin rồi bấm **Người dùng** trên form Nhóm hàng. Chọn **Nhập mới**, điền tên tài khoản, mật khẩu từ 8 ký tự và vai trò rồi bấm **Thêm tài khoản**. Chọn một tài khoản trong bảng để đổi vai trò, khóa hoặc mở khóa bằng ô **Đang hoạt động**, hoặc nhập mật khẩu mới. Để trống mật khẩu nếu chỉ muốn cập nhật quyền hoặc trạng thái.

Admin đang đăng nhập có thể đặt lại mật khẩu của mình và ứng dụng sẽ đưa về màn hình đăng nhập. Tài khoản Admin hiện tại được bảo vệ khỏi tự khóa hoặc tự hạ quyền. Mật khẩu được lưu dạng băm trong bộ nhớ. Khi đổi mật khẩu, vai trò hoặc trạng thái, token cũ của tài khoản bị mất hiệu lực. Danh sách tài khoản trở về dữ liệu mẫu sau khi khởi động lại API.

| Ca thử | Kết quả mong đợi |
|---|---|
| Gọi `GET /api/users` chưa có token hoặc dùng token Cashier | Lần lượt nhận `401` hoặc `403` |
| Admin mở **Người dùng**, tìm và thêm một tài khoản Cashier | Tài khoản xuất hiện trong bảng và đăng nhập được |
| Admin thêm tài khoản có cùng tên, kể cả khác hoa thường | API trả `409` |
| Admin bỏ chọn **Đang hoạt động** và lưu | Tài khoản không đăng nhập được, token đang dùng trả `401` |
| Admin mở khóa và đặt mật khẩu mới | Mật khẩu cũ bị từ chối, mật khẩu mới đăng nhập được |

## 5. Cơ sở dữ liệu Buổi 3

`MiniSupermarket.API` dùng các gói `Microsoft.EntityFrameworkCore.SqlServer`, `Design` và `Tools` phiên bản `8.0.34`. `SupermarketDbContext` mô tả cấu trúc bảng từ các lớp C#. Các controller gọi `SaveChangesAsync` để ghi dữ liệu xuống SQL Server. Hai form WinForms gửi yêu cầu tới API bằng `ApiClientService` như trước.

### Cấu hình kết nối

`MiniSupermarket.API/appsettings.json` mặc định trỏ tới `(localdb)\MSSQLLocalDB`, cơ sở dữ liệu `MiniSupermarketDb`, dùng tài khoản Windows hiện tại. Với SQL Server khác, đặt `ConnectionStrings__DefaultConnection` cho cả quá trình chạy migration và quá trình chạy API. Ví dụ trong PowerShell, khi dùng SQL Server Express và xác thực Windows:

```powershell
$env:ConnectionStrings__DefaultConnection = 'Server=.\SQLEXPRESS;Database=MiniSupermarketDb;Trusted_Connection=True;TrustServerCertificate=True;'
```

Nếu dùng tài khoản SQL Server, lấy thông tin truy cập được cấp cho máy thực hành và nhập qua cấu hình riêng trên máy. Giữ chuỗi kết nối có mật khẩu ngoài Git.

### Áp dụng migrations

Trong Visual Studio, mở **Tools → NuGet Package Manager → Package Manager Console**. Chạy lệnh sau để áp dụng các migration đã có trong project.

```powershell
Update-Database -Project MiniSupermarket.API -StartupProject MiniSupermarket.API -Args '--environment Development'
```

Nếu dùng terminal, chạy tại thư mục chứa solution sau khi cài công cụ `dotnet-ef` phiên bản `8.0.34`.

```powershell
dotnet tool install --global dotnet-ef --version 8.0.34
dotnet ef database update --project MiniSupermarket.API -- --environment Development
```

| Migration | Thay đổi |
|---|---|
| `InitialCreateDatabase` | Tạo `Categories`, `Products`, khóa ngoại `Products.CategoryId` và 5 nhóm hàng mẫu |
| `AddCustomersTable` | Tạo `Customers`, chỉ mục duy nhất cho số điện thoại và 3 khách hàng mẫu |

`Add-Migration` dùng khi có thay đổi mới ở model. `Update-Database` áp dụng các migration còn thiếu và SQL Server lưu lịch sử trong bảng `__EFMigrationsHistory`.

### Kiểm chứng bằng Swagger, SSMS và WinForms

1. Mở Swagger, đăng nhập Admin rồi thử `GET /api/categories` và `GET /api/customers`. Trên cơ sở dữ liệu vừa tạo, kết quả có lần lượt 5 và 3 bản ghi.
2. Dùng `POST` thêm một nhóm hàng và một khách hàng. Kiểm tra ID được sinh tự động, rồi dùng `PUT` sửa dữ liệu và `GET` kiểm tra lại. Tìm khách theo tên hoặc số điện thoại qua `GET /api/customers/search`.
3. Trong SSMS, kết nối cùng SQL Server instance, mở `MiniSupermarketDb` và chạy các truy vấn sau để đối soát dữ liệu.

   ```sql
   SELECT * FROM dbo.__EFMigrationsHistory ORDER BY MigrationId;
   SELECT * FROM dbo.Categories ORDER BY CategoryId;
   SELECT * FROM dbo.Products ORDER BY ProductId;
   SELECT * FROM dbo.Customers ORDER BY CustomerId;
   ```

4. Trên WinForms, thêm và sửa bản ghi thử ở cả hai form. Tắt WinForms và API, khởi động lại và đăng nhập. Tìm lại bản ghi để xác nhận dữ liệu vẫn còn, sau đó xóa bằng Admin và kiểm tra lại trong SQL Server.

## 6. Bảng ca nghiệm thu Nhóm hàng và Khách hàng

Đăng nhập trước khi gọi API trong các ca bên dưới. Dùng tài khoản Admin để thử xóa nhóm hàng hoặc khách hàng.

| Phân hệ | Thao tác kiểm thử | Kết quả mong đợi |
|---|---|---|
| Nhóm hàng (API / WinForms) | Tải danh sách (`GET /api/categories`) | Trả về `200 OK` với 5 nhóm hàng mẫu |
| Nhóm hàng (API / WinForms) | Thêm mới (`POST`), sửa (`PUT`), xóa (`DELETE`) | Thêm trả `201`, sửa/xóa trả `204`; tên rỗng trả `400` |
| Nhóm hàng (API / WinForms) | Admin xóa nhóm hàng đang có sản phẩm | API trả `409 Conflict`; WinForms báo lý do |
| Nhóm hàng (WinForms) | Chọn 1 dòng rồi tìm từ khóa không khớp | Bỏ chọn dòng cũ, xóa ô ID và khóa nút Sửa/Xóa |
| Khách hàng (API / WinForms) | Tìm kiếm (`GET /api/customers/search?keyword=...`) | Tìm được theo tên (không phân biệt hoa thường) hoặc SĐT |
| Khách hàng (API / WinForms) | Thêm hoặc sửa trùng số điện thoại của khách khác | API trả **`409 Conflict`**; WinForms báo lỗi riêng và giữ dữ liệu đang nhập để sửa |
| Khách hàng (API / WinForms) | Nhập điểm âm hoặc hạng ngoài 4 mức (`Chuẩn`, `Bạc`, `Vàng`, `Bạch Kim`) | WinForms chặn điểm âm trước khi gửi; API trả `400 BadRequest` |
| Khách hàng (API) | Xóa khách hàng (`DELETE /api/customers/{id}`) rồi `GET` lại ID đó | Xóa trả `204 NoContent`, tra lại trả `404 NotFound` |

## 7. Phần tham khảo từ tài liệu bài giảng

Các phần sau được tham khảo trực tiếp từ tài liệu `Bài giảng Thực hành Buổi 1 - Lập trình Ứng dụng .NET Core.docx` của giảng viên:
- Cấu trúc model `Category` (3 trường) và `Customer` (6 trường).
- 5 dòng dữ liệu mẫu In-Memory cho Nhóm hàng (`Bánh kẹo & Đồ ăn vặt`, `Nước giải khát & Trà`, `Sữa & Sản phẩm từ sữa`, `Mì gói & Thực phẩm ăn liền`, `Gia vị & Dầu ăn`).
- 5 dòng dữ liệu mẫu In-Memory cho Khách hàng (`Nguyễn Văn A`, `Trần Thị B`, `Lê Văn C`, `Phạm Hồng Nhung`, `Võ Thành Nam`).
- Định tuyến RESTful (`/api/categories`, `/api/customers`) và khung giao tiếp `HttpClient` với `System.Net.Http.Json` (`GetFromJsonAsync`, `PostAsJsonAsync`, `PutAsJsonAsync`, `DeleteAsync`).

Phần `AuthController`, xác thực Bearer JWT, các quyền Admin/Cashier và ràng buộc đầu vào của Khách hàng tham khảo tài liệu **Bài giảng Thực hành Buổi 2 - Lập trình Ứng dụng .NET Core**.

Ánh xạ bảng, hai migration và dữ liệu mẫu SQL Server tham khảo **Bài giảng Thực hành Buổi 3 - Lập trình Ứng dụng .NET Core**.


Người thực hiện:Huỳnh Minh Kha
MSSV: 2124110175
