# Mini-SuperMarket-HuynhMinhKha

- **Môn học:** Lập trình Ứng dụng .NET Core
- **Nội dung:** Bài thực hành Buổi 1 (Quản lý Nhóm hàng & Bài tập mở rộng Quản lý Khách hàng, lưu dữ liệu In-Memory)
- **Môi trường:** .NET 8.0, Visual Studio 2022

## 1. Cấu trúc Solution

```text
Mini-SuperMarket-HuynhMinhKha/
├── Mini-SuperMarket-HuynhMinhKha.sln
├── MiniSupermarket.API/                  # ASP.NET Core Web API (.NET 8.0) + Swagger
│   ├── Models/
│   │   ├── Category.cs                   # Thực thể Nhóm hàng
│   │   └── Customer.cs                   # Thực thể Khách hàng
│   ├── Controllers/
│   │   ├── CategoriesController.cs       # CRUD & Tìm kiếm Nhóm hàng
│   │   └── CustomersController.cs        # CRUD, Tìm kiếm & Chặn trùng SĐT Khách hàng
│   ├── Properties/launchSettings.json    # Profile https: https://localhost:7174
│   └── Program.cs                        # Đăng ký Controllers và Swagger UI
├── MiniSupermarket.WinForms/             # Windows Forms (.NET 8.0) + System.Net.Http.Json
│   ├── FormCategoryManagement.cs         # Form chính: Quản lý Nhóm hàng
│   ├── FormCustomerManagement.cs         # Form Quản lý Khách hàng
│   └── Program.cs                        # Khởi động FormCategoryManagement
├── .gitignore
└── README.md
```

## 2. Hướng dẫn chạy nhanh để chấm bài

1. Mở `Mini-SuperMarket-HuynhMinhKha.sln` bằng Visual Studio 2022 trên Windows có .NET 8 SDK, workload ASP.NET và .NET Desktop.
2. Nếu Windows chưa tin cậy chứng chỉ HTTPS phát triển, chạy `dotnet dev-certs https --trust` trong terminal và xác nhận hộp thoại.
3. Chọn `MiniSupermarket.API` làm project khởi động, chọn profile **`https`** và nhấn `F5`.
4. Khi Swagger đã mở, giữ API chạy và mở `MiniSupermarket.WinForms` qua **Debug → Start New Instance** trong Solution Explorer.
   - **Swagger UI:** mở trình duyệt tại `https://localhost:7174/swagger`
   - **WinForms:** form `FormCategoryManagement` tự động mở và tải danh sách Nhóm hàng.
   - **Mở form Khách hàng:** trên `FormCategoryManagement`, bấm nút **`Khách hàng`** ở thanh công cụ phía trên để mở `FormCustomerManagement`.

## 3. Bảng ca nghiệm thu nhanh

| Phân hệ | Thao tác kiểm thử | Kết quả mong đợi |
|---|---|---|
| Nhóm hàng (API / WinForms) | Tải danh sách (`GET /api/categories`) | Trả về `200 OK` với 5 nhóm hàng mẫu |
| Nhóm hàng (API / WinForms) | Thêm mới (`POST`), sửa (`PUT`), xóa (`DELETE`) | Thêm trả `201`, sửa/xóa trả `204`; tên rỗng trả `400` |
| Nhóm hàng (WinForms) | Chọn 1 dòng rồi tìm từ khóa không khớp | Bỏ chọn dòng cũ, xóa ô ID và khóa nút Sửa/Xóa |
| Khách hàng (API / WinForms) | Tìm kiếm (`GET /api/customers/search?keyword=...`) | Tìm được theo tên (không phân biệt hoa thường) hoặc SĐT |
| Khách hàng (API / WinForms) | Thêm hoặc sửa trùng số điện thoại của khách khác | API trả **`409 Conflict`**; WinForms báo lỗi riêng và giữ dữ liệu đang nhập để sửa |
| Khách hàng (API / WinForms) | Nhập điểm âm hoặc hạng ngoài 4 mức (`Chuẩn`, `Bạc`, `Vàng`, `Bạch Kim`) | WinForms chặn điểm âm trước khi gửi; API trả `400 BadRequest` |
| Khách hàng (API) | Xóa khách hàng (`DELETE /api/customers/{id}`) rồi `GET` lại ID đó | Xóa trả `204 NoContent`, tra lại trả `404 NotFound` |

## 4. Phần tham khảo từ tài liệu bài giảng

Các phần sau được tham khảo trực tiếp từ tài liệu `Bài giảng Thực hành Buổi 1 - Lập trình Ứng dụng .NET Core.docx` của giảng viên:
- Cấu trúc model `Category` (3 trường) và `Customer` (6 trường).
- 5 dòng dữ liệu mẫu In-Memory cho Nhóm hàng (`Bánh kẹo & Đồ ăn vặt`, `Nước giải khát & Trà`, `Sữa & Sản phẩm từ sữa`, `Mì gói & Thực phẩm ăn liền`, `Gia vị & Dầu ăn`).
- 5 dòng dữ liệu mẫu In-Memory cho Khách hàng (`Nguyễn Văn A`, `Trần Thị B`, `Lê Văn C`, `Phạm Hồng Nhung`, `Võ Thành Nam`).
- Định tuyến RESTful (`/api/categories`, `/api/customers`) và khung giao tiếp `HttpClient` với `System.Net.Http.Json` (`GetFromJsonAsync`, `PostAsJsonAsync`, `PutAsJsonAsync`, `DeleteAsync`).


Người thực hiện:Huỳnh Minh Kha
MSSV: 2124110175
