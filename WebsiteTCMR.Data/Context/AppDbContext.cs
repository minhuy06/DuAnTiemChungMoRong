using System;
using System.Collections.Generic;
using WebsiteTCMR.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace WebsiteTCMR.Data.Context;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TbChiTietChiDinh> TbChiTietChiDinh { get; set; }

    public virtual DbSet<TbChiTietHoaDon> TbChiTietHoaDon { get; set; }

    public virtual DbSet<TbChiTietTheoDoiSauTiem> TbChiTietTheoDoiSauTiem { get; set; }

    public virtual DbSet<TbCoSoLoVacXin> TbCoSoLoVacXin { get; set; }

    public virtual DbSet<TbCoSoYte> TbCoSoYte { get; set; }

    public virtual DbSet<TbDanhMucKhungGio> TbDanhMucKhungGio { get; set; }

    public virtual DbSet<TbDanhMucPhongKham> TbDanhMucPhongKham { get; set; }

    public virtual DbSet<TbDanhMucVacXin> TbDanhMucVacXin { get; set; }

    public virtual DbSet<TbGiayChungNhanTiemChung> TbGiayChungNhanTiemChung { get; set; }

    public virtual DbSet<TbHoSoTheoDoiSauTiem> TbHoSoTheoDoiSauTiem { get; set; }

    public virtual DbSet<TbHoSoTiemChung> TbHoSoTiemChung { get; set; }

    public virtual DbSet<TbHoSoTre> TbHoSoTre { get; set; }

    public virtual DbSet<TbHoaDonThanhToan> TbHoaDonThanhToan { get; set; }

    public virtual DbSet<TbKhachHangPhuHuynh> TbKhachHangPhuHuynh { get; set; }

    public virtual DbSet<TbLichHen> TbLichHen { get; set; }

    public virtual DbSet<TbLoVacXin> TbLoVacXin { get; set; }

    public virtual DbSet<TbLichSuKhoVacXin> TbLichSuKhoVacXin { get; set; }

    public virtual DbSet<TbNhanSuYte> TbNhanSuYte { get; set; }

    public virtual DbSet<TbPhieuSangLoc> TbPhieuSangLoc { get; set; }

    public virtual DbSet<TbTaiKhoan> TbTaiKhoan { get; set; }

    public virtual DbSet<TbThucHienTiem> TbThucHienTiem { get; set; }

    public virtual DbSet<TbVaiTro> TbVaiTro { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TbChiTietChiDinh>(entity =>
        {
            entity.HasKey(e => e.MaChiDinh);

            entity.ToTable("tbChiTietChiDinh");

            entity.Property(e => e.MaChiDinh)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.DonViChiDinh)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.DuongTiemChiDinh).HasMaxLength(50);
            entity.Property(e => e.GhiChu).HasMaxLength(300);
            entity.Property(e => e.LieuLuongChiDinh).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.MaPhieuSangLoc)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MaVacXin)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TrangThai)
                .HasMaxLength(30)
                .HasDefaultValue("Chờ tiêm", "DF_tbChiTietChiDinh_TrangThai");

            entity.HasOne(d => d.MaPhieuSangLocNavigation).WithMany(p => p.TbChiTietChiDinh)
                .HasForeignKey(d => d.MaPhieuSangLoc)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbChiTietChiDinh_tbPhieuSangLoc");

            entity.HasOne(d => d.MaVacXinNavigation).WithMany(p => p.TbChiTietChiDinh)
                .HasForeignKey(d => d.MaVacXin)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbChiTietChiDinh_tbDanhMucVacXin");
        });

        modelBuilder.Entity<TbChiTietHoaDon>(entity =>
        {
            entity.HasKey(e => e.MaChiTietHd);

            entity.ToTable("tbChiTietHoaDon");

            entity.Property(e => e.MaChiTietHd)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("MaChiTietHD");
            entity.Property(e => e.DonGia).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.GhiChu).HasMaxLength(200);
            entity.Property(e => e.MaHoaDon)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MaVacXin)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.SoLuong).HasDefaultValue(1, "DF_tbChiTietHoaDon_SoLuong");

            entity.HasOne(d => d.MaHoaDonNavigation).WithMany(p => p.TbChiTietHoaDon)
                .HasForeignKey(d => d.MaHoaDon)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbChiTietHoaDon_tbHoaDonThanhToan");

            entity.HasOne(d => d.MaVacXinNavigation).WithMany(p => p.TbChiTietHoaDon)
                .HasForeignKey(d => d.MaVacXin)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbChiTietHoaDon_tbDanhMucVacXin");
        });

        modelBuilder.Entity<TbChiTietTheoDoiSauTiem>(entity =>
        {
            entity.HasKey(e => e.MaDanhGia);

            entity.ToTable("tbChiTietTheoDoiSauTiem");

            entity.Property(e => e.MaDanhGia)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.BienPhapXuTri).HasMaxLength(500);
            entity.Property(e => e.DauHieuToanThan).HasMaxLength(200);
            entity.Property(e => e.DauHieuViTriTiem).HasMaxLength(200);
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.MaCoSoChuyenVien)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MaDieuDuong)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MaHoSoTheoDoi)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MucDoPhanUng).HasMaxLength(50);
            entity.Property(e => e.NhietDoSauTiem).HasColumnType("decimal(4, 1)");
            entity.Property(e => e.ThoiDiemDanhGia).HasDefaultValueSql("(sysdatetime())", "DF_tbChiTietTheoDoi_ThoiDiem");
            entity.Property(e => e.TinhTrang).HasMaxLength(50);

            entity.HasOne(d => d.MaCoSoChuyenVienNavigation).WithMany(p => p.TbChiTietTheoDoiSauTiem)
                .HasForeignKey(d => d.MaCoSoChuyenVien)
                .HasConstraintName("FK_tbChiTietTheoDoi_tbCoSoYTe");

            entity.HasOne(d => d.MaDieuDuongNavigation).WithMany(p => p.TbChiTietTheoDoiSauTiem)
                .HasForeignKey(d => d.MaDieuDuong)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbChiTietTheoDoi_tbNhanSuYTe");

            entity.HasOne(d => d.MaHoSoTheoDoiNavigation).WithMany(p => p.TbChiTietTheoDoiSauTiem)
                .HasForeignKey(d => d.MaHoSoTheoDoi)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbChiTietTheoDoi_tbHoSoTheoDoi");
        });

        modelBuilder.Entity<TbCoSoLoVacXin>(entity =>
        {
            entity.HasKey(e => e.MaLoCoSo);

            entity.ToTable("tbCoSoLoVacXin");

            entity.HasIndex(e => new { e.MaCoSo, e.SoLoVacXin }, "UQ_tbCoSoLoVacXin_CoSo_Lo").IsUnique();

            entity.Property(e => e.MaLoCoSo)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.LyDoNiemPhong).HasMaxLength(500);
            entity.Property(e => e.MaCoSo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SoLoVacXin)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TrangThai)
                .HasMaxLength(30)
                .HasDefaultValue("Đang sử dụng", "DF_tbCoSoLoVacXin_TrangThai");

            entity.HasOne(d => d.MaCoSoNavigation).WithMany(p => p.TbCoSoLoVacXin)
                .HasForeignKey(d => d.MaCoSo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbCoSoLoVacXin_tbCoSoYTe");

            entity.HasOne(d => d.SoLoVacXinNavigation).WithMany(p => p.TbCoSoLoVacXin)
                .HasForeignKey(d => d.SoLoVacXin)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbCoSoLoVacXin_tbLoVacXin");
        });

        modelBuilder.Entity<TbCoSoYte>(entity =>
        {
            entity.HasKey(e => e.MaCoSo);

            entity.ToTable("tbCoSoYTe");

            entity.Property(e => e.MaCoSo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.DiaChi).HasMaxLength(300);
            entity.Property(e => e.GioLamViec).HasMaxLength(200);
            entity.Property(e => e.LoaiCoSo).HasMaxLength(100);
            entity.Property(e => e.Sdt)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("SDT");
            entity.Property(e => e.TenCoSo).HasMaxLength(200);
        });

        modelBuilder.Entity<TbDanhMucKhungGio>(entity =>
        {
            entity.HasKey(e => e.MaKhungGio);

            entity.ToTable("tbDanhMucKhungGio");

            entity.Property(e => e.MaKhungGio)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CaLam).HasMaxLength(30);
            entity.Property(e => e.KhoaDatLich).HasDefaultValue(2, "DF_tbDanhMucKhungGio_KhoaDatLich");
            entity.Property(e => e.NgayApDung).HasMaxLength(150);
            entity.Property(e => e.TrangThai)
                .HasMaxLength(30)
                .HasDefaultValue("Hoạt động", "DF_tbDanhMucKhungGio_TrangThai");
        });

        modelBuilder.Entity<TbDanhMucPhongKham>(entity =>
        {
            entity.HasKey(e => e.MaPhong);

            entity.ToTable("tbDanhMucPhongKham");

            entity.Property(e => e.MaPhong)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MaCoSo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.PhanLoaiPhong).HasMaxLength(50);
            entity.Property(e => e.TenPhong).HasMaxLength(150);
            entity.Property(e => e.TrangThai)
                .HasMaxLength(30)
                .HasDefaultValue("Hoạt động", "DF_tbDanhMucPhongKham_TrangThai");
            entity.Property(e => e.ViTriTang).HasMaxLength(100);

            entity.HasOne(d => d.MaCoSoNavigation).WithMany(p => p.TbDanhMucPhongKham)
                .HasForeignKey(d => d.MaCoSo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbDanhMucPhongKham_tbCoSoYTe");
        });

        modelBuilder.Entity<TbDanhMucVacXin>(entity =>
        {
            entity.HasKey(e => e.MaVacXin);

            entity.ToTable("tbDanhMucVacXin");

            entity.Property(e => e.MaVacXin)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.DoTuoiChiDinh).HasMaxLength(100);
            entity.Property(e => e.DonGia).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.MoTa).HasMaxLength(500);
            entity.Property(e => e.NhaSanXuat).HasMaxLength(150);
            entity.Property(e => e.NhomChuongTrinh).HasMaxLength(50);
            entity.Property(e => e.SoMuiCoBan).HasDefaultValue(1, "DF_tbDanhMucVacXin_SoMuiCoBan");
            entity.Property(e => e.TenVacXin).HasMaxLength(150);
            entity.Property(e => e.TrangThai)
                .HasMaxLength(30)
                .HasDefaultValue("Hoạt động", "DF_tbDanhMucVacXin_TrangThai");
            entity.Property(e => e.ViTriTiem).HasMaxLength(100);
        });

        modelBuilder.Entity<TbGiayChungNhanTiemChung>(entity =>
        {
            entity.HasKey(e => e.SoGcn);

            entity.ToTable("tbGiayChungNhanTiemChung");

            entity.HasIndex(e => e.QrdinhDanh, "UQ_tbGiayChungNhan_QRDinhDanh").IsUnique();

            entity.Property(e => e.SoGcn)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("SoGCN");
            entity.Property(e => e.MaBacSiKySo)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MaDieuDuongIn)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MaThucHienTiem)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.NgayCap).HasDefaultValueSql("(sysdatetime())", "DF_tbGiayChungNhan_NgayCap");
            entity.Property(e => e.PhienBan).HasDefaultValue(1, "DF_tbGiayChungNhan_PhienBan");
            entity.Property(e => e.QrdinhDanh)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("QRDinhDanh");
            entity.Property(e => e.SoGcnthayThe)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("SoGCNThayThe");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(30)
                .HasDefaultValue("Đang hiệu lực", "DF_tbGiayChungNhan_TrangThai");
            entity.Property(e => e.VacXinHenTiem).HasMaxLength(150);

            entity.HasOne(d => d.MaBacSiKySoNavigation).WithMany(p => p.TbGiayChungNhanTiemChungMaBacSiKySoNavigation)
                .HasForeignKey(d => d.MaBacSiKySo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbGiayChungNhan_BacSiKySo");

            entity.HasOne(d => d.MaDieuDuongInNavigation).WithMany(p => p.TbGiayChungNhanTiemChungMaDieuDuongInNavigation)
                .HasForeignKey(d => d.MaDieuDuongIn)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbGiayChungNhan_DieuDuongIn");

            entity.HasOne(d => d.MaThucHienTiemNavigation).WithMany(p => p.TbGiayChungNhanTiemChung)
                .HasForeignKey(d => d.MaThucHienTiem)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbGiayChungNhan_tbThucHienTiem");

            entity.HasOne(d => d.SoGcnthayTheNavigation).WithMany(p => p.InverseSoGcnthayTheNavigation)
                .HasForeignKey(d => d.SoGcnthayThe)
                .HasConstraintName("FK_tbGiayChungNhan_SoGCNThayThe");
        });

        modelBuilder.Entity<TbHoSoTheoDoiSauTiem>(entity =>
        {
            entity.HasKey(e => e.MaHoSoTheoDoi);

            entity.ToTable("tbHoSoTheoDoiSauTiem");

            entity.HasIndex(e => e.MaHoSoTiemChung, "UQ_tbHoSoTheoDoi_MaHoSoTiemChung").IsUnique();

            entity.Property(e => e.MaHoSoTheoDoi)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MaHoSoTiemChung)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MaPhongTheoDoi)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ThoiDiemBatDau).HasDefaultValueSql("(sysdatetime())", "DF_tbHoSoTheoDoi_BatDau");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(30)
                .HasDefaultValue("Đang theo dõi sau tiêm", "DF_tbHoSoTheoDoi_TrangThai");

            entity.HasOne(d => d.MaHoSoTiemChungNavigation).WithOne(p => p.TbHoSoTheoDoiSauTiem)
                .HasForeignKey<TbHoSoTheoDoiSauTiem>(d => d.MaHoSoTiemChung)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbHoSoTheoDoi_tbHoSoTiemChung");

            entity.HasOne(d => d.MaPhongTheoDoiNavigation).WithMany(p => p.TbHoSoTheoDoiSauTiem)
                .HasForeignKey(d => d.MaPhongTheoDoi)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbHoSoTheoDoi_tbDanhMucPhongKham");
        });

        modelBuilder.Entity<TbHoSoTiemChung>(entity =>
        {
            entity.HasKey(e => e.MaHoSoTiemChung);

            entity.ToTable("tbHoSoTiemChung");

            entity.HasIndex(e => e.MaLichHen, "UQ_tbHoSoTiemChung_MaLichHen").IsUnique();

            entity.Property(e => e.MaHoSoTiemChung)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MaLeTanTiepNhan)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MaLichHen)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MaPhongKham)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ThoiDiemTiepNhan).HasDefaultValueSql("(sysdatetime())", "DF_tbHoSoTiemChung_ThoiDiem");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(30)
                .HasDefaultValue("Chờ khám sàng lọc", "DF_tbHoSoTiemChung_TrangThai");

            entity.HasOne(d => d.MaLeTanTiepNhanNavigation).WithMany(p => p.TbHoSoTiemChung)
                .HasForeignKey(d => d.MaLeTanTiepNhan)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbHoSoTiemChung_tbNhanSuYTe");

            entity.HasOne(d => d.MaLichHenNavigation).WithOne(p => p.TbHoSoTiemChung)
                .HasForeignKey<TbHoSoTiemChung>(d => d.MaLichHen)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbHoSoTiemChung_tbLichHen");

            entity.HasOne(d => d.MaPhongKhamNavigation).WithMany(p => p.TbHoSoTiemChung)
                .HasForeignKey(d => d.MaPhongKham)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbHoSoTiemChung_tbDanhMucPhongKham");
        });

        modelBuilder.Entity<TbHoSoTre>(entity =>
        {
            entity.HasKey(e => e.MaHoSoTre);

            entity.ToTable("tbHoSoTre");

            entity.Property(e => e.MaHoSoTre)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.GioiTinh).HasMaxLength(10);
            entity.Property(e => e.HoTen).HasMaxLength(150);
            entity.Property(e => e.MaDinhDanh)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MaKhachHang)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MaNhanSuXacMinh)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.NgayTao).HasDefaultValueSql("(sysdatetime())", "DF_tbHoSoTre_NgayTao");
            entity.Property(e => e.QuanHeVoiTre).HasMaxLength(50);
            entity.Property(e => e.TienSuDiUng).HasMaxLength(500);
            entity.Property(e => e.TrangThai)
                .HasMaxLength(30)
                .HasDefaultValue("Chưa xác minh", "DF_tbHoSoTre_TrangThai");

            entity.HasOne(d => d.MaKhachHangNavigation).WithMany(p => p.TbHoSoTre)
                .HasForeignKey(d => d.MaKhachHang)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbHoSoTre_tbKhachHangPhuHuynh");

            entity.HasOne(d => d.MaNhanSuXacMinhNavigation).WithMany(p => p.TbHoSoTreXacMinh)
                .HasForeignKey(d => d.MaNhanSuXacMinh)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbHoSoTre_tbNhanSuYTe_XacMinh");
        });

        modelBuilder.Entity<TbHoaDonThanhToan>(entity =>
        {
            entity.HasKey(e => e.MaHoaDon);

            entity.ToTable("tbHoaDonThanhToan");

            entity.Property(e => e.MaHoaDon)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MaHoSoTiemChung)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MaNguoiXacNhan)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MaThamChieu)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NgayTao).HasDefaultValueSql("(sysdatetime())", "DF_tbHoaDonThanhToan_NgayTao");
            entity.Property(e => e.NoiDungDoiChieu).HasMaxLength(500);
            entity.Property(e => e.PhuongThuc).HasMaxLength(30);
            entity.Property(e => e.SoBienLai)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.SoThucNhan).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(30)
                .HasDefaultValue("Chưa thanh toán", "DF_tbHoaDonThanhToan_TrangThai");

            entity.HasOne(d => d.MaHoSoTiemChungNavigation).WithMany(p => p.TbHoaDonThanhToan)
                .HasForeignKey(d => d.MaHoSoTiemChung)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbHoaDonThanhToan_tbHoSoTiemChung");

            entity.HasOne(d => d.MaNguoiXacNhanNavigation).WithMany(p => p.TbHoaDonThanhToan)
                .HasForeignKey(d => d.MaNguoiXacNhan)
                .HasConstraintName("FK_tbHoaDonThanhToan_tbNhanSuYTe");
        });

        modelBuilder.Entity<TbKhachHangPhuHuynh>(entity =>
        {
            entity.HasKey(e => e.MaKhachHang);

            entity.ToTable("tbKhachHangPhuHuynh");

            entity.HasIndex(e => e.Sdt, "UQ_tbKhachHangPhuHuynh_SDT").IsUnique();

            entity.HasIndex(e => e.SoCccd, "UQ_tbKhachHangPhuHuynh_SoCCCD").IsUnique();

            entity.Property(e => e.MaKhachHang)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.DiaChi).HasMaxLength(300);
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.HoTen).HasMaxLength(150);
            entity.Property(e => e.MaTaiKhoan)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Sdt)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("SDT");
            entity.Property(e => e.SoCccd)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SoCCCD");
            entity.Property(e => e.TrangThaiVneId)
                .HasMaxLength(50)
                .HasDefaultValue("Đã xác thực", "DF_tbKhachHangPhuHuynh_VNeID")
                .HasColumnName("TrangThaiVNeID");

            entity.HasOne(d => d.MaTaiKhoanNavigation).WithMany(p => p.TbKhachHangPhuHuynh)
                .HasForeignKey(d => d.MaTaiKhoan)
                .HasConstraintName("FK_tbKhachHangPhuHuynh_tbTaiKhoan");
        });

        modelBuilder.Entity<TbLichHen>(entity =>
        {
            entity.HasKey(e => e.MaLichHen);

            entity.ToTable("tbLichHen");

            entity.Property(e => e.MaLichHen)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.KenhDat).HasMaxLength(30);
            entity.Property(e => e.LyDoHuy).HasMaxLength(500);
            entity.Property(e => e.MaHoSoTre)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MaKhungGio)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MaPhong)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MaVacXin)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.NgayTao).HasDefaultValueSql("(sysdatetime())", "DF_tbLichHen_NgayTao");
            entity.Property(e => e.NoiDungKhaiBaoSucKhoe).HasMaxLength(500);
            entity.Property(e => e.TrangThai)
                .HasMaxLength(30)
                .HasDefaultValue("Đã đặt", "DF_tbLichHen_TrangThai");

            entity.HasOne(d => d.MaHoSoTreNavigation).WithMany(p => p.TbLichHen)
                .HasForeignKey(d => d.MaHoSoTre)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbLichHen_tbHoSoTre");

            entity.HasOne(d => d.MaKhungGioNavigation).WithMany(p => p.TbLichHen)
                .HasForeignKey(d => d.MaKhungGio)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbLichHen_tbDanhMucKhungGio");

            entity.HasOne(d => d.MaPhongNavigation).WithMany(p => p.TbLichHen)
                .HasForeignKey(d => d.MaPhong)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbLichHen_tbDanhMucPhongKham");

            entity.HasOne(d => d.MaVacXinNavigation).WithMany(p => p.TbLichHen)
                .HasForeignKey(d => d.MaVacXin)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbLichHen_tbDanhMucVacXin");
        });

        modelBuilder.Entity<TbLichSuKhoVacXin>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.ToTable("tbLichSuKhoVacXin");
            entity.Property(e => e.MaLoCoSo).HasMaxLength(30).IsUnicode(false).IsRequired();
            entity.Property(e => e.LoaiGiaoDich).HasMaxLength(20).IsRequired();
            entity.Property(e => e.LyDo).HasMaxLength(500);
            entity.Property(e => e.NguoiThucHien).HasMaxLength(150);
            entity.Property(e => e.ThoiGian).HasDefaultValueSql("(sysdatetime())");
            entity.HasOne(e => e.MaLoCoSoNavigation)
                .WithMany(e => e.TbLichSuKhoVacXin)
                .HasForeignKey(e => e.MaLoCoSo)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_tbLichSuKho_tbCoSoLoVacXin");
        });

        modelBuilder.Entity<TbLoVacXin>(entity =>
        {
            entity.HasKey(e => e.SoLoVacXin);

            entity.ToTable("tbLoVacXin");

            entity.Property(e => e.SoLoVacXin)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Hsd).HasColumnName("HSD");
            entity.Property(e => e.MaVacXin)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TrangThai)
                .HasMaxLength(30)
                .HasDefaultValue("Đang lưu hành", "DF_tbLoVacXin_TrangThai");

            entity.HasOne(d => d.MaVacXinNavigation).WithMany(p => p.TbLoVacXin)
                .HasForeignKey(d => d.MaVacXin)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbLoVacXin_tbDanhMucVacXin");
        });

        modelBuilder.Entity<TbNhanSuYte>(entity =>
        {
            entity.HasKey(e => e.MaNhanSu);

            entity.ToTable("tbNhanSuYTe");

            entity.HasIndex(e => e.MaTaiKhoan, "UQ_tbNhanSuYTe_MaTaiKhoan").IsUnique();

            entity.HasIndex(e => e.Sdt, "UQ_tbNhanSuYTe_SDT").IsUnique();

            entity.Property(e => e.MaNhanSu)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ChucDanhChuyenMon).HasMaxLength(150);
            entity.Property(e => e.ChuyenMon).HasMaxLength(150);
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.HanGcnatt).HasColumnName("HanGCNATT");
            entity.Property(e => e.HocHamChucDanh).HasMaxLength(50);
            entity.Property(e => e.MaPhongPhuTrach)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MaTaiKhoan)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Sdt)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("SDT");
            entity.Property(e => e.SoCchn)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SoCCHN");
            entity.Property(e => e.SoGcnatt)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SoGCNATT");

            entity.HasOne(d => d.MaPhongPhuTrachNavigation).WithMany(p => p.TbNhanSuYte)
                .HasForeignKey(d => d.MaPhongPhuTrach)
                .HasConstraintName("FK_tbNhanSuYTe_tbDanhMucPhongKham");

            entity.HasOne(d => d.MaTaiKhoanNavigation).WithOne(p => p.TbNhanSuYte)
                .HasForeignKey<TbNhanSuYte>(d => d.MaTaiKhoan)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbNhanSuYTe_tbTaiKhoan");
        });

        modelBuilder.Entity<TbPhieuSangLoc>(entity =>
        {
            entity.HasKey(e => e.MaPhieuSangLoc);

            entity.ToTable("tbPhieuSangLoc");

            entity.HasIndex(e => e.MaHoSoTiemChung, "UQ_tbPhieuSangLoc_MaHoSoTiemChung").IsUnique();

            entity.Property(e => e.MaPhieuSangLoc)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CanNang).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.HuyetAp)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.KetLuan).HasMaxLength(50);
            entity.Property(e => e.LyDoKetLuan).HasMaxLength(500);
            entity.Property(e => e.MaBacSi)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MaCoSoChuyenTuyen)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MaHoSoTiemChung)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MaPhongTiemTiepNhan)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.NhietDo).HasColumnType("decimal(4, 1)");
            entity.Property(e => e.ThoiGianKham).HasDefaultValueSql("(sysdatetime())", "DF_tbPhieuSangLoc_ThoiGianKham");
            entity.Property(e => e.TinhTrangHienTai).HasMaxLength(500);
            entity.Property(e => e.TrangThai)
                .HasMaxLength(30)
                .HasDefaultValue("Đã xác nhận", "DF_tbPhieuSangLoc_TrangThai");

            entity.HasOne(d => d.MaBacSiNavigation).WithMany(p => p.TbPhieuSangLoc)
                .HasForeignKey(d => d.MaBacSi)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbPhieuSangLoc_tbNhanSuYTe");

            entity.HasOne(d => d.MaCoSoChuyenTuyenNavigation).WithMany(p => p.TbPhieuSangLoc)
                .HasForeignKey(d => d.MaCoSoChuyenTuyen)
                .HasConstraintName("FK_tbPhieuSangLoc_tbCoSoYTe");

            entity.HasOne(d => d.MaHoSoTiemChungNavigation).WithOne(p => p.TbPhieuSangLoc)
                .HasForeignKey<TbPhieuSangLoc>(d => d.MaHoSoTiemChung)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbPhieuSangLoc_tbHoSoTiemChung");

            entity.HasOne(d => d.MaPhongTiemTiepNhanNavigation).WithMany(p => p.TbPhieuSangLoc)
                .HasForeignKey(d => d.MaPhongTiemTiepNhan)
                .HasConstraintName("FK_tbPhieuSangLoc_tbDanhMucPhongKham");
        });

        modelBuilder.Entity<TbTaiKhoan>(entity =>
        {
            entity.HasKey(e => e.MaTk);

            entity.ToTable("tbTaiKhoan");

            entity.HasIndex(e => e.TenDangNhap, "UQ_tbTaiKhoan_TenDangNhap").IsUnique();

            entity.Property(e => e.MaTk)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("MaTK");
            entity.Property(e => e.GioiTinh).HasMaxLength(10);
            entity.Property(e => e.HoTen).HasMaxLength(150);
            entity.Property(e => e.MaVaiTro)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MatKhau)
                .HasMaxLength(256)
                .IsUnicode(false);
            entity.Property(e => e.TenDangNhap)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TrangThai)
                .HasMaxLength(30)
                .HasDefaultValue("Đang hoạt động", "DF_tbTaiKhoan_TrangThai");

            entity.HasOne(d => d.MaVaiTroNavigation).WithMany(p => p.TbTaiKhoan)
                .HasForeignKey(d => d.MaVaiTro)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbTaiKhoan_tbVaiTro");
        });

        modelBuilder.Entity<TbThucHienTiem>(entity =>
        {
            entity.HasKey(e => e.MaThucHienTiem);

            entity.ToTable("tbThucHienTiem");

            entity.HasIndex(e => e.MaChiDinh, "UQ_tbThucHienTiem_MaChiDinh").IsUnique();

            entity.Property(e => e.MaThucHienTiem)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MaBacSiTiem)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MaChiDinh)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MaLoCoSo)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.NgayTao).HasDefaultValueSql("(sysdatetime())", "DF_tbThucHienTiem_NgayTao");
            entity.Property(e => e.PhienBan).HasDefaultValue(1, "DF_tbThucHienTiem_PhienBan");
            entity.Property(e => e.ThoiDiemTiem).HasDefaultValueSql("(sysdatetime())", "DF_tbThucHienTiem_ThoiDiemTiem");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(30)
                .HasDefaultValue("Đã hoàn tất", "DF_tbThucHienTiem_TrangThai");
            entity.Property(e => e.ViTriTiem).HasMaxLength(100);

            entity.HasOne(d => d.MaBacSiTiemNavigation).WithMany(p => p.TbThucHienTiem)
                .HasForeignKey(d => d.MaBacSiTiem)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbThucHienTiem_tbNhanSuYTe");

            entity.HasOne(d => d.MaChiDinhNavigation).WithOne(p => p.TbThucHienTiem)
                .HasForeignKey<TbThucHienTiem>(d => d.MaChiDinh)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbThucHienTiem_tbChiTietChiDinh");

            entity.HasOne(d => d.MaLoCoSoNavigation).WithMany(p => p.TbThucHienTiem)
                .HasForeignKey(d => d.MaLoCoSo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbThucHienTiem_tbCoSoLoVacXin");
        });

        modelBuilder.Entity<TbVaiTro>(entity =>
        {
            entity.HasKey(e => e.MaVaiTro);

            entity.ToTable("tbVaiTro");

            entity.HasIndex(e => e.TenVaiTro, "UQ_tbVaiTro_TenVaiTro").IsUnique();

            entity.Property(e => e.MaVaiTro)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MoTa).HasMaxLength(500);
            entity.Property(e => e.NgayTao).HasDefaultValueSql("(sysdatetime())", "DF_tbVaiTro_NgayTao");
            entity.Property(e => e.TenVaiTro).HasMaxLength(100);
            entity.Property(e => e.TrangThai)
                .HasMaxLength(30)
                .HasDefaultValue("Hoạt động", "DF_tbVaiTro_TrangThai");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
