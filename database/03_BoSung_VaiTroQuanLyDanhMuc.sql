/* Chạy trên database QL_TiemChungTreEm_DaNang đã được khởi tạo. */
IF DB_NAME() <> N'QL_TiemChungTreEm_DaNang'
    THROW 50010, N'Sai database. Hãy chọn QL_TiemChungTreEm_DaNang trước khi chạy script.', 1;
GO

IF OBJECT_ID(N'dbo.tbVaiTro', N'U') IS NULL
    THROW 50011, N'Chưa có bảng dbo.tbVaiTro. Hãy chạy SQLDatabase.sql trước.', 1;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.tbVaiTro WHERE MaVaiTro = 'VT_QUANLYDM')
BEGIN
    INSERT INTO dbo.tbVaiTro (MaVaiTro, TenVaiTro, MoTa, TrangThai)
    VALUES ('VT_QUANLYDM', N'Quản lý danh mục',
            N'Quản trị cơ sở, phòng khám, khung giờ, danh mục vắc-xin và tồn kho', N'Hoạt động');
END;
GO
