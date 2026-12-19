/* Chạy trên đúng database QL_TiemChungTreEm_DaNang.
   Script an toàn khi chạy lại: chỉ tạo bảng nếu chưa tồn tại. */
IF DB_NAME() <> N'QL_TiemChungTreEm_DaNang'
    THROW 50000, N'Sai database. Hãy chọn QL_TiemChungTreEm_DaNang trước khi chạy script.', 1;
GO
IF OBJECT_ID(N'dbo.tbCoSoLoVacXin', N'U') IS NULL
    THROW 50001, N'Chưa có bảng dbo.tbCoSoLoVacXin. Hãy kiểm tra/chạy script CSDL chính trước.', 1;
GO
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
        CONSTRAINT FK_tbLichSuKho_tbCoSoLoVacXin FOREIGN KEY (MaLoCoSo)
            REFERENCES dbo.tbCoSoLoVacXin(MaLoCoSo),
        CONSTRAINT CK_tbLichSuKho_SoLuong CHECK (SoLuong > 0),
        CONSTRAINT CK_tbLichSuKho_Loai CHECK (LoaiGiaoDich IN (N'Nhập kho', N'Xuất kho'))
    );
    CREATE INDEX IX_tbLichSuKhoVacXin_ThoiGian ON dbo.tbLichSuKhoVacXin(ThoiGian DESC);
    PRINT N'Đã tạo bảng tbLichSuKhoVacXin.';
END
ELSE
    PRINT N'Bảng tbLichSuKhoVacXin đã tồn tại, không cần tạo lại.';
GO
SELECT DB_NAME() AS DatabaseHienTai, OBJECT_ID(N'dbo.tbLichSuKhoVacXin', N'U') AS ObjectIdLichSuKho;
GO
