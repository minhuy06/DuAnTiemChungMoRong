using Microsoft.EntityFrameworkCore;
using WebsiteTCMR.Data.Context;
using WebsiteTCMR.Data.Entities;
using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.DTOs.Clinical;
using WebsiteTCMR.Shared.Enums;
using WebsiteTCMR.Shared.Utilities;

namespace WebsiteTCMR.Data.Services.Clinical;

public class ScreeningService : IScreeningService
{
    private readonly AppDbContext _db;
    private readonly IScreeningSuggestionService _suggestionService;

    public ScreeningService(AppDbContext db, IScreeningSuggestionService suggestionService)
    {
        _db = db;
        _suggestionService = suggestionService;
    }

    public async Task<List<ScreeningQueueItemDto>> GetWaitingQueueAsync(
        string? maNhanSu,
        DateOnly? ngayTiepNhan,
        string? maPhong,
        string? keyword,
        string? trangThai)
    {
        var query = _db.TbHoSoTiemChung
            .AsNoTracking()
            .Include(x => x.MaLichHenNavigation).ThenInclude(l => l.MaHoSoTreNavigation).ThenInclude(t => t.MaKhachHangNavigation)
            .Include(x => x.MaLichHenNavigation).ThenInclude(l => l.MaVacXinNavigation)
            .Include(x => x.MaPhongKhamNavigation).ThenInclude(p => p.MaCoSoNavigation)
            .Include(x => x.TbPhieuSangLoc)
            .AsQueryable();

        var effectiveStatus = string.IsNullOrWhiteSpace(trangThai)
            ? VaccinationRecordStatuses.WaitingScreening
            : trangThai.Trim();

        if (!string.Equals(effectiveStatus, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(x => x.TrangThai == effectiveStatus);
        }

        if (ngayTiepNhan.HasValue)
        {
            var start = ngayTiepNhan.Value.ToDateTime(TimeOnly.MinValue);
            var end = ngayTiepNhan.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
            query = query.Where(x => x.ThoiDiemTiepNhan >= start && x.ThoiDiemTiepNhan < end);
        }

        if (!string.IsNullOrWhiteSpace(maPhong) && !string.Equals(maPhong, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(x => x.MaPhongKham == maPhong);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            query = query.Where(x =>
                x.MaHoSoTiemChung.Contains(kw) ||
                x.MaLichHenNavigation.MaHoSoTreNavigation.HoTen.Contains(kw) ||
                x.MaLichHenNavigation.MaHoSoTreNavigation.MaHoSoTre.Contains(kw) ||
                (x.MaLichHenNavigation.MaHoSoTreNavigation.MaDinhDanh != null &&
                 x.MaLichHenNavigation.MaHoSoTreNavigation.MaDinhDanh.Contains(kw)) ||
                x.MaLichHenNavigation.MaHoSoTreNavigation.MaKhachHangNavigation.Sdt.Contains(kw));
        }

        var items = await query
            .OrderByDescending(x => x.ThoiDiemTiepNhan.Date)
            .ThenBy(x => x.SoThuTu)
            .Take(200)
            .ToListAsync();

        return items.Select(MapQueueItem).ToList();
    }

    public async Task<List<ChildClinicalHistoryDto>> SearchChildrenAsync(string? keyword)
    {
        var query = _db.TbHoSoTre
            .AsNoTracking()
            .Include(x => x.MaKhachHangNavigation)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            query = query.Where(x =>
                x.MaHoSoTre.Contains(kw) ||
                x.HoTen.Contains(kw) ||
                (x.MaDinhDanh != null && x.MaDinhDanh.Contains(kw)) ||
                x.MaKhachHangNavigation.HoTen.Contains(kw) ||
                x.MaKhachHangNavigation.Sdt.Contains(kw));
        }

        var children = await query
            .OrderBy(x => x.HoTen)
            .Take(50)
            .ToListAsync();

        var results = new List<ChildClinicalHistoryDto>(children.Count);
        foreach (var child in children)
        {
            results.Add(await BuildChildHistoryDtoAsync(child));
        }

        return results;
    }

    public async Task<ServiceResult<ChildClinicalHistoryDto>> GetChildHistoryAsync(string maHoSoTre)
    {
        if (string.IsNullOrWhiteSpace(maHoSoTre))
            return ServiceResult<ChildClinicalHistoryDto>.BadRequest("Vui lòng nhập mã hồ sơ trẻ.");

        var child = await _db.TbHoSoTre
            .AsNoTracking()
            .Include(x => x.MaKhachHangNavigation)
            .FirstOrDefaultAsync(x => x.MaHoSoTre == maHoSoTre.Trim());

        if (child == null)
            return ServiceResult<ChildClinicalHistoryDto>.NotFound("Không tìm thấy hồ sơ trẻ em phù hợp.");

        return ServiceResult<ChildClinicalHistoryDto>.Ok(await BuildChildHistoryDtoAsync(child));
    }

    public async Task<ServiceResult<ScreeningDetailDto>> GetScreeningDetailAsync(string maHoSoTiemChung)
    {
        if (string.IsNullOrWhiteSpace(maHoSoTiemChung))
            return ServiceResult<ScreeningDetailDto>.BadRequest("Thiếu mã hồ sơ tiêm chủng.");

        var hstc = await _db.TbHoSoTiemChung
            .AsNoTracking()
            .Include(x => x.MaLichHenNavigation).ThenInclude(l => l.MaHoSoTreNavigation).ThenInclude(t => t.MaKhachHangNavigation)
            .Include(x => x.MaLichHenNavigation).ThenInclude(l => l.MaVacXinNavigation)
            .Include(x => x.MaPhongKhamNavigation).ThenInclude(p => p.MaCoSoNavigation)
            .Include(x => x.TbPhieuSangLoc).ThenInclude(p => p!.MaBacSiNavigation).ThenInclude(ns => ns.MaTaiKhoanNavigation)
            .Include(x => x.TbPhieuSangLoc).ThenInclude(p => p!.MaPhongTiemTiepNhanNavigation)
            .Include(x => x.TbPhieuSangLoc).ThenInclude(p => p!.MaCoSoChuyenTuyenNavigation)
            .Include(x => x.TbPhieuSangLoc).ThenInclude(p => p!.TbChiTietChiDinh).ThenInclude(c => c.MaVacXinNavigation)
            .FirstOrDefaultAsync(x => x.MaHoSoTiemChung == maHoSoTiemChung.Trim());

        if (hstc == null)
            return ServiceResult<ScreeningDetailDto>.NotFound("Không tìm thấy hồ sơ tiêm chủng.");

        var history = await BuildChildHistoryDtoAsync(hstc.MaLichHenNavigation.MaHoSoTreNavigation);
        var psl = hstc.TbPhieuSangLoc;

        var chiDinhs = psl == null
            ? new List<PrescriptionItemDto>()
            : psl.TbChiTietChiDinh.Select(c => new PrescriptionItemDto
            {
                MaChiDinh = c.MaChiDinh,
                MaVacXin = c.MaVacXin,
                TenVacXin = c.MaVacXinNavigation.TenVacXin,
                NhomChuongTrinh = c.MaVacXinNavigation.NhomChuongTrinh,
                DonGia = c.MaVacXinNavigation.DonGia,
                ThuTuMuiTiem = c.ThuTuMuiTiem,
                LieuLuongChiDinh = c.LieuLuongChiDinh,
                DonViChiDinh = c.DonViChiDinh,
                DuongTiemChiDinh = c.DuongTiemChiDinh,
                GhiChu = c.GhiChu,
                TrangThai = c.TrangThai
            }).ToList();

        var suggestion = await _suggestionService.SuggestAsync(
            history,
            psl?.NhietDo,
            psl?.Mach,
            psl?.HuyetAp,
            psl?.NhipTho,
            psl?.CanNang,
            psl?.TinhTrangHienTai,
            hstc.MaLichHenNavigation.NoiDungKhaiBaoSucKhoe);

        var detail = new ScreeningDetailDto
        {
            HoSo = MapQueueItem(hstc),
            LichSuTre = history,
            MaPhieuSangLoc = psl?.MaPhieuSangLoc,
            ThoiGianKham = psl?.ThoiGianKham,
            NhietDo = psl?.NhietDo,
            Mach = psl?.Mach,
            HuyetAp = psl?.HuyetAp,
            NhipTho = psl?.NhipTho,
            CanNang = psl?.CanNang,
            TinhTrangHienTai = psl?.TinhTrangHienTai,
            KetLuan = psl?.KetLuan,
            LyDoKetLuan = psl?.LyDoKetLuan,
            MaPhongTiemTiepNhan = psl?.MaPhongTiemTiepNhan,
            TenPhongTiemTiepNhan = psl?.MaPhongTiemTiepNhanNavigation?.TenPhong,
            MaCoSoChuyenTuyen = psl?.MaCoSoChuyenTuyen,
            TenCoSoChuyenTuyen = psl?.MaCoSoChuyenTuyenNavigation?.TenCoSo,
            NgayHenTiemLai = psl?.NgayHenTiemLai,
            TrangThaiPhieu = psl?.TrangThai,
            TenBacSiKham = psl?.MaBacSiNavigation?.MaTaiKhoanNavigation?.HoTen,
            ChiDinhs = chiDinhs,
            GoiYAi = suggestion
        };

        return ServiceResult<ScreeningDetailDto>.Ok(detail);
    }

    public async Task<ServiceResult<ScreeningDetailDto>> SaveScreeningAsync(string maNhanSu, SaveScreeningRequestDto dto)
    {
        var staff = await ClinicalDataHelper.GetStaffContextAsync(_db, maNhanSu);
        if (staff == null)
            return ServiceResult<ScreeningDetailDto>.Unauthorized("Không xác định được thông tin bác sĩ khám sàng lọc.");

        var conclusionType = ClinicalStatusMapper.ParseConclusion(dto.KetLuan);
        if (conclusionType == null)
            return ServiceResult<ScreeningDetailDto>.BadRequest("Kết luận khám sàng lọc không hợp lệ.");

        if (dto.NhietDo < 34.0m || dto.NhietDo > 43.0m || dto.Mach <= 0 || dto.NhipTho <= 0 || dto.CanNang <= 0)
            return ServiceResult<ScreeningDetailDto>.BadRequest("Các chỉ số sinh hiệu không hợp lệ.");

        if (string.IsNullOrWhiteSpace(dto.TinhTrangHienTai))
            return ServiceResult<ScreeningDetailDto>.BadRequest("Vui lòng nhập tình trạng hiện tại của trẻ.");

        var hstc = await _db.TbHoSoTiemChung
            .Include(x => x.MaLichHenNavigation)
            .Include(x => x.MaPhongKhamNavigation)
            .Include(x => x.TbPhieuSangLoc).ThenInclude(p => p!.TbChiTietChiDinh).ThenInclude(c => c.TbThucHienTiem)
            .FirstOrDefaultAsync(x => x.MaHoSoTiemChung == dto.MaHoSoTiemChung);

        if (hstc == null)
            return ServiceResult<ScreeningDetailDto>.NotFound("Không tìm thấy hồ sơ tiêm chủng.");

        if (hstc.TbPhieuSangLoc?.TbChiTietChiDinh.Any(c => c.TbThucHienTiem != null) == true)
            return ServiceResult<ScreeningDetailDto>.Conflict("Lượt tiêm này đã thực hiện tiêm, không thể ghi đè kết quả sàng lọc.");

        if (conclusionType == ScreeningConclusionType.Eligible)
        {
            if (dto.ChiDinhVacXins == null || dto.ChiDinhVacXins.Count == 0)
                return ServiceResult<ScreeningDetailDto>.BadRequest("Kết luận đủ điều kiện tiêm phải có ít nhất một vắc-xin chỉ định.");

            if (dto.ChiDinhVacXins.Select(x => x.MaVacXin).Distinct().Count() != dto.ChiDinhVacXins.Count)
                return ServiceResult<ScreeningDetailDto>.BadRequest("Không được chỉ định trùng cùng một loại vắc-xin trong một lượt.");
        }
        else
        {
            if (string.IsNullOrWhiteSpace(dto.LyDoKetLuan))
                return ServiceResult<ScreeningDetailDto>.BadRequest("Vui lòng nhập lý do hoãn tiêm hoặc chống chỉ định.");

            if (dto.ChiDinhVacXins is { Count: > 0 })
                return ServiceResult<ScreeningDetailDto>.BadRequest("Không được tạo chỉ định tiêm khi kết luận Hoãn tiêm hoặc Chống chỉ định.");
        }

        if (conclusionType == ScreeningConclusionType.Deferred && dto.NgayHenTiemLai.HasValue)
        {
            if (dto.NgayHenTiemLai.Value <= DateOnly.FromDateTime(DateTime.Today))
                return ServiceResult<ScreeningDetailDto>.BadRequest("Ngày hẹn tiêm lại phải lớn hơn ngày hiện tại.");
        }

        if (!string.IsNullOrWhiteSpace(dto.MaPhongTiemTiepNhan))
        {
            var room = await _db.TbDanhMucPhongKham.AsNoTracking()
                .FirstOrDefaultAsync(r => r.MaPhong == dto.MaPhongTiemTiepNhan);
            if (room == null || room.PhanLoaiPhong != RoomTypes.Injection || room.TrangThai != "Hoạt động")
                return ServiceResult<ScreeningDetailDto>.BadRequest("Phòng tiêm tiếp nhận không hợp lệ hoặc đang tạm ngưng.");
        }

        if (!string.IsNullOrWhiteSpace(dto.MaCoSoChuyenTuyen))
        {
            var exists = await _db.TbCoSoYte.AsNoTracking().AnyAsync(c => c.MaCoSo == dto.MaCoSoChuyenTuyen);
            if (!exists)
                return ServiceResult<ScreeningDetailDto>.BadRequest("Cơ sở chuyển tuyến không tồn tại.");
        }

        using var tx = await _db.Database.BeginTransactionAsync();

        var psl = hstc.TbPhieuSangLoc;
        var isNewSlip = psl == null;
        if (psl == null)
        {
            psl = new TbPhieuSangLoc
            {
                MaPhieuSangLoc = QrCodeHelper.GenerateShortCode("PSL_"),
                MaHoSoTiemChung = hstc.MaHoSoTiemChung
            };
            _db.TbPhieuSangLoc.Add(psl);
        }

        psl.MaBacSi = staff.MaNhanSu;
        psl.ThoiGianKham = DateTime.Now;
        psl.NhietDo = dto.NhietDo;
        psl.Mach = dto.Mach;
        psl.HuyetAp = string.IsNullOrWhiteSpace(dto.HuyetAp) ? null : dto.HuyetAp.Trim();
        psl.NhipTho = dto.NhipTho;
        psl.CanNang = dto.CanNang;
        psl.TinhTrangHienTai = dto.TinhTrangHienTai.Trim();
        psl.KetLuan = ClinicalStatusMapper.ToConclusionText(conclusionType.Value);
        psl.LyDoKetLuan = string.IsNullOrWhiteSpace(dto.LyDoKetLuan) ? null : dto.LyDoKetLuan.Trim();

        // Xóa chỉ định cũ chưa tiêm (nếu cập nhật lại phiếu trước khi tiêm)
        if (!isNewSlip && psl.TbChiTietChiDinh.Count > 0)
        {
            _db.TbChiTietChiDinh.RemoveRange(psl.TbChiTietChiDinh);
            psl.TbChiTietChiDinh.Clear();
        }

        if (conclusionType == ScreeningConclusionType.Eligible)
        {
            psl.MaCoSoChuyenTuyen = null;
            psl.NgayHenTiemLai = null;
            psl.MaPhongTiemTiepNhan = string.IsNullOrWhiteSpace(dto.MaPhongTiemTiepNhan) ? null : dto.MaPhongTiemTiepNhan;

            var vaccineIds = dto.ChiDinhVacXins.Select(x => x.MaVacXin).ToList();
            var vaccines = await _db.TbDanhMucVacXin
                .Where(v => vaccineIds.Contains(v.MaVacXin) && v.TrangThai == "Hoạt động")
                .ToDictionaryAsync(v => v.MaVacXin);

            if (vaccines.Count != vaccineIds.Count)
                return ServiceResult<ScreeningDetailDto>.BadRequest("Có vắc-xin chỉ định không tồn tại hoặc đang ngừng hoạt động.");

            var idx = 0;
            foreach (var item in dto.ChiDinhVacXins)
            {
                var chiDinh = new TbChiTietChiDinh
                {
                    MaChiDinh = QrCodeHelper.GenerateShortCode("CD_", idx++),
                    MaPhieuSangLoc = psl.MaPhieuSangLoc,
                    MaVacXin = item.MaVacXin,
                    ThuTuMuiTiem = item.ThuTuMuiTiem,
                    LieuLuongChiDinh = item.LieuLuongChiDinh,
                    DonViChiDinh = item.DonViChiDinh.Trim(),
                    DuongTiemChiDinh = item.DuongTiemChiDinh.Trim(),
                    GhiChu = string.IsNullOrWhiteSpace(item.GhiChu) ? null : item.GhiChu.Trim(),
                    TrangThai = PrescriptionItemStatuses.WaitingInjection
                };
                _db.TbChiTietChiDinh.Add(chiDinh);
                psl.TbChiTietChiDinh.Add(chiDinh);
            }

            if (!string.IsNullOrWhiteSpace(psl.MaPhongTiemTiepNhan))
            {
                await SyncInvoiceAndQueueStatusAsync(hstc, psl, vaccines);
            }
            else
            {
                psl.TrangThai = ScreeningSlipStatuses.Confirmed;
                hstc.TrangThai = VaccinationRecordStatuses.WaitingScreening;
            }
        }
        else if (conclusionType == ScreeningConclusionType.Deferred)
        {
            psl.MaPhongTiemTiepNhan = null;
            psl.MaCoSoChuyenTuyen = null;
            psl.NgayHenTiemLai = dto.NgayHenTiemLai;
            psl.TrangThai = ScreeningSlipStatuses.Confirmed;
            hstc.TrangThai = VaccinationRecordStatuses.Deferred;

            await CancelUnpaidInvoiceIfAnyAsync(hstc.MaHoSoTiemChung, "Hủy do hoãn tiêm sau khám sàng lọc");

            if (dto.NgayHenTiemLai.HasValue && !string.IsNullOrWhiteSpace(dto.MaKhungGioHenLai))
            {
                await AddReAppointmentInternalAsync(
                    hstc,
                    dto.MaVacXinHenLai ?? hstc.MaLichHenNavigation.MaVacXin,
                    dto.NgayHenTiemLai.Value,
                    dto.MaKhungGioHenLai,
                    psl.LyDoKetLuan ?? "Hẹn tiêm lại sau khám sàng lọc");
            }
        }
        else
        {
            psl.MaPhongTiemTiepNhan = null;
            psl.NgayHenTiemLai = null;
            psl.MaCoSoChuyenTuyen = string.IsNullOrWhiteSpace(dto.MaCoSoChuyenTuyen) ? null : dto.MaCoSoChuyenTuyen;
            psl.TrangThai = ScreeningSlipStatuses.Confirmed;
            hstc.TrangThai = VaccinationRecordStatuses.Contraindicated;

            await CancelUnpaidInvoiceIfAnyAsync(hstc.MaHoSoTiemChung, "Hủy do chống chỉ định tiêm");
        }

        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        return await GetScreeningDetailAsync(hstc.MaHoSoTiemChung);
    }

    public async Task<ServiceResult<ScreeningDetailDto>> TransferToInjectionRoomAsync(string maNhanSu, TransferToInjectionRoomDto dto)
    {
        var staff = await ClinicalDataHelper.GetStaffContextAsync(_db, maNhanSu);
        if (staff == null)
            return ServiceResult<ScreeningDetailDto>.Unauthorized("Không xác định được nhân sự thực hiện.");

        if (string.IsNullOrWhiteSpace(dto.MaPhongTiemTiepNhan))
            return ServiceResult<ScreeningDetailDto>.BadRequest("Vui lòng chọn phòng tiêm tiếp nhận.");

        var hstc = await _db.TbHoSoTiemChung
            .Include(x => x.TbPhieuSangLoc).ThenInclude(p => p!.TbChiTietChiDinh)
            .FirstOrDefaultAsync(x => x.MaHoSoTiemChung == dto.MaHoSoTiemChung);

        if (hstc == null)
            return ServiceResult<ScreeningDetailDto>.NotFound("Không tìm thấy hồ sơ tiêm chủng.");

        var psl = hstc.TbPhieuSangLoc;
        if (psl == null || psl.KetLuan != ScreeningConclusions.Eligible || psl.TbChiTietChiDinh.Count == 0)
            return ServiceResult<ScreeningDetailDto>.BadRequest("Chỉ chuyển phòng tiêm cho hồ sơ đã kết luận Đủ điều kiện tiêm và có chỉ định vắc-xin.");

        var room = await _db.TbDanhMucPhongKham.AsNoTracking()
            .FirstOrDefaultAsync(r => r.MaPhong == dto.MaPhongTiemTiepNhan);
        if (room == null || room.PhanLoaiPhong != RoomTypes.Injection || room.TrangThai != "Hoạt động")
            return ServiceResult<ScreeningDetailDto>.BadRequest("Phòng tiêm tiếp nhận không hợp lệ hoặc đang tạm ngưng.");

        var vaccineIds = psl.TbChiTietChiDinh.Select(c => c.MaVacXin).Distinct().ToList();
        var vaccines = await _db.TbDanhMucVacXin
            .Where(v => vaccineIds.Contains(v.MaVacXin))
            .ToDictionaryAsync(v => v.MaVacXin);

        using var tx = await _db.Database.BeginTransactionAsync();
        psl.MaPhongTiemTiepNhan = dto.MaPhongTiemTiepNhan;
        await SyncInvoiceAndQueueStatusAsync(hstc, psl, vaccines);

        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        return await GetScreeningDetailAsync(hstc.MaHoSoTiemChung);
    }

    public async Task<ServiceResult<ScreeningDetailDto>> CreateDeferralAppointmentAsync(string maNhanSu, CreateDeferralAppointmentDto dto)
    {
        var staff = await ClinicalDataHelper.GetStaffContextAsync(_db, maNhanSu);
        if (staff == null)
            return ServiceResult<ScreeningDetailDto>.Unauthorized("Không xác định được thông tin bác sĩ.");

        if (dto.NgayHenTiemLai <= DateOnly.FromDateTime(DateTime.Today))
            return ServiceResult<ScreeningDetailDto>.BadRequest("Ngày hẹn tiêm lại phải lớn hơn ngày hiện tại.");

        var hstc = await _db.TbHoSoTiemChung
            .Include(x => x.MaLichHenNavigation)
            .Include(x => x.TbPhieuSangLoc)
            .FirstOrDefaultAsync(x => x.MaHoSoTiemChung == dto.MaHoSoTiemChung);

        if (hstc == null)
            return ServiceResult<ScreeningDetailDto>.NotFound("Không tìm thấy hồ sơ tiêm chủng.");

        if (hstc.TbPhieuSangLoc == null || hstc.TbPhieuSangLoc.KetLuan != ScreeningConclusions.Deferred)
            return ServiceResult<ScreeningDetailDto>.BadRequest("Chỉ lập phiếu hẹn tiêm lại cho hồ sơ có kết luận Hoãn tiêm.");

        var slotValid = await _db.TbDanhMucKhungGio.AsNoTracking()
            .AnyAsync(k => k.MaKhungGio == dto.MaKhungGio && k.TrangThai == "Hoạt động");
        if (!slotValid)
            return ServiceResult<ScreeningDetailDto>.BadRequest("Khung giờ hẹn không tồn tại hoặc đã ngừng hoạt động.");

        var vaccineValid = await _db.TbDanhMucVacXin.AsNoTracking()
            .AnyAsync(v => v.MaVacXin == dto.MaVacXinHenLai && v.TrangThai == "Hoạt động");
        if (!vaccineValid)
            return ServiceResult<ScreeningDetailDto>.BadRequest("Vắc-xin hẹn lại không hợp lệ.");

        using var tx = await _db.Database.BeginTransactionAsync();

        hstc.TrangThai = VaccinationRecordStatuses.Deferred;
        hstc.TbPhieuSangLoc.NgayHenTiemLai = dto.NgayHenTiemLai;
        hstc.TbPhieuSangLoc.LyDoKetLuan = dto.LyDoHoan.Trim();

        await AddReAppointmentInternalAsync(
            hstc,
            dto.MaVacXinHenLai,
            dto.NgayHenTiemLai,
            dto.MaKhungGio,
            dto.LyDoHoan.Trim());

        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        return await GetScreeningDetailAsync(hstc.MaHoSoTiemChung);
    }

    public async Task<ServiceResult<ScreeningPrintSlipDto>> GetPrintSlipAsync(string maHoSoTiemChung)
    {
        var hstc = await _db.TbHoSoTiemChung
            .AsNoTracking()
            .Include(x => x.MaLichHenNavigation).ThenInclude(l => l.MaHoSoTreNavigation).ThenInclude(t => t.MaKhachHangNavigation)
            .Include(x => x.MaPhongKhamNavigation).ThenInclude(p => p.MaCoSoNavigation)
            .Include(x => x.TbPhieuSangLoc).ThenInclude(p => p!.MaBacSiNavigation).ThenInclude(ns => ns.MaTaiKhoanNavigation)
            .Include(x => x.TbPhieuSangLoc).ThenInclude(p => p!.MaPhongTiemTiepNhanNavigation)
            .Include(x => x.TbPhieuSangLoc).ThenInclude(p => p!.TbChiTietChiDinh).ThenInclude(c => c.MaVacXinNavigation)
            .FirstOrDefaultAsync(x => x.MaHoSoTiemChung == maHoSoTiemChung);

        if (hstc == null)
            return ServiceResult<ScreeningPrintSlipDto>.NotFound("Không tìm thấy hồ sơ tiêm chủng.");

        var psl = hstc.TbPhieuSangLoc;
        if (psl == null)
            return ServiceResult<ScreeningPrintSlipDto>.BadRequest("Hồ sơ chưa có kết quả khám sàng lọc để in phiếu.");

        if (psl.KetLuan == ScreeningConclusions.Contraindicated)
            return ServiceResult<ScreeningPrintSlipDto>.BadRequest("Kết luận Chống chỉ định không thuộc phạm vi in Phiếu chỉ định tiêm hoặc Phiếu hẹn tiêm lại.");

        var formType = psl.KetLuan == ScreeningConclusions.Eligible
            ? PrintFormType.InjectionReferralSlip
            : PrintFormType.DeferralAppointmentSlip;

        var tre = hstc.MaLichHenNavigation.MaHoSoTreNavigation;
        var ph = tre.MaKhachHangNavigation;

        var dto = new ScreeningPrintSlipDto
        {
            FormType = formType,
            TieuDePhieu = formType == PrintFormType.InjectionReferralSlip
                ? "PHIẾU CHỈ ĐỊNH TIÊM CHỦNG"
                : "PHIẾU HẸN TIÊM LẠI (HOÃN TIÊM)",
            MaPhieuSangLoc = psl.MaPhieuSangLoc,
            MaHoSoTiemChung = hstc.MaHoSoTiemChung,
            SoThuTu = hstc.SoThuTu,
            ThoiGianKham = psl.ThoiGianKham,
            TenCoSo = hstc.MaPhongKhamNavigation.MaCoSoNavigation.TenCoSo,
            DiaChiCoSo = hstc.MaPhongKhamNavigation.MaCoSoNavigation.DiaChi,
            TenPhongKham = hstc.MaPhongKhamNavigation.TenPhong,
            TenPhongTiemTiepNhan = psl.MaPhongTiemTiepNhanNavigation?.TenPhong,
            TenBacSiKham = psl.MaBacSiNavigation.MaTaiKhoanNavigation.HoTen,
            TenTre = tre.HoTen,
            NgaySinhTre = tre.NgaySinh,
            GioiTinhTre = tre.GioiTinh,
            MaDinhDanhTre = tre.MaDinhDanh,
            TenPhuHuynh = ph.HoTen,
            SdtPhuHuynh = ph.Sdt,
            NhietDo = psl.NhietDo,
            Mach = psl.Mach,
            HuyetAp = psl.HuyetAp,
            NhipTho = psl.NhipTho,
            CanNang = psl.CanNang,
            TinhTrangHienTai = psl.TinhTrangHienTai,
            KetLuan = psl.KetLuan,
            LyDoKetLuan = psl.LyDoKetLuan,
            NgayHenTiemLai = psl.NgayHenTiemLai,
            TrangThaiThanhToan = await ClinicalDataHelper.GetPaymentStatusLabelAsync(_db, hstc.MaHoSoTiemChung),
            ChiDinhs = psl.TbChiTietChiDinh.Select(c => new PrescriptionItemDto
            {
                MaChiDinh = c.MaChiDinh,
                MaVacXin = c.MaVacXin,
                TenVacXin = c.MaVacXinNavigation.TenVacXin,
                NhomChuongTrinh = c.MaVacXinNavigation.NhomChuongTrinh,
                DonGia = c.MaVacXinNavigation.DonGia,
                ThuTuMuiTiem = c.ThuTuMuiTiem,
                LieuLuongChiDinh = c.LieuLuongChiDinh,
                DonViChiDinh = c.DonViChiDinh,
                DuongTiemChiDinh = c.DuongTiemChiDinh,
                GhiChu = c.GhiChu,
                TrangThai = c.TrangThai
            }).ToList()
        };

        return ServiceResult<ScreeningPrintSlipDto>.Ok(dto);
    }

    public async Task<List<RoomOptionDto>> GetRoomsByTypeAsync(string phanLoaiPhong, string? maCoSo = null)
    {
        var query = _db.TbDanhMucPhongKham
            .AsNoTracking()
            .Include(x => x.MaCoSoNavigation)
            .Where(x => x.TrangThai == "Hoạt động" && x.PhanLoaiPhong == phanLoaiPhong);

        if (!string.IsNullOrWhiteSpace(maCoSo))
            query = query.Where(x => x.MaCoSo == maCoSo);

        return await query
            .OrderBy(x => x.MaCoSo)
            .ThenBy(x => x.TenPhong)
            .Select(x => new RoomOptionDto
            {
                MaPhong = x.MaPhong,
                MaCoSo = x.MaCoSo,
                TenPhong = x.TenPhong,
                PhanLoaiPhong = x.PhanLoaiPhong,
                TenCoSo = x.MaCoSoNavigation.TenCoSo
            })
            .ToListAsync();
    }

    public async Task<List<VaccineOptionDto>> GetActiveVaccinesAsync() =>
        await _db.TbDanhMucVacXin
            .AsNoTracking()
            .Where(v => v.TrangThai == "Hoạt động")
            .OrderBy(v => v.TenVacXin)
            .Select(v => new VaccineOptionDto
            {
                MaVacXin = v.MaVacXin,
                TenVacXin = v.TenVacXin,
                NhomChuongTrinh = v.NhomChuongTrinh,
                ViTriTiem = v.ViTriTiem,
                SoMuiCoBan = v.SoMuiCoBan,
                DonGia = v.DonGia
            })
            .ToListAsync();

    public async Task<List<FacilityOptionDto>> GetFacilitiesAsync() =>
        await _db.TbCoSoYte
            .AsNoTracking()
            .OrderBy(c => c.TenCoSo)
            .Select(c => new FacilityOptionDto
            {
                MaCoSo = c.MaCoSo,
                TenCoSo = c.TenCoSo,
                LoaiCoSo = c.LoaiCoSo,
                DiaChi = c.DiaChi
            })
            .ToListAsync();

    public async Task<List<TimeSlotOptionDto>> GetActiveTimeSlotsAsync() =>
        await _db.TbDanhMucKhungGio
            .AsNoTracking()
            .Where(k => k.TrangThai == "Hoạt động")
            .OrderBy(k => k.GioBatDau)
            .Select(k => new TimeSlotOptionDto
            {
                MaKhungGio = k.MaKhungGio,
                DisplayName = $"{k.CaLam} ({k.GioBatDau:HH\\:mm} - {k.GioKetThuc:HH\\:mm})"
            })
            .ToListAsync();

    private async Task SyncInvoiceAndQueueStatusAsync(
        TbHoSoTiemChung hstc,
        TbPhieuSangLoc psl,
        Dictionary<string, TbDanhMucVacXin> vaccines)
    {
        var activeInvoices = await _db.TbHoaDonThanhToan
            .Include(i => i.TbChiTietHoaDon)
            .Where(i => i.MaHoSoTiemChung == hstc.MaHoSoTiemChung && i.TrangThai != InvoiceStatuses.Cancelled)
            .ToListAsync();

        var settledInvoice = activeInvoices.FirstOrDefault(i =>
            i.TrangThai is InvoiceStatuses.Paid or InvoiceStatuses.Free);

        var totalAmount = psl.TbChiTietChiDinh.Sum(c => vaccines[c.MaVacXin].DonGia);

        if (settledInvoice != null && (totalAmount == 0 || settledInvoice.TrangThai == InvoiceStatuses.Paid))
        {
            hstc.TrangThai = VaccinationRecordStatuses.WaitingInjection;
            psl.TrangThai = ScreeningSlipStatuses.WaitingInjection;
            return;
        }

        // Hủy hóa đơn chưa thu cũ (nếu có) để đồng bộ đúng danh sách vắc-xin mới chỉ định
        foreach (var unpaid in activeInvoices.Where(i => i.TrangThai == InvoiceStatuses.Unpaid))
        {
            unpaid.TrangThai = InvoiceStatuses.Cancelled;
            unpaid.NoiDungDoiChieu = "Cập nhật lại theo chỉ định khám sàng lọc mới";
        }

        var isFree = totalAmount <= 0;
        var newInvoice = new TbHoaDonThanhToan
        {
            MaHoaDon = QrCodeHelper.GenerateShortCode("HD_"),
            MaHoSoTiemChung = hstc.MaHoSoTiemChung,
            MaNguoiXacNhan = isFree ? psl.MaBacSi : null,
            SoThucNhan = 0,
            DaDoiChieu = isFree,
            NoiDungDoiChieu = isFree
                ? "Vắc-xin miễn phí chương trình TCMR"
                : "Chờ phụ huynh thanh toán tại quầy Lễ tân",
            TrangThai = isFree ? InvoiceStatuses.Free : InvoiceStatuses.Unpaid,
            ThoiDiemXacNhan = isFree ? DateTime.Now : null,
            NgayTao = DateTime.Now
        };
        _db.TbHoaDonThanhToan.Add(newInvoice);

        var idx = 0;
        foreach (var item in psl.TbChiTietChiDinh)
        {
            var vx = vaccines[item.MaVacXin];
            _db.TbChiTietHoaDon.Add(new TbChiTietHoaDon
            {
                MaChiTietHd = QrCodeHelper.GenerateShortCode("CTHD_", idx++),
                MaHoaDon = newInvoice.MaHoaDon,
                MaVacXin = item.MaVacXin,
                DonGia = vx.DonGia,
                SoLuong = 1,
                GhiChu = vx.DonGia <= 0 ? "Miễn phí TCMR" : $"Chỉ định mũi {item.ThuTuMuiTiem}"
            });
        }

        if (isFree)
        {
            hstc.TrangThai = VaccinationRecordStatuses.WaitingInjection;
            psl.TrangThai = ScreeningSlipStatuses.WaitingInjection;
        }
        else
        {
            hstc.TrangThai = VaccinationRecordStatuses.WaitingPayment;
            psl.TrangThai = ScreeningSlipStatuses.WaitingPayment;
        }
    }

    private async Task CancelUnpaidInvoiceIfAnyAsync(string maHoSoTiemChung, string reason)
    {
        var unpaidInvoices = await _db.TbHoaDonThanhToan
            .Where(i => i.MaHoSoTiemChung == maHoSoTiemChung && i.TrangThai == InvoiceStatuses.Unpaid)
            .ToListAsync();

        foreach (var inv in unpaidInvoices)
        {
            inv.TrangThai = InvoiceStatuses.Cancelled;
            inv.NoiDungDoiChieu = reason;
        }
    }

    private async Task AddReAppointmentInternalAsync(
        TbHoSoTiemChung hstc,
        string maVacXin,
        DateOnly ngayHenLai,
        string maKhungGio,
        string ghiChu)
    {
        // Tránh tạo trùng lịch hẹn tiêm lại cùng ngày và cùng vắc-xin
        var existed = await _db.TbLichHen.AnyAsync(l =>
            l.MaHoSoTre == hstc.MaLichHenNavigation.MaHoSoTre &&
            l.NgayHen == ngayHenLai &&
            l.MaVacXin == maVacXin &&
            l.TrangThai != AppointmentStatuses.Cancelled);

        if (existed)
            return;

        _db.TbLichHen.Add(new TbLichHen
        {
            MaLichHen = QrCodeHelper.GenerateShortCode("LH_"),
            MaHoSoTre = hstc.MaLichHenNavigation.MaHoSoTre,
            MaPhong = hstc.MaPhongKham,
            MaVacXin = maVacXin,
            NgayHen = ngayHenLai,
            MaKhungGio = maKhungGio,
            NoiDungKhaiBaoSucKhoe = ghiChu,
            KenhDat = AppointmentChannels.ReAppointment,
            TrangThai = AppointmentStatuses.Booked,
            NgayTao = DateTime.Now
        });
    }

    private async Task<ChildClinicalHistoryDto> BuildChildHistoryDtoAsync(TbHoSoTre tre)
    {
        var pastInjections = await _db.TbThucHienTiem
            .AsNoTracking()
            .Include(t => t.MaChiDinhNavigation).ThenInclude(c => c.MaVacXinNavigation)
            .Include(t => t.MaChiDinhNavigation).ThenInclude(c => c.MaPhieuSangLocNavigation).ThenInclude(p => p.MaHoSoTiemChungNavigation)
            .Include(t => t.MaLoCoSoNavigation).ThenInclude(l => l.MaCoSoNavigation)
            .Include(t => t.MaBacSiTiemNavigation).ThenInclude(ns => ns.MaTaiKhoanNavigation)
            .Include(t => t.TbGiayChungNhanTiemChung)
            .Where(t => t.MaChiDinhNavigation.MaPhieuSangLocNavigation.MaHoSoTiemChungNavigation.MaLichHenNavigation.MaHoSoTre == tre.MaHoSoTre)
            .OrderByDescending(t => t.ThoiDiemTiem)
            .ToListAsync();

        var pastScreenings = await _db.TbPhieuSangLoc
            .AsNoTracking()
            .Include(p => p.MaBacSiNavigation).ThenInclude(ns => ns.MaTaiKhoanNavigation)
            .Include(p => p.MaHoSoTiemChungNavigation).ThenInclude(h => h.MaLichHenNavigation)
            .Where(p => p.MaHoSoTiemChungNavigation.MaLichHenNavigation.MaHoSoTre == tre.MaHoSoTre)
            .OrderByDescending(p => p.ThoiGianKham)
            .Take(10)
            .ToListAsync();

        var pastReactions = await _db.TbChiTietTheoDoiSauTiem
            .AsNoTracking()
            .Include(d => d.MaHoSoTheoDoiNavigation).ThenInclude(td => td.MaHoSoTiemChungNavigation).ThenInclude(h => h.MaLichHenNavigation)
            .Where(d => d.MaHoSoTheoDoiNavigation.MaHoSoTiemChungNavigation.MaLichHenNavigation.MaHoSoTre == tre.MaHoSoTre &&
                        d.TinhTrang == PostReactionStatuses.Abnormal)
            .OrderByDescending(d => d.ThoiDiemDanhGia)
            .ToListAsync();

        return new ChildClinicalHistoryDto
        {
            MaHoSoTre = tre.MaHoSoTre,
            MaDinhDanh = tre.MaDinhDanh,
            HoTen = tre.HoTen,
            NgaySinh = tre.NgaySinh,
            GioiTinh = tre.GioiTinh,
            TienSuDiUng = tre.TienSuDiUng,
            TrangThai = tre.TrangThai,
            TenPhuHuynh = tre.MaKhachHangNavigation.HoTen,
            QuanHeVoiTre = tre.QuanHeVoiTre,
            SdtPhuHuynh = tre.MaKhachHangNavigation.Sdt,
            DiaChi = tre.MaKhachHangNavigation.DiaChi,
            MuiDaTiem = pastInjections.Select(t => new PastInjectionItemDto
            {
                MaThucHienTiem = t.MaThucHienTiem,
                ThoiDiemTiem = t.ThoiDiemTiem,
                MaVacXin = t.MaChiDinhNavigation.MaVacXin,
                TenVacXin = t.MaChiDinhNavigation.MaVacXinNavigation.TenVacXin,
                ThuTuMuiTiem = t.MaChiDinhNavigation.ThuTuMuiTiem,
                SoLoVacXin = t.MaLoCoSoNavigation.SoLoVacXin,
                ViTriTiem = t.ViTriTiem,
                TenCoSo = t.MaLoCoSoNavigation.MaCoSoNavigation.TenCoSo,
                TenBacSiTiem = t.MaBacSiTiemNavigation.MaTaiKhoanNavigation.HoTen,
                SoGcn = t.TbGiayChungNhanTiemChung
                    .FirstOrDefault(g => g.TrangThai == CertificateStatuses.Active)?.SoGcn
            }).ToList(),
            LichSuSangLoc = pastScreenings.Select(p => new PastScreeningItemDto
            {
                MaPhieuSangLoc = p.MaPhieuSangLoc,
                ThoiGianKham = p.ThoiGianKham,
                NhietDo = p.NhietDo,
                CanNang = p.CanNang,
                TinhTrangHienTai = p.TinhTrangHienTai,
                KetLuan = p.KetLuan,
                LyDoKetLuan = p.LyDoKetLuan,
                TenBacSi = p.MaBacSiNavigation.MaTaiKhoanNavigation.HoTen
            }).ToList(),
            PhanUngSauTiem = pastReactions.Select(r => new PastReactionItemDto
            {
                MaDanhGia = r.MaDanhGia,
                ThoiDiemDanhGia = r.ThoiDiemDanhGia,
                NhietDoSauTiem = r.NhietDoSauTiem,
                TinhTrang = r.TinhTrang,
                MucDoPhanUng = r.MucDoPhanUng,
                DauHieuToanThan = r.DauHieuToanThan,
                BienPhapXuTri = r.BienPhapXuTri
            }).ToList()
        };
    }

    private static ScreeningQueueItemDto MapQueueItem(TbHoSoTiemChung x)
    {
        var lh = x.MaLichHenNavigation;
        var tre = lh.MaHoSoTreNavigation;
        var ph = tre.MaKhachHangNavigation;

        return new ScreeningQueueItemDto
        {
            MaHoSoTiemChung = x.MaHoSoTiemChung,
            MaLichHen = x.MaLichHen,
            SoThuTu = x.SoThuTu,
            ThoiDiemTiepNhan = x.ThoiDiemTiepNhan,
            TrangThai = x.TrangThai,
            MaHoSoTre = tre.MaHoSoTre,
            TenTre = tre.HoTen,
            NgaySinhTre = tre.NgaySinh,
            GioiTinhTre = tre.GioiTinh,
            TienSuDiUng = tre.TienSuDiUng,
            TenPhuHuynh = ph.HoTen,
            SdtPhuHuynh = ph.Sdt,
            MaVacXinDangKy = lh.MaVacXin,
            TenVacXinDangKy = lh.MaVacXinNavigation.TenVacXin,
            MaPhongKham = x.MaPhongKham,
            TenPhongKham = x.MaPhongKhamNavigation.TenPhong,
            MaCoSo = x.MaPhongKhamNavigation.MaCoSo,
            TenCoSo = x.MaPhongKhamNavigation.MaCoSoNavigation.TenCoSo,
            NoiDungKhaiBaoSucKhoe = lh.NoiDungKhaiBaoSucKhoe,
            DaCoPhieuSangLoc = x.TbPhieuSangLoc != null,
            KetLuan = x.TbPhieuSangLoc?.KetLuan
        };
    }
}
