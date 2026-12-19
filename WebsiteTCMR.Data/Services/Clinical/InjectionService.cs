using Microsoft.EntityFrameworkCore;
using WebsiteTCMR.Data.Context;
using WebsiteTCMR.Data.Entities;
using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.DTOs.Clinical;
using WebsiteTCMR.Shared.Utilities;

namespace WebsiteTCMR.Data.Services.Clinical;

public class InjectionService : IInjectionService
{
    private readonly AppDbContext _db;

    public InjectionService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<InjectionQueueItemDto>> GetWaitingQueueAsync(
        string? maPhongTiem,
        string? keyword,
        string? trangThai)
    {
        var effectiveStatus = string.IsNullOrWhiteSpace(trangThai)
            ? VaccinationRecordStatuses.WaitingInjection
            : trangThai.Trim();

        var query = _db.TbHoSoTiemChung
            .AsNoTracking()
            .Include(x => x.MaLichHenNavigation).ThenInclude(l => l.MaHoSoTreNavigation).ThenInclude(t => t.MaKhachHangNavigation)
            .Include(x => x.MaPhongKhamNavigation).ThenInclude(p => p.MaCoSoNavigation)
            .Include(x => x.TbPhieuSangLoc).ThenInclude(p => p!.MaBacSiNavigation).ThenInclude(ns => ns.MaTaiKhoanNavigation)
            .Include(x => x.TbPhieuSangLoc).ThenInclude(p => p!.MaPhongTiemTiepNhanNavigation)
            .Include(x => x.TbPhieuSangLoc).ThenInclude(p => p!.TbChiTietChiDinh).ThenInclude(c => c.MaVacXinNavigation)
            .Where(x => x.TbPhieuSangLoc != null && x.TbPhieuSangLoc.KetLuan == ScreeningConclusions.Eligible);

        if (!string.Equals(effectiveStatus, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(x => x.TrangThai == effectiveStatus);
        }

        if (!string.IsNullOrWhiteSpace(maPhongTiem) && !string.Equals(maPhongTiem, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(x => x.TbPhieuSangLoc!.MaPhongTiemTiepNhan == maPhongTiem);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            query = query.Where(x =>
                x.MaHoSoTiemChung.Contains(kw) ||
                x.MaLichHenNavigation.MaHoSoTreNavigation.HoTen.Contains(kw) ||
                x.MaLichHenNavigation.MaHoSoTreNavigation.MaHoSoTre.Contains(kw) ||
                x.MaLichHenNavigation.MaHoSoTreNavigation.MaKhachHangNavigation.Sdt.Contains(kw));
        }

        var list = await query
            .OrderByDescending(x => x.ThoiDiemTiepNhan.Date)
            .ThenBy(x => x.SoThuTu)
            .Take(200)
            .ToListAsync();

        return list.Select(x =>
        {
            var tre = x.MaLichHenNavigation.MaHoSoTreNavigation;
            var ph = tre.MaKhachHangNavigation;
            var psl = x.TbPhieuSangLoc!;
            var chiDinhs = psl.TbChiTietChiDinh.ToList();

            return new InjectionQueueItemDto
            {
                MaHoSoTiemChung = x.MaHoSoTiemChung,
                MaPhieuSangLoc = psl.MaPhieuSangLoc,
                SoThuTu = x.SoThuTu,
                ThoiDiemTiepNhan = x.ThoiDiemTiepNhan,
                ThoiGianKham = psl.ThoiGianKham,
                TrangThai = x.TrangThai,
                MaHoSoTre = tre.MaHoSoTre,
                TenTre = tre.HoTen,
                NgaySinhTre = tre.NgaySinh,
                TienSuDiUng = tre.TienSuDiUng,
                TenPhuHuynh = ph.HoTen,
                SdtPhuHuynh = ph.Sdt,
                MaPhongTiem = psl.MaPhongTiemTiepNhan,
                TenPhongTiem = psl.MaPhongTiemTiepNhanNavigation?.TenPhong,
                MaCoSo = x.MaPhongKhamNavigation.MaCoSo,
                TenCoSo = x.MaPhongKhamNavigation.MaCoSoNavigation.TenCoSo,
                TenBacSiKham = psl.MaBacSiNavigation.MaTaiKhoanNavigation.HoTen,
                TongSoMuiChiDinh = chiDinhs.Count,
                SoMuiDaTiem = chiDinhs.Count(c => c.TrangThai == PrescriptionItemStatuses.Injected),
                TomTatChiDinh = string.Join(", ", chiDinhs.Select(c => $"{c.MaVacXinNavigation.TenVacXin} (M{c.ThuTuMuiTiem})"))
            };
        }).ToList();
    }

    public async Task<ServiceResult<InjectionExecutionDetailDto>> GetExecutionDetailAsync(string maHoSoTiemChung)
    {
        if (string.IsNullOrWhiteSpace(maHoSoTiemChung))
            return ServiceResult<InjectionExecutionDetailDto>.BadRequest("Thiếu mã hồ sơ tiêm chủng.");

        var hstc = await _db.TbHoSoTiemChung
            .AsNoTracking()
            .Include(x => x.MaLichHenNavigation).ThenInclude(l => l.MaHoSoTreNavigation).ThenInclude(t => t.MaKhachHangNavigation)
            .Include(x => x.MaPhongKhamNavigation).ThenInclude(p => p.MaCoSoNavigation)
            .Include(x => x.TbPhieuSangLoc).ThenInclude(p => p!.MaBacSiNavigation).ThenInclude(ns => ns.MaTaiKhoanNavigation)
            .Include(x => x.TbPhieuSangLoc).ThenInclude(p => p!.MaPhongTiemTiepNhanNavigation)
            .Include(x => x.TbPhieuSangLoc).ThenInclude(p => p!.TbChiTietChiDinh).ThenInclude(c => c.MaVacXinNavigation)
            .Include(x => x.TbPhieuSangLoc).ThenInclude(p => p!.TbChiTietChiDinh).ThenInclude(c => c.TbThucHienTiem).ThenInclude(t => t!.MaLoCoSoNavigation)
            .Include(x => x.TbPhieuSangLoc).ThenInclude(p => p!.TbChiTietChiDinh).ThenInclude(c => c.TbThucHienTiem).ThenInclude(t => t!.MaBacSiTiemNavigation).ThenInclude(ns => ns.MaTaiKhoanNavigation)
            .FirstOrDefaultAsync(x => x.MaHoSoTiemChung == maHoSoTiemChung.Trim());

        if (hstc == null)
            return ServiceResult<InjectionExecutionDetailDto>.NotFound("Không tìm thấy hồ sơ tiêm chủng.");

        if (hstc.TbPhieuSangLoc == null || hstc.TbPhieuSangLoc.KetLuan != ScreeningConclusions.Eligible)
            return ServiceResult<InjectionExecutionDetailDto>.BadRequest("Hồ sơ này chưa có kết luận đủ điều kiện tiêm.");

        var psl = hstc.TbPhieuSangLoc;
        var tre = hstc.MaLichHenNavigation.MaHoSoTreNavigation;
        var ph = tre.MaKhachHangNavigation;
        var maCoSo = hstc.MaPhongKhamNavigation.MaCoSo;
        var today = DateOnly.FromDateTime(DateTime.Today);

        var vaccineIds = psl.TbChiTietChiDinh.Select(c => c.MaVacXin).Distinct().ToList();
        var eligibleBatches = await _db.TbCoSoLoVacXin
            .AsNoTracking()
            .Include(b => b.SoLoVacXinNavigation).ThenInclude(l => l.MaVacXinNavigation)
            .Where(b =>
                b.MaCoSo == maCoSo &&
                b.TrangThai == FacilityBatchStatuses.InUse &&
                b.SoLuongTon > 0 &&
                b.SoLoVacXinNavigation.TrangThai == BatchStatuses.Active &&
                b.SoLoVacXinNavigation.Hsd >= today &&
                vaccineIds.Contains(b.SoLoVacXinNavigation.MaVacXin))
            .OrderBy(b => b.SoLoVacXinNavigation.Hsd)
            .ToListAsync();

        var batchesByVaccine = eligibleBatches
            .GroupBy(b => b.SoLoVacXinNavigation.MaVacXin)
            .ToDictionary(g => g.Key, g => g.Select(b => new AvailableBatchDto
            {
                MaLoCoSo = b.MaLoCoSo,
                SoLoVacXin = b.SoLoVacXin,
                MaVacXin = b.SoLoVacXinNavigation.MaVacXin,
                TenVacXin = b.SoLoVacXinNavigation.MaVacXinNavigation.TenVacXin,
                NgaySanXuat = b.SoLoVacXinNavigation.NgaySanXuat,
                Hsd = b.SoLoVacXinNavigation.Hsd,
                SoLuongTon = b.SoLuongTon,
                TrangThaiLo = b.SoLoVacXinNavigation.TrangThai,
                TrangThaiLoCoSo = b.TrangThai,
                IsNearExpiry = b.SoLoVacXinNavigation.Hsd <= today.AddDays(ClinicalDefaults.NearExpiryWarningDays)
            }).ToList());

        var monitoringRooms = await _db.TbDanhMucPhongKham
            .AsNoTracking()
            .Include(r => r.MaCoSoNavigation)
            .Where(r => r.MaCoSo == maCoSo && r.PhanLoaiPhong == RoomTypes.Monitoring && r.TrangThai == "Hoạt động")
            .OrderBy(r => r.TenPhong)
            .Select(r => new RoomOptionDto
            {
                MaPhong = r.MaPhong,
                MaCoSo = r.MaCoSo,
                TenPhong = r.TenPhong,
                PhanLoaiPhong = r.PhanLoaiPhong,
                TenCoSo = r.MaCoSoNavigation.TenCoSo
            })
            .ToListAsync();

        var detail = new InjectionExecutionDetailDto
        {
            MaHoSoTiemChung = hstc.MaHoSoTiemChung,
            MaPhieuSangLoc = psl.MaPhieuSangLoc,
            SoThuTu = hstc.SoThuTu,
            TrangThaiHoSo = hstc.TrangThai,
            MaCoSo = maCoSo,
            TenCoSo = hstc.MaPhongKhamNavigation.MaCoSoNavigation.TenCoSo,
            MaPhongTiem = psl.MaPhongTiemTiepNhan,
            TenPhongTiem = psl.MaPhongTiemTiepNhanNavigation?.TenPhong,
            MaHoSoTre = tre.MaHoSoTre,
            TenTre = tre.HoTen,
            NgaySinhTre = tre.NgaySinh,
            GioiTinhTre = tre.GioiTinh,
            TienSuDiUng = tre.TienSuDiUng,
            TenPhuHuynh = ph.HoTen,
            SdtPhuHuynh = ph.Sdt,
            NhietDo = psl.NhietDo,
            CanNang = psl.CanNang,
            TinhTrangHienTai = psl.TinhTrangHienTai,
            KetLuanSangLoc = psl.KetLuan,
            TenBacSiKham = psl.MaBacSiNavigation.MaTaiKhoanNavigation.HoTen,
            TrangThaiThanhToan = await ClinicalDataHelper.GetPaymentStatusLabelAsync(_db, hstc.MaHoSoTiemChung),
            PhongTheoDois = monitoringRooms,
            ChiDinhs = psl.TbChiTietChiDinh.Select(c =>
            {
                var tht = c.TbThucHienTiem;
                batchesByVaccine.TryGetValue(c.MaVacXin, out var batches);
                return new PrescriptionExecutionItemDto
                {
                    MaChiDinh = c.MaChiDinh,
                    MaVacXin = c.MaVacXin,
                    TenVacXin = c.MaVacXinNavigation.TenVacXin,
                    NhomChuongTrinh = c.MaVacXinNavigation.NhomChuongTrinh,
                    ThuTuMuiTiem = c.ThuTuMuiTiem,
                    LieuLuongChiDinh = c.LieuLuongChiDinh,
                    DonViChiDinh = c.DonViChiDinh,
                    DuongTiemChiDinh = c.DuongTiemChiDinh,
                    ViTriTiemMacDinh = c.MaVacXinNavigation.ViTriTiem,
                    GhiChu = c.GhiChu,
                    TrangThai = c.TrangThai,
                    MaThucHienTiem = tht?.MaThucHienTiem,
                    MaLoCoSo = tht?.MaLoCoSo,
                    SoLoVacXin = tht?.MaLoCoSoNavigation?.SoLoVacXin,
                    ThoiDiemTiem = tht?.ThoiDiemTiem,
                    ViTriTiemThucTe = tht?.ViTriTiem,
                    TenBacSiTiem = tht?.MaBacSiTiemNavigation?.MaTaiKhoanNavigation?.HoTen,
                    PhienBan = tht?.PhienBan ?? 0,
                    TrangThaiThucHien = tht?.TrangThai,
                    LoKhaDung = batches ?? []
                };
            }).ToList()
        };

        return ServiceResult<InjectionExecutionDetailDto>.Ok(detail);
    }

    public async Task<ServiceResult<InjectionExecutionDetailDto>> ConfirmInjectionAsync(string maNhanSu, ConfirmInjectionRequestDto dto)
    {
        var staff = await ClinicalDataHelper.GetStaffContextAsync(_db, maNhanSu);
        if (staff == null)
            return ServiceResult<InjectionExecutionDetailDto>.Unauthorized("Không xác định được thông tin bác sĩ tiêm.");

        if (string.IsNullOrWhiteSpace(dto.ViTriTiem))
            return ServiceResult<InjectionExecutionDetailDto>.BadRequest("Vui lòng nhập vị trí tiêm thực tế.");

        using var tx = await _db.Database.BeginTransactionAsync();

        var chiDinh = await _db.TbChiTietChiDinh
            .Include(c => c.MaVacXinNavigation)
            .Include(c => c.TbThucHienTiem)
            .Include(c => c.MaPhieuSangLocNavigation).ThenInclude(p => p.TbChiTietChiDinh)
            .Include(c => c.MaPhieuSangLocNavigation).ThenInclude(p => p.MaHoSoTiemChungNavigation).ThenInclude(h => h.MaPhongKhamNavigation)
            .Include(c => c.MaPhieuSangLocNavigation).ThenInclude(p => p.MaHoSoTiemChungNavigation).ThenInclude(h => h.TbHoSoTheoDoiSauTiem)
            .FirstOrDefaultAsync(c => c.MaChiDinh == dto.MaChiDinh);

        if (chiDinh == null)
            return ServiceResult<InjectionExecutionDetailDto>.NotFound("Không tìm thấy chỉ định tiêm.");

        var psl = chiDinh.MaPhieuSangLocNavigation;
        var hstc = psl.MaHoSoTiemChungNavigation;

        if (chiDinh.TbThucHienTiem != null || chiDinh.TrangThai == PrescriptionItemStatuses.Injected)
            return ServiceResult<InjectionExecutionDetailDto>.Conflict("Mũi chỉ định này đã được ghi nhận tiêm trước đó, hệ thống không trừ tồn kho lần nữa.");

        if (psl.KetLuan != ScreeningConclusions.Eligible || hstc.TrangThai != VaccinationRecordStatuses.WaitingInjection)
            return ServiceResult<InjectionExecutionDetailDto>.BadRequest($"Hồ sơ hiện đang ở trạng thái \"{hstc.TrangThai}\", chưa thể xác nhận tiêm.");

        if (chiDinh.MaVacXinNavigation.DonGia > 0)
        {
            var isPaid = await _db.TbHoaDonThanhToan.AnyAsync(i =>
                i.MaHoSoTiemChung == hstc.MaHoSoTiemChung &&
                (i.TrangThai == InvoiceStatuses.Paid || i.TrangThai == InvoiceStatuses.Free));
            if (!isPaid)
                return ServiceResult<InjectionExecutionDetailDto>.BadRequest("Vắc-xin dịch vụ chưa được xác nhận thanh toán tại quầy Lễ tân.");
        }

        var maCoSo = hstc.MaPhongKhamNavigation.MaCoSo;
        var batchError = await ValidateAndDeductBatchAsync(dto.MaLoCoSo, chiDinh.MaVacXin, maCoSo);
        if (batchError != null)
            return ServiceResult<InjectionExecutionDetailDto>.BadRequest(batchError);

        var injectionTime = dto.ThoiDiemTiem ?? DateTime.Now;
        var tht = new TbThucHienTiem
        {
            MaThucHienTiem = QrCodeHelper.GenerateShortCode("THT_"),
            MaChiDinh = chiDinh.MaChiDinh,
            MaLoCoSo = dto.MaLoCoSo,
            MaBacSiTiem = staff.MaNhanSu,
            ThoiDiemTiem = injectionTime,
            ViTriTiem = dto.ViTriTiem.Trim(),
            PhienBan = 1,
            TrangThai = InjectionExecutionStatuses.Completed,
            NgayTao = DateTime.Now
        };
        _db.TbThucHienTiem.Add(tht);
        chiDinh.TrangThai = PrescriptionItemStatuses.Injected;

        var allInjected = psl.TbChiTietChiDinh.All(c => c.MaChiDinh == chiDinh.MaChiDinh || c.TrangThai == PrescriptionItemStatuses.Injected);
        if (allInjected)
        {
            psl.TrangThai = ScreeningSlipStatuses.Injected;
            hstc.TrangThai = VaccinationRecordStatuses.Monitoring;

            if (hstc.TbHoSoTheoDoiSauTiem == null)
            {
                var maPhongTheoDoi = await ResolveMonitoringRoomIdAsync(maCoSo, dto.MaPhongTheoDoi);
                if (string.IsNullOrEmpty(maPhongTheoDoi))
                    return ServiceResult<InjectionExecutionDetailDto>.BadRequest("Không tìm thấy phòng Theo dõi sau tiêm đang hoạt động.");

                _db.TbHoSoTheoDoiSauTiem.Add(new TbHoSoTheoDoiSauTiem
                {
                    MaHoSoTheoDoi = QrCodeHelper.GenerateShortCode("TD_"),
                    MaHoSoTiemChung = hstc.MaHoSoTiemChung,
                    MaPhongTheoDoi = maPhongTheoDoi,
                    ThoiDiemBatDau = injectionTime,
                    TrangThai = VaccinationRecordStatuses.Monitoring
                });
            }
        }

        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        return await GetExecutionDetailAsync(hstc.MaHoSoTiemChung);
    }

    public async Task<ServiceResult<InjectionExecutionDetailDto>> AdjustInjectionAsync(string maNhanSu, AdjustInjectionRequestDto dto)
    {
        var staff = await ClinicalDataHelper.GetStaffContextAsync(_db, maNhanSu);
        if (staff == null)
            return ServiceResult<InjectionExecutionDetailDto>.Unauthorized("Không xác định được thông tin bác sĩ.");

        if (string.IsNullOrWhiteSpace(dto.LyDoDieuChinh))
            return ServiceResult<InjectionExecutionDetailDto>.BadRequest("Vui lòng ghi rõ lý do điều chỉnh mũi tiêm.");

        using var tx = await _db.Database.BeginTransactionAsync();

        var tht = await _db.TbThucHienTiem
            .Include(t => t.MaChiDinhNavigation).ThenInclude(c => c.MaPhieuSangLocNavigation).ThenInclude(p => p.MaHoSoTiemChungNavigation).ThenInclude(h => h.MaPhongKhamNavigation)
            .Include(t => t.MaLoCoSoNavigation)
            .Include(t => t.TbGiayChungNhanTiemChung)
            .FirstOrDefaultAsync(t => t.MaThucHienTiem == dto.MaThucHienTiem);

        if (tht == null)
            return ServiceResult<InjectionExecutionDetailDto>.NotFound("Không tìm thấy bản ghi thực hiện tiêm.");

        if (dto.PhienBanHienTai > 0 && tht.PhienBan != dto.PhienBanHienTai)
            return ServiceResult<InjectionExecutionDetailDto>.Conflict("Bản ghi mũi tiêm vừa được cập nhật bởi người khác, vui lòng tải lại trang.");

        var chiDinh = tht.MaChiDinhNavigation;
        var hstc = chiDinh.MaPhieuSangLocNavigation.MaHoSoTiemChungNavigation;
        var maCoSo = hstc.MaPhongKhamNavigation.MaCoSo;

        if (!string.Equals(dto.MaLoCoSo, tht.MaLoCoSo, StringComparison.Ordinal))
        {
            var err = await ValidateAndDeductBatchAsync(dto.MaLoCoSo, chiDinh.MaVacXin, maCoSo);
            if (err != null)
                return ServiceResult<InjectionExecutionDetailDto>.BadRequest(err);

            // Bút toán hoàn trả tồn kho cho lô cũ
            var oldBatch = tht.MaLoCoSoNavigation;
            if (oldBatch.SoLuongTon < oldBatch.SoLuongNhap)
            {
                oldBatch.SoLuongTon += 1;
                if (oldBatch.TrangThai == FacilityBatchStatuses.OutOfStock && oldBatch.SoLuongTon > 0)
                    oldBatch.TrangThai = FacilityBatchStatuses.InUse;
            }
            tht.MaLoCoSo = dto.MaLoCoSo;
        }

        tht.ViTriTiem = dto.ViTriTiem.Trim();
        tht.PhienBan += 1;
        tht.TrangThai = InjectionExecutionStatuses.Adjusted;

        // Đánh dấu giấy chứng nhận cũ đang hiệu lực là đã bị thay thế để điều dưỡng cấp lại phiên bản mới
        foreach (var gcn in tht.TbGiayChungNhanTiemChung.Where(g => g.TrangThai == CertificateStatuses.Active))
        {
            gcn.TrangThai = CertificateStatuses.Replaced;
        }

        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        return await GetExecutionDetailAsync(hstc.MaHoSoTiemChung);
    }

    public async Task<List<FacilityInventoryItemDto>> GetFacilityInventoryAsync(string? maCoSo, string? keyword, string? trangThai)
    {
        var query = _db.TbCoSoLoVacXin
            .AsNoTracking()
            .Include(x => x.MaCoSoNavigation)
            .Include(x => x.SoLoVacXinNavigation).ThenInclude(l => l.MaVacXinNavigation)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(maCoSo) && !string.Equals(maCoSo, "ALL", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.MaCoSo == maCoSo);

        if (!string.IsNullOrWhiteSpace(trangThai) && !string.Equals(trangThai, "ALL", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.TrangThai == trangThai);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            query = query.Where(x =>
                x.SoLoVacXin.Contains(kw) ||
                x.SoLoVacXinNavigation.MaVacXinNavigation.TenVacXin.Contains(kw) ||
                x.MaCoSoNavigation.TenCoSo.Contains(kw));
        }

        return await query
            .OrderBy(x => x.SoLoVacXinNavigation.Hsd)
            .ThenBy(x => x.MaCoSo)
            .Select(x => new FacilityInventoryItemDto
            {
                MaLoCoSo = x.MaLoCoSo,
                MaCoSo = x.MaCoSo,
                TenCoSo = x.MaCoSoNavigation.TenCoSo,
                MaVacXin = x.SoLoVacXinNavigation.MaVacXin,
                TenVacXin = x.SoLoVacXinNavigation.MaVacXinNavigation.TenVacXin,
                NhomChuongTrinh = x.SoLoVacXinNavigation.MaVacXinNavigation.NhomChuongTrinh,
                SoLoVacXin = x.SoLoVacXin,
                NgaySanXuat = x.SoLoVacXinNavigation.NgaySanXuat,
                Hsd = x.SoLoVacXinNavigation.Hsd,
                SoLuongNhap = x.SoLuongNhap,
                SoLuongTon = x.SoLuongTon,
                TrangThaiLo = x.SoLoVacXinNavigation.TrangThai,
                TrangThaiLoCoSo = x.TrangThai,
                LyDoNiemPhong = x.LyDoNiemPhong
            })
            .ToListAsync();
    }

    private async Task<string?> ValidateAndDeductBatchAsync(string maLoCoSo, string expectedMaVacXin, string expectedMaCoSo)
    {
        var loCoSo = await _db.TbCoSoLoVacXin
            .Include(b => b.SoLoVacXinNavigation)
            .FirstOrDefaultAsync(b => b.MaLoCoSo == maLoCoSo);

        if (loCoSo == null)
            return "Lô vắc-xin cơ sở không tồn tại.";

        if (loCoSo.MaCoSo != expectedMaCoSo)
            return "Lô vắc-xin được chọn không thuộc cơ sở y tế đang thực hiện tiêm.";

        if (loCoSo.SoLoVacXinNavigation.MaVacXin != expectedMaVacXin)
            return "Lô vắc-xin được chọn không đúng loại vắc-xin đã chỉ định.";

        if (loCoSo.TrangThai != FacilityBatchStatuses.InUse || loCoSo.SoLoVacXinNavigation.TrangThai != BatchStatuses.Active)
            return $"Lô {loCoSo.SoLoVacXin} đang ở trạng thái không thể sử dụng ({loCoSo.TrangThai} / {loCoSo.SoLoVacXinNavigation.TrangThai}).";

        var today = DateOnly.FromDateTime(DateTime.Today);
        if (loCoSo.SoLoVacXinNavigation.Hsd < today)
            return $"Lô {loCoSo.SoLoVacXin} đã hết hạn sử dụng ({loCoSo.SoLoVacXinNavigation.Hsd:dd/MM/yyyy}).";

        if (loCoSo.SoLuongTon < 1)
            return $"Lô {loCoSo.SoLoVacXin} đã hết tồn kho.";

        loCoSo.SoLuongTon -= 1;
        if (loCoSo.SoLuongTon == 0)
            loCoSo.TrangThai = FacilityBatchStatuses.OutOfStock;

        return null;
    }

    private async Task<string?> ResolveMonitoringRoomIdAsync(string maCoSo, string? requestedRoomId)
    {
        if (!string.IsNullOrWhiteSpace(requestedRoomId))
        {
            var valid = await _db.TbDanhMucPhongKham.AsNoTracking().AnyAsync(r =>
                r.MaPhong == requestedRoomId &&
                r.PhanLoaiPhong == RoomTypes.Monitoring &&
                r.TrangThai == "Hoạt động");
            if (valid) return requestedRoomId;
        }

        var roomSameFacility = await _db.TbDanhMucPhongKham.AsNoTracking()
            .Where(r => r.MaCoSo == maCoSo && r.PhanLoaiPhong == RoomTypes.Monitoring && r.TrangThai == "Hoạt động")
            .Select(r => r.MaPhong)
            .FirstOrDefaultAsync();

        if (!string.IsNullOrEmpty(roomSameFacility))
            return roomSameFacility;

        return await _db.TbDanhMucPhongKham.AsNoTracking()
            .Where(r => r.PhanLoaiPhong == RoomTypes.Monitoring && r.TrangThai == "Hoạt động")
            .Select(r => r.MaPhong)
            .FirstOrDefaultAsync();
    }
}
