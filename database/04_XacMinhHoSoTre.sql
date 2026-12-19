/*
    Thêm thông tin kiểm toán cho việc Lễ tân xác minh hồ sơ trẻ.
    Chạy một lần trên database đã được tạo từ SQLDatabase.sql.
*/
IF COL_LENGTH('dbo.tbHoSoTre', 'MaNhanSuXacMinh') IS NULL
    ALTER TABLE dbo.tbHoSoTre ADD MaNhanSuXacMinh VARCHAR(30) NULL;
GO

IF COL_LENGTH('dbo.tbHoSoTre', 'ThoiDiemXacMinh') IS NULL
    ALTER TABLE dbo.tbHoSoTre ADD ThoiDiemXacMinh DATETIME2 NULL;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = 'FK_tbHoSoTre_tbNhanSuYTe_XacMinh'
      AND parent_object_id = OBJECT_ID('dbo.tbHoSoTre'))
BEGIN
    ALTER TABLE dbo.tbHoSoTre
        ADD CONSTRAINT FK_tbHoSoTre_tbNhanSuYTe_XacMinh
        FOREIGN KEY (MaNhanSuXacMinh) REFERENCES dbo.tbNhanSuYTe(MaNhanSu);
END;
GO

DECLARE @TrangThaiDefault sysname;
SELECT @TrangThaiDefault = dc.name
FROM sys.default_constraints dc
JOIN sys.columns c
  ON c.object_id = dc.parent_object_id
 AND c.column_id = dc.parent_column_id
WHERE dc.parent_object_id = OBJECT_ID('dbo.tbHoSoTre')
  AND c.name = 'TrangThai';

IF @TrangThaiDefault IS NOT NULL
BEGIN
    DECLARE @DropDefaultSql NVARCHAR(MAX) =
        N'ALTER TABLE dbo.tbHoSoTre DROP CONSTRAINT ' + QUOTENAME(@TrangThaiDefault);
    EXEC sys.sp_executesql @DropDefaultSql;
END;

IF NOT EXISTS (
    SELECT 1
    FROM sys.default_constraints dc
    JOIN sys.columns c
      ON c.object_id = dc.parent_object_id
     AND c.column_id = dc.parent_column_id
    WHERE dc.parent_object_id = OBJECT_ID('dbo.tbHoSoTre')
      AND c.name = 'TrangThai')
BEGIN
    ALTER TABLE dbo.tbHoSoTre
        ADD CONSTRAINT DF_tbHoSoTre_TrangThai
        DEFAULT N'Chưa xác minh' FOR TrangThai;
END;
GO
