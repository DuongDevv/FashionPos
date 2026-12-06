# 🛒 FashionPOS - Phần Mềm Quản Lý Bán Hàng Thời Trang

[![Target Framework](https://img.shields.io/badge/.NET_Framework-4.8-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![UI Framework](https://img.shields.io/badge/UI-Windows_Forms_%2B_Guna.UI2-0078D4?logo=windows)](https://gunai.net/)
[![Database](https://img.shields.io/badge/Database-SQL_Server-CC292B?logo=microsoftsqlserver)](https://www.microsoft.com/sql-server/)
[![Data Access](https://img.shields.io/badge/Data_Access-ADO.NET-blue)](https://docs.microsoft.com/dotnet/framework/data/adonet/)
[![Security](https://img.shields.io/badge/Security-BCrypt.Net--Next-green)](https://github.com/BcryptNet/bcrypt.net)
[![Unit Testing](https://img.shields.io/badge/Tests-MSTest_15_Passed-success)](https://github.com/microsoft/testfx)

Dự án đồ án tốt nghiệp / đồ án môn học xây dựng phần mềm quản lý bán hàng thời trang tại quầy (Desktop POS) viết bằng ngôn ngữ **C# Windows Forms trên nền tảng .NET Framework 4.8**, sử dụng hệ quản trị cơ sở dữ liệu **Microsoft SQL Server**, truy xuất dữ liệu qua **ADO.NET thuần** theo mô hình kiến trúc **3 lớp (3-Tier Architecture: GUI - BUS - DAL)** kết hợp các đối tượng truyền dữ liệu (DTO).

---

## 🏛️ SƠ ĐỒ KIẾN TRÚC HỆ THỐNG (3-TIER ARCHITECTURE)

Hệ thống được tổ chức phân tầng rõ ràng theo nguyên tắc phân tách trách nhiệm (Separation of Concerns):

```mermaid
graph TD
    subgraph Presentation_Layer [GUI - Tầng Giao Diện Người Dùng]
        FormMain[Form1: Giao diện chính điều hướng]
        Forms[Views/Auth: frmLogin, frmPayment, frmPickCustomer, frmEditStaff, frmEditCustomer, frmChangePassword]
        Controls[UserControls: ucSell, ucProducts, ucCustomer, ucStaff, ucStockIn, ucReport, ucHome, ucSetting]
    end

    subgraph Business_Layer [BUS - Tầng Xử Lý Nghiệp Vụ]
        OBus[OrderBUS: Tính tiền, chiết khấu %, chiết khấu tiền mặt, giỏ hàng]
        CBus[CustomerBUS: Xếp hạng thành viên, tích điểm, kiểm tra SĐT]
        SBus[StaffBUS: Xác thực băm BCrypt, kiểm tra độ dài mật khẩu]
        PBus[ProductBUS / PurchaseOrderBUS / SupplierBUS / SystemInformationBUS]
    end

    subgraph Data_Layer [DAL - Tầng Truy Xuất Dữ Liệu]
        ODal[OrderDAL: SqlTransaction thanh toán, trừ tồn kho nguyên tử]
        CDal[CustomerDAL: CRUD khách hàng, cộng dồn chi tiêu]
        SDal[StaffDAL: Truy vấn nhân viên theo tên đăng nhập]
        PDal[ProductDAL / PurchaseOrderDAL / SupplierDAL]
        Helper[DataHelper: Wrapper cho SqlConnection, SqlCommand, SqlDataAdapter]
    end

    subgraph Database_Layer [Database - SQL Server]
        DB[(SQL Server Database: FashionPOS)]
        Tables[Bảng: HoaDon, ChiTietHoaDon, BienTheSanPham, KhachHang, NhanVien, PhieuNhap, SanPham, DanhMuc...]
    end

    subgraph DTO_Layer [DTO - Đối Tượng Vận Chuyển Dữ Liệu]
        DTOs[OrderDTO, CustomerDTO, StaffDTO, SupplierDTO, PurchaseOrderDTO...]
    end

    subgraph Test_Layer [FashionPos.Tests - Dự Án Kiểm Thử Độc Lập]
        Tests[MSTest Unit Tests: OrderBusTests, CustomerBusTests, StaffBusTests]
    end

    Presentation_Layer -->|1. Gửi sự kiện & DTO| Business_Layer
    Business_Layer -->|2. Gọi hàm thực thi dữ liệu| Data_Layer
    Data_Layer -->|3. Thực thi câu lệnh SQL Parameterized / Transaction| Database_Layer
    Database_Layer -.->|4. Trả về kết quả truy vấn| Data_Layer
    Data_Layer -.->|5. Trả về DataTable / DataRow / Scalar| Business_Layer
    Business_Layer -.->|6. Trả dữ liệu hiển thị| Presentation_Layer
    DTO_Layer -.->|Truyền dữ liệu xuyên tầng| Presentation_Layer
    DTO_Layer -.->|Truyền dữ liệu xuyên tầng| Business_Layer

    Test_Layer -->|Kiểm thử các hàm tính toán thuần túy| Business_Layer
```

---

## 🎯 QUYẾT ĐỊNH THIẾT KẾ (DESIGN DECISIONS)

Khi thiết kế và phát triển hệ thống, các quyết định kỹ thuật sau đây được lựa chọn để đảm bảo tính an toàn dữ liệu, tính module và khả năng bảo trì:

### 1. Vì sao dùng `SqlTransaction` trong thanh toán và nhập hàng?
* **Bản chất nghiệp vụ:** Thao tác tạo đơn hàng (`CreateOrder`) không phải là một câu lệnh SQL đơn lẻ, mà là một chuỗi gồm 4 thao tác tuần tự:
  1. Thêm bản ghi mới vào bảng `HoaDon`.
  2. Lặp qua giỏ hàng để thêm các bản ghi vào bảng `ChiTietHoaDon`.
  3. Trừ số lượng tồn kho tương ứng trong bảng `BienTheSanPham`.
  4. Cập nhật điểm tích lũy và tổng chi tiêu của khách hàng trong bảng `KhachHang`.
* **Đảm bảo tính toàn vẹn (ACID):** Nếu không dùng Transaction, giả sử bước 1 và 2 thành công nhưng bước 3 bị lỗi (do biến thể đó vừa hết hàng hoặc mất điện), CSDL sẽ bị rác: hóa đơn đã tạo nhưng kho không trừ, dữ liệu kế toán bị sai lệch nghiêm trọng.
* **Cơ chế hoạt động:** Toàn bộ luồng được bọc trong `conn.BeginTransaction()`. Khi có bất kỳ lỗi nào phát sinh, khối `catch` lập tức gọi `transaction.Rollback()` để hoàn tác 100% các câu lệnh đã chạy trước đó, giữ cho cơ sở dữ liệu luôn ở trạng thái nhất quán.
* **Chống bán âm kho mức CSDL (Atomic Guard):** Câu lệnh trừ tồn kho được thiết kế kèm điều kiện kiểm tra tồn kho tại thời điểm cập nhật:
  ```sql
  UPDATE BienTheSanPham 
  SET SoLuongTon = SoLuongTon - @SoLuong
  WHERE MaBienThe = @MaBienThe AND SoLuongTon >= @SoLuong
  ```
  Nếu số dòng bị ảnh hưởng (`ExecuteNonQuery`) bằng 0, code lập tức quăng ngoại lệ để kích hoạt `Rollback`, ngăn chặn triệt để lỗi bán vượt tồn kho khi hai thu ngân cùng bấm thanh toán một sản phẩm cuối cùng.

### 2. Vì sao phân tách rành mạch giữa tầng BUS và DAL?
* **Tuân thủ nguyên tắc phân tách trách nhiệm (Separation of Concerns):**
  * **DAL (Data Access Layer):** Chỉ đảm nhận nhiệm vụ duy nhất là kết nối CSDL, chuẩn bị tham số `SqlParameter`, thực thi câu lệnh SQL và trả về kết quả thô (`DataTable`, `DataRow`, `int`). DAL không chứa logic phán đoán đúng/sai về mặt nghiệp vụ kinh doanh.
  * **BUS (Business Logic Layer):** Đóng vai trò bộ não của ứng dụng. Chịu trách nhiệm kiểm tra tính hợp lệ của dữ liệu đầu vào (Validation), thực thi các công thức tính toán (tính tiền chiết khấu %, chiết khấu tiền mặt, quy đổi điểm thưởng sang tiền, phân hạng thành viên, băm mật khẩu).
* **Khả năng kiểm thử (Testability):** Việc bóc tách các phép tính thành các hàm thuần túy (Pure Functions) ở tầng BUS giúp ta có thể viết Unit Test kiểm thử 100% công thức nghiệp vụ (như tính tiền, tích điểm, xét hạng) mà hoàn toàn không cần phải kết nối đến CSDL hay bật giao diện WinForms.

### 3. Vì sao dùng ràng buộc CHECK và UNIQUE trong Cơ sở dữ liệu?
* **Phòng thủ đa tầng (Defense in Depth):** Mặc dù tầng GUI và BUS đã thực hiện kiểm tra dữ liệu đầu vào, việc cài đặt ràng buộc ở tầng CSDL là chốt chặn an toàn cuối cùng. Điều này bảo vệ dữ liệu khỏi bị sai hỏng kể cả khi lập trình viên viết sót điều kiện kiểm tra ở ứng dụng, hoặc khi quản trị viên thực hiện chỉnh sửa dữ liệu trực tiếp bằng SQL Server Management Studio (SSMS).
* **Ràng buộc `UNIQUE (TenDangNhap)`:** Đảm bảo mỗi nhân viên chỉ có một tài khoản đăng nhập duy nhất, loại bỏ hoàn toàn khả năng trùng lặp tài khoản.
* **Ràng buộc `CHECK (GioiTinh IN (0, 1, 2))`:** Giới hạn giá trị của cột `GioiTinh` chỉ nhận 3 trạng thái chuẩn hóa (0: Không xác định, 1: Nam, 2: Nữ), ngăn chặn việc chèn các số bất kỳ làm vỡ giao diện hiển thị.
* **Ràng buộc `CHECK (TrangThai IN (N'Đang làm việc', N'Nghỉ việc'))`:** Đảm bảo trạng thái công tác của nhân sự luôn tuân thủ đúng từ khóa quy định trong hệ thống phân quyền.

---

## ✨ CÁC CHỨC NĂNG ĐÃ TRIỂN KHAI THỰC TẾ

1. **Màn hình Bán hàng (POS Terminal - `ucSell` & `frmPayment`):**
   * Hiển thị danh mục sản phẩm trực quan, lọc nhanh theo kích cỡ, màu sắc.
   * Thêm/sửa số lượng sản phẩm trong giỏ hàng, tự động tính tổng tiền hàng.
   * Áp dụng chiết khấu theo phần trăm (%) hoặc giảm tiền mặt trực tiếp (VND).
   * Tra cứu khách hàng theo số điện thoại; tự động tính phần trăm giảm giá theo hạng thẻ.
   * Thanh toán an toàn với `SqlTransaction`, tự động trừ kho nguyên tử và tích lũy điểm thưởng.
2. **Quản lý Sản phẩm & Biến thể (`ucProducts` & Dialogs):**
   * Quản lý danh mục quần áo, sản phẩm cha và các biến thể chi tiết (Size: S, M, L, XL; Màu sắc; Giá bán; Tồn kho).
   * Cập nhật trạng thái đang bán / ngừng bán.
3. **Quản lý Nhập kho (`ucStockIn`):**
   * Lập phiếu nhập hàng từ nhà cung cấp với nhiều mặt hàng cùng lúc.
   * Cập nhật tự động số lượng tồn kho theo giao dịch nhập.
4. **Quản lý Khách hàng & Hạng thành viên (`ucCustomer`):**
   * Lưu trữ hồ sơ khách hàng, lịch sử mua hàng và tổng chi tiêu.
   * Tự động tích lũy điểm (`1.000đ = 1 điểm`) và phân hạng thành viên theo các mốc:
     * **Hạng Đồng:** < 100 điểm (Chiết khấu 0%)
     * **Hạng Bạc:** 100 - 199 điểm (Chiết khấu 0%)
     * **Hạng Vàng:** 200 - 299 điểm (Chiết khấu 5%)
     * **Hạng Đen (VIP):** >= 300 điểm (Chiết khấu 10%)
5. **Quản lý Nhân sự & Bảo mật (`ucStaff` & `frmLogin`):**
   * Phân quyền 3 cấp độ: `SuperManager`, `Manager`, `Staff`.
   * **Bảo mật mật khẩu:** Mã hóa băm một chiều kèm muối ngẫu nhiên bằng thuật toán **BCrypt** qua thư viện `BCrypt.Net-Next`. CSDL không lưu mật khẩu thô.
   * Đổi mật khẩu có kiểm tra độ mạnh mật khẩu và xác thực mật khẩu cũ bằng BCrypt.
6. **Báo cáo & Thống kê (`ucHome`, `ucReport`):**
   * Dashboard trang chủ: Doanh thu hôm nay, số đơn hàng mới, cảnh báo mặt hàng sắp hết kho (< 5 cái), số khách hàng mới trong tháng.
   * Biểu đồ doanh thu hàng tháng và bảng xếp hạng Top 5 sản phẩm bán chạy nhất.
7. **Hệ thống Kiểm thử Tự động (`FashionPos.Tests`):**
   * 15 ca kiểm thử MSTest độc lập bao phủ toàn bộ các trường hợp biên của nghiệp vụ tính tiền, tính điểm, xếp hạng và kiểm tra định dạng dữ liệu.

---

## ⚠️ HẠN CHẾ VÀ VIỆC SẼ LÀM TIẾP

Dự án được xây dựng với mục tiêu phục vụ đồ án học phần và làm sản phẩm minh chứng năng lực phỏng vấn thực tập sinh .NET. Nhìn nhận một cách thẳng thắn theo tiêu chuẩn kỹ thuật phần mềm, dự án vẫn còn các hạn chế cần hoàn thiện:

### Hạn chế hiện tại:
1. **Truyền nhận dữ liệu qua `DataTable` / `DataRow`:**
   * Một số phương thức giữa BUS và DAL vẫn trả về `DataTable` thay vì ánh xạ hoàn toàn sang danh sách các đối tượng DTO mạnh kiểu (`List<T>`). Điều này khiến việc bắt lỗi thời gian biên dịch (Compile-time) bị hạn chế khi tên cột CSDL thay đổi.
2. **Cấu hình chuỗi kết nối (Connection String):**
   * Hiện tại chuỗi kết nối đang được quản lý tập trung ở biến tĩnh trong lớp `DataHelper.cs` thay vì đọc từ file cấu hình `App.config` qua `ConfigurationManager`.
3. **In hóa đơn vật lý & Xuất báo cáo:**
   * Hệ thống mới hiển thị thông tin hóa đơn và báo cáo trên DataGridView giao diện, chưa tích hợp lệnh in trực tiếp ra máy in hóa đơn nhiệt khổ 80mm (ESC/POS) và chưa có nút xuất dữ liệu ra file Excel (`.xlsx`).
4. **Phạm vi nền tảng:**
   * Là ứng dụng WinForms chạy trên .NET Framework 4.8, hệ thống chỉ chạy được trên hệ điều hành Windows, chưa hỗ trợ đa nền tảng hoặc bán hàng trực tuyến qua nền tảng Web/Mobile.

### Kế hoạch phát triển tiếp theo:
* [ ] Chuyển toàn bộ cấu hình kết nối CSDL sang thẻ `<connectionStrings>` trong `App.config`.
* [ ] Refactor toàn bộ phương thức truy vấn DAL để map dữ liệu tự động sang danh sách DTO, giảm thiểu sự phụ thuộc vào `DataTable`.
* [ ] Tích hợp thư viện `ClosedXML` để hỗ trợ xuất báo cáo doanh thu và danh sách tồn kho ra file Excel.
* [ ] Tích hợp in hóa đơn thanh toán trực tiếp qua cổng máy in POS.
* [ ] Nghiên cứu chuyển đổi lõi nghiệp vụ sang ASP.NET Core Web API (.NET 8) khi có nhu cầu mở rộng hệ thống thành chuỗi nhiều chi nhánh đồng bộ qua đám mây.

---

## 🚀 HƯỚNG DẪN CÀI ĐẶT & CHẠY DỰ ÁN

### 1. Yêu cầu môi trường
* Hệ điều hành: Windows 10 / 11.
* Microsoft Visual Studio 2019 hoặc Visual Studio 2022 (cài đặt workload *.NET desktop development*).
* Microsoft SQL Server 2016 trở lên (hoặc SQL Server Express).

### 2. Cài đặt Cơ sở dữ liệu
1. Mở **SQL Server Management Studio (SSMS)**.
2. Mở file script `Fashion.sql` (hoặc `infrastructure/db/Fashion.sql`).
3. Bấm **Execute (`F5`)** để tạo CSDL `FashionPOS`, cấu trúc bảng và toàn bộ dữ liệu mẫu ban đầu.

### 3. Cấu hình & Chạy ứng dụng
1. Mở solution `WindowsFormsApp1.sln` bằng Visual Studio.
2. Kiểm tra chuỗi kết nối trong file `DAL/DataHelper.cs` đảm bảo trỏ đúng vào SQL Server trên máy của bạn (mặc định: `Data Source=.\SQLEXPRESS; Initial Catalog=FashionPOS; Integrated Security=True`).
3. Chuột phải vào project `WindowsFormsApp1` -> Chọn **Set as Startup Project**.
4. Bấm **Start (`F5`)** để biên dịch và khởi chạy phần mềm.

### 4. Tài khoản Demo đăng nhập

| Tên đăng nhập | Mật khẩu | Quyền hạn (Role) | Chức năng truy cập |
| :--- | :---: | :--- | :--- |
| **`admin`** | `123456` | `SuperManager` | Toàn quyền quản trị hệ thống, cài đặt, doanh thu |
| **`quanly01`** | `123456` | `Manager` | Quản lý bán hàng, nhập kho, sản phẩm, nhân viên |
| **`nhanvien01`** | `123456` | `Staff` | Thu ngân bán hàng tại quầy (POS), xem tồn kho |

### 5. Cách chạy kiểm thử tự động (Unit Tests)
* **Trong Visual Studio:**
  1. Mở thanh menu: **Test** -> **Test Explorer** (Phím tắt: `Ctrl + E, T`).
  2. Bấm nút **Run All Tests** (Phím tắt: `Ctrl + R, A`).
  3. Toàn bộ 15 ca kiểm thử trong `FashionPos.Tests` sẽ chạy và hiển thị trạng thái Passed màu xanh.
* **Bằng dòng lệnh (CLI):**
  ```bash
  cd legacy_winforms/Source_FashionPos/FashionPos.Tests
  dotnet test -f net8.0
  ```
