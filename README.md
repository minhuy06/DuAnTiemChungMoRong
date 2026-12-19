# Website Quản lý Tiêm chủng Mở rộng & Dịch vụ cho Trẻ em

> Dự án cuối kỳ học phần **Lập trình Web Nâng cao** — Xây dựng hệ thống quản lý tiêm chủng đa phân hệ kết hợp **ASP.NET Core MVC (.NET 10)**, **RESTful API (.NET 10)**, **Frontend (HTML/CSS/Vanilla JS)** và **Machine Learning (ML.NET)** đồng bộ trên cùng một cơ sở dữ liệu **SQL Server** (`QL_TiemChungTreEm_DaNang`).

---

## 1. Phân công nhiệm vụ nhóm (Full-Stack)

> **Nguyên tắc phân công:** Mỗi người phụ trách trọn gói một mảng nghiệp vụ xuyên suốt từ **Database → `WebsiteTCMR.Shared` / `WebsiteTCMR.Data` → `WebsiteTCMR.Api` → `Frontend (wwwroot)` → `WebsiteTCMR.Web`**, kèm theo hạng mục hạ tầng nền tảng dùng chung.

### 1.1. Bảng tổng hợp phân công 4 thành viên

| STT | Thành viên | Mã SV | Mảng nghiệp vụ phụ trách (Full-Stack) | Hạng mục nền tảng |
| :-: | :--- | :--- | :--- | :--- |
| **1** | **Võ Minh Huy** *(Nhóm trưởng)* | `2415053122117` | **Tài khoản, Phân quyền, Quản lý Người dùng & Cấu hình hệ thống** | **Nhóm trưởng**, dựng khung Solution, cơ chế xác thực `Auth/JWT`/Cookie, duyệt PR **& Chuẩn bị dữ liệu, huấn luyện mô hình ML.NET (`WebsiteTCMR.ML`, `ml-data/`)** |
| **2** | **Trương Văn Chiến** | `2415053122104` | **Danh mục Y tế, Vắc-xin, Quản lý Lô tồn kho & Cổng thông tin Tra cứu** | Chuẩn hóa & quản trị Script CSDL (`database/SQLDatabase.sql`) & tầng dữ liệu EF Core (`WebsiteTCMR.Data`) |
| **3** | **Phạm Duy Hưng** | `2415053122116` | **Hồ sơ Trẻ em, Đặt lịch hẹn, Tiếp nhận Lễ tân & Thanh toán hóa đơn** | Khung giao diện dùng chung (`_Layout.cshtml`, `base.css`, `config.js` / `apiClient.js`) |
| **4** | **Võ Quốc Khánh** | `2415053122121` | **Khám sàng lọc, Thực hiện tiêm, Theo dõi sau tiêm & Sổ/Chứng nhận tiêm chủng** | Chuẩn hóa thư viện dùng chung `WebsiteTCMR.Shared` (`DTOs`, `Enums`, `Constants`), tiện ích biểu mẫu in ấn & mã QR |

---

### 1.2. Chi tiết phạm vi Full-Stack theo Sơ đồ Use Case & CSDL

#### Võ Minh Huy (Nhóm trưởng) — Tài khoản, Phân quyền, Hồ sơ Người dùng & Machine Learning (`ML.NET`)
* **Tác nhân & Use Case đảm nhận:**
  * *Khách vãng lai:* Đăng ký tài khoản; Đăng nhập hệ thống.
  * *Phụ huynh / Người giám hộ:* Xem thông tin cá nhân, Cập nhật thông tin cá nhân.
  * *Quản trị hệ thống (Admin):* Phân quyền người dùng; Xem danh sách người dùng; Cập nhật dữ liệu tài khoản *(bao gồm Cập nhật dữ liệu nhân sự & Cập nhật dữ liệu tài khoản khách hàng)*; Cấu hình tham số hệ thống.
* **Bảng CSDL phụ trách chính:** `tbVaiTro`, `tbTaiKhoan`, `tbNhanSuYTe`, `tbKhachHangPhuHuynh`.
* **Triển khai Full-Stack & AI:**
  * **`WebsiteTCMR.ML` & `ml-data/`:** Thu thập, làm sạch tập dữ liệu `.csv`, huấn luyện mô hình học máy với ML.NET Model Builder (`MainModel.mbconfig`) và xây dựng `PredictService` phục vụ đánh giá/dự báo thông minh trong quy trình tiêm chủng.
  * **`WebsiteTCMR.Api` + `Frontend (wwwroot)`:** API xác thực JWT (`/api/auth`), quản lý hồ sơ cá nhân (`/api/profile`), tích hợp endpoint dự đoán AI; giao diện Đăng ký, Đăng nhập và Quản lý thông tin cá nhân cho Phụ huynh.
  * **`WebsiteTCMR.Web` (MVC):** Phân hệ Admin quản lý danh sách người dùng, cấp phát/khóa tài khoản, quản lý hồ sơ nhân sự y tế (`SoCCHN`, `SoGCNATT`), phân quyền theo vai trò, cấu hình tham số hệ thống; báo cáo thống kê cơ cấu tài khoản, danh sách nhân sự y tế theo cơ sở/chuyên môn và cảnh báo hạn giấy chứng nhận an toàn tiêm chủng (`HanGCNATT`).

#### Trương Văn Chiến — Danh mục Y tế, Quản lý Lô Vắc-xin & Cổng Tra cứu Công khai
* **Tác nhân & Use Case đảm nhận:**
  * *Khách vãng lai:* Xem thông tin chung *(bao gồm Tra cứu thông tin vắc-xin & Tra cứu cẩm nang y tế)*.
  * *Quản trị hệ thống (Admin):* Cấu hình dữ liệu danh mục *(Cấu hình cơ sở y tế, Cấu hình danh mục phòng khám, Cấu hình khung giờ đặt hẹn, Danh mục vắc-xin & Quản lý lô vắc-xin)*; Xuất báo cáo thống kê danh mục/tồn kho.
  * *Bác sĩ tiêm:* Xem danh sách vắc-xin và tra cứu lô vắc-xin lưu hành tại cơ sở.
* **Bảng CSDL phụ trách chính:** `tbCoSoYTe`, `tbDanhMucPhongKham`, `tbDanhMucKhungGio`, `tbDanhMucVacXin`, `tbLoVacXin`, `tbCoSoLoVacXin`.
* **Triển khai Full-Stack:**
  * **`WebsiteTCMR.Api` + `Frontend (wwwroot)`:** API công khai danh mục vắc-xin (TCMR & dịch vụ), cơ sở tiêm chủng, khung giờ hoạt động và bài viết cẩm nang; giao diện Trang chủ, Tra cứu vắc-xin (lọc theo độ tuổi, nhóm chương trình, đơn giá) và Cẩm nang y tế.
  * **`WebsiteTCMR.Web` (MVC):** Phân hệ Admin cấu hình Cơ sở y tế, Phòng khám chức năng (`SucChuaMoiCa`), Khung giờ đặt hẹn (`SoCaToiDa`, `KhoaDatLich`), Danh mục vắc-xin và quản lý nhập/xuất/niêm phong Lô vắc-xin tại cơ sở; báo cáo kiểm kê tồn kho lô vắc-xin theo từng cơ sở y tế, cảnh báo lô vắc-xin sắp hết hạn sử dụng (`HSD`) và báo cáo tổng hợp độ phủ danh mục vắc-xin.

#### Phạm Duy Hưng — Hồ sơ Trẻ em, Đặt lịch hẹn, Tiếp nhận Lễ tân & Thanh toán
* **Tác nhân & Use Case đảm nhận:**
  * *Phụ huynh / Người giám hộ:* Cập nhật hồ sơ con em; Đăng ký lịch hẹn; Hủy lịch hẹn.
  * *Lễ tân:* Xem danh sách lịch hẹn; Tạo lịch hẹn & Xác nhận lịch hẹn; Hủy lịch hẹn; Cập nhật hồ sơ người giám hộ; Xử lý hồ sơ bệnh nhân *(tiếp nhận & cấp số thứ tự vào phòng khám)*; Xác nhận thanh toán & In hóa đơn.
* **Bảng CSDL phụ trách chính:** `tbHoSoTre`, `tbLichHen`, `tbHoSoTiemChung`, `tbHoaDonThanhToan`, `tbChiTietHoaDon`.
* **Triển khai Full-Stack:**
  * **`WebsiteTCMR.Api` + `Frontend (wwwroot)`:** API quản lý hồ sơ trẻ em (`tbHoSoTre`, tiền sử dị ứng), kiểm tra chỗ trống khung giờ và đặt/hủy lịch hẹn trực tuyến; giao diện Phụ huynh thêm/sửa hồ sơ con em, đặt lịch tiêm và quản lý danh sách lịch hẹn.
  * **`WebsiteTCMR.Web` (MVC):** Phân hệ Lễ tân quản lý lịch hẹn (tạo mới tại quầy, xác nhận, hủy lịch), tra cứu/cập nhật thông tin người giám hộ, tiếp nhận bệnh nhi lập hồ sơ tiêm chủng (`tbHoSoTiemChung`, cấp `SoThuTu`), thu phí/xác nhận thanh toán (`tbHoaDonThanhToan`), xuất biểu mẫu In hóa đơn/biên lai thanh toán dịch vụ (`tbChiTietHoaDon`) và báo cáo đối chiếu doanh thu, thống kê tỷ lệ đặt hẹn/đến khám/hủy lịch theo ca.

#### Võ Quốc Khánh — Khám sàng lọc, Thực hiện tiêm, Theo dõi sau tiêm & Sổ Tiêm chủng
* **Tác nhân & Use Case đảm nhận:**
  * *Bác sĩ khám sàng lọc:* Xem danh sách chờ khám; Tra cứu hồ sơ và lịch sử tiêm chủng; Cập nhật kết quả khám sàng lọc *(bao gồm Tạo phiếu chuyển hồ sơ sang phòng tiêm, Tạo phiếu hẹn tiêm lại & In phiếu)*.
  * *Bác sĩ tiêm:* Xem danh sách cần tiêm; Cập nhật thông tin thực hiện tiêm *(ghi nhận mũi tiêm & trừ tồn kho lô vắc-xin)*.
  * *Điều dưỡng:* Xem danh sách theo dõi sau tiêm; Cập nhật kết quả theo dõi sau tiêm *(mở rộng: Lập biên bản cấp cứu hoặc chuyển viện & In giấy chứng nhận tiêm chủng)*.
  * *Phụ huynh / Người giám hộ:* Tra cứu lịch sử tiêm chủng & Xem chi tiết lịch sử tiêm chủng của trẻ.
* **Bảng CSDL phụ trách chính:** `tbPhieuSangLoc`, `tbChiTietChiDinh`, `tbThucHienTiem`, `tbHoSoTheoDoiSauTiem`, `tbChiTietTheoDoiSauTiem`, `tbGiayChungNhanTiemChung`.
* **Triển khai Full-Stack:**
  * **`WebsiteTCMR.Api` + `Frontend (wwwroot)`:** API tra cứu sổ tiêm chủng điện tử, chi tiết mũi tiêm, lịch hẹn mũi kế tiếp và xác thực mã QR chứng nhận; giao diện Phụ huynh tra cứu lịch sử tiêm chủng chi tiết và xem Giấy chứng nhận điện tử của trẻ.
  * **`WebsiteTCMR.Web` (MVC):** Phân hệ Lâm sàng liên hoàn dành cho Bác sĩ khám sàng lọc (nhập sinh hiệu, kết luận đủ điều kiện/tạm hoãn, gọi gợi ý từ `WebsiteTCMR.ML`, chỉ định vắc-xin, in phiếu chuyển phòng tiêm/phiếu hẹn tiêm lại), Bác sĩ tiêm (xác nhận thực hiện tiêm theo lô) và Điều dưỡng (theo dõi 30 phút sau tiêm, ghi nhận phản ứng, lập biên bản cấp cứu/chuyển viện, in giấy chứng nhận tiêm chủng kèm `QRDinhDanh`) cùng báo cáo thống kê kết quả tiêm chủng & phản ứng sau tiêm toàn hệ thống.

---

## 2. Tác nhân & Vai trò trong hệ thống

Hệ thống phục vụ **8 nhóm tác nhân** trên sơ đồ Use Case (tương ứng khách vãng lai không cần đăng nhập và **7 vai trò định danh** trong bảng `tbVaiTro`):

| Mã vai trò (`tbVaiTro`) | Tác nhân trên Use Case | Phân hệ sử dụng chính |
| :--- | :--- | :--- |
| *(Công khai)* | **Khách vãng lai (`KhachVangLai`)** | `Frontend (wwwroot)` + `WebsiteTCMR.Api` |
| `VT_PHUHUYNH` | **Phụ huynh / Người giám hộ (`PhuHuynh`)** | `Frontend (wwwroot)` + `WebsiteTCMR.Api` |
| `VT_LETAN` | **Lễ tân (`LeTan`)** | `WebsiteTCMR.Web` (Tiếp nhận, Thu ngân, In hóa đơn) |
| `VT_BSSANGLOC` | **Bác sĩ khám sàng lọc (`BacSiKhamSangLoc`)** | `WebsiteTCMR.Web` (Khám sàng lọc, In phiếu) + `WebsiteTCMR.ML` |
| `VT_BSTIEM` | **Bác sĩ tiêm (`BacSiTiem`)** | `WebsiteTCMR.Web` (Thực hiện tiêm & Trừ tồn kho lô) |
| `VT_DIEUDUONG` | **Điều dưỡng (`DieuDuong`)** | `WebsiteTCMR.Web` (Theo dõi sau tiêm, In GCN tiêm chủng, Biên bản) |
| `VT_QUANLYDM` | **Quản lý danh mục (`QuanLyDanhMuc`)** | `WebsiteTCMR.Web` (Cơ sở, phòng khám, khung giờ, vắc-xin & kho) |
| `VT_ADMIN` | **Quản trị hệ thống (`Admin`)** | `WebsiteTCMR.Web` (Quản lý người dùng/vai trò và xem thống kê tổng hợp) |

---

## 3. Kiến trúc hệ thống & Cấu trúc thư mục

Hệ thống áp dụng mô hình **Multi-Project Solution** đồng nhất hoàn toàn trên nền tảng **`.NET 10.0`** (ASP.NET Core MVC, ASP.NET Core Web API, Entity Framework Core & ML.NET), đồng bộ dữ liệu qua cơ sở dữ liệu SQL Server duy nhất `QL_TiemChungTreEm_DaNang` (gồm **21 bảng** chia thành 5 nhóm nghiệp vụ).

```text
WebsiteTCMR/
├── WebsiteTCMR.slnx                # File Solution quản lý toàn bộ 5 project .NET 10
├── WebsiteTCMR.slnLaunch.user      # Cấu hình khởi chạy đồng thời Api & Web MVC
├── .gitignore                      # Chặn bin/, obj/, .vs/, file cấu hình bí mật
├── README.md                       # Tài liệu kiến trúc, phân công & hướng dẫn cài đặt
├── database/                       # Script khởi tạo CSDL (21 bảng) & dữ liệu mẫu Đà Nẵng
│   └── SQLDatabase.sql
├── ml-data/                        # Tập dữ liệu .csv gốc dùng huấn luyện mô hình ML.NET
├── WebsiteTCMR.Shared/             # [01-Core] Class Library (.NET 10) - DTOs, Enums, Constants
├── WebsiteTCMR.Data/               # [01-Core] Class Library (.NET 10) - EF Core DbContext, Entities & Services
├── WebsiteTCMR.ML/                 # [01-Core] Class Library (.NET 10) - MainModel.mbconfig & PredictService
├── WebsiteTCMR.Api/                # [02-Backend] ASP.NET Core Web API (.NET 10) + wwwroot (Frontend SPA/MPA)
└── WebsiteTCMR.Web/                # [03-WebApps] ASP.NET Core MVC (.NET 10) - Cổng Quản trị, Y tế, In ấn & Báo cáo
```

### Phân vai công nghệ

| Project | Nền tảng | Vai trò chính |
| :--- | :--- | :--- |
| `WebsiteTCMR.Shared` | `.NET 10.0` | Chứa DTO, Enum và hằng số dùng chung xuyên suốt giữa tầng dữ liệu, Web API và Web MVC. |
| `WebsiteTCMR.Data` | `.NET 10.0` | Tầng truy cập dữ liệu Entity Framework Core (`AppDbContext`, 21 Entity) và các nghiệp vụ nền dùng chung (`AuthService`,...). |
| `WebsiteTCMR.ML` | `.NET 10.0` | Đóng gói mô hình học máy (`MainModel.mbconfig`, `.mlnet`) và dịch vụ dự đoán chạy in-process cùng `WebsiteTCMR.Api` / `WebsiteTCMR.Web`. |
| `WebsiteTCMR.Api` | `.NET 10.0` | Cung cấp RESTful API (JSON, JWT), gọi dự đoán AI và phục vụ trực tiếp giao diện Khách hàng/Phụ huynh trong `wwwroot/`. |
| `WebsiteTCMR.Web` | `.NET 10.0` | Cổng Quản trị hệ thống, Nghiệp vụ y tế nội bộ, Xuất biểu mẫu in ấn và Báo cáo thống kê cho Admin, Lễ tân, Bác sĩ và Điều dưỡng (Razor View SSR, Cookie Auth). |

---

## 4. Yêu cầu môi trường (Bắt buộc trước khi chạy)

Mở **Visual Studio Installer → Modify** và đảm bảo đã cài đặt đầy đủ các thành phần sau:

* **Workloads:**
  * `ASP.NET and web development`
* **Individual components:**
  * `ML.NET Model Builder`
  * `SQL Server Express LocalDB`
* **SDK:** `.NET 10.0 SDK`

---

## 5. Hướng dẫn cài đặt và chạy dự án

### Bước 1: Clone mã nguồn
```bash
git clone https://github.com/minhuy06/DuAnTiemChungMoRong.git
cd DuAnTiemChungMoRong
```

### Bước 2: Khởi tạo cơ sở dữ liệu (SQL Server LocalDB)
Cả nhóm thống nhất sử dụng `(localdb)\MSSQLLocalDB` với **Windows Authentication** (tên chuỗi kết nối `MainDb`, cơ sở dữ liệu `QL_TiemChungTreEm_DaNang`, không dùng tài khoản `sa` hay `AttachDbFilename`).

1. Mở **SQL Server Management Studio (SSMS)** hoặc **SQL Server Object Explorer** trong Visual Studio.
2. Kết nối tới Server: `(localdb)\MSSQLLocalDB` (Authentication: `Windows Authentication`).
3. Mở và thực thi tệp `database/SQLDatabase.sql` để tạo CSDL `QL_TiemChungTreEm_DaNang` cùng 21 bảng và dữ liệu mẫu.
4. Nếu CSDL đã được tạo trước đó, chạy tiếp `database/04_XacMinhHoSoTre.sql` để thêm thông tin người/thời điểm xác minh và đặt mặc định hồ sơ trẻ mới là **Chưa xác minh**. Nếu vừa tạo CSDL từ `SQLDatabase.sql` bản hiện tại thì không cần chạy lại script này.

### Bước 3: Cấu hình khóa bảo mật (User Secrets cho JWT)
Không ghi cứng `Jwt:SecretKey` vào `appsettings.json`. Chạy lệnh sau tại thư mục gốc Solution:

```powershell
dotnet user-secrets init --project WebsiteTCMR.Api
dotnet user-secrets set "Jwt:SecretKey" "Thay-Bang-Chuoi-Bi-Mat-Dai-Toi-Thieu-32-Ky-Tu" --project WebsiteTCMR.Api
```

### Bước 4: Cấu hình Visual Studio và khởi chạy
1. Mở tệp `WebsiteTCMR.slnx` bằng Visual Studio.
2. Kiểm tra thanh công cụ phía trên: **Solution Platforms** bắt buộc để **`Any CPU`** hoặc **`x64`** *(tuyệt đối không chuyển sang `x86` vì ML.NET sẽ báo lỗi `BadImageFormatException`)*.
3. Chuột phải vào tên Solution → **Configure Startup Projects...** → chọn **Multiple startup projects**:
   * `WebsiteTCMR.Shared`: **None**
   * `WebsiteTCMR.Data`: **None**
   * `WebsiteTCMR.ML`: **None**
   * `WebsiteTCMR.Api`: **Start**
   * `WebsiteTCMR.Web`: **Start**
4. Nhấn **Ctrl + Shift + B** để Rebuild toàn bộ Solution (đảm bảo `5 succeeded, 0 failed`).
5. Nhấn **F5** để chạy đồng thời cả 2 phân hệ Web.

### Địa chỉ truy cập cục bộ (Local Ports)

| Phân hệ | Địa chỉ mặc định (HTTPS) | Địa chỉ HTTP dự phòng | Ghi chú |
| :--- | :--- | :--- | :--- |
| **Frontend + RESTful API (`WebsiteTCMR.Api`)** | `https://localhost:7031` | `http://localhost:5095` | Cổng Phụ huynh/Khách (`index.html`) & `/api/*` |
| **Cổng Quản trị & Y tế (`WebsiteTCMR.Web`)** | `https://localhost:7180` | `http://localhost:5192` | Phân hệ Admin, Lễ tân, Bác sĩ & Điều dưỡng (MVC, In phiếu & Báo cáo) |

---

## 6. Quy ước làm việc nhóm trên GitHub

* **Cấu trúc nhánh (theo nghiệp vụ Full-Stack):**
  * `main`: Bản ổn định để demo/nộp bài. **Cấm push trực tiếp.**
  * `develop`: Nhánh tích hợp toàn hệ thống.
  * `feat/<nghiep-vu>-<tinh-nang>`: Nhánh phát triển chức năng tách từ `develop` (ví dụ: `feat/auth-rbac`, `feat/ml-risk-model`, `feat/catalog-vaccine`, `feat/booking-billing`, `feat/clinical-screening`).
* **Chuẩn thông điệp Commit:**
  * `feat(auth): implement jwt login and role-based user management`
  * `feat(catalog): add vaccine batch inventory management and public search`
  * `feat(booking): add child profile crud and appointment slot validation`
  * `feat(clinical): add pre-vaccination screening and certificate printing`
  * `chore(ml): add training dataset and PredictService wrapper`
* **Lưu ý chống xung đột khi cả 4 thành viên cùng làm Full-Stack:**
  * Mỗi thành viên tạo Controller, View và trang JS/CSS theo đúng thư mục/tiền tố nghiệp vụ của mình để không đụng tệp của nhau.
  * Mọi thay đổi đối với `database/SQLDatabase.sql`, `WebsiteTCMR.Data` hoặc `WebsiteTCMR.Shared` cần thông qua Pull Request để Nhóm trưởng và thành viên phụ trách nền tảng kiểm tra đồng bộ toàn hệ thống.
  * Luôn chạy `git status` trước khi commit để đảm bảo không đẩy nhầm `bin/`, `obj/`, `.vs/` hay cấu hình cá nhân.
