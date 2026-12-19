CREATE DATABASE QL_TiemChungTreEm_DaNang;
GO

USE QL_TiemChungTreEm_DaNang;
GO

-- ============================================================================
-- NHÓM 1: CÁC BẢNG DANH MỤC GỐC (KHÔNG PHỤ THUỘC KHÓA NGOẠI)
-- ============================================================================

-- 1. Bảng tbVaiTro
CREATE TABLE tbVaiTro (
    MaVaiTro   VARCHAR(30)   NOT NULL,
    TenVaiTro  NVARCHAR(100) NOT NULL,
    MoTa       NVARCHAR(500) NULL,
    TrangThai  NVARCHAR(30)  NOT NULL CONSTRAINT DF_tbVaiTro_TrangThai DEFAULT N'Hoạt động',
    NgayTao    DATETIME2     NOT NULL CONSTRAINT DF_tbVaiTro_NgayTao DEFAULT SYSDATETIME(),
    CONSTRAINT PK_tbVaiTro PRIMARY KEY (MaVaiTro),
    CONSTRAINT UQ_tbVaiTro_TenVaiTro UNIQUE (TenVaiTro)
);
GO

-- 2. Bảng tbCoSoYTe
CREATE TABLE tbCoSoYTe (
    MaCoSo     VARCHAR(20)   NOT NULL,
    TenCoSo    NVARCHAR(200) NOT NULL,
    LoaiCoSo   NVARCHAR(100) NOT NULL,
    DiaChi     NVARCHAR(300) NULL,
    SDT        VARCHAR(30)   NULL,
    GioLamViec NVARCHAR(200) NULL,
    CONSTRAINT PK_tbCoSoYTe PRIMARY KEY (MaCoSo)
);
GO

-- 3. Bảng tbDanhMucVacXin
CREATE TABLE tbDanhMucVacXin (
    MaVacXin               VARCHAR(30)   NOT NULL,
    TenVacXin              NVARCHAR(150) NOT NULL,
    MoTa                   NVARCHAR(500) NOT NULL,
    NhomChuongTrinh        NVARCHAR(50)  NOT NULL,
    NhaSanXuat             NVARCHAR(150) NOT NULL,
    DoTuoiChiDinh          NVARCHAR(100) NOT NULL,
    SoMuiCoBan             INT           NOT NULL CONSTRAINT DF_tbDanhMucVacXin_SoMuiCoBan DEFAULT 1,
    KhoangCachToiThieuNgay INT           NOT NULL CONSTRAINT DF_tbDanhMucVacXin_KhoangCach DEFAULT 0,
    ViTriTiem              NVARCHAR(100) NOT NULL,
    DonGia                 DECIMAL(18,0) NOT NULL CONSTRAINT DF_tbDanhMucVacXin_DonGia DEFAULT 0,
    TrangThai              NVARCHAR(30)  NOT NULL CONSTRAINT DF_tbDanhMucVacXin_TrangThai DEFAULT N'Hoạt động',
    CONSTRAINT PK_tbDanhMucVacXin PRIMARY KEY (MaVacXin),
    CONSTRAINT CK_tbDanhMucVacXin_SoMuiCoBan CHECK (SoMuiCoBan >= 1),
    CONSTRAINT CK_tbDanhMucVacXin_KhoangCach CHECK (KhoangCachToiThieuNgay >= 0),
    CONSTRAINT CK_tbDanhMucVacXin_DonGia CHECK (DonGia >= 0)
);
GO

-- 4. Bảng tbDanhMucKhungGio
CREATE TABLE tbDanhMucKhungGio (
    MaKhungGio  VARCHAR(20)   NOT NULL,
    CaLam       NVARCHAR(30)  NOT NULL,
    GioBatDau   TIME          NOT NULL,
    GioKetThuc  TIME          NOT NULL,
    SoCaToiDa   INT           NOT NULL,
    NgayApDung  NVARCHAR(150) NOT NULL,
    KhoaDatLich INT           NOT NULL CONSTRAINT DF_tbDanhMucKhungGio_KhoaDatLich DEFAULT 2,
    TrangThai   NVARCHAR(30)  NOT NULL CONSTRAINT DF_tbDanhMucKhungGio_TrangThai DEFAULT N'Hoạt động',
    CONSTRAINT PK_tbDanhMucKhungGio PRIMARY KEY (MaKhungGio),
    CONSTRAINT CK_tbDanhMucKhungGio_Gio CHECK (GioKetThuc > GioBatDau),
    CONSTRAINT CK_tbDanhMucKhungGio_SoCaToiDa CHECK (SoCaToiDa > 0),
    CONSTRAINT CK_tbDanhMucKhungGio_KhoaDatLich CHECK (KhoaDatLich >= 0)
);
GO

-- ============================================================================
-- NHÓM 2: TÀI KHOẢN, PHÒNG KHÁM, LÔ VẮC-XIN & TỒN KHO CƠ SỞ
-- ============================================================================

-- 5. Bảng tbTaiKhoan
CREATE TABLE tbTaiKhoan (
    MaTK        VARCHAR(30)   NOT NULL,
    MaVaiTro    VARCHAR(30)   NOT NULL,
    TenDangNhap VARCHAR(50)   NOT NULL,
    HoTen       NVARCHAR(150) NOT NULL,
    NgaySinh    DATE          NULL,
    GioiTinh    NVARCHAR(10)  NULL,
    MatKhau     VARCHAR(256)  NOT NULL,
    TrangThai   NVARCHAR(30)  NOT NULL CONSTRAINT DF_tbTaiKhoan_TrangThai DEFAULT N'Đang hoạt động',
    CONSTRAINT PK_tbTaiKhoan PRIMARY KEY (MaTK),
    CONSTRAINT FK_tbTaiKhoan_tbVaiTro FOREIGN KEY (MaVaiTro) REFERENCES tbVaiTro(MaVaiTro),
    CONSTRAINT UQ_tbTaiKhoan_TenDangNhap UNIQUE (TenDangNhap),
    CONSTRAINT CK_tbTaiKhoan_NgaySinh CHECK (DATEDIFF(YEAR, NgaySinh, GETDATE()) >= 18),
    CONSTRAINT CK_tbTaiKhoan_GioiTinh CHECK (GioiTinh IN (N'Nam', N'Nữ', N'Khác'))
);
GO

-- 6. Bảng tbDanhMucPhongKham
CREATE TABLE tbDanhMucPhongKham (
    MaPhong       VARCHAR(30)   NOT NULL,
    MaCoSo        VARCHAR(20)   NOT NULL,
    TenPhong      NVARCHAR(150) NOT NULL,
    PhanLoaiPhong NVARCHAR(50)  NOT NULL,
    SucChuaMoiCa  INT           NOT NULL,
    ViTriTang     NVARCHAR(100) NULL,
    TrangThai     NVARCHAR(30)  NOT NULL CONSTRAINT DF_tbDanhMucPhongKham_TrangThai DEFAULT N'Hoạt động',
    CONSTRAINT PK_tbDanhMucPhongKham PRIMARY KEY (MaPhong),
    CONSTRAINT FK_tbDanhMucPhongKham_tbCoSoYTe FOREIGN KEY (MaCoSo) REFERENCES tbCoSoYTe(MaCoSo),
    CONSTRAINT CK_tbDanhMucPhongKham_SucChua CHECK (SucChuaMoiCa > 0)
);
GO

-- 7. Bảng tbLoVacXin
CREATE TABLE tbLoVacXin (
    SoLoVacXin  VARCHAR(50)  NOT NULL,
    MaVacXin    VARCHAR(30)  NOT NULL,
    NgaySanXuat DATE         NULL,
    HSD         DATE         NOT NULL,
    TrangThai   NVARCHAR(30) NOT NULL CONSTRAINT DF_tbLoVacXin_TrangThai DEFAULT N'Đang lưu hành',
    CONSTRAINT PK_tbLoVacXin PRIMARY KEY (SoLoVacXin),
    CONSTRAINT FK_tbLoVacXin_tbDanhMucVacXin FOREIGN KEY (MaVacXin) REFERENCES tbDanhMucVacXin(MaVacXin),
    CONSTRAINT CK_tbLoVacXin_HSD CHECK (NgaySanXuat IS NULL OR HSD > NgaySanXuat)
);
GO

-- 8. Bảng tbCoSoLoVacXin
CREATE TABLE tbCoSoLoVacXin (
    MaLoCoSo      VARCHAR(30)   NOT NULL,
    MaCoSo        VARCHAR(20)   NOT NULL,
    SoLoVacXin    VARCHAR(50)   NOT NULL,
    SoLuongNhap   INT           NOT NULL,
    SoLuongTon    INT           NOT NULL,
    TrangThai     NVARCHAR(30)  NOT NULL CONSTRAINT DF_tbCoSoLoVacXin_TrangThai DEFAULT N'Đang sử dụng',
    LyDoNiemPhong NVARCHAR(500) NULL,
    CONSTRAINT PK_tbCoSoLoVacXin PRIMARY KEY (MaLoCoSo),
    CONSTRAINT FK_tbCoSoLoVacXin_tbCoSoYTe FOREIGN KEY (MaCoSo) REFERENCES tbCoSoYTe(MaCoSo),
    CONSTRAINT FK_tbCoSoLoVacXin_tbLoVacXin FOREIGN KEY (SoLoVacXin) REFERENCES tbLoVacXin(SoLoVacXin),
    CONSTRAINT UQ_tbCoSoLoVacXin_CoSo_Lo UNIQUE (MaCoSo, SoLoVacXin),
    CONSTRAINT CK_tbCoSoLoVacXin_SoLuongNhap CHECK (SoLuongNhap > 0),
    CONSTRAINT CK_tbCoSoLoVacXin_SoLuongTon CHECK (SoLuongTon >= 0 AND SoLuongTon <= SoLuongNhap)
);
GO

-- ============================================================================
-- NHÓM 3: NHÂN SỰ, PHỤ HUYNH & HỒ SƠ TRẺ
-- ============================================================================

-- 9. Bảng tbNhanSuYTe
CREATE TABLE tbNhanSuYTe (
    MaNhanSu          VARCHAR(30)   NOT NULL,
    MaTaiKhoan        VARCHAR(30)   NOT NULL,
    MaPhongPhuTrach   VARCHAR(30)   NULL,
    HocHamChucDanh    NVARCHAR(50)  NULL,
    ChucDanhChuyenMon NVARCHAR(150) NOT NULL,
    ChuyenMon         NVARCHAR(150) NULL,
    SoCCHN            VARCHAR(50)   NULL, -- UNIQUE (khi có giá trị) xử lý bằng Trigger/Filtered Index
    SoGCNATT          VARCHAR(50)   NULL,
    HanGCNATT         DATE          NULL,
    ChuKySo           BIT           NOT NULL CONSTRAINT DF_tbNhanSuYTe_ChuKySo DEFAULT 0,
    GhiChu            NVARCHAR(500) NULL,
    Email             VARCHAR(150)  NULL, -- UNIQUE (khi có giá trị) xử lý bằng Trigger/Filtered Index
    SDT               VARCHAR(10)   NOT NULL,
    CONSTRAINT PK_tbNhanSuYTe PRIMARY KEY (MaNhanSu),
    CONSTRAINT FK_tbNhanSuYTe_tbTaiKhoan FOREIGN KEY (MaTaiKhoan) REFERENCES tbTaiKhoan(MaTK),
    CONSTRAINT FK_tbNhanSuYTe_tbDanhMucPhongKham FOREIGN KEY (MaPhongPhuTrach) REFERENCES tbDanhMucPhongKham(MaPhong),
    CONSTRAINT UQ_tbNhanSuYTe_MaTaiKhoan UNIQUE (MaTaiKhoan),
    CONSTRAINT UQ_tbNhanSuYTe_SDT UNIQUE (SDT),
    CONSTRAINT CK_tbNhanSuYTe_Email CHECK (Email LIKE '%_@_%.__%'),
    CONSTRAINT CK_tbNhanSuYTe_SDT CHECK (LEN(SDT) = 10 AND SDT NOT LIKE '%[^0-9]%')
);
GO

-- 10. Bảng tbKhachHangPhuHuynh
CREATE TABLE tbKhachHangPhuHuynh (
    MaKhachHang    VARCHAR(30)   NOT NULL,
    MaTaiKhoan     VARCHAR(30)   NULL, -- UNIQUE (khi có giá trị) xử lý bằng Trigger/Filtered Index
    HoTen          NVARCHAR(150) NOT NULL,
    SoCCCD         VARCHAR(20)   NOT NULL,
    NgaySinh       DATE          NULL,
    SDT            VARCHAR(10)   NOT NULL,
    Email          VARCHAR(150)  NULL, -- UNIQUE (khi có giá trị) xử lý bằng Trigger/Filtered Index
    DiaChi         NVARCHAR(300) NULL,
    TrangThaiVNeID NVARCHAR(50)  NOT NULL CONSTRAINT DF_tbKhachHangPhuHuynh_VNeID DEFAULT N'Đã xác thực',
    CONSTRAINT PK_tbKhachHangPhuHuynh PRIMARY KEY (MaKhachHang),
    CONSTRAINT FK_tbKhachHangPhuHuynh_tbTaiKhoan FOREIGN KEY (MaTaiKhoan) REFERENCES tbTaiKhoan(MaTK),
    CONSTRAINT UQ_tbKhachHangPhuHuynh_SoCCCD UNIQUE (SoCCCD),
    CONSTRAINT UQ_tbKhachHangPhuHuynh_SDT UNIQUE (SDT),
    CONSTRAINT CK_tbKhachHangPhuHuynh_Email CHECK (Email LIKE '%_@_%.__%'),
    CONSTRAINT CK_tbKhachHangPhuHuynh_SDT CHECK (LEN(SDT) = 10 AND SDT NOT LIKE '%[^0-9]%')
);
GO

-- 11. Bảng tbHoSoTre
CREATE TABLE tbHoSoTre (
    MaHoSoTre    VARCHAR(30)   NOT NULL,
    MaKhachHang  VARCHAR(30)   NOT NULL,
    QuanHeVoiTre NVARCHAR(50)  NOT NULL,
    MaDinhDanh   VARCHAR(30)   NULL, -- UNIQUE (khi có giá trị) xử lý bằng Trigger/Filtered Index
    HoTen        NVARCHAR(150) NOT NULL,
    NgaySinh     DATE          NOT NULL,
    GioiTinh     NVARCHAR(10)  NULL,
    TienSuDiUng  NVARCHAR(500) NULL,
    TrangThai    NVARCHAR(30)  NOT NULL CONSTRAINT DF_tbHoSoTre_TrangThai DEFAULT N'Chưa xác minh',
    NgayTao      DATETIME2     NOT NULL CONSTRAINT DF_tbHoSoTre_NgayTao DEFAULT SYSDATETIME(),
    MaNhanSuXacMinh VARCHAR(30) NULL,
    ThoiDiemXacMinh DATETIME2 NULL,
    CONSTRAINT PK_tbHoSoTre PRIMARY KEY (MaHoSoTre),
    CONSTRAINT FK_tbHoSoTre_tbKhachHangPhuHuynh FOREIGN KEY (MaKhachHang) REFERENCES tbKhachHangPhuHuynh(MaKhachHang),
    CONSTRAINT FK_tbHoSoTre_tbNhanSuYTe_XacMinh FOREIGN KEY (MaNhanSuXacMinh) REFERENCES tbNhanSuYTe(MaNhanSu),
    CONSTRAINT CK_tbHoSoTre_NgaySinh CHECK (NgaySinh <= CAST(GETDATE() AS DATE)),
    CONSTRAINT CK_tbHoSoTre_GioiTinh CHECK (GioiTinh IN (N'Nam', N'Nữ', N'Khác'))
);
GO

-- ============================================================================
-- NHÓM 4: ĐẶT LỊCH, TIẾP NHẬN & THANH TOÁN
-- ============================================================================

-- 12. Bảng tbLichHen
CREATE TABLE tbLichHen (
    MaLichHen             VARCHAR(30)   NOT NULL,
    MaHoSoTre             VARCHAR(30)   NOT NULL,
    MaPhong               VARCHAR(30)   NOT NULL,
    MaVacXin              VARCHAR(30)   NOT NULL,
    NgayHen               DATE          NOT NULL,
    MaKhungGio            VARCHAR(20)   NOT NULL,
    NoiDungKhaiBaoSucKhoe NVARCHAR(500) NULL,
    KenhDat               NVARCHAR(30)  NOT NULL,
    TrangThai             NVARCHAR(30)  NOT NULL CONSTRAINT DF_tbLichHen_TrangThai DEFAULT N'Đã đặt',
    NgayTao               DATETIME2     NOT NULL CONSTRAINT DF_tbLichHen_NgayTao DEFAULT SYSDATETIME(),
    LyDoHuy               NVARCHAR(500) NULL,
    CONSTRAINT PK_tbLichHen PRIMARY KEY (MaLichHen),
    CONSTRAINT FK_tbLichHen_tbHoSoTre FOREIGN KEY (MaHoSoTre) REFERENCES tbHoSoTre(MaHoSoTre),
    CONSTRAINT FK_tbLichHen_tbDanhMucPhongKham FOREIGN KEY (MaPhong) REFERENCES tbDanhMucPhongKham(MaPhong),
    CONSTRAINT FK_tbLichHen_tbDanhMucVacXin FOREIGN KEY (MaVacXin) REFERENCES tbDanhMucVacXin(MaVacXin),
    CONSTRAINT FK_tbLichHen_tbDanhMucKhungGio FOREIGN KEY (MaKhungGio) REFERENCES tbDanhMucKhungGio(MaKhungGio)
);
GO

-- 13. Bảng tbHoSoTiemChung
CREATE TABLE tbHoSoTiemChung (
    MaHoSoTiemChung  VARCHAR(30)  NOT NULL,
    MaLichHen        VARCHAR(30)  NOT NULL,
    MaPhongKham      VARCHAR(30)  NOT NULL,
    SoThuTu          INT          NOT NULL,
    ThoiDiemTiepNhan DATETIME2    NOT NULL CONSTRAINT DF_tbHoSoTiemChung_ThoiDiem DEFAULT SYSDATETIME(),
    MaLeTanTiepNhan  VARCHAR(30)  NOT NULL,
    TrangThai        NVARCHAR(30) NOT NULL CONSTRAINT DF_tbHoSoTiemChung_TrangThai DEFAULT N'Chờ khám sàng lọc',
    CONSTRAINT PK_tbHoSoTiemChung PRIMARY KEY (MaHoSoTiemChung),
    CONSTRAINT FK_tbHoSoTiemChung_tbLichHen FOREIGN KEY (MaLichHen) REFERENCES tbLichHen(MaLichHen),
    CONSTRAINT FK_tbHoSoTiemChung_tbDanhMucPhongKham FOREIGN KEY (MaPhongKham) REFERENCES tbDanhMucPhongKham(MaPhong),
    CONSTRAINT FK_tbHoSoTiemChung_tbNhanSuYTe FOREIGN KEY (MaLeTanTiepNhan) REFERENCES tbNhanSuYTe(MaNhanSu),
    CONSTRAINT UQ_tbHoSoTiemChung_MaLichHen UNIQUE (MaLichHen),
    CONSTRAINT CK_tbHoSoTiemChung_SoThuTu CHECK (SoThuTu > 0)
);
GO

-- 14. Bảng tbHoaDonThanhToan
CREATE TABLE tbHoaDonThanhToan (
    MaHoaDon        VARCHAR(30)   NOT NULL,
    MaHoSoTiemChung VARCHAR(30)   NOT NULL, -- UNIQUE WHERE TrangThai <> N'Đã hủy' xử lý bằng Trigger/Filtered Index
    MaNguoiXacNhan  VARCHAR(30)   NULL,
    SoBienLai       VARCHAR(30)   NULL,     -- UNIQUE (khi có giá trị) xử lý bằng Trigger/Filtered Index
    PhuongThuc      NVARCHAR(30)  NULL,
    SoThucNhan      DECIMAL(18,0) NOT NULL CONSTRAINT DF_tbHoaDonThanhToan_SoThucNhan DEFAULT 0,
    MaThamChieu     VARCHAR(100)  NULL,     -- UNIQUE (khi có giá trị) xử lý bằng Trigger/Filtered Index
    NoiDungDoiChieu NVARCHAR(500) NULL,
    DaDoiChieu      BIT           NOT NULL CONSTRAINT DF_tbHoaDonThanhToan_DaDoiChieu DEFAULT 0,
    TrangThai       NVARCHAR(30)  NOT NULL CONSTRAINT DF_tbHoaDonThanhToan_TrangThai DEFAULT N'Chưa thanh toán',
    ThoiDiemXacNhan DATETIME2     NULL,
    NgayTao         DATETIME2     NOT NULL CONSTRAINT DF_tbHoaDonThanhToan_NgayTao DEFAULT SYSDATETIME(),
    CONSTRAINT PK_tbHoaDonThanhToan PRIMARY KEY (MaHoaDon),
    CONSTRAINT FK_tbHoaDonThanhToan_tbHoSoTiemChung FOREIGN KEY (MaHoSoTiemChung) REFERENCES tbHoSoTiemChung(MaHoSoTiemChung),
    CONSTRAINT FK_tbHoaDonThanhToan_tbNhanSuYTe FOREIGN KEY (MaNguoiXacNhan) REFERENCES tbNhanSuYTe(MaNhanSu),
    CONSTRAINT CK_tbHoaDonThanhToan_SoThucNhan CHECK (SoThucNhan >= 0)
);
GO

-- 15. Bảng tbChiTietHoaDon
CREATE TABLE tbChiTietHoaDon (
    MaChiTietHD VARCHAR(30)   NOT NULL,
    MaHoaDon    VARCHAR(30)   NOT NULL,
    MaVacXin    VARCHAR(30)   NOT NULL,
    DonGia      DECIMAL(18,0) NOT NULL,
    SoLuong     INT           NOT NULL CONSTRAINT DF_tbChiTietHoaDon_SoLuong DEFAULT 1,
    GhiChu      NVARCHAR(200) NULL,
    CONSTRAINT PK_tbChiTietHoaDon PRIMARY KEY (MaChiTietHD),
    CONSTRAINT FK_tbChiTietHoaDon_tbHoaDonThanhToan FOREIGN KEY (MaHoaDon) REFERENCES tbHoaDonThanhToan(MaHoaDon),
    CONSTRAINT FK_tbChiTietHoaDon_tbDanhMucVacXin FOREIGN KEY (MaVacXin) REFERENCES tbDanhMucVacXin(MaVacXin),
    CONSTRAINT CK_tbChiTietHoaDon_DonGia CHECK (DonGia >= 0),
    CONSTRAINT CK_tbChiTietHoaDon_SoLuong CHECK (SoLuong > 0)
);
GO

-- ============================================================================
-- NHÓM 5: KHÁM SÀNG LỌC, CHỈ ĐỊNH, TIÊM, THEO DÕI & CHỨNG NHẬN
-- ============================================================================

-- 16. Bảng tbPhieuSangLoc
CREATE TABLE tbPhieuSangLoc (
    MaPhieuSangLoc      VARCHAR(30)   NOT NULL,
    MaHoSoTiemChung     VARCHAR(30)   NOT NULL,
    MaBacSi             VARCHAR(30)   NOT NULL,
    MaPhongTiemTiepNhan VARCHAR(30)   NULL,
    MaCoSoChuyenTuyen   VARCHAR(20)   NULL,
    ThoiGianKham        DATETIME2     NOT NULL CONSTRAINT DF_tbPhieuSangLoc_ThoiGianKham DEFAULT SYSDATETIME(),
    NhietDo             DECIMAL(4,1)  NOT NULL,
    Mach                INT           NOT NULL,
    HuyetAp             VARCHAR(20)   NULL,
    NhipTho             INT           NOT NULL,
    CanNang             DECIMAL(5,2)  NOT NULL,
    TinhTrangHienTai    NVARCHAR(500) NOT NULL,
    KetLuan             NVARCHAR(50)  NOT NULL,
    NgayHenTiemLai      DATE          NULL,
    LyDoKetLuan         NVARCHAR(500) NULL,
    TrangThai           NVARCHAR(30)  NOT NULL CONSTRAINT DF_tbPhieuSangLoc_TrangThai DEFAULT N'Đã xác nhận',
    CONSTRAINT PK_tbPhieuSangLoc PRIMARY KEY (MaPhieuSangLoc),
    CONSTRAINT FK_tbPhieuSangLoc_tbHoSoTiemChung FOREIGN KEY (MaHoSoTiemChung) REFERENCES tbHoSoTiemChung(MaHoSoTiemChung),
    CONSTRAINT FK_tbPhieuSangLoc_tbNhanSuYTe FOREIGN KEY (MaBacSi) REFERENCES tbNhanSuYTe(MaNhanSu),
    CONSTRAINT FK_tbPhieuSangLoc_tbDanhMucPhongKham FOREIGN KEY (MaPhongTiemTiepNhan) REFERENCES tbDanhMucPhongKham(MaPhong),
    CONSTRAINT FK_tbPhieuSangLoc_tbCoSoYTe FOREIGN KEY (MaCoSoChuyenTuyen) REFERENCES tbCoSoYTe(MaCoSo),
    CONSTRAINT UQ_tbPhieuSangLoc_MaHoSoTiemChung UNIQUE (MaHoSoTiemChung),
    CONSTRAINT CK_tbPhieuSangLoc_NhietDo CHECK (NhietDo BETWEEN 34.0 AND 43.0),
    CONSTRAINT CK_tbPhieuSangLoc_Mach CHECK (Mach > 0),
    CONSTRAINT CK_tbPhieuSangLoc_NhipTho CHECK (NhipTho > 0),
    CONSTRAINT CK_tbPhieuSangLoc_CanNang CHECK (CanNang > 0)
);
GO

-- 17. Bảng tbChiTietChiDinh
CREATE TABLE tbChiTietChiDinh (
    MaChiDinh        VARCHAR(30)   NOT NULL,
    MaPhieuSangLoc   VARCHAR(30)   NOT NULL,
    MaVacXin         VARCHAR(30)   NOT NULL,
    ThuTuMuiTiem     INT           NOT NULL,
    LieuLuongChiDinh DECIMAL(5,2)  NOT NULL,
    DonViChiDinh     VARCHAR(30)   NOT NULL,
    DuongTiemChiDinh NVARCHAR(50)  NOT NULL,
    GhiChu           NVARCHAR(300) NULL,
    TrangThai        NVARCHAR(30)  NOT NULL CONSTRAINT DF_tbChiTietChiDinh_TrangThai DEFAULT N'Chờ tiêm',
    CONSTRAINT PK_tbChiTietChiDinh PRIMARY KEY (MaChiDinh),
    CONSTRAINT FK_tbChiTietChiDinh_tbPhieuSangLoc FOREIGN KEY (MaPhieuSangLoc) REFERENCES tbPhieuSangLoc(MaPhieuSangLoc),
    CONSTRAINT FK_tbChiTietChiDinh_tbDanhMucVacXin FOREIGN KEY (MaVacXin) REFERENCES tbDanhMucVacXin(MaVacXin),
    CONSTRAINT CK_tbChiTietChiDinh_ThuTuMuiTiem CHECK (ThuTuMuiTiem >= 1),
    CONSTRAINT CK_tbChiTietChiDinh_LieuLuong CHECK (LieuLuongChiDinh > 0)
);
GO

-- 18. Bảng tbThucHienTiem
CREATE TABLE tbThucHienTiem (
    MaThucHienTiem VARCHAR(30)   NOT NULL,
    MaChiDinh      VARCHAR(30)   NOT NULL,
    MaLoCoSo       VARCHAR(30)   NOT NULL,
    MaBacSiTiem    VARCHAR(30)   NOT NULL,
    ThoiDiemTiem   DATETIME2     NOT NULL CONSTRAINT DF_tbThucHienTiem_ThoiDiemTiem DEFAULT SYSDATETIME(),
    ViTriTiem      NVARCHAR(100) NOT NULL,
    PhienBan       INT           NOT NULL CONSTRAINT DF_tbThucHienTiem_PhienBan DEFAULT 1,
    TrangThai      NVARCHAR(30)  NOT NULL CONSTRAINT DF_tbThucHienTiem_TrangThai DEFAULT N'Đã hoàn tất',
    NgayTao        DATETIME2     NOT NULL CONSTRAINT DF_tbThucHienTiem_NgayTao DEFAULT SYSDATETIME(),
    CONSTRAINT PK_tbThucHienTiem PRIMARY KEY (MaThucHienTiem),
    CONSTRAINT FK_tbThucHienTiem_tbChiTietChiDinh FOREIGN KEY (MaChiDinh) REFERENCES tbChiTietChiDinh(MaChiDinh),
    CONSTRAINT FK_tbThucHienTiem_tbCoSoLoVacXin FOREIGN KEY (MaLoCoSo) REFERENCES tbCoSoLoVacXin(MaLoCoSo),
    CONSTRAINT FK_tbThucHienTiem_tbNhanSuYTe FOREIGN KEY (MaBacSiTiem) REFERENCES tbNhanSuYTe(MaNhanSu),
    CONSTRAINT UQ_tbThucHienTiem_MaChiDinh UNIQUE (MaChiDinh),
    CONSTRAINT CK_tbThucHienTiem_PhienBan CHECK (PhienBan >= 1)
);
GO

-- 19. Bảng tbHoSoTheoDoiSauTiem
CREATE TABLE tbHoSoTheoDoiSauTiem (
    MaHoSoTheoDoi   VARCHAR(30)  NOT NULL,
    MaHoSoTiemChung VARCHAR(30)  NOT NULL,
    MaPhongTheoDoi  VARCHAR(30)  NOT NULL,
    ThoiDiemBatDau  DATETIME2    NOT NULL CONSTRAINT DF_tbHoSoTheoDoi_BatDau DEFAULT SYSDATETIME(),
    ThoiDiemKetThuc DATETIME2    NULL,
    TrangThai       NVARCHAR(30) NOT NULL CONSTRAINT DF_tbHoSoTheoDoi_TrangThai DEFAULT N'Đang theo dõi sau tiêm',
    CONSTRAINT PK_tbHoSoTheoDoiSauTiem PRIMARY KEY (MaHoSoTheoDoi),
    CONSTRAINT FK_tbHoSoTheoDoi_tbHoSoTiemChung FOREIGN KEY (MaHoSoTiemChung) REFERENCES tbHoSoTiemChung(MaHoSoTiemChung),
    CONSTRAINT FK_tbHoSoTheoDoi_tbDanhMucPhongKham FOREIGN KEY (MaPhongTheoDoi) REFERENCES tbDanhMucPhongKham(MaPhong),
    CONSTRAINT UQ_tbHoSoTheoDoi_MaHoSoTiemChung UNIQUE (MaHoSoTiemChung),
    CONSTRAINT CK_tbHoSoTheoDoi_ThoiGian CHECK (ThoiDiemKetThuc IS NULL OR ThoiDiemKetThuc >= ThoiDiemBatDau)
);
GO

-- 20. Bảng tbChiTietTheoDoiSauTiem
CREATE TABLE tbChiTietTheoDoiSauTiem (
    MaDanhGia          VARCHAR(30)   NOT NULL,
    MaHoSoTheoDoi      VARCHAR(30)   NOT NULL,
    MaDieuDuong        VARCHAR(30)   NOT NULL,
    MaCoSoChuyenVien   VARCHAR(20)   NULL,
    ThoiDiemDanhGia    DATETIME2     NOT NULL CONSTRAINT DF_tbChiTietTheoDoi_ThoiDiem DEFAULT SYSDATETIME(),
    NhietDoSauTiem     DECIMAL(4,1)  NOT NULL,
    TinhTrang          NVARCHAR(50)  NOT NULL,
    DauHieuViTriTiem   NVARCHAR(200) NULL,
    DauHieuToanThan    NVARCHAR(200) NULL,
    MucDoPhanUng       NVARCHAR(50)  NULL,
    BienPhapXuTri      NVARCHAR(500) NULL,
    ThoiDiemChuyenVien DATETIME2     NULL,
    GhiChu             NVARCHAR(500) NULL,
    CONSTRAINT PK_tbChiTietTheoDoiSauTiem PRIMARY KEY (MaDanhGia),
    CONSTRAINT FK_tbChiTietTheoDoi_tbHoSoTheoDoi FOREIGN KEY (MaHoSoTheoDoi) REFERENCES tbHoSoTheoDoiSauTiem(MaHoSoTheoDoi),
    CONSTRAINT FK_tbChiTietTheoDoi_tbNhanSuYTe FOREIGN KEY (MaDieuDuong) REFERENCES tbNhanSuYTe(MaNhanSu),
    CONSTRAINT FK_tbChiTietTheoDoi_tbCoSoYTe FOREIGN KEY (MaCoSoChuyenVien) REFERENCES tbCoSoYTe(MaCoSo),
    CONSTRAINT CK_tbChiTietTheoDoi_NhietDo CHECK (NhietDoSauTiem BETWEEN 34.0 AND 43.0),
    CONSTRAINT CK_tbChiTietTheoDoi_TinhTrang CHECK (TinhTrang IN (N'Bình thường', N'Bất thường')),
    CONSTRAINT CK_tbChiTietTheoDoi_MucDoPhanUng CHECK (MucDoPhanUng IN (N'Nhẹ', N'Trung bình', N'Nặng', N'Phản vệ'))
);
GO

-- 21. Bảng tbGiayChungNhanTiemChung
CREATE TABLE tbGiayChungNhanTiemChung (
    SoGCN          VARCHAR(30)   NOT NULL,
    MaThucHienTiem VARCHAR(30)   NOT NULL,
    MaDieuDuongIn  VARCHAR(30)   NOT NULL,
    MaBacSiKySo    VARCHAR(30)   NOT NULL,
    SoGCNThayThe   VARCHAR(30)   NULL,
    PhienBan       INT           NOT NULL CONSTRAINT DF_tbGiayChungNhan_PhienBan DEFAULT 1,
    QRDinhDanh     VARCHAR(100)  NOT NULL,
    NgayCap        DATETIME2     NOT NULL CONSTRAINT DF_tbGiayChungNhan_NgayCap DEFAULT SYSDATETIME(),
    VacXinHenTiem  NVARCHAR(150) NULL,
    NgayHenTiep    DATE          NULL,
    SoLanIn        INT           NOT NULL CONSTRAINT DF_tbGiayChungNhan_SoLanIn DEFAULT 0,
    TrangThai      NVARCHAR(30)  NOT NULL CONSTRAINT DF_tbGiayChungNhan_TrangThai DEFAULT N'Đang hiệu lực',
    CONSTRAINT PK_tbGiayChungNhanTiemChung PRIMARY KEY (SoGCN),
    CONSTRAINT FK_tbGiayChungNhan_tbThucHienTiem FOREIGN KEY (MaThucHienTiem) REFERENCES tbThucHienTiem(MaThucHienTiem),
    CONSTRAINT FK_tbGiayChungNhan_DieuDuongIn FOREIGN KEY (MaDieuDuongIn) REFERENCES tbNhanSuYTe(MaNhanSu),
    CONSTRAINT FK_tbGiayChungNhan_BacSiKySo FOREIGN KEY (MaBacSiKySo) REFERENCES tbNhanSuYTe(MaNhanSu),
    CONSTRAINT FK_tbGiayChungNhan_SoGCNThayThe FOREIGN KEY (SoGCNThayThe) REFERENCES tbGiayChungNhanTiemChung(SoGCN),
    CONSTRAINT UQ_tbGiayChungNhan_QRDinhDanh UNIQUE (QRDinhDanh),
    CONSTRAINT CK_tbGiayChungNhan_PhienBan CHECK (PhienBan >= 1),
    CONSTRAINT CK_tbGiayChungNhan_SoLanIn CHECK (SoLanIn >= 0)
);
GO

-- ============================================================================
-- 1. tbVaiTro (7 vai trò nội bộ/công khai theo đặc tả hệ thống)
-- ============================================================================
INSERT INTO tbVaiTro (MaVaiTro, TenVaiTro, MoTa, TrangThai) VALUES
('VT_ADMIN',     N'Quản trị viên',        N'Quản lý danh sách người dùng, tài khoản và phân quyền vai trò',              N'Hoạt động'),
('VT_LETAN',     N'Lễ tân',               N'Tiếp nhận, quản lý lịch hẹn, hồ sơ hành chính và thu phí dịch vụ',        N'Hoạt động'),
('VT_BSSANGLOC', N'Bác sĩ khám sàng lọc', N'Khám lâm sàng, đánh giá sức khỏe và chỉ định vắc-xin trước tiêm',        N'Hoạt động'),
('VT_BSTIEM',    N'Bác sĩ tiêm',          N'Thực hiện tiêm chủng, ghi nhận lô vắc-xin và quản lý tồn kho phòng tiêm',   N'Hoạt động'),
('VT_DIEUDUONG', N'Điều dưỡng',           N'Theo dõi 30 phút sau tiêm, xử trí phản ứng và cấp giấy chứng nhận',         N'Hoạt động'),
('VT_QUANLYDM',  N'Quản lý danh mục',     N'Quản trị cơ sở, phòng khám, khung giờ, danh mục vắc-xin và tồn kho',    N'Hoạt động'),
('VT_PHUHUYNH',  N'Phụ huynh',            N'Đăng ký lịch hẹn trực tuyến, quản lý hồ sơ con và tra cứu lịch sử tiêm',    N'Hoạt động');
GO

-- ============================================================================
-- 2. tbCoSoYTe (15 cơ sở y tế tại TP. Đà Nẵng)
-- ============================================================================
INSERT INTO tbCoSoYTe (MaCoSo, TenCoSo, LoaiCoSo, DiaChi, SDT, GioLamViec) VALUES
('CS00', N'Trung tâm Kiểm soát bệnh tật TP. Đà Nẵng (CDC)', N'CDC Thành phố',          N'118 Lê Đình Lý, Hải Châu, Đà Nẵng',       '02363890408', N'Thứ 2 - Thứ 6: 07:30 - 16:30'),
('CS01', N'Trung tâm Y tế Quận Hải Châu',                  N'Trung tâm Y tế Quận/Huyện', N'38 Cao Thắng, Hải Châu, Đà Nẵng',         '02363821114', N'Thứ 2 - Thứ 7: 07:30 - 16:30'),
('CS02', N'Trung tâm Y tế Quận Thanh Khê',                 N'Trung tâm Y tế Quận/Huyện', N'62 Hà Huy Tập, Thanh Khê, Đà Nẵng',       '02363654220', N'Thứ 2 - Thứ 7: 07:30 - 16:30'),
('CS03', N'Trung tâm Y tế Quận Liên Chiểu',                N'Trung tâm Y tế Quận/Huyện', N'525 Tôn Đức Thắng, Liên Chiểu, Đà Nẵng',  '02363733902', N'Thứ 2 - Thứ 7: 07:30 - 16:30'),
('CS04', N'Trung tâm Y tế Quận Sơn Trà',                   N'Trung tâm Y tế Quận/Huyện', N'1118 Ngô Quyền, Sơn Trà, Đà Nẵng',        '02363831234', N'Thứ 2 - Thứ 7: 07:30 - 16:30'),
('CS05', N'Trung tâm Y tế Quận Ngũ Hành Sơn',              N'Trung tâm Y tế Quận/Huyện', N'582 Lê Văn Hiến, Ngũ Hành Sơn, Đà Nẵng',  '02363960441', N'Thứ 2 - Thứ 7: 07:30 - 16:30'),
('CS06', N'Trung tâm Y tế Quận Cẩm Lệ',                    N'Trung tâm Y tế Quận/Huyện', N'105 Nguyễn Nhàn, Cẩm Lệ, Đà Nẵng',        '02363672888', N'Thứ 2 - Thứ 7: 07:30 - 16:30'),
('CS07', N'Trung tâm Y tế Huyện Hòa Vang',                 N'Trung tâm Y tế Quận/Huyện', N'QL14B, Hòa Phong, Hòa Vang, Đà Nẵng',     '02363789115', N'Thứ 2 - Thứ 6: 07:30 - 16:30'),
('CS08', N'Trạm Y tế Phường Bình Hiên',                    N'Trạm tiêm chủng',         N'45 Trưng Nữ Vương, Hải Châu, Đà Nẵng',    '02363822101', N'Thứ 2 - Thứ 6: 07:30 - 11:30'),
('CS09', N'Trạm Y tế Phường Thạch Thang',                  N'Trạm tiêm chủng',         N'22 Lý Tự Trọng, Hải Châu, Đà Nẵng',       '02363822102', N'Thứ 2 - Thứ 6: 07:30 - 11:30'),
('CS10', N'Trạm Y tế Phường Hòa Khánh Bắc',                N'Trạm tiêm chủng',         N'80 Lạc Long Quân, Liên Chiểu, Đà Nẵng',   '02363733105', N'Thứ 2 - Thứ 6: 07:30 - 11:30'),
('CS11', N'Trạm Y tế Phường An Hải Bắc',                   N'Trạm tiêm chủng',         N'15 Phạm Văn Đồng, Sơn Trà, Đà Nẵng',      '02363831109', N'Thứ 2 - Thứ 6: 07:30 - 11:30'),
('CS12', N'Trạm Y tế Phường Khuê Trung',                   N'Trạm tiêm chủng',         N'120 Cách Mạng Tháng 8, Cẩm Lệ, Đà Nẵng',  '02363672112', N'Thứ 2 - Thứ 6: 07:30 - 11:30'),
('BV01', N'Bệnh viện Phụ sản - Nhi Đà Nẵng',               N'Bệnh viện tuyến trên',    N'402 Lê Văn Hiến, Ngũ Hành Sơn, Đà Nẵng',  '02363957777', N'Trực cấp cứu 24/7'),
('BV02', N'Bệnh viện Đà Nẵng',                             N'Bệnh viện tuyến trên',    N'124 Hải Phòng, Hải Châu, Đà Nẵng',        '02363821118', N'Trực cấp cứu 24/7');
GO

-- ============================================================================
-- 3. tbDanhMucVacXin (15 loại vắc-xin TCMR & Dịch vụ)
-- ============================================================================
INSERT INTO tbDanhMucVacXin (MaVacXin, TenVacXin, MoTa, NhomChuongTrinh, NhaSanXuat, DoTuoiChiDinh, SoMuiCoBan, KhoangCachToiThieuNgay, ViTriTiem, DonGia, TrangThai) VALUES
('VX01', N'BCG (Phòng Lao)',            N'Phòng bệnh Lao sơ sinh',                                N'Tiêm chủng mở rộng', N'IVAC (Việt Nam)',     N'Sơ sinh (trong 30 ngày đầu)', 1, 0,  N'Tiêm trong da vai trái',       0,       N'Hoạt động'),
('VX02', N'Viêm gan B (Engerix-B)',     N'Phòng bệnh Viêm gan B',                                 N'Tiêm chủng mở rộng', N'GSK (Bỉ)',            N'Sơ sinh - 18 tháng tuổi',     3, 28, N'Tiêm bắp mặt ngoài đùi',       0,       N'Hoạt động'),
('VX03', N'ComBE Five (5 trong 1)',     N'Bạch hầu, Ho gà, Uốn ván, Viêm gan B, Hib',             N'Tiêm chủng mở rộng', N'Biological E (Ấn Độ)',N'2 - 24 tháng tuổi',           3, 28, N'Tiêm bắp mặt ngoài đùi',       0,       N'Hoạt động'),
('VX04', N'Pentaxim (5 trong 1)',       N'Bạch hầu, Ho gà, Uốn ván, Bại liệt, Hib',               N'Tiêm chủng dịch vụ', N'Sanofi (Pháp)',       N'2 - 24 tháng tuổi',           4, 28, N'Tiêm bắp mặt ngoài đùi',       795000,  N'Hoạt động'),
('VX05', N'Hexaxim (6 trong 1)',        N'Bạch hầu, Ho gà, Uốn ván, Bại liệt, Viêm gan B, Hib',   N'Tiêm chủng dịch vụ', N'Sanofi (Pháp)',       N'2 - 24 tháng tuổi',           4, 28, N'Tiêm bắp mặt ngoài đùi',       1045000, N'Hoạt động'),
('VX06', N'Infanrix Hexa (6 trong 1)',  N'Bạch hầu, Ho gà, Uốn ván, Bại liệt, Viêm gan B, Hib',   N'Tiêm chủng dịch vụ', N'GSK (Bỉ)',            N'2 - 24 tháng tuổi',           4, 28, N'Tiêm bắp mặt ngoài đùi',       1015000, N'Hoạt động'),
('VX07', N'Rotarix (Tiêu chảy Rota)',   N'Phòng tiêu chảy cấp do Rotavirus',                      N'Tiêm chủng dịch vụ', N'GSK (Bỉ)',            N'6 tuần - 24 tuần tuổi',       2, 28, N'Đường uống',                   825000,  N'Hoạt động'),
('VX08', N'Rotateq (Tiêu chảy Rota)',   N'Phòng tiêu chảy cấp do Rotavirus (5 chủng)',            N'Tiêm chủng dịch vụ', N'MSD (Mỹ)',            N'6 tuần - 32 tuần tuổi',       3, 28, N'Đường uống',                   665000,  N'Hoạt động'),
('VX09', N'Prevenar 13 (Phế cầu)',      N'Phòng viêm phổi, viêm màng não, viêm tai giữa do phế cầu', N'Tiêm chủng dịch vụ', N'Pfizer (Bỉ)',       N'6 tuần tuổi trở lên',         4, 28, N'Tiêm bắp mặt ngoài đùi',       1290000, N'Hoạt động'),
('VX10', N'Synflorix (Phế cầu 10)',     N'Phòng các bệnh do phế cầu khuẩn (10 chủng)',            N'Tiêm chủng dịch vụ', N'GSK (Bỉ)',            N'6 tuần - 5 tuổi',             4, 28, N'Tiêm bắp mặt ngoài đùi',       1024000, N'Hoạt động'),
('VX11', N'MVVAC (Sởi đơn)',            N'Phòng bệnh Sởi',                                        N'Tiêm chủng mở rộng', N'Polyvac (Việt Nam)',  N'Từ 9 tháng tuổi',             1, 0,  N'Tiêm dưới da cánh tay',        0,       N'Hoạt động'),
('VX12', N'MMR II (Sởi-Quai bị-Rubella)',N'Phòng Sởi, Quai bị, Rubella',                          N'Tiêm chủng dịch vụ', N'MSD (Mỹ)',            N'Từ 12 tháng tuổi',            2, 90, N'Tiêm dưới da cánh tay',        445000,  N'Hoạt động'),
('VX13', N'Varivax (Thủy đậu)',         N'Phòng bệnh Thủy đậu',                                   N'Tiêm chủng dịch vụ', N'MSD (Mỹ)',            N'Từ 12 tháng tuổi',            2, 90, N'Tiêm dưới da cánh tay',        1085000, N'Hoạt động'),
('VX14', N'Jevax (Viêm não Nhật Bản)',  N'Phòng bệnh Viêm não Nhật Bản B',                        N'Tiêm chủng mở rộng', N'Vabiotech (Việt Nam)',N'Từ 12 tháng tuổi',            3, 7,  N'Tiêm dưới da cánh tay',        0,       N'Hoạt động'),
('VX15', N'Vaxigrip Tetra (Cúm mùa)',   N'Phòng bệnh Cúm tứ giá (A/H1N1, A/H3N2, B)',             N'Tiêm chủng dịch vụ', N'Sanofi (Pháp)',       N'Từ 6 tháng tuổi trở lên',     2, 28, N'Tiêm bắp cơ delta',            356000,  N'Hoạt động'),
('VX16', N'Menactra (Não mô cầu ACYW)', N'Phòng viêm màng não mô cầu 4 tuýp A, C, Y, W-135',     N'Tiêm chủng dịch vụ', N'Sanofi (Pháp)',       N'9 tháng - 55 tuổi',           2, 90, N'Tiêm bắp',                     1370000, N'Tạm ngưng');
GO

-- ============================================================================
-- 4. tbDanhMucKhungGio (15 khung giờ: 14 hoạt động + 1 tạm ngưng)
-- ============================================================================
INSERT INTO tbDanhMucKhungGio (MaKhungGio, CaLam, GioBatDau, GioKetThuc, SoCaToiDa, NgayApDung, KhoaDatLich, TrangThai) VALUES
('KG_S01', N'Ca sáng',  '07:30:00', '08:00:00', 15, N'Thứ 2 - Thứ 7', 2, N'Hoạt động'),
('KG_S02', N'Ca sáng',  '08:00:00', '08:30:00', 20, N'Thứ 2 - Thứ 7', 2, N'Hoạt động'),
('KG_S03', N'Ca sáng',  '08:30:00', '09:00:00', 20, N'Thứ 2 - Thứ 7', 2, N'Hoạt động'),
('KG_S04', N'Ca sáng',  '09:00:00', '09:30:00', 20, N'Thứ 2 - Thứ 7', 2, N'Hoạt động'),
('KG_S05', N'Ca sáng',  '09:30:00', '10:00:00', 15, N'Thứ 2 - Thứ 7', 2, N'Hoạt động'),
('KG_S06', N'Ca sáng',  '10:00:00', '10:30:00', 15, N'Thứ 2 - Thứ 7', 2, N'Hoạt động'),
('KG_S07', N'Ca sáng',  '10:30:00', '11:00:00', 10, N'Thứ 2 - Thứ 7', 2, N'Hoạt động'),
('KG_S08', N'Ca sáng',  '11:00:00', '11:30:00', 10, N'Thứ 2 - Thứ 7', 2, N'Hoạt động'),
('KG_C01', N'Ca chiều', '13:30:00', '14:00:00', 15, N'Thứ 2 - Thứ 7', 2, N'Hoạt động'),
('KG_C02', N'Ca chiều', '14:00:00', '14:30:00', 20, N'Thứ 2 - Thứ 7', 2, N'Hoạt động'),
('KG_C03', N'Ca chiều', '14:30:00', '15:00:00', 20, N'Thứ 2 - Thứ 7', 2, N'Hoạt động'),
('KG_C04', N'Ca chiều', '15:00:00', '15:30:00', 15, N'Thứ 2 - Thứ 7', 2, N'Hoạt động'),
('KG_C05', N'Ca chiều', '15:30:00', '16:00:00', 15, N'Thứ 2 - Thứ 7', 2, N'Hoạt động'),
('KG_C06', N'Ca chiều', '16:00:00', '16:30:00', 10, N'Thứ 2 - Thứ 7', 2, N'Hoạt động'),
('KG_C07', N'Ca chiều', '16:30:00', '17:00:00',  8, N'Thứ 2 - Thứ 6', 2, N'Tạm ngưng');
GO

-- ============================================================================
-- 5. tbTaiKhoan (32 tài khoản: gồm Đang hoạt động, Tạm khóa, Ngừng hoạt động)
--    Mật khẩu mặc định của toàn bộ tài khoản mẫu: 123456 (đã băm bằng BCrypt, mỗi tài khoản 1 salt riêng)
-- ============================================================================
INSERT INTO tbTaiKhoan (MaTK, MaVaiTro, TenDangNhap, HoTen, NgaySinh, GioiTinh, MatKhau, TrangThai) VALUES
-- 16 tài khoản nhân sự y tế
('TK_NS01', 'VT_ADMIN',     'admin.huy',       N'Lê Minh Huy',        '1990-05-12', N'Nam', '$2a$11$R6cqDcSWE1dvR.El8yD/AOpADJHrwWPpAQWdqGEYR1I2iFkjEXIii', N'Đang hoạt động'),
('TK_NS02', 'VT_LETAN',     'lt.thuha',        N'Trần Thu Hà',        '1995-08-20', N'Nữ',  '$2a$11$FzzEfhrNAjXDMv2YHQGqFO6d/hoBmKgb6kkte4h5KegpmYnPRCJeS', N'Đang hoạt động'),
('TK_NS03', 'VT_LETAN',     'lt.minhanh',      N'Nguyễn Minh Anh',    '1997-03-14', N'Nữ',  '$2a$11$rpow4G812Ch6ki.gMeuYDutJFn4vrD7jRKGYTLOTLLXpk7Nm16i1a', N'Đang hoạt động'),
('TK_NS04', 'VT_LETAN',     'lt.hoangnam',     N'Phạm Hoàng Nam',     '1996-11-02', N'Nam', '$2a$11$oRkYmJTiU5nDrDX2wVwnn.xRvcFscr1MUVZguS6aphR8VT6Y1worO', N'Đang hoạt động'),
('TK_NS05', 'VT_BSSANGLOC', 'bs.vanthai',      N'Hoàng Văn Thái',     '1982-04-18', N'Nam', '$2a$11$hhEvJ.ieGO2S/yosYw8rE.4g1AhRmHPXaEuKQ.bXj1CLpWS6Lh702', N'Đang hoạt động'),
('TK_NS06', 'VT_BSSANGLOC', 'bs.minhkhang',    N'Nguyễn Minh Khang',  '1985-09-25', N'Nam', '$2a$11$vuRQ8zEYloXG5CvWZ7aREOjUKMtYjwyojtdHukMfW/No4ql.oc4m6', N'Đang hoạt động'),
('TK_NS07', 'VT_BSSANGLOC', 'bs.thuytrang',    N'Lê Thùy Trang',      '1988-01-30', N'Nữ',  '$2a$11$x.kF28PV36FlDy2bMZ.ByemBz/r4xC2R8Z3GXDDAlMJgapdySQhd2', N'Đang hoạt động'),
('TK_NS08', 'VT_BSSANGLOC', 'bs.quocbao',      N'Võ Quốc Bảo',        '1984-07-11', N'Nam', '$2a$11$MHW95E8o1nPsY5Xy8/gsZekMZLjiEIAJgbOikoKB1V7edCiAQh/fW', N'Đang hoạt động'),
('TK_NS09', 'VT_BSTIEM',    'bs.minhkhoa',     N'Phạm Minh Khoa',     '1989-12-05', N'Nam', '$2a$11$US69HZ93mTdB0kGGD2pKt.x5DWG9CLcNpuRTEfZCBnr609bBxOuKC', N'Đang hoạt động'),
('TK_NS10', 'VT_BSTIEM',    'bs.ngoclan',      N'Đặng Ngọc Lan',      '1991-06-19', N'Nữ',  '$2a$11$0Q7BTpty0HtscYaIgJ8JFu.dthGBPrqKgCHh/8GCsWhTwUZT/MtPm', N'Đang hoạt động'),
('TK_NS11', 'VT_BSTIEM',    'bs.tuananh',      N'Trương Tuấn Anh',    '1990-10-22', N'Nam', '$2a$11$nTqXSLjd5y1Au8.o45i1K.QQTyUySUYkeRzBv0scW2.AnxjYv0Oy6', N'Đang hoạt động'),
('TK_NS12', 'VT_DIEUDUONG', 'dd.thimai',       N'Nguyễn Thị Mai',     '1993-02-17', N'Nữ',  '$2a$11$8WNIIvBRAZrtxepSh4RxNukcf6cmA6oNf4epVcNCORAwy6fRI.8E6', N'Đang hoạt động'),
('TK_NS13', 'VT_DIEUDUONG', 'dd.kimchi',       N'Huỳnh Kim Chi',      '1994-05-29', N'Nữ',  '$2a$11$T0mJtNdRC4sNtXtqcHD0he7qLyeUVXF6qgNhXSpADH4bqDbKUtoKy', N'Đang hoạt động'),
('TK_NS14', 'VT_DIEUDUONG', 'dd.thanhnga',     N'Bùi Thanh Nga',      '1992-08-08', N'Nữ',  '$2a$11$6OYtczPcReTh9cE7ScFomexdHoqra8Z.LqKLxqhXdi83pwO2xRL5i', N'Đang hoạt động'),
('TK_NS15', 'VT_DIEUDUONG', 'dd.phuongthao',   N'Đỗ Phương Thảo',     '1996-04-03', N'Nữ',  '$2a$11$cK1T7LfxT7x6B569DUH21.m3fYrCU3vEyT//RY6bj1ME0C1Fh7REe', N'Đang hoạt động'),
('TK_NS16', 'VT_LETAN',     'lt.thanhson',     N'Vũ Thanh Sơn',       '1994-02-11', N'Nam', '$2a$11$4PNFLVDe50RT64TPuDTHsOQiGDfsbevE6XSJQSC3NezkzUg3PmZwy', N'Ngừng hoạt động'), -- Test nhân sự đã nghỉ việc
-- 16 tài khoản phụ huynh
('TK_KH01', 'VT_PHUHUYNH',  'ph.nguyenvanhung',N'Nguyễn Văn Hùng',    '1992-03-10', N'Nam', '$2a$11$Cai6sxWrrjKcyvZgzLgLlej4fLlA.RsN4UCRQ6PwDaPNbtHoTeaaC', N'Đang hoạt động'),
('TK_KH02', 'VT_PHUHUYNH',  'ph.tranthithao',  N'Trần Thị Thanh Thảo','1994-09-18', N'Nữ',  '$2a$11$PjzrbEZlRmMDdHbxcAkNX.S768pIzCqVyjaFxUIMrYf1sqtHEzWqi', N'Đang hoạt động'),
('TK_KH03', 'VT_PHUHUYNH',  'ph.nguyenthilan', N'Nguyễn Thị Lan',     '1995-07-22', N'Nữ',  '$2a$11$cy/iHV7dYHrz0PLkcJrsOuwYnG730hQYAjOvkEQtsK14F2QhIqpfW', N'Đang hoạt động'),
('TK_KH04', 'VT_PHUHUYNH',  'ph.levanhoang',   N'Lê Văn Hoàng',       '1991-11-15', N'Nam', '$2a$11$Eo35XGpqdq1jVxcKNt1gseTIwD6FLPTFSzIKOOcVAkf2rI886OWWq', N'Đang hoạt động'),
('TK_KH05', 'VT_PHUHUYNH',  'ph.tranthihanh',  N'Trần Thị Hạnh',      '1993-04-05', N'Nữ',  '$2a$11$KMiADrPFa9GZw3Vu5IsrVe1I/MrPARefCR/q9kzmu6WRQQzwgfdsi', N'Đang hoạt động'),
('TK_KH06', 'VT_PHUHUYNH',  'ph.phamvanlong',  N'Phạm Văn Long',      '1990-08-12', N'Nam', '$2a$11$XdiaOjFs25yS1d4o6PIdpOxTnJ9veLgLxwI4skbIPbE9W.ZHBFDXe', N'Đang hoạt động'),
('TK_KH07', 'VT_PHUHUYNH',  'ph.vothihoa',     N'Võ Thị Hoa',         '1996-01-25', N'Nữ',  '$2a$11$4rdnHBmaiUib.X7EhTE08.OzG0XXIvZQoSd5p7g7Fs7nRcRykqXGu', N'Đang hoạt động'),
('TK_KH08', 'VT_PHUHUYNH',  'ph.dangvantin',   N'Đặng Văn Tín',       '1989-12-09', N'Nam', '$2a$11$TbkNp2z.bkfUGcys4jLqhO1NO5U3KTnjtcE9X3G1g37GjdjTQSRmO', N'Đang hoạt động'),
('TK_KH09', 'VT_PHUHUYNH',  'ph.hothimai',     N'Hồ Thị Mai',         '1994-06-14', N'Nữ',  '$2a$11$x1fynWP18QQQtCP6fjCCxuJP0oBtb2VOXuiNyYjV4z5tsuz2dhGYy', N'Đang hoạt động'),
('TK_KH10', 'VT_PHUHUYNH',  'ph.buivanson',    N'Bùi Văn Sơn',        '1991-02-28', N'Nam', '$2a$11$x8SI2qMaZ38eycJo3nONP.v4/qD31pai71IRX7JSDhV.7T8CW/BK6', N'Đang hoạt động'),
('TK_KH11', 'VT_PHUHUYNH',  'ph.ngothile',     N'Ngô Thị Lệ',         '1993-10-19', N'Nữ',  '$2a$11$ektOzYMj68cv3n2.spx9R.wASRSTlC0cpoBC04atnBlcK7dKLhFLa', N'Đang hoạt động'),
('TK_KH12', 'VT_PHUHUYNH',  'ph.dinhvanhai',   N'Đinh Văn Hải',       '1990-05-07', N'Nam', '$2a$11$bTctM/gihSyVfzkJqaJZDOp7VcmkfoBIwiMVi/tgmPNCfmFArGB4q', N'Đang hoạt động'),
('TK_KH13', 'VT_PHUHUYNH',  'ph.lythihuong',   N'Lý Thị Hương',       '1995-11-30', N'Nữ',  '$2a$11$LRR4Dsy5eBxPtYyqwA3LFu1B8a2m/77g.sqhpyegAs/iCJEobuGOW', N'Đang hoạt động'),
('TK_KH14', 'VT_PHUHUYNH',  'ph.duongvanminh', N'Dương Văn Minh',     '1992-07-04', N'Nam', '$2a$11$41on5zirW.C6s4p8CpTAOOT5dxSi.IZZfIRfkBbRTWRhQDQfD9NnC', N'Đang hoạt động'),
('TK_KH15', 'VT_PHUHUYNH',  'ph.truongthiyen', N'Trương Thị Yến',     '1996-03-21', N'Nữ',  '$2a$11$TShlezzHetWbFKRol5DiM.bklfqctdsUplVLlZTJ0FD2JYBGv/yya', N'Đang hoạt động'),
('TK_KH16', 'VT_PHUHUYNH',  'ph.phanvankhanh', N'Phan Văn Khánh',     '1993-08-19', N'Nam', '$2a$11$thmfaxMhfMIZSxaKU4GVA.eQD/whLgRr578c5OFN5GpGGXRTJBxpC', N'Tạm khóa'); -- Test chặn đăng nhập tài khoản bị khóa
GO

-- ============================================================================
-- 6. tbDanhMucPhongKham (16 phòng chức năng: 15 hoạt động + 1 tạm ngưng bảo trì)
-- ============================================================================
INSERT INTO tbDanhMucPhongKham (MaPhong, MaCoSo, TenPhong, PhanLoaiPhong, SucChuaMoiCa, ViTriTang, TrangThai) VALUES
('PK_HC01', 'CS01', N'Phòng Khám sàng lọc Nhi 01', N'Khám sàng lọc',    50, N'Tầng 1 - Khu A', N'Hoạt động'),
('PK_HC02', 'CS01', N'Phòng Khám sàng lọc Nhi 02', N'Khám sàng lọc',    50, N'Tầng 1 - Khu A', N'Hoạt động'),
('PT_HC01', 'CS01', N'Phòng Tiêm chủng 01',        N'Phòng tiêm',       45, N'Tầng 1 - Khu B', N'Hoạt động'),
('PT_HC02', 'CS01', N'Phòng Tiêm chủng 02',        N'Phòng tiêm',       45, N'Tầng 1 - Khu B', N'Hoạt động'),
('PT_HC03', 'CS01', N'Phòng Tiêm chủng 03',        N'Phòng tiêm',       30, N'Tầng 2 - Khu B', N'Tạm ngưng'), -- Test phòng đang bảo trì khử khuẩn
('TD_HC01', 'CS01', N'Phòng Theo dõi sau tiêm 01', N'Theo dõi sau tiêm',30, N'Tầng 1 - Khu C', N'Hoạt động'),
('PK_TK01', 'CS02', N'Phòng Khám sàng lọc TK 01',  N'Khám sàng lọc',    40, N'Tầng 1',         N'Hoạt động'),
('PT_TK01', 'CS02', N'Phòng Tiêm chủng TK 01',     N'Phòng tiêm',       40, N'Tầng 1',         N'Hoạt động'),
('TD_TK01', 'CS02', N'Phòng Theo dõi TK 01',       N'Theo dõi sau tiêm',25, N'Tầng 1',         N'Hoạt động'),
('PK_LC01', 'CS03', N'Phòng Khám sàng lọc LC 01',  N'Khám sàng lọc',    40, N'Tầng 1',         N'Hoạt động'),
('PT_LC01', 'CS03', N'Phòng Tiêm chủng LC 01',     N'Phòng tiêm',       40, N'Tầng 1',         N'Hoạt động'),
('TD_LC01', 'CS03', N'Phòng Theo dõi LC 01',       N'Theo dõi sau tiêm',25, N'Tầng 1',         N'Hoạt động'),
('PK_ST01', 'CS04', N'Phòng Khám sàng lọc ST 01',  N'Khám sàng lọc',    35, N'Tầng 2',         N'Hoạt động'),
('PT_ST01', 'CS04', N'Phòng Tiêm chủng ST 01',     N'Phòng tiêm',       35, N'Tầng 2',         N'Hoạt động'),
('TD_ST01', 'CS04', N'Phòng Theo dõi ST 01',       N'Theo dõi sau tiêm',20, N'Tầng 2',         N'Hoạt động'),
('PK_CL01', 'CS06', N'Phòng Khám sàng lọc CL 01',  N'Khám sàng lọc',    35, N'Tầng 1',         N'Hoạt động');
GO

-- ============================================================================
-- 7. tbLoVacXin (18 lô vắc-xin: Đang lưu hành, Sắp hết hạn, Hết hạn, Tạm dừng)
-- ============================================================================
INSERT INTO tbLoVacXin (SoLoVacXin, MaVacXin, NgaySanXuat, HSD, TrangThai) VALUES
('BCG-2026A', 'VX01', '2026-01-15', '2027-07-15', N'Đang lưu hành'),
('VGB-2026A', 'VX02', '2026-02-10', '2028-02-10', N'Đang lưu hành'),
('CBF-2026A', 'VX03', '2026-03-01', '2027-09-01', N'Đang lưu hành'),
('PX-2026A',  'VX04', '2026-03-15', '2027-09-15', N'Đang lưu hành'),
('HX-2026A',  'VX05', '2026-04-01', '2028-04-01', N'Đang lưu hành'),
('INF-2026A', 'VX06', '2026-02-20', '2027-08-20', N'Đang lưu hành'),
('RT-2026A',  'VX07', '2026-05-10', '2027-11-10', N'Đang lưu hành'),
('RTQ-2026A', 'VX08', '2026-04-12', '2027-10-12', N'Đang lưu hành'),
('PV-2026A',  'VX09', '2026-01-25', '2028-01-25', N'Đang lưu hành'),
('SYN-2026A', 'VX10', '2026-03-18', '2027-09-18', N'Đang lưu hành'),
('MVV-2026A', 'VX11', '2026-04-05', '2027-10-05', N'Đang lưu hành'),
('MMR-2026A', 'VX12', '2026-02-14', '2027-08-14', N'Đang lưu hành'),
('VAR-2026A', 'VX13', '2026-03-22', '2027-09-22', N'Đang lưu hành'),
('JEV-2026A', 'VX14', '2026-05-01', '2027-11-01', N'Đang lưu hành'),
('VAX-2026A', 'VX15', '2026-06-01', '2027-06-01', N'Đang lưu hành'),
('MMR-2025C', 'VX12', '2025-06-15', '2026-12-20', N'Đang lưu hành'), -- Test cảnh báo lô sắp hết hạn (< 30 ngày)
('PX-2025B',  'VX04', '2025-01-10', '2026-10-01', N'Hết hạn'),       -- Test lô đã quá hạn sử dụng
('HX-2026B',  'VX05', '2026-05-01', '2027-11-01', N'Tạm dừng');      -- Test lô đang tạm dừng lưu hành
GO

-- ============================================================================
-- 8. tbCoSoLoVacXin (19 dòng tồn kho: Đang sử dụng, Tồn thấp, Hết hàng, Đã niêm phong, Hết hạn)
-- ============================================================================
INSERT INTO tbCoSoLoVacXin (MaLoCoSo, MaCoSo, SoLoVacXin, SoLuongNhap, SoLuongTon, TrangThai, LyDoNiemPhong) VALUES
('LCS01', 'CS01', 'PX-2026A',  200, 150, N'Đang sử dụng',  NULL),
('LCS02', 'CS01', 'HX-2026A',  180, 120, N'Đang sử dụng',  NULL),
('LCS03', 'CS01', 'RT-2026A',  150, 110, N'Đang sử dụng',  NULL),
('LCS04', 'CS01', 'PV-2026A',  160, 130, N'Đang sử dụng',  NULL),
('LCS05', 'CS01', 'MMR-2026A', 200, 175, N'Đang sử dụng',  NULL),
('LCS06', 'CS01', 'VAR-2026A', 120,  95, N'Đang sử dụng',  NULL),
('LCS07', 'CS01', 'JEV-2026A', 250, 210, N'Đang sử dụng',  NULL),
('LCS08', 'CS01', 'VAX-2026A', 300, 240, N'Đang sử dụng',  NULL),
('LCS09', 'CS01', 'CBF-2026A', 200, 165, N'Đang sử dụng',  NULL),
('LCS10', 'CS01', 'MVV-2026A', 200, 180, N'Đang sử dụng',  NULL),
('LCS11', 'CS02', 'PX-2026A',  150, 115, N'Đang sử dụng',  NULL), -- Cùng lô PX-2026A nhưng ở Thanh Khê
('LCS12', 'CS02', 'HX-2026A',  140, 100, N'Đang sử dụng',  NULL),
('LCS13', 'CS02', 'PV-2026A',  120,  90, N'Đang sử dụng',  NULL),
('LCS14', 'CS03', 'MMR-2026A', 150, 130, N'Đang sử dụng',  NULL),
('LCS15', 'CS04', 'VGB-2026A', 100,  85, N'Đang sử dụng',  NULL),
('LCS16', 'CS01', 'MMR-2025C', 100,   6, N'Đang sử dụng',  NULL), -- Test cảnh báo sắp hết tồn kho (6 liều) & sắp hết HSD
('LCS17', 'CS01', 'HX-2026B',  120,  45, N'Đã niêm phong', N'Cảnh báo nhiệt độ tủ bảo quản vượt ngưỡng 8°C'),
('LCS18', 'CS01', 'PX-2025B',  150,  12, N'Hết hạn',       N'Lô quá hạn sử dụng, chờ hội đồng thanh hủy'),
('LCS19', 'CS02', 'CBF-2026A', 100,   0, N'Hết hàng',      NULL); -- Test tồn kho = 0
GO

-- ============================================================================
-- 9. tbNhanSuYTe (16 nhân sự: có ca sắp hết hạn & đã quá hạn chứng chỉ ATTC)
-- ============================================================================
INSERT INTO tbNhanSuYTe (MaNhanSu, MaTaiKhoan, MaPhongPhuTrach, HocHamChucDanh, ChucDanhChuyenMon, ChuyenMon, SoCCHN, SoGCNATT, HanGCNATT, ChuKySo, GhiChu, Email, SDT) VALUES
('NS01', 'TK_NS01', NULL,      N'KS.',     N'Quản trị hệ thống',   N'Công nghệ thông tin', NULL,              NULL,         NULL,         0, N'Quản trị CDC Đà Nẵng',   'huy.lm@danang.gov.vn',   '0905100001'),
('NS02', 'TK_NS02', NULL,      N'LT.',     N'Nhân viên Lễ tân',    N'Hành chính y tế',     NULL,              NULL,         NULL,         0, N'Quầy tiếp đón CS01',     'ha.tt@danang.gov.vn',    '0905100002'),
('NS03', 'TK_NS03', NULL,      N'LT.',     N'Nhân viên Lễ tân',    N'Hành chính y tế',     NULL,              NULL,         NULL,         0, N'Quầy tiếp đón CS02',     'anh.nm@danang.gov.vn',   '0905100003'),
('NS04', 'TK_NS04', NULL,      N'LT.',     N'Nhân viên Lễ tân',    N'Hành chính y tế',     NULL,              NULL,         NULL,         0, N'Quầy tiếp đón CS03',     'nam.ph@danang.gov.vn',   '0905100004'),
('NS05', 'TK_NS05', 'PK_HC01', N'BS.CKI',  N'Bác sĩ khám sàng lọc',N'Nhi khoa',            '001209/DNA-CCHN', 'AT-2026-001','2029-01-15', 1, N'Trưởng phòng khám CS01', 'thai.hv@danang.gov.vn',  '0905100005'),
('NS06', 'TK_NS06', 'PK_HC02', N'BS.',     N'Bác sĩ khám sàng lọc',N'Y học dự phòng',      '001210/DNA-CCHN', 'AT-2026-002','2029-02-20', 1, N'Phụ trách PK_HC02',      'khang.nm@danang.gov.vn', '0905100006'),
('NS07', 'TK_NS07', 'PK_TK01', N'BS.CKI',  N'Bác sĩ khám sàng lọc',N'Nhi khoa',            '001211/DNA-CCHN', 'AT-2026-003','2029-03-10', 1, N'Phụ trách PK_TK01',      'trang.lt@danang.gov.vn', '0905100007'),
('NS08', 'TK_NS08', 'PK_LC01', N'BS.',     N'Bác sĩ khám sàng lọc',N'Y học dự phòng',      '001212/DNA-CCHN', 'AT-2023-004','2026-12-20', 1, N'Sắp hết hạn GCNATT',     'bao.vq@danang.gov.vn',   '0905100008'),
('NS09', 'TK_NS09', 'PT_HC01', N'BS.',     N'Bác sĩ tiêm',         N'Y học dự phòng',      '002301/DNA-CCHN', 'AT-2026-005','2029-05-12', 1, N'Phụ trách PT_HC01',      'khoa.pm@danang.gov.vn',  '0905100009'),
('NS10', 'TK_NS10', 'PT_HC02', N'BS.',     N'Bác sĩ tiêm',         N'Nhi khoa',            '002302/DNA-CCHN', 'AT-2026-006','2029-06-18', 1, N'Phụ trách PT_HC02',      'lan.dn@danang.gov.vn',   '0905100010'),
('NS11', 'TK_NS11', 'PT_TK01', N'BS.',     N'Bác sĩ tiêm',         N'Y học dự phòng',      '002303/DNA-CCHN', 'AT-2026-007','2029-07-22', 1, N'Phụ trách PT_TK01',      'anh.tt@danang.gov.vn',   '0905100011'),
('NS12', 'TK_NS12', 'TD_HC01', N'ĐD.',     N'Điều dưỡng theo dõi', N'Điều dưỡng đa khoa',  '004821/DNA-CCHN', 'AT-2026-008','2029-08-01', 0, N'Trực phòng theo dõi 01', 'mai.nt@danang.gov.vn',   '0905100012'),
('NS13', 'TK_NS13', 'TD_HC01', N'ĐD.',     N'Điều dưỡng theo dõi', N'Điều dưỡng đa khoa',  '004822/DNA-CCHN', 'AT-2026-009','2029-08-15', 0, N'Trực phòng theo dõi 01', 'chi.hk@danang.gov.vn',   '0905100013'),
('NS14', 'TK_NS14', 'TD_TK01', N'ĐD.',     N'Điều dưỡng theo dõi', N'Điều dưỡng đa khoa',  '004823/DNA-CCHN', 'AT-2026-010','2029-09-01', 0, N'Trực phòng theo dõi TK', 'nga.bt@danang.gov.vn',   '0905100014'),
('NS15', 'TK_NS15', 'TD_LC01', N'ĐD.',     N'Điều dưỡng theo dõi', N'Điều dưỡng đa khoa',  '004824/DNA-CCHN', 'AT-2023-011','2026-11-10', 0, N'Đã hết hạn GCNATT, chờ tập huấn lại', 'thao.dp@danang.gov.vn', '0905100015'),
('NS16', 'TK_NS16', NULL,      N'LT.',     N'Nhân viên Lễ tân',    N'Hành chính y tế',     NULL,              NULL,         NULL,         0, N'Đã nghỉ việc tháng 10/2026', 'son.vt@danang.gov.vn', '0905100016');
GO

-- ============================================================================
-- 10. tbKhachHangPhuHuynh (17 phụ huynh / người giám hộ)
-- ============================================================================
INSERT INTO tbKhachHangPhuHuynh (MaKhachHang, MaTaiKhoan, HoTen, SoCCCD, NgaySinh, SDT, Email, DiaChi, TrangThaiVNeID) VALUES
('KH01', 'TK_KH01', N'Nguyễn Văn Hùng',     '048092001001', '1992-03-10', '0914200001', 'hung.nv@gmail.com',   N'45 Nguyễn Văn Linh, Hải Châu, Đà Nẵng',  N'Đã xác thực'),
('KH02', 'TK_KH02', N'Trần Thị Thanh Thảo', '048194001002', '1994-09-18', '0914200002', 'thao.ttt@gmail.com',  N'118 Hoàng Diệu, Hải Châu, Đà Nẵng',      N'Đã xác thực'),
('KH03', 'TK_KH03', N'Nguyễn Thị Lan',      '048195001003', '1995-07-22', '0914200003', 'lan.nt@gmail.com',    N'20 Lê Duẩn, Hải Châu, Đà Nẵng',          N'Đã xác thực'),
('KH04', 'TK_KH04', N'Lê Văn Hoàng',        '048091001004', '1991-11-15', '0914200004', 'hoang.lv@gmail.com',  N'75 Điện Biên Phủ, Thanh Khê, Đà Nẵng',   N'Đã xác thực'),
('KH05', 'TK_KH05', N'Trần Thị Hạnh',       '048193001005', '1993-04-05', '0914200005', 'hanh.tt@gmail.com',   N'102 Nguyễn Tri Phương, Thanh Khê, ĐN',   N'Đã xác thực'),
('KH06', 'TK_KH06', N'Phạm Văn Long',       '048090001006', '1990-08-12', '0914200006', 'long.pv@gmail.com',   N'50 Tôn Đức Thắng, Liên Chiểu, Đà Nẵng',  N'Đã xác thực'),
('KH07', 'TK_KH07', N'Võ Thị Hoa',          '048196001007', '1996-01-25', '0914200007', 'hoa.vt@gmail.com',    N'88 Ngô Quyền, Sơn Trà, Đà Nẵng',         N'Đã xác thực'),
('KH08', 'TK_KH08', N'Đặng Văn Tín',        '048089001008', '1989-12-09', '0914200008', 'tin.dv@gmail.com',    N'14 Phạm Văn Đồng, Sơn Trà, Đà Nẵng',     N'Đã xác thực'),
('KH09', 'TK_KH09', N'Hồ Thị Mai',          '048194001009', '1994-06-14', '0914200009', 'mai.ht@gmail.com',    N'210 Lê Văn Hiến, Ngũ Hành Sơn, Đà Nẵng', N'Đã xác thực'),
('KH10', 'TK_KH10', N'Bùi Văn Sơn',         '048091001010', '1991-02-28', '0914200010', 'son.bv@gmail.com',    N'33 Cách Mạng Tháng 8, Cẩm Lệ, Đà Nẵng',  N'Đã xác thực'),
('KH11', 'TK_KH11', N'Ngô Thị Lệ',          '048193001011', '1993-10-19', '0914200011', 'le.nt@gmail.com',     N'66 Ông Ích Đường, Cẩm Lệ, Đà Nẵng',      N'Đã xác thực'),
('KH12', 'TK_KH12', N'Đinh Văn Hải',        '048090001012', '1990-05-07', '0914200012', 'hai.dv@gmail.com',    N'19 Hùng Vương, Hải Châu, Đà Nẵng',       N'Đã xác thực'),
('KH13', 'TK_KH13', N'Lý Thị Hương',        '048195001013', '1995-11-30', '0914200013', 'huong.lt@gmail.com',  N'77 Phan Châu Trinh, Hải Châu, Đà Nẵng',  N'Đã xác thực'),
('KH14', NULL,      N'Dương Văn Minh',      '048092001014', '1992-07-04', '0914200014', NULL,                  N'12 Hòa Phong, Hòa Vang, Đà Nẵng',        N'Chưa xác thực'), -- Khách tại quầy chưa có TK
('KH15', 'TK_KH15', N'Trương Thị Yến',      '048196001015', '1996-03-21', '0914200015', 'yen.tt@gmail.com',    N'90 Nguyễn Hữu Thọ, Hải Châu, Đà Nẵng',   N'Đã xác thực'),
('KH16', 'TK_KH16', N'Phan Văn Khánh',      '048093001016', '1993-08-19', '0914200016', 'khanh.pv@gmail.com',  N'25 Nguyễn Tất Thành, Thanh Khê, Đà Nẵng',N'Chưa xác thực'),
('KH17', NULL,      N'Lê Thị Bích Ngọc',    '048168001017', '1968-04-12', '0914200017', NULL,                  N'15 Ông Ích Khiêm, Hải Châu, Đà Nẵng',    N'Chưa xác thực'); -- Bà ngoại đưa cháu đi tiêm tại quầy
GO

-- ============================================================================
-- 11. tbHoSoTre (18 hồ sơ trẻ em: có gia đình 2 con, trẻ sơ sinh, trẻ đi cùng bà ngoại)
-- ============================================================================
INSERT INTO tbHoSoTre (MaHoSoTre, MaKhachHang, QuanHeVoiTre, MaDinhDanh, HoTen, NgaySinh, GioiTinh, TienSuDiUng, TrangThai) VALUES
('TRE01', 'KH01', N'Cha',      N'048224000001', N'Nguyễn Minh Khôi',  '2024-05-14', N'Nam', NULL,                   N'Đã xác minh'),
('TRE02', 'KH02', N'Mẹ',       N'048324000002', N'Trần Bảo Ngọc',     '2024-11-02', N'Nữ',  N'Dị ứng nhẹ đạm sữa',  N'Đã xác minh'),
('TRE03', 'KH03', N'Mẹ',       N'048325000003', N'Nguyễn Khánh An',   '2025-03-14', N'Nữ',  NULL,                   N'Đã xác minh'),
('TRE04', 'KH04', N'Cha',      N'048224000004', N'Lê Hoàng Gia Bảo',  '2024-11-21', N'Nam', NULL,                   N'Đã xác minh'),
('TRE05', 'KH05', N'Mẹ',       N'048325000005', N'Trần Mai Chi',      '2025-08-02', N'Nữ',  NULL,                   N'Đã xác minh'),
('TRE06', 'KH06', N'Cha',      N'048225000006', N'Phạm Quốc Huy',     '2025-05-17', N'Nam', NULL,                   N'Đã xác minh'),
('TRE07', 'KH07', N'Mẹ',       N'048326000007', N'Võ Thảo Nguyên',    '2026-01-09', N'Nữ',  NULL,                   N'Đã xác minh'),
('TRE08', 'KH08', N'Cha',      N'048224000008', N'Đặng Gia Khang',    '2024-06-25', N'Nam', N'Dị ứng trứng gà',     N'Đã xác minh'),
('TRE09', 'KH09', N'Mẹ',       N'048325000009', N'Hồ Ngọc Diệp',      '2025-02-11', N'Nữ',  NULL,                   N'Đã xác minh'),
('TRE10', 'KH10', N'Cha',      N'048225000010', N'Bùi Minh Quân',     '2025-09-30', N'Nam', NULL,                   N'Đã xác minh'),
('TRE11', 'KH11', N'Mẹ',       N'048324000011', N'Ngô Bảo Châu',      '2024-12-18', N'Nữ',  NULL,                   N'Đã xác minh'),
('TRE12', 'KH12', N'Cha',      N'048225000012', N'Đinh Tuấn Kiệt',    '2025-07-05', N'Nam', NULL,                   N'Đã xác minh'),
('TRE13', 'KH13', N'Mẹ',       N'048326000013', N'Lý Gia Hân',        '2026-06-10', N'Nữ',  NULL,                   N'Đã xác minh'),
('TRE14', 'KH14', N'Cha',      NULL,            N'Dương Bảo Nam',     '2025-04-20', N'Nam', N'Đang ho nhẹ',         N'Chưa xác minh'),
('TRE15', 'KH15', N'Mẹ',       N'048324000015', N'Trương Ngọc Ánh',   '2024-09-12', N'Nữ',  N'Tiền sử sốc phản vệ', N'Đã xác minh'),
('TRE16', 'KH01', N'Cha',      N'048326000016', N'Nguyễn Minh Thư',   '2026-09-20', N'Nữ',  NULL,                   N'Đã xác minh'), -- Con thứ 2 của KH01
('TRE17', 'KH02', N'Mẹ',       N'048226000017', N'Trần Gia Hưng',     '2026-10-05', N'Nam', NULL,                   N'Đã xác minh'), -- Con thứ 2 của KH02
('TRE18', 'KH17', N'Bà ngoại', NULL,            N'Hoàng Minh Đăng',   '2025-11-15', N'Nam', N'Dị ứng kháng sinh nhẹ',N'Chưa xác minh');
GO

-- ============================================================================
-- 12. tbLichHen (29 lịch hẹn phủ đủ: Đã đặt, Đã xác nhận, Đã tiếp nhận, Đã hủy, Vắng mặt)
-- ============================================================================
INSERT INTO tbLichHen (MaLichHen, MaHoSoTre, MaPhong, MaVacXin, NgayHen, MaKhungGio, NoiDungKhaiBaoSucKhoe, KenhDat, TrangThai, LyDoHuy) VALUES
('LH01', 'TRE01', 'PK_HC01', 'VX04', '2026-10-25', 'KG_S02', N'Trẻ khỏe mạnh, ăn ngủ tốt', N'Trực tuyến',   N'Đã tiếp nhận', NULL),
('LH02', 'TRE02', 'PK_HC01', 'VX05', '2026-10-25', 'KG_S02', N'Trẻ bình thường',           N'Trực tuyến',   N'Đã tiếp nhận', NULL),
('LH03', 'TRE03', 'PK_HC01', 'VX12', '2026-10-25', 'KG_S03', N'Trẻ khỏe mạnh',             N'Trực tuyến',   N'Đã tiếp nhận', NULL),
('LH04', 'TRE04', 'PK_HC01', 'VX14', '2026-10-25', 'KG_S03', N'Trẻ khỏe mạnh',             N'Tại quầy',     N'Đã tiếp nhận', NULL),
('LH05', 'TRE05', 'PK_HC01', 'VX07', '2026-10-25', 'KG_S04', N'Trẻ ăn uống bình thường',   N'Trực tuyến',   N'Đã tiếp nhận', NULL),
('LH06', 'TRE06', 'PK_HC02', 'VX13', '2026-10-25', 'KG_S04', N'Trẻ khỏe mạnh',             N'Trực tuyến',   N'Đã tiếp nhận', NULL),
('LH07', 'TRE07', 'PK_HC02', 'VX11', '2026-10-25', 'KG_S05', N'Trẻ khỏe mạnh',             N'Tại quầy',     N'Đã tiếp nhận', NULL),
('LH08', 'TRE08', 'PK_HC02', 'VX15', '2026-10-25', 'KG_S05', N'Trẻ khỏe, lưu ý dị ứng',    N'Trực tuyến',   N'Đã tiếp nhận', NULL),
('LH09', 'TRE09', 'PK_HC02', 'VX12', '2026-10-25', 'KG_C01', N'Trẻ khỏe mạnh',             N'Trực tuyến',   N'Đã tiếp nhận', NULL),
('LH10', 'TRE10', 'PK_HC02', 'VX03', '2026-10-25', 'KG_C01', N'Trẻ khỏe mạnh',             N'Trực tuyến',   N'Đã tiếp nhận', NULL),
('LH11', 'TRE11', 'PK_TK01', 'VX04', '2026-10-25', 'KG_S02', N'Trẻ khỏe mạnh',             N'Trực tuyến',   N'Đã tiếp nhận', NULL),
('LH12', 'TRE12', 'PK_TK01', 'VX05', '2026-10-25', 'KG_S03', N'Trẻ khỏe mạnh',             N'Tại quầy',     N'Đã tiếp nhận', NULL),
('LH13', 'TRE13', 'PK_TK01', 'VX09', '2026-10-25', 'KG_S04', N'Trẻ khỏe mạnh',             N'Trực tuyến',   N'Đã tiếp nhận', NULL),
('LH14', 'TRE14', 'PK_HC01', 'VX04', '2026-10-25', 'KG_C02', N'Trẻ có dấu hiệu ho nhẹ',    N'Tại quầy',     N'Đã tiếp nhận', NULL),
('LH15', 'TRE15', 'PK_HC01', 'VX05', '2026-10-25', 'KG_C02', N'Trẻ từng phản vệ nặng',     N'Trực tuyến',   N'Đã tiếp nhận', NULL),
('LH16', 'TRE14', 'PK_HC01', 'VX04', '2026-12-05', 'KG_S02', N'Hẹn tiêm lại sau khi hết ho',N'Hẹn tiêm lại',N'Đã đặt',       NULL),
('LH17', 'TRE01', 'PK_HC01', 'VX09', '2026-12-10', 'KG_S03', N'Đặt lịch mũi nhắc lại',     N'Trực tuyến',   N'Đã đặt',       NULL),
('LH18', 'TRE03', 'PK_HC01', 'VX15', '2026-10-28', 'KG_C03', N'Trẻ khỏe mạnh',             N'Trực tuyến',   N'Đã hủy',       N'Gia đình thay đổi kế hoạch'),
('LH19', 'TRE17', 'PK_HC01', 'VX01', '2026-12-03', 'KG_S01', N'Tiêm BCG sơ sinh',          N'Trực tuyến',   N'Đã xác nhận',  NULL), -- Chờ trẻ đến quầy tiếp nhận
('LH20', 'TRE08', 'PK_TK01', 'VX15', '2026-12-03', 'KG_S02', N'Tiêm nhắc Cúm mùa',         N'Trực tuyến',   N'Đã xác nhận',  NULL), -- Chờ trẻ đến quầy tiếp nhận CS02
('LH21', 'TRE16', 'PK_HC01', 'VX02', '2026-12-02', 'KG_S02', N'Trẻ bú tốt, không sốt',     N'Trực tuyến',   N'Đã tiếp nhận', NULL), -- -> HSTC16: Chờ khám sàng lọc
('LH22', 'TRE18', 'PK_HC01', 'VX04', '2026-12-02', 'KG_S02', N'Bà ngoại đưa đi khám',      N'Tại quầy',     N'Đã tiếp nhận', NULL), -- -> HSTC17: Chờ khám sàng lọc
('LH23', 'TRE07', 'PK_HC02', 'VX09', '2026-12-02', 'KG_S03', N'Trẻ khỏe mạnh',             N'Trực tuyến',   N'Đã tiếp nhận', NULL), -- -> HSTC18: Chờ khám sàng lọc
('LH24', 'TRE04', 'PK_HC01', 'VX09', '2026-12-02', 'KG_S03', N'Trẻ khỏe mạnh',             N'Trực tuyến',   N'Đã tiếp nhận', NULL), -- -> HSTC19: Chờ thanh toán
('LH25', 'TRE05', 'PK_HC01', 'VX03', '2026-12-02', 'KG_S04', N'Trẻ khỏe mạnh',             N'Trực tuyến',   N'Đã tiếp nhận', NULL), -- -> HSTC20 / PSL17: Chờ tiêm (TCMR)
('LH26', 'TRE06', 'PK_HC01', 'VX09', '2026-12-02', 'KG_S04', N'Trẻ khỏe mạnh',             N'Tại quầy',     N'Đã tiếp nhận', NULL), -- -> HSTC21 / PSL18: Chờ tiêm (Dịch vụ)
('LH27', 'TRE09', 'PK_HC02', 'VX05', '2026-12-02', 'KG_S05', N'Đăng ký tiêm 6in1 + Rota',  N'Trực tuyến',   N'Đã tiếp nhận', NULL), -- -> HSTC22 / PSL19: Chờ tiêm (1/2 mũi)
('LH28', 'TRE10', 'PK_HC02', 'VX14', '2026-12-02', 'KG_S05', N'Trẻ khỏe mạnh',             N'Trực tuyến',   N'Đã tiếp nhận', NULL), -- -> HSTC23 / TD14: Đang theo dõi 30p
('LH29', 'TRE11', 'PK_TK01', 'VX04', '2026-11-28', 'KG_C02', N'Trẻ khỏe mạnh',             N'Trực tuyến',   N'Vắng mặt',     N'Quá giờ hẹn không đến cơ sở');
GO

-- ============================================================================
-- 13. tbHoSoTiemChung (23 lượt tiếp nhận phủ đủ mọi bước trong quy trình)
-- ============================================================================
INSERT INTO tbHoSoTiemChung (MaHoSoTiemChung, MaLichHen, MaPhongKham, SoThuTu, ThoiDiemTiepNhan, MaLeTanTiepNhan, TrangThai) VALUES
('HSTC01', 'LH01', 'PK_HC01', 1, '2026-10-25 08:00:00', 'NS02', N'Hoàn tất theo dõi'),
('HSTC02', 'LH02', 'PK_HC01', 2, '2026-10-25 08:05:00', 'NS02', N'Chuyển viện'),            -- Ca phản ứng nặng chuyển BV Phụ sản - Nhi
('HSTC03', 'LH03', 'PK_HC01', 3, '2026-10-25 08:30:00', 'NS02', N'Hoàn tất theo dõi'),
('HSTC04', 'LH04', 'PK_HC01', 4, '2026-10-25 08:35:00', 'NS02', N'Hoàn tất theo dõi'),
('HSTC05', 'LH05', 'PK_HC01', 5, '2026-10-25 09:00:00', 'NS02', N'Hoàn tất theo dõi'),
('HSTC06', 'LH06', 'PK_HC02', 1, '2026-10-25 09:05:00', 'NS02', N'Hoàn tất theo dõi'),
('HSTC07', 'LH07', 'PK_HC02', 2, '2026-10-25 09:30:00', 'NS02', N'Hoàn tất theo dõi'),
('HSTC08', 'LH08', 'PK_HC02', 3, '2026-10-25 09:35:00', 'NS02', N'Cần xử trí'),             -- Ca sốt nhẹ đang theo dõi xử trí thêm
('HSTC09', 'LH09', 'PK_HC02', 4, '2026-10-25 13:30:00', 'NS02', N'Hoàn tất theo dõi'),
('HSTC10', 'LH10', 'PK_HC02', 5, '2026-10-25 13:35:00', 'NS02', N'Hoàn tất theo dõi'),
('HSTC11', 'LH11', 'PK_TK01', 1, '2026-10-25 08:10:00', 'NS03', N'Hoàn tất theo dõi'),
('HSTC12', 'LH12', 'PK_TK01', 2, '2026-10-25 08:35:00', 'NS03', N'Hoàn tất theo dõi'),
('HSTC13', 'LH13', 'PK_TK01', 3, '2026-10-25 09:05:00', 'NS03', N'Hoàn tất theo dõi'),
('HSTC14', 'LH14', 'PK_HC01', 6, '2026-10-25 14:00:00', 'NS02', N'Hoãn tiêm'),              -- Ca khám xong bị Hoãn tiêm
('HSTC15', 'LH15', 'PK_HC01', 7, '2026-10-25 14:10:00', 'NS02', N'Chống chỉ định'),         -- Ca khám xong bị Chống chỉ định
('HSTC16', 'LH21', 'PK_HC01', 1, '2026-12-02 08:02:00', 'NS02', N'Chờ khám sàng lọc'),      -- Hàng đợi cho BS khám sàng lọc PK_HC01
('HSTC17', 'LH22', 'PK_HC01', 2, '2026-12-02 08:10:00', 'NS02', N'Chờ khám sàng lọc'),      -- Hàng đợi cho BS khám sàng lọc PK_HC01
('HSTC18', 'LH23', 'PK_HC02', 1, '2026-12-02 08:32:00', 'NS02', N'Chờ khám sàng lọc'),      -- Hàng đợi cho BS khám sàng lọc PK_HC02
('HSTC19', 'LH24', 'PK_HC01', 3, '2026-12-02 08:35:00', 'NS02', N'Chờ thanh toán'),         -- Khám xong chờ thu ngân xác nhận HD15
('HSTC20', 'LH25', 'PK_HC01', 4, '2026-12-02 09:00:00', 'NS02', N'Chờ tiêm'),               -- Chờ BS tiêm tại PT_HC01 (TCMR)
('HSTC21', 'LH26', 'PK_HC01', 5, '2026-12-02 09:05:00', 'NS02', N'Chờ tiêm'),               -- Chờ BS tiêm tại PT_HC01 (Dịch vụ)
('HSTC22', 'LH27', 'PK_HC02', 2, '2026-12-02 09:30:00', 'NS02', N'Chờ tiêm'),               -- Đã tiêm 1 mũi, còn 1 mũi chờ uống tại PT_HC02
('HSTC23', 'LH28', 'PK_HC02', 3, '2026-12-02 09:35:00', 'NS02', N'Đang theo dõi sau tiêm'); -- Vừa tiêm xong đang ngồi chờ đủ 30 phút
GO

-- ============================================================================
-- 14. tbHoaDonThanhToan (20 hóa đơn: Chưa thanh toán, Đã thanh toán, Miễn phí, Đã hủy)
-- ============================================================================
INSERT INTO tbHoaDonThanhToan (MaHoaDon, MaHoSoTiemChung, MaNguoiXacNhan, SoBienLai, PhuongThuc, SoThucNhan, MaThamChieu, NoiDungDoiChieu, DaDoiChieu, TrangThai, ThoiDiemXacNhan) VALUES
('HD00', 'HSTC01', 'NS02', NULL,          NULL,            0,       NULL,             N'Hủy do khách bổ sung thêm mũi Phế cầu', 0, N'Đã hủy',          NULL),
('HD01', 'HSTC01', 'NS02', 'BL261025001', N'Chuyển khoản', 2085000, 'VCB2610250001',  N'Đã đối chiếu nhận đủ tiền CK',        1, N'Đã thanh toán',   '2026-10-25 08:12:00'),
('HD02', 'HSTC02', 'NS02', 'BL261025002', N'Tiền mặt',     1045000, NULL,             N'Đã kiểm đếm tiền mặt',                1, N'Đã thanh toán',   '2026-10-25 08:18:00'),
('HD03', 'HSTC03', 'NS02', 'BL261025003', N'Chuyển khoản',  445000, 'VCB2610250003',  N'Đã đối chiếu nhận đủ tiền CK',        1, N'Đã thanh toán',   '2026-10-25 08:42:00'),
('HD04', 'HSTC04', 'NS02', NULL,          NULL,                  0, NULL,             N'Vắc-xin miễn phí chương trình TCMR',  1, N'Miễn phí',        '2026-10-25 08:48:00'),
('HD05', 'HSTC05', 'NS02', 'BL261025005', N'Tiền mặt',      825000, NULL,             N'Đã kiểm đếm tiền mặt',                1, N'Đã thanh toán',   '2026-10-25 09:12:00'),
('HD06', 'HSTC06', 'NS02', 'BL261025006', N'Chuyển khoản', 1085000, 'BIDV261025006',  N'Đã đối chiếu nhận đủ tiền CK',        1, N'Đã thanh toán',   '2026-10-25 09:18:00'),
('HD07', 'HSTC07', 'NS02', NULL,          NULL,                  0, NULL,             N'Vắc-xin miễn phí chương trình TCMR',  1, N'Miễn phí',        '2026-10-25 09:42:00'),
('HD08', 'HSTC08', 'NS02', 'BL261025008', N'Tiền mặt',      356000, NULL,             N'Đã kiểm đếm tiền mặt',                1, N'Đã thanh toán',   '2026-10-25 09:48:00'),
('HD09', 'HSTC09', 'NS02', 'BL261025009', N'Chuyển khoản',  445000, 'TCB2610250009',  N'Đã đối chiếu nhận đủ tiền CK',        1, N'Đã thanh toán',   '2026-10-25 13:42:00'),
('HD10', 'HSTC10', 'NS02', NULL,          NULL,                  0, NULL,             N'Vắc-xin miễn phí chương trình TCMR',  1, N'Miễn phí',        '2026-10-25 13:48:00'),
('HD11', 'HSTC11', 'NS03', 'BL261025011', N'Tiền mặt',      795000, NULL,             N'Đã kiểm đếm tiền mặt',                1, N'Đã thanh toán',   '2026-10-25 08:22:00'),
('HD12', 'HSTC12', 'NS03', 'BL261025012', N'Chuyển khoản', 2335000, 'MBB2610250012',  N'Đã đối chiếu nhận đủ tiền CK',        1, N'Đã thanh toán',   '2026-10-25 08:48:00'),
('HD13', 'HSTC13', 'NS03', 'BL261025013', N'Tiền mặt',     1290000, NULL,             N'Đã kiểm đếm tiền mặt',                1, N'Đã thanh toán',   '2026-10-25 09:18:00'),
('HD14', 'HSTC14', NULL,   NULL,          NULL,                  0, NULL,             N'Chưa thu do hoãn tiêm',               0, N'Đã hủy',          NULL),
('HD15', 'HSTC19', NULL,   NULL,          NULL,                  0, NULL,             N'Chờ phụ huynh thanh toán tại quầy',   0, N'Chưa thanh toán', NULL), -- Test Lễ tân xác nhận thu tiền
('HD16', 'HSTC20', 'NS02', NULL,          NULL,                  0, NULL,             N'Vắc-xin miễn phí chương trình TCMR',  1, N'Miễn phí',        '2026-12-02 09:08:00'),
('HD17', 'HSTC21', 'NS02', 'BL261202001', N'Tiền mặt',     1290000, NULL,             N'Thu tiền mặt ca sáng, chờ chốt sổ',   0, N'Đã thanh toán',   '2026-12-02 09:14:00'), -- Test chưa đối chiếu cuối ca
('HD18', 'HSTC22', 'NS02', 'BL261202002', N'Chuyển khoản', 1870000, 'VCB2612020002',  N'Đã đối chiếu nhận đủ tiền CK',        1, N'Đã thanh toán',   '2026-12-02 09:40:00'),
('HD19', 'HSTC23', 'NS02', NULL,          NULL,                  0, NULL,             N'Vắc-xin miễn phí chương trình TCMR',  1, N'Miễn phí',        '2026-12-02 09:44:00');
GO

-- ============================================================================
-- 15. tbChiTietHoaDon (22 dòng chi tiết tương ứng các hóa đơn trên)
-- ============================================================================
INSERT INTO tbChiTietHoaDon (MaChiTietHD, MaHoaDon, MaVacXin, DonGia, SoLuong, GhiChu) VALUES
('CTHD01', 'HD00', 'VX04',  795000, 1, N'Vắc-xin dịch vụ (HĐ đã hủy)'),
('CTHD02', 'HD01', 'VX04',  795000, 1, N'Vắc-xin dịch vụ'),
('CTHD03', 'HD01', 'VX09', 1290000, 1, N'Vắc-xin dịch vụ (tiêm cùng lượt)'),
('CTHD04', 'HD02', 'VX05', 1045000, 1, N'Vắc-xin dịch vụ'),
('CTHD05', 'HD03', 'VX12',  445000, 1, N'Vắc-xin dịch vụ'),
('CTHD06', 'HD04', 'VX14',       0, 1, N'Miễn phí TCMR'),
('CTHD07', 'HD05', 'VX07',  825000, 1, N'Vắc-xin dịch vụ'),
('CTHD08', 'HD06', 'VX13', 1085000, 1, N'Vắc-xin dịch vụ'),
('CTHD09', 'HD07', 'VX11',       0, 1, N'Miễn phí TCMR'),
('CTHD10', 'HD08', 'VX15',  356000, 1, N'Vắc-xin dịch vụ'),
('CTHD11', 'HD09', 'VX12',  445000, 1, N'Vắc-xin dịch vụ'),
('CTHD12', 'HD10', 'VX03',       0, 1, N'Miễn phí TCMR'),
('CTHD13', 'HD11', 'VX04',  795000, 1, N'Vắc-xin dịch vụ'),
('CTHD14', 'HD12', 'VX05', 1045000, 1, N'Vắc-xin dịch vụ'),
('CTHD15', 'HD12', 'VX09', 1290000, 1, N'Vắc-xin dịch vụ (tiêm cùng lượt)'),
('CTHD16', 'HD13', 'VX09', 1290000, 1, N'Vắc-xin dịch vụ'),
('CTHD17', 'HD15', 'VX09', 1290000, 1, N'Chờ thanh toán Phế cầu 13'),
('CTHD18', 'HD16', 'VX03',       0, 1, N'Miễn phí TCMR'),
('CTHD19', 'HD17', 'VX09', 1290000, 1, N'Vắc-xin dịch vụ'),
('CTHD20', 'HD18', 'VX05', 1045000, 1, N'Vắc-xin dịch vụ (mũi 1)'),
('CTHD21', 'HD18', 'VX07',  825000, 1, N'Vắc-xin dịch vụ uống cùng lượt'),
('CTHD22', 'HD19', 'VX14',       0, 1, N'Miễn phí TCMR');
GO

-- ============================================================================
-- 16. tbPhieuSangLoc (20 phiếu: Đã tiêm, Chờ tiêm, Chờ thanh toán, Đã xác nhận)
-- ============================================================================
INSERT INTO tbPhieuSangLoc (MaPhieuSangLoc, MaHoSoTiemChung, MaBacSi, MaPhongTiemTiepNhan, MaCoSoChuyenTuyen, ThoiGianKham, NhietDo, Mach, HuyetAp, NhipTho, CanNang, TinhTrangHienTai, KetLuan, NgayHenTiemLai, LyDoKetLuan, TrangThai) VALUES
('PSL01', 'HSTC01', 'NS05', 'PT_HC01', NULL,   '2026-10-25 08:08:00', 36.6, 110, NULL, 28, 13.20, N'Tỉnh táo, tim phổi bình thường',      N'Đủ điều kiện tiêm', NULL,         NULL,                                            N'Đã tiêm'),
('PSL02', 'HSTC02', 'NS05', 'PT_HC01', NULL,   '2026-10-25 08:12:00', 36.7, 112, NULL, 30, 11.50, N'Tỉnh táo, không sốt, họng sạch',      N'Đủ điều kiện tiêm', NULL,         NULL,                                            N'Đã tiêm'),
('PSL03', 'HSTC03', 'NS05', 'PT_HC01', NULL,   '2026-10-25 08:36:00', 36.8, 114, NULL, 29, 10.80, N'Tỉnh táo, sinh hiệu ổn định',         N'Đủ điều kiện tiêm', NULL,         NULL,                                            N'Đã tiêm'),
('PSL04', 'HSTC04', 'NS05', 'PT_HC01', NULL,   '2026-10-25 08:42:00', 36.5, 108, NULL, 27, 12.00, N'Tỉnh táo, tim phổi trong',            N'Đủ điều kiện tiêm', NULL,         NULL,                                            N'Đã tiêm'),
('PSL05', 'HSTC05', 'NS05', 'PT_HC01', NULL,   '2026-10-25 09:06:00', 36.7, 118, NULL, 32,  9.50, N'Tỉnh táo, bú tốt',                    N'Đủ điều kiện tiêm', NULL,         NULL,                                            N'Đã tiêm'),
('PSL06', 'HSTC06', 'NS06', 'PT_HC02', NULL,   '2026-10-25 09:12:00', 36.6, 112, NULL, 28, 10.20, N'Tỉnh táo, không bệnh cấp tính',       N'Đủ điều kiện tiêm', NULL,         NULL,                                            N'Đã tiêm'),
('PSL07', 'HSTC07', 'NS06', 'PT_HC02', NULL,   '2026-10-25 09:36:00', 36.8, 120, NULL, 34,  8.40, N'Tỉnh táo, da niêm hồng hào',          N'Đủ điều kiện tiêm', NULL,         NULL,                                            N'Đã tiêm'),
('PSL08', 'HSTC08', 'NS06', 'PT_HC02', NULL,   '2026-10-25 09:42:00', 36.7, 106, NULL, 26, 13.50, N'Tỉnh táo, lưu ý theo dõi dị ứng',     N'Đủ điều kiện tiêm', NULL,         NULL,                                            N'Đã tiêm'),
('PSL09', 'HSTC09', 'NS06', 'PT_HC02', NULL,   '2026-10-25 13:36:00', 36.5, 110, NULL, 28, 11.00, N'Tỉnh táo, sinh hiệu bình thường',     N'Đủ điều kiện tiêm', NULL,         NULL,                                            N'Đã tiêm'),
('PSL10', 'HSTC10', 'NS06', 'PT_HC02', NULL,   '2026-10-25 13:42:00', 36.6, 116, NULL, 30,  9.80, N'Tỉnh táo, không sốt',                 N'Đủ điều kiện tiêm', NULL,         NULL,                                            N'Đã tiêm'),
('PSL11', 'HSTC11', 'NS07', 'PT_TK01', NULL,   '2026-10-25 08:16:00', 36.7, 110, NULL, 28, 12.10, N'Tỉnh táo, tim phổi bình thường',      N'Đủ điều kiện tiêm', NULL,         NULL,                                            N'Đã tiêm'),
('PSL12', 'HSTC12', 'NS07', 'PT_TK01', NULL,   '2026-10-25 08:42:00', 36.6, 115, NULL, 30, 10.40, N'Tỉnh táo, đủ điều kiện tiêm 2 mũi',   N'Đủ điều kiện tiêm', NULL,         NULL,                                            N'Đã tiêm'),
('PSL13', 'HSTC13', 'NS07', 'PT_TK01', NULL,   '2026-10-25 09:12:00', 36.8, 122, NULL, 35,  6.80, N'Tỉnh táo, bú tốt',                    N'Đủ điều kiện tiêm', NULL,         NULL,                                            N'Đã tiêm'),
('PSL14', 'HSTC14', 'NS05', NULL,      NULL,   '2026-10-25 14:05:00', 38.2, 128, NULL, 34, 10.50, N'Sốt nhẹ 38.2 độ C, ho có đờm',        N'Hoãn tiêm',         '2026-12-05', N'Trẻ đang viêm đường hô hấp cấp, hẹn tiêm lại', N'Đã xác nhận'),
('PSL15', 'HSTC15', 'NS05', NULL,      'BV01', '2026-10-25 14:15:00', 36.7, 112, NULL, 28, 12.30, N'Tiền sử sốc phản vệ độ III mũi trước',N'Chống chỉ định',    NULL,         N'Chống chỉ định tại trạm, chuyển BV tuyến trên',N'Đã xác nhận'),
('PSL16', 'HSTC19', 'NS05', 'PT_HC01', NULL,   '2026-12-02 08:42:00', 36.6, 110, NULL, 28, 12.40, N'Tỉnh táo, tim phổi bình thường',      N'Đủ điều kiện tiêm', NULL,         NULL,                                            N'Chờ thanh toán'),
('PSL17', 'HSTC20', 'NS05', 'PT_HC01', NULL,   '2026-12-02 09:06:00', 36.7, 116, NULL, 30,  9.90, N'Tỉnh táo, bú tốt, không sốt',         N'Đủ điều kiện tiêm', NULL,         NULL,                                            N'Chờ tiêm'),
('PSL18', 'HSTC21', 'NS05', 'PT_HC01', NULL,   '2026-12-02 09:10:00', 36.6, 112, NULL, 29, 10.60, N'Tỉnh táo, sinh hiệu ổn định',         N'Đủ điều kiện tiêm', NULL,         NULL,                                            N'Chờ tiêm'),
('PSL19', 'HSTC22', 'NS06', 'PT_HC02', NULL,   '2026-12-02 09:36:00', 36.5, 114, NULL, 30, 11.20, N'Tỉnh táo, đủ điều kiện tiêm + uống',  N'Đủ điều kiện tiêm', NULL,         NULL,                                            N'Chờ tiêm'),
('PSL20', 'HSTC23', 'NS06', 'PT_HC02', NULL,   '2026-12-02 09:42:00', 36.6, 115, NULL, 29, 10.10, N'Tỉnh táo, tim phổi trong',            N'Đủ điều kiện tiêm', NULL,         NULL,                                            N'Đã tiêm');
GO

-- ============================================================================
-- 17. tbChiTietChiDinh (21 dòng chỉ định: gồm Đã tiêm và Chờ tiêm)
-- ============================================================================
INSERT INTO tbChiTietChiDinh (MaChiDinh, MaPhieuSangLoc, MaVacXin, ThuTuMuiTiem, LieuLuongChiDinh, DonViChiDinh, DuongTiemChiDinh, GhiChu, TrangThai) VALUES
('CD01', 'PSL01', 'VX04', 2, 0.50, 'ml',   N'Tiêm bắp',     N'Tiêm mũi 2 Pentaxim',                N'Đã tiêm'),
('CD02', 'PSL01', 'VX09', 1, 0.50, 'ml',   N'Tiêm bắp',     N'Tiêm cùng lượt ở đùi đối diện',      N'Đã tiêm'),
('CD03', 'PSL02', 'VX05', 3, 0.50, 'ml',   N'Tiêm bắp',     N'Tiêm mũi 3 Hexaxim',                 N'Đã tiêm'),
('CD04', 'PSL03', 'VX12', 1, 0.50, 'ml',   N'Tiêm dưới da', N'Tiêm mũi 1 MMR II',                  N'Đã tiêm'),
('CD05', 'PSL04', 'VX14', 1, 0.50, 'ml',   N'Tiêm dưới da', N'Tiêm mũi 1 Viêm não Nhật Bản',       N'Đã tiêm'),
('CD06', 'PSL05', 'VX07', 2, 1.50, 'ml',   N'Uống',         N'Uống liều 2 Rotarix',                N'Đã tiêm'),
('CD07', 'PSL06', 'VX13', 1, 0.50, 'ml',   N'Tiêm dưới da', N'Tiêm mũi 1 Thủy đậu',                N'Đã tiêm'),
('CD08', 'PSL07', 'VX11', 1, 0.50, 'ml',   N'Tiêm dưới da', N'Tiêm mũi 1 Sởi đơn',                 N'Đã tiêm'),
('CD09', 'PSL08', 'VX15', 1, 0.50, 'ml',   N'Tiêm bắp',     N'Theo dõi kỹ sau tiêm 30 phút',       N'Đã tiêm'),
('CD10', 'PSL09', 'VX12', 1, 0.50, 'ml',   N'Tiêm dưới da', N'Tiêm mũi 1 MMR II',                  N'Đã tiêm'),
('CD11', 'PSL10', 'VX03', 3, 0.50, 'ml',   N'Tiêm bắp',     N'Tiêm mũi 3 ComBE Five',              N'Đã tiêm'),
('CD12', 'PSL11', 'VX04', 2, 0.50, 'ml',   N'Tiêm bắp',     N'Tiêm mũi 2 Pentaxim tại CS02',       N'Đã tiêm'),
('CD13', 'PSL12', 'VX05', 2, 0.50, 'ml',   N'Tiêm bắp',     N'Tiêm mũi 2 Hexaxim tại CS02',        N'Đã tiêm'),
('CD14', 'PSL12', 'VX09', 2, 0.50, 'ml',   N'Tiêm bắp',     N'Tiêm cùng lượt Phế cầu 13',          N'Đã tiêm'),
('CD15', 'PSL13', 'VX09', 1, 0.50, 'ml',   N'Tiêm bắp',     N'Tiêm mũi 1 Phế cầu 13',              N'Đã tiêm'),
('CD16', 'PSL16', 'VX09', 2, 0.50, 'ml',   N'Tiêm bắp',     N'Chờ thanh toán trước khi tiêm',      N'Chờ tiêm'),
('CD17', 'PSL17', 'VX03', 2, 0.50, 'ml',   N'Tiêm bắp',     N'Chờ tiêm mũi 2 ComBE Five',          N'Chờ tiêm'),
('CD18', 'PSL18', 'VX09', 1, 0.50, 'ml',   N'Tiêm bắp',     N'Chờ tiêm mũi 1 Phế cầu 13',          N'Chờ tiêm'),
('CD19', 'PSL19', 'VX05', 1, 0.50, 'ml',   N'Tiêm bắp',     N'Đã tiêm xong mũi 1 Hexaxim',         N'Đã tiêm'),
('CD20', 'PSL19', 'VX07', 1, 1.50, 'ml',   N'Uống',         N'Còn chờ cho trẻ uống Rotarix',       N'Chờ tiêm'),
('CD21', 'PSL20', 'VX14', 2, 0.50, 'ml',   N'Tiêm dưới da', N'Tiêm mũi 2 Viêm não Nhật Bản',       N'Đã tiêm');
GO

-- ============================================================================
-- 18. tbThucHienTiem (17 mũi tiêm thực tế)
-- ============================================================================
INSERT INTO tbThucHienTiem (MaThucHienTiem, MaChiDinh, MaLoCoSo, MaBacSiTiem, ThoiDiemTiem, ViTriTiem, PhienBan, TrangThai) VALUES
('THT01', 'CD01', 'LCS01', 'NS09', '2026-10-25 08:15:00', N'Mặt ngoài giữa đùi trái', 2, N'Đã điều chỉnh'), -- Điều chỉnh vị trí tiêm -> cấp lại GCN v2
('THT02', 'CD02', 'LCS04', 'NS09', '2026-10-25 08:16:00', N'Mặt ngoài giữa đùi phải', 1, N'Đã hoàn tất'),
('THT03', 'CD03', 'LCS02', 'NS09', '2026-10-25 08:25:00', N'Mặt ngoài giữa đùi phải', 1, N'Đã hoàn tất'),
('THT04', 'CD04', 'LCS05', 'NS09', '2026-10-25 08:48:00', N'Mặt ngoài cánh tay trái', 1, N'Đã hoàn tất'),
('THT05', 'CD05', 'LCS07', 'NS09', '2026-10-25 08:55:00', N'Mặt ngoài cánh tay trái', 1, N'Đã hoàn tất'),
('THT06', 'CD06', 'LCS03', 'NS09', '2026-10-25 09:18:00', N'Đường uống',              1, N'Đã hoàn tất'),
('THT07', 'CD07', 'LCS06', 'NS10', '2026-10-25 09:24:00', N'Mặt ngoài cánh tay trái', 1, N'Đã hoàn tất'),
('THT08', 'CD08', 'LCS10', 'NS10', '2026-10-25 09:48:00', N'Mặt ngoài cánh tay trái', 1, N'Đã hoàn tất'),
('THT09', 'CD09', 'LCS08', 'NS10', '2026-10-25 09:54:00', N'Cơ delta cánh tay trái',  1, N'Đã hoàn tất'),
('THT10', 'CD10', 'LCS05', 'NS10', '2026-10-25 13:48:00', N'Mặt ngoài cánh tay phải', 1, N'Đã hoàn tất'),
('THT11', 'CD11', 'LCS09', 'NS10', '2026-10-25 13:54:00', N'Mặt ngoài giữa đùi trái', 1, N'Đã hoàn tất'),
('THT12', 'CD12', 'LCS11', 'NS11', '2026-10-25 08:28:00', N'Mặt ngoài giữa đùi trái', 1, N'Đã hoàn tất'),
('THT13', 'CD13', 'LCS12', 'NS11', '2026-10-25 08:54:00', N'Mặt ngoài giữa đùi trái', 1, N'Đã hoàn tất'),
('THT14', 'CD14', 'LCS13', 'NS11', '2026-10-25 08:55:00', N'Mặt ngoài giữa đùi phải', 1, N'Đã hoàn tất'),
('THT15', 'CD15', 'LCS13', 'NS11', '2026-10-25 09:24:00', N'Mặt ngoài giữa đùi trái', 1, N'Đã hoàn tất'),
('THT16', 'CD19', 'LCS02', 'NS10', '2026-12-02 09:46:00', N'Mặt ngoài giữa đùi trái', 1, N'Đã hoàn tất'), -- Mũi 1 của PSL19 đã tiêm, còn CD20 chờ uống
('THT17', 'CD21', 'LCS07', 'NS10', '2026-12-02 09:50:00', N'Mặt ngoài cánh tay trái', 1, N'Đã hoàn tất'); -- Vừa tiêm xong, chuyển sang TD14
GO

-- ============================================================================
-- 19. tbHoSoTheoDoiSauTiem (14 phiên: Đang theo dõi sau tiêm, Cần xử trí, Hoàn tất, Chuyển viện)
-- ============================================================================
INSERT INTO tbHoSoTheoDoiSauTiem (MaHoSoTheoDoi, MaHoSoTiemChung, MaPhongTheoDoi, ThoiDiemBatDau, ThoiDiemKetThuc, TrangThai) VALUES
('TD01', 'HSTC01', 'TD_HC01', '2026-10-25 08:16:00', '2026-10-25 08:46:00', N'Hoàn tất theo dõi'),
('TD02', 'HSTC02', 'TD_HC01', '2026-10-25 08:25:00', '2026-10-25 08:47:00', N'Chuyển viện'),
('TD03', 'HSTC03', 'TD_HC01', '2026-10-25 08:48:00', '2026-10-25 09:18:00', N'Hoàn tất theo dõi'),
('TD04', 'HSTC04', 'TD_HC01', '2026-10-25 08:55:00', '2026-10-25 09:25:00', N'Hoàn tất theo dõi'),
('TD05', 'HSTC05', 'TD_HC01', '2026-10-25 09:18:00', '2026-10-25 09:48:00', N'Hoàn tất theo dõi'),
('TD06', 'HSTC06', 'TD_HC01', '2026-10-25 09:24:00', '2026-10-25 09:54:00', N'Hoàn tất theo dõi'),
('TD07', 'HSTC07', 'TD_HC01', '2026-10-25 09:48:00', '2026-10-25 10:18:00', N'Hoàn tất theo dõi'),
('TD08', 'HSTC08', 'TD_HC01', '2026-10-25 09:54:00', NULL,                  N'Cần xử trí'),
('TD09', 'HSTC09', 'TD_HC01', '2026-10-25 13:48:00', '2026-10-25 14:18:00', N'Hoàn tất theo dõi'),
('TD10', 'HSTC10', 'TD_HC01', '2026-10-25 13:54:00', '2026-10-25 14:24:00', N'Hoàn tất theo dõi'),
('TD11', 'HSTC11', 'TD_TK01', '2026-10-25 08:28:00', '2026-10-25 08:58:00', N'Hoàn tất theo dõi'),
('TD12', 'HSTC12', 'TD_TK01', '2026-10-25 08:55:00', '2026-10-25 09:25:00', N'Hoàn tất theo dõi'),
('TD13', 'HSTC13', 'TD_TK01', '2026-10-25 09:24:00', '2026-10-25 09:54:00', N'Hoàn tất theo dõi'),
('TD14', 'HSTC23', 'TD_HC01', '2026-12-02 09:51:00', NULL,                  N'Đang theo dõi sau tiêm'); -- Đang ngồi chờ đủ 30p để Điều dưỡng đánh giá & cấp GCN
GO

-- ============================================================================
-- 20. tbChiTietTheoDoiSauTiem (15 lần đánh giá: TD02 và TD08 có 2 lần đánh giá)
-- ============================================================================
INSERT INTO tbChiTietTheoDoiSauTiem (MaDanhGia, MaHoSoTheoDoi, MaDieuDuong, MaCoSoChuyenVien, ThoiDiemDanhGia, NhietDoSauTiem, TinhTrang, DauHieuViTriTiem, DauHieuToanThan, MucDoPhanUng, BienPhapXuTri, ThoiDiemChuyenVien, GhiChu) VALUES
('DG01', 'TD01', 'NS12', NULL,   '2026-10-25 08:46:00', 36.7, N'Bình thường', N'Khô ráo, không sưng đỏ', N'Tỉnh táo, hồng hào',            NULL,      NULL,                                            NULL,                  N'Đủ 30 phút an toàn'),
('DG02', 'TD02', 'NS12', NULL,   '2026-10-25 08:40:00', 38.8, N'Bất thường',  N'Sưng đỏ lan rộng',       N'Nổi mề đay, khó thở nhanh',     N'Phản vệ',N'Tiêm bắp Adrenaline 1mg/ml (0.12ml), thở Oxy', NULL,                  N'Báo động đỏ tại trạm'),
('DG03', 'TD02', 'NS12', 'BV01', '2026-10-25 08:47:00', 38.5, N'Bất thường',  N'Sưng đỏ',                N'SpO2 97%, mạch 126 l/p',        N'Nặng',   N'Duy trì Oxy 2l/p, bàn giao xe cấp cứu 115',    '2026-10-25 08:47:00', N'Chuyển BV Phụ sản - Nhi Đà Nẵng'),
('DG04', 'TD03', 'NS12', NULL,   '2026-10-25 09:18:00', 36.6, N'Bình thường', N'Khô ráo',                N'Tỉnh táo, chơi ngoan',          NULL,      NULL,                                            NULL,                  N'Đủ 30 phút an toàn'),
('DG05', 'TD04', 'NS12', NULL,   '2026-10-25 09:25:00', 36.7, N'Bình thường', N'Khô ráo',                N'Tỉnh táo, bình thường',         NULL,      NULL,                                            NULL,                  N'Đủ 30 phút an toàn'),
('DG06', 'TD05', 'NS13', NULL,   '2026-10-25 09:48:00', 36.5, N'Bình thường', N'Đường uống',             N'Tỉnh táo, không nôn trớ',       NULL,      NULL,                                            NULL,                  N'Đủ 30 phút an toàn'),
('DG07', 'TD06', 'NS13', NULL,   '2026-10-25 09:54:00', 36.6, N'Bình thường', N'Khô ráo',                N'Tỉnh táo, bình thường',         NULL,      NULL,                                            NULL,                  N'Đủ 30 phút an toàn'),
('DG08', 'TD07', 'NS13', NULL,   '2026-10-25 10:18:00', 36.8, N'Bình thường', N'Khô ráo',                N'Tỉnh táo, bú tốt',              NULL,      NULL,                                            NULL,                  N'Đủ 30 phút an toàn'),
('DG09', 'TD08', 'NS13', NULL,   '2026-10-25 10:10:00', 37.9, N'Bất thường',  N'Sưng đỏ nhẹ tại vết tiêm',N'Quấy khóc, sốt nhẹ',           N'Nhẹ',    N'Chườm ấm, lau mát, tiếp tục theo dõi thêm 30p',NULL,                  N'Chưa kết thúc theo dõi'),
('DG10', 'TD08', 'NS13', NULL,   '2026-10-25 10:25:00', 37.6, N'Bất thường',  N'Giảm sưng đỏ',           N'Đỡ quấy khóc, nhiệt độ đang hạ',N'Nhẹ',    N'Tiếp tục theo dõi đến khi nhiệt độ < 37.5°C',  NULL,                  N'Đang đáp ứng tốt'),
('DG11', 'TD09', 'NS12', NULL,   '2026-10-25 14:18:00', 36.6, N'Bình thường', N'Khô ráo',                N'Tỉnh táo, bình thường',         NULL,      NULL,                                            NULL,                  N'Đủ 30 phút an toàn'),
('DG12', 'TD10', 'NS12', NULL,   '2026-10-25 14:24:00', 36.7, N'Bình thường', N'Khô ráo',                N'Tỉnh táo, bình thường',         NULL,      NULL,                                            NULL,                  N'Đủ 30 phút an toàn'),
('DG13', 'TD11', 'NS14', NULL,   '2026-10-25 08:58:00', 36.6, N'Bình thường', N'Khô ráo',                N'Tỉnh táo, bình thường',         NULL,      NULL,                                            NULL,                  N'Đủ 30 phút an toàn'),
('DG14', 'TD12', 'NS14', NULL,   '2026-10-25 09:25:00', 36.7, N'Bình thường', N'Khô ráo',                N'Tỉnh táo, chơi ngoan',          NULL,      NULL,                                            NULL,                  N'Đủ 30 phút an toàn'),
('DG15', 'TD13', 'NS14', NULL,   '2026-10-25 09:54:00', 36.6, N'Bình thường', N'Khô ráo',                N'Tỉnh táo, bú tốt',              NULL,      NULL,                                            NULL,                  N'Đủ 30 phút an toàn');
GO

-- ============================================================================
-- 21. tbGiayChungNhanTiemChung (15 giấy: Đang hiệu lực, Đã bị thay thế, Đã thu hồi)
-- ============================================================================
INSERT INTO tbGiayChungNhanTiemChung (SoGCN, MaThucHienTiem, MaDieuDuongIn, MaBacSiKySo, SoGCNThayThe, PhienBan, QRDinhDanh, NgayCap, VacXinHenTiem, NgayHenTiep, SoLanIn, TrangThai) VALUES
('GCN-261025-001', 'THT01', 'NS12', 'NS05', NULL,             1, 'QR-GCN-261025-001', '2026-10-25 08:47:00', N'Pentaxim (Mũi 3)',        '2026-11-25', 1, N'Đã bị thay thế'),
('GCN-261025-002', 'THT01', 'NS12', 'NS05', 'GCN-261025-001', 2, 'QR-GCN-261025-002', '2026-10-25 08:52:00', N'Pentaxim (Mũi 3)',        '2026-11-25', 1, N'Đang hiệu lực'),
('GCN-261025-003', 'THT02', 'NS12', 'NS05', NULL,             1, 'QR-GCN-261025-003', '2026-10-25 08:48:00', N'Prevenar 13 (Mũi 2)',     '2026-11-25', 1, N'Đang hiệu lực'),
('GCN-261025-004', 'THT04', 'NS12', 'NS05', NULL,             1, 'QR-GCN-261025-004', '2026-10-25 09:20:00', N'MMR II (Mũi 2)',          '2027-01-25', 1, N'Đang hiệu lực'),
('GCN-261025-005', 'THT05', 'NS12', 'NS05', NULL,             1, 'QR-GCN-261025-005', '2026-10-25 09:26:00', N'Jevax (Mũi 2)',           '2026-11-02', 1, N'Đang hiệu lực'),
('GCN-261025-006', 'THT06', 'NS13', 'NS05', NULL,             1, 'QR-GCN-261025-006', '2026-10-25 09:50:00', NULL,                       NULL,         0, N'Đang hiệu lực'), -- Chỉ cấp bản điện tử QR chưa in giấy
('GCN-261025-007', 'THT07', 'NS13', 'NS06', NULL,             1, 'QR-GCN-261025-007', '2026-10-25 09:56:00', N'Varivax (Mũi 2)',         '2027-01-25', 1, N'Đang hiệu lực'),
('GCN-261025-008', 'THT08', 'NS13', 'NS06', NULL,             1, 'QR-GCN-261025-008', '2026-10-25 10:20:00', N'MMR II (Mũi 1)',          '2027-01-25', 1, N'Đang hiệu lực'),
('GCN-261025-009', 'THT10', 'NS12', 'NS06', NULL,             1, 'QR-GCN-261025-009', '2026-10-25 14:20:00', N'MMR II (Mũi 2)',          '2027-01-25', 2, N'Đang hiệu lực'), -- Đã in lại lần 2
('GCN-261025-010', 'THT11', 'NS12', 'NS06', NULL,             1, 'QR-GCN-261025-010', '2026-10-25 14:26:00', NULL,                       NULL,         1, N'Đang hiệu lực'),
('GCN-261025-011', 'THT12', 'NS14', 'NS07', NULL,             1, 'QR-GCN-261025-011', '2026-10-25 09:00:00', N'Pentaxim (Mũi 3)',        '2026-11-25', 1, N'Đang hiệu lực'),
('GCN-261025-012', 'THT13', 'NS14', 'NS07', NULL,             1, 'QR-GCN-261025-012', '2026-10-25 09:27:00', N'Hexaxim (Mũi 3)',         '2026-11-25', 1, N'Đang hiệu lực'),
('GCN-261025-013', 'THT14', 'NS14', 'NS07', NULL,             1, 'QR-GCN-261025-013', '2026-10-25 09:28:00', N'Prevenar 13 (Mũi 3)',     '2026-11-25', 1, N'Đang hiệu lực'),
('GCN-261025-014', 'THT15', 'NS14', 'NS07', NULL,             1, 'QR-GCN-261025-014', '2026-10-25 09:56:00', N'Prevenar 13 (Mũi 2)',     '2026-11-25', 1, N'Đang hiệu lực'),
('GCN-261025-015', 'THT03', 'NS12', 'NS05', NULL,             1, 'QR-GCN-261025-015', '2026-10-25 08:38:00', N'Hexaxim (Mũi 4)',         '2027-04-25', 0, N'Đã thu hồi'); -- Thu hồi do trẻ phản vệ nặng chuyển viện ở TD02
GO

-- ============================================================================
-- BỔ SUNG: LỊCH SỬ NHẬP / XUẤT KHO VẮC-XIN (phục vụ kiểm kê và truy vết)
-- Có thể chạy lại script mà không tạo trùng bảng.
-- ============================================================================
IF OBJECT_ID(N'dbo.tbLichSuKhoVacXin', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbLichSuKhoVacXin
    (
        Id BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tbLichSuKhoVacXin PRIMARY KEY,
        MaLoCoSo VARCHAR(30) NOT NULL,
        LoaiGiaoDich NVARCHAR(20) NOT NULL,
        SoLuong INT NOT NULL,
        SoLuongTruoc INT NOT NULL,
        SoLuongSau INT NOT NULL,
        LyDo NVARCHAR(500) NULL,
        NguoiThucHien NVARCHAR(150) NULL,
        ThoiGian DATETIME2 NOT NULL CONSTRAINT DF_tbLichSuKhoVacXin_ThoiGian DEFAULT SYSDATETIME(),
        CONSTRAINT FK_tbLichSuKho_tbCoSoLoVacXin FOREIGN KEY (MaLoCoSo) REFERENCES dbo.tbCoSoLoVacXin(MaLoCoSo),
        CONSTRAINT CK_tbLichSuKho_SoLuong CHECK (SoLuong > 0),
        CONSTRAINT CK_tbLichSuKho_Loai CHECK (LoaiGiaoDich IN (N'Nhập kho', N'Xuất kho'))
    );
END;
GO
