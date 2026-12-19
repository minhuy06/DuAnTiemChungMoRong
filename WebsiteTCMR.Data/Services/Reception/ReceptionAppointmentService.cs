using Microsoft.EntityFrameworkCore;
using WebsiteTCMR.Data.Context;
using WebsiteTCMR.Data.Entities;
using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.DTOs.Appointments;
using WebsiteTCMR.Shared.DTOs.Reception;

namespace WebsiteTCMR.Data.Services.Reception;

public class ReceptionAppointmentService : IReceptionAppointmentService
{
    private const string StatusBooked = "Đã đặt";
    private const string StatusConfirmed = "Đã xác nhận";
    private const string StatusReceived = "Đã tiếp nhận";
    private const string StatusCancelled = "Đã hủy";
    private const string ChannelCounter = "Tại quầy";
    private const string RoomTypeScreening = "Khám sàng lọc";
    private const string ActiveStatus = "Hoạt động";

    private readonly AppDbContext _db;

    public ReceptionAppointmentService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<ReceptionAppointmentListItemDto>> GetAppointmentsAsync(
        DateOnly? ngayHen, string? trangThai, string? keyword)
    {
        var query = _db.TbLichHen
            .AsNoTracking()
            .Include(x => x.MaHoSoTreNavigation).ThenInclude(t => t.MaKhachHangNavigation)
            .Include(x => x.MaVacXinNavigation)
            .Include(x => x.MaKhungGioNavigation)
            .Include(x => x.MaPhongNavigation).ThenInclude(p => p.MaCoSoNavigation)
            .Include(x => x.TbHoSoTiemChung)
            .AsQueryable();

        if (ngayHen.HasValue)
            query = query.Where(x => x.NgayHen == ngayHen.Value);

        if (!string.IsNullOrWhiteSpace(trangThai))
            query = query.Where(x => x.TrangThai == trangThai);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            query = query.Where(x =>
                x.MaLichHen.Contains(kw) ||
                x.MaHoSoTreNavigation.HoTen.Contains(kw) ||
                x.MaHoSoTreNavigation.MaKhachHangNavigation.HoTen.Contains(kw) ||
                x.MaHoSoTreNavigation.MaKhachHangNavigation.Sdt.Contains(kw) ||
                x.MaHoSoTreNavigation.MaKhachHangNavigation.SoCccd.Contains(kw) ||
                x.MaVacXinNavigation.TenVacXin.Contains(kw));
        }

        var list = await query
            .OrderByDescending(x => x.NgayHen)
            .ThenBy(x => x.MaKhungGio)
            .ThenByDescending(x => x.NgayTao)
            .ToListAsync();

        return list.Select(MapToListItem).ToList();
    }

    public async Task<ServiceResult<List<ParentLookupDto>>> SearchParentsAsync(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword) || keyword.Trim().Length < 3)
            return ServiceResult<List<ParentLookupDto>>.BadRequest("Nhập ít nhất 3 ký tự (SĐT, CCCD hoặc mã khách hàng).");

        var kw = keyword.Trim();
        var parents = await _db.TbKhachHangPhuHuynh
            .AsNoTracking()
            .Include(x => x.TbHoSoTre)
            .Where(x =>
                x.MaKhachHang.Contains(kw) ||
                x.Sdt.Contains(kw) ||
                x.SoCccd.Contains(kw) ||
                x.HoTen.Contains(kw))
            .OrderBy(x => x.HoTen)
            .Take(20)
            .ToListAsync();

        var result = parents.Select(p => new ParentLookupDto
        {
            MaKhachHang = p.MaKhachHang,
            HoTen = p.HoTen,
            Sdt = p.Sdt,
            SoCCCD = p.SoCccd,
            Children = p.TbHoSoTre
                .OrderBy(c => c.HoTen)
                .Select(c => new ChildLookupDto
                {
                    MaHoSoTre = c.MaHoSoTre,
                    HoTen = c.HoTen,
                    NgaySinh = c.NgaySinh,
                    GioiTinh = c.GioiTinh
                }).ToList()
        }).ToList();

        return ServiceResult<List<ParentLookupDto>>.Ok(result);
    }

    public async Task<ServiceResult<List<VaccineOptionDto>>> GetVaccinesAsync()
    {
        var list = await _db.TbDanhMucVacXin
            .AsNoTracking()
            .Where(x => x.TrangThai == ActiveStatus)
            .OrderBy(x => x.TenVacXin)
            .Select(x => new VaccineOptionDto
            {
                MaVacXin = x.MaVacXin,
                TenVacXin = x.TenVacXin,
                NhomChuongTrinh = x.NhomChuongTrinh,
                DoTuoiChiDinh = x.DoTuoiChiDinh,
                DonGia = x.DonGia
            })
            .ToListAsync();

        return ServiceResult<List<VaccineOptionDto>>.Ok(list);
    }

    public async Task<ServiceResult<List<SlotOptionDto>>> GetSlotsAsync(DateTime ngayHen, bool relaxLockDays = true)
    {
        var date = DateOnly.FromDateTime(ngayHen);
        var today = DateOnly.FromDateTime(DateTime.Today);
        if (date < today)
            return ServiceResult<List<SlotOptionDto>>.BadRequest("Ngày hẹn không được nhỏ hơn ngày hiện tại.");

        var dayLabel = GetVietnameseDayLabel(date);
        var slots = await _db.TbDanhMucKhungGio
            .AsNoTracking()
            .Where(x => x.TrangThai == ActiveStatus)
            .OrderBy(x => x.GioBatDau)
            .ToListAsync();

        var result = slots
            .Where(x => IsDayAllowed(x.NgayApDung, dayLabel))
            .Where(x => relaxLockDays || date >= today.AddDays(x.KhoaDatLich))
            .Select(x => new SlotOptionDto
            {
                MaKhungGio = x.MaKhungGio,
                CaLam = x.CaLam,
                GioBatDau = x.GioBatDau.ToString("HH:mm"),
                GioKetThuc = x.GioKetThuc.ToString("HH:mm"),
                TenHienThi = $"{x.CaLam} {x.GioBatDau:HH:mm} - {x.GioKetThuc:HH:mm}",
                SoCaToiDa = x.SoCaToiDa,
                KhoaDatLich = x.KhoaDatLich
            })
            .ToList();

        return ServiceResult<List<SlotOptionDto>>.Ok(result);
    }

    public async Task<ServiceResult<List<FacilityOptionDto>>> GetFacilitiesAsync(DateTime ngayHen, string maKhungGio)
    {
        if (string.IsNullOrWhiteSpace(maKhungGio))
            return ServiceResult<List<FacilityOptionDto>>.BadRequest("Vui lòng chọn khung giờ trước.");

        var date = DateOnly.FromDateTime(ngayHen);
        var facilities = await _db.TbCoSoYte
            .AsNoTracking()
            .Include(x => x.TbDanhMucPhongKham)
            .OrderBy(x => x.TenCoSo)
            .ToListAsync();

        var rooms = facilities
            .SelectMany(f => f.TbDanhMucPhongKham
                .Where(p => p.TrangThai == ActiveStatus && p.PhanLoaiPhong == RoomTypeScreening)
                .Select(p => new { f.MaCoSo, Room = p }))
            .ToList();

        var counts = await GetRoomBookingCountsAsync(date, maKhungGio, rooms.Select(r => r.Room.MaPhong).ToList(), null);

        var result = facilities
            .Where(f => rooms.Any(r => r.MaCoSo == f.MaCoSo))
            .Select(f =>
            {
                var facilityRooms = rooms.Where(r => r.MaCoSo == f.MaCoSo).Select(r => r.Room).ToList();
                return new FacilityOptionDto
                {
                    MaCoSo = f.MaCoSo,
                    TenCoSo = f.TenCoSo,
                    DiaChi = f.DiaChi,
                    SDT = f.Sdt,
                    ConPhongTrong = facilityRooms.Any(r => counts.GetValueOrDefault(r.MaPhong) < r.SucChuaMoiCa)
                };
            })
            .ToList();

        return ServiceResult<List<FacilityOptionDto>>.Ok(result);
    }

    public async Task<ServiceResult<ReceptionAppointmentListItemDto>> GetByIdAsync(string maLichHen)
    {
        var entity = await LoadAppointmentAsync(maLichHen);
        if (entity == null)
            return ServiceResult<ReceptionAppointmentListItemDto>.NotFound("Không tìm thấy lịch hẹn.");

        return ServiceResult<ReceptionAppointmentListItemDto>.Ok(MapToListItem(entity));
    }

    public async Task<ServiceResult<ReceptionAppointmentListItemDto>> CreateAtCounterAsync(CreateCounterAppointmentDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.MaHoSoTre) ||
            string.IsNullOrWhiteSpace(dto.MaVacXin) ||
            string.IsNullOrWhiteSpace(dto.MaKhungGio) ||
            string.IsNullOrWhiteSpace(dto.MaCoSo))
        {
            return ServiceResult<ReceptionAppointmentListItemDto>.BadRequest("Vui lòng chọn đủ trẻ, vắc-xin, khung giờ và cơ sở.");
        }

        var child = await _db.TbHoSoTre
            .Include(x => x.MaKhachHangNavigation)
            .FirstOrDefaultAsync(x => x.MaHoSoTre == dto.MaHoSoTre);
        if (child == null)
            return ServiceResult<ReceptionAppointmentListItemDto>.BadRequest("Hồ sơ trẻ không hợp lệ.");

        var vaccine = await _db.TbDanhMucVacXin.AsNoTracking()
            .FirstOrDefaultAsync(x => x.MaVacXin == dto.MaVacXin && x.TrangThai == ActiveStatus);
        if (vaccine == null)
            return ServiceResult<ReceptionAppointmentListItemDto>.BadRequest("Vắc-xin không hợp lệ hoặc đã tạm ngưng.");

        var date = DateOnly.FromDateTime(dto.NgayHen);
        var today = DateOnly.FromDateTime(DateTime.Today);
        if (date < today)
            return ServiceResult<ReceptionAppointmentListItemDto>.BadRequest("Ngày hẹn không được nhỏ hơn ngày hiện tại.");

        var slot = await _db.TbDanhMucKhungGio.AsNoTracking()
            .FirstOrDefaultAsync(x => x.MaKhungGio == dto.MaKhungGio && x.TrangThai == ActiveStatus);
        if (slot == null)
            return ServiceResult<ReceptionAppointmentListItemDto>.BadRequest("Khung giờ không hợp lệ.");

        var dayLabel = GetVietnameseDayLabel(date);
        if (!IsDayAllowed(slot.NgayApDung, dayLabel))
            return ServiceResult<ReceptionAppointmentListItemDto>.BadRequest($"Khung giờ này không áp dụng vào {dayLabel}.");

        var hasActiveSameDay = await _db.TbLichHen.AnyAsync(x =>
            x.MaHoSoTre == dto.MaHoSoTre &&
            x.NgayHen == date &&
            x.TrangThai != StatusCancelled);
        if (hasActiveSameDay)
            return ServiceResult<ReceptionAppointmentListItemDto>.Conflict("Trẻ đã có lịch hẹn khác trong ngày này.");

        var assignedRoom = await TryAssignRoomAsync(dto.MaCoSo, date, dto.MaKhungGio, null);
        if (assignedRoom == null)
        {
            return ServiceResult<ReceptionAppointmentListItemDto>.Conflict(
                "Không còn phòng trống tại cơ sở này cho khung giờ đã chọn. Vui lòng chọn cơ sở/khung giờ khác hoặc xếp phòng thủ công sau.");
        }

        var facilityRoomIds = await _db.TbDanhMucPhongKham
            .AsNoTracking()
            .Where(p => p.MaCoSo == dto.MaCoSo && p.PhanLoaiPhong == RoomTypeScreening)
            .Select(p => p.MaPhong)
            .ToListAsync();

        var facilityBooked = await _db.TbLichHen.CountAsync(x =>
            x.NgayHen == date &&
            x.MaKhungGio == dto.MaKhungGio &&
            facilityRoomIds.Contains(x.MaPhong) &&
            x.TrangThai != StatusCancelled);

        if (facilityBooked >= slot.SoCaToiDa)
            return ServiceResult<ReceptionAppointmentListItemDto>.Conflict("Khung giờ tại cơ sở này đã đủ số ca.");

        var health = string.IsNullOrWhiteSpace(dto.NoiDungKhaiBaoSucKhoe) ? null : dto.NoiDungKhaiBaoSucKhoe.Trim();
        if (health != null && health.Length > 500)
            return ServiceResult<ReceptionAppointmentListItemDto>.BadRequest("Khai báo sức khỏe tối đa 500 ký tự.");

        var entity = new TbLichHen
        {
            MaLichHen = $"LH_{DateTime.UtcNow:yyMMddHHmmssfff}",
            MaHoSoTre = dto.MaHoSoTre.Trim(),
            MaVacXin = dto.MaVacXin.Trim(),
            MaPhong = assignedRoom.MaPhong,
            NgayHen = date,
            MaKhungGio = dto.MaKhungGio.Trim(),
            NoiDungKhaiBaoSucKhoe = health,
            KenhDat = ChannelCounter,
            TrangThai = StatusConfirmed,
            NgayTao = DateTime.Now
        };

        _db.TbLichHen.Add(entity);
        await _db.SaveChangesAsync();

        var created = await LoadAppointmentAsync(entity.MaLichHen);
        return ServiceResult<ReceptionAppointmentListItemDto>.Ok(MapToListItem(created!), "Tạo lịch hẹn tại quầy thành công.");
    }

    public async Task<ServiceResult<ReceptionAppointmentListItemDto>> UpdateAtCounterAsync(UpdateCounterAppointmentDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.MaLichHen) ||
            string.IsNullOrWhiteSpace(dto.MaHoSoTre) ||
            string.IsNullOrWhiteSpace(dto.MaVacXin) ||
            string.IsNullOrWhiteSpace(dto.MaKhungGio) ||
            string.IsNullOrWhiteSpace(dto.MaCoSo))
        {
            return ServiceResult<ReceptionAppointmentListItemDto>.BadRequest("Vui lòng chọn đủ trẻ, vắc-xin, khung giờ và cơ sở.");
        }

        var entity = await _db.TbLichHen
            .Include(x => x.MaHoSoTreNavigation).ThenInclude(t => t.MaKhachHangNavigation)
            .Include(x => x.MaVacXinNavigation)
            .Include(x => x.MaKhungGioNavigation)
            .Include(x => x.MaPhongNavigation).ThenInclude(p => p.MaCoSoNavigation)
            .Include(x => x.TbHoSoTiemChung)
            .FirstOrDefaultAsync(x => x.MaLichHen == dto.MaLichHen);

        if (entity == null)
            return ServiceResult<ReceptionAppointmentListItemDto>.NotFound("Không tìm thấy lịch hẹn.");

        if (entity.TrangThai is not (StatusBooked or StatusConfirmed) || entity.TbHoSoTiemChung != null)
            return ServiceResult<ReceptionAppointmentListItemDto>.BadRequest($"Không thể sửa lịch ở trạng thái \"{entity.TrangThai}\".");

        var child = await _db.TbHoSoTre
            .Include(x => x.MaKhachHangNavigation)
            .FirstOrDefaultAsync(x => x.MaHoSoTre == dto.MaHoSoTre);
        if (child == null)
            return ServiceResult<ReceptionAppointmentListItemDto>.BadRequest("Hồ sơ trẻ không hợp lệ.");

        var vaccine = await _db.TbDanhMucVacXin.AsNoTracking()
            .FirstOrDefaultAsync(x => x.MaVacXin == dto.MaVacXin && x.TrangThai == ActiveStatus);
        if (vaccine == null)
            return ServiceResult<ReceptionAppointmentListItemDto>.BadRequest("Vắc-xin không hợp lệ hoặc đã tạm ngưng.");

        var date = DateOnly.FromDateTime(dto.NgayHen);
        var today = DateOnly.FromDateTime(DateTime.Today);
        if (date < today)
            return ServiceResult<ReceptionAppointmentListItemDto>.BadRequest("Ngày hẹn không được nhỏ hơn ngày hiện tại.");

        var slot = await _db.TbDanhMucKhungGio.AsNoTracking()
            .FirstOrDefaultAsync(x => x.MaKhungGio == dto.MaKhungGio && x.TrangThai == ActiveStatus);
        if (slot == null)
            return ServiceResult<ReceptionAppointmentListItemDto>.BadRequest("Khung giờ không hợp lệ.");

        var dayLabel = GetVietnameseDayLabel(date);
        if (!IsDayAllowed(slot.NgayApDung, dayLabel))
            return ServiceResult<ReceptionAppointmentListItemDto>.BadRequest($"Khung giờ này không áp dụng vào {dayLabel}.");

        var hasActiveSameDay = await _db.TbLichHen.AnyAsync(x =>
            x.MaLichHen != dto.MaLichHen &&
            x.MaHoSoTre == dto.MaHoSoTre &&
            x.NgayHen == date &&
            x.TrangThai != StatusCancelled);
        if (hasActiveSameDay)
            return ServiceResult<ReceptionAppointmentListItemDto>.Conflict("Trẻ đã có lịch hẹn khác trong ngày này.");

        var scheduleChanged =
            entity.NgayHen != date ||
            entity.MaKhungGio != dto.MaKhungGio.Trim() ||
            (entity.MaPhongNavigation?.MaCoSo ?? string.Empty) != dto.MaCoSo.Trim();

        var maPhong = entity.MaPhong;
        if (scheduleChanged)
        {
            var assignedRoom = await TryAssignRoomAsync(dto.MaCoSo, date, dto.MaKhungGio, dto.MaLichHen);
            if (assignedRoom == null)
            {
                return ServiceResult<ReceptionAppointmentListItemDto>.Conflict(
                    "Không còn phòng trống tại cơ sở này cho khung giờ đã chọn.");
            }

            var facilityRoomIds = await _db.TbDanhMucPhongKham
                .AsNoTracking()
                .Where(p => p.MaCoSo == dto.MaCoSo && p.PhanLoaiPhong == RoomTypeScreening)
                .Select(p => p.MaPhong)
                .ToListAsync();

            var facilityBooked = await _db.TbLichHen.CountAsync(x =>
                x.MaLichHen != dto.MaLichHen &&
                x.NgayHen == date &&
                x.MaKhungGio == dto.MaKhungGio &&
                facilityRoomIds.Contains(x.MaPhong) &&
                x.TrangThai != StatusCancelled);

            if (facilityBooked >= slot.SoCaToiDa)
                return ServiceResult<ReceptionAppointmentListItemDto>.Conflict("Khung giờ tại cơ sở này đã đủ số ca.");

            maPhong = assignedRoom.MaPhong;
        }

        var health = string.IsNullOrWhiteSpace(dto.NoiDungKhaiBaoSucKhoe) ? null : dto.NoiDungKhaiBaoSucKhoe.Trim();
        if (health != null && health.Length > 500)
            return ServiceResult<ReceptionAppointmentListItemDto>.BadRequest("Khai báo sức khỏe tối đa 500 ký tự.");

        entity.MaHoSoTre = dto.MaHoSoTre.Trim();
        entity.MaVacXin = dto.MaVacXin.Trim();
        entity.NgayHen = date;
        entity.MaKhungGio = dto.MaKhungGio.Trim();
        entity.MaPhong = maPhong;
        entity.NoiDungKhaiBaoSucKhoe = health;
        entity.LyDoHuy = null;
        // Lễ tân sửa: giữ trạng thái hiện tại (Đã đặt / Đã xác nhận)

        await _db.SaveChangesAsync();

        var updated = await LoadAppointmentAsync(entity.MaLichHen);
        return ServiceResult<ReceptionAppointmentListItemDto>.Ok(MapToListItem(updated!), "Cập nhật lịch hẹn thành công.");
    }

    public async Task<ServiceResult<ReceptionAppointmentListItemDto>> ConfirmAsync(string maLichHen)
    {
        var entity = await _db.TbLichHen
            .Include(x => x.MaHoSoTreNavigation).ThenInclude(t => t.MaKhachHangNavigation)
            .Include(x => x.MaVacXinNavigation)
            .Include(x => x.MaKhungGioNavigation)
            .Include(x => x.MaPhongNavigation).ThenInclude(p => p.MaCoSoNavigation)
            .Include(x => x.TbHoSoTiemChung)
            .FirstOrDefaultAsync(x => x.MaLichHen == maLichHen);

        if (entity == null)
            return ServiceResult<ReceptionAppointmentListItemDto>.NotFound("Không tìm thấy lịch hẹn.");

        if (entity.TrangThai != StatusBooked)
            return ServiceResult<ReceptionAppointmentListItemDto>.BadRequest($"Chỉ xác nhận được lịch ở trạng thái \"{StatusBooked}\".");

        entity.TrangThai = StatusConfirmed;
        await _db.SaveChangesAsync();

        return ServiceResult<ReceptionAppointmentListItemDto>.Ok(MapToListItem(entity), "Đã xác nhận lịch hẹn.");
    }

    public async Task<ServiceResult<ReceptionAppointmentListItemDto>> CancelAsync(string maLichHen, CancelCounterAppointmentDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.LyDoHuy))
            return ServiceResult<ReceptionAppointmentListItemDto>.BadRequest("Vui lòng nhập lý do hủy.");

        var lyDo = dto.LyDoHuy.Trim();
        if (lyDo.Length > 500)
            return ServiceResult<ReceptionAppointmentListItemDto>.BadRequest("Lý do hủy tối đa 500 ký tự.");

        var entity = await _db.TbLichHen
            .Include(x => x.MaHoSoTreNavigation).ThenInclude(t => t.MaKhachHangNavigation)
            .Include(x => x.MaVacXinNavigation)
            .Include(x => x.MaKhungGioNavigation)
            .Include(x => x.MaPhongNavigation).ThenInclude(p => p.MaCoSoNavigation)
            .Include(x => x.TbHoSoTiemChung)
            .FirstOrDefaultAsync(x => x.MaLichHen == maLichHen);

        if (entity == null)
            return ServiceResult<ReceptionAppointmentListItemDto>.NotFound("Không tìm thấy lịch hẹn.");

        if (entity.TrangThai is not (StatusBooked or StatusConfirmed))
            return ServiceResult<ReceptionAppointmentListItemDto>.BadRequest($"Không thể hủy lịch ở trạng thái \"{entity.TrangThai}\".");

        if (entity.TbHoSoTiemChung != null)
            return ServiceResult<ReceptionAppointmentListItemDto>.BadRequest("Lịch đã tiếp nhận, không thể hủy.");

        entity.TrangThai = StatusCancelled;
        entity.LyDoHuy = lyDo;
        await _db.SaveChangesAsync();

        return ServiceResult<ReceptionAppointmentListItemDto>.Ok(MapToListItem(entity), "Đã hủy lịch hẹn.");
    }

    private async Task<TbLichHen?> LoadAppointmentAsync(string maLichHen) =>
        await _db.TbLichHen
            .AsNoTracking()
            .Include(x => x.MaHoSoTreNavigation).ThenInclude(t => t.MaKhachHangNavigation)
            .Include(x => x.MaVacXinNavigation)
            .Include(x => x.MaKhungGioNavigation)
            .Include(x => x.MaPhongNavigation).ThenInclude(p => p.MaCoSoNavigation)
            .Include(x => x.TbHoSoTiemChung)
            .FirstOrDefaultAsync(x => x.MaLichHen == maLichHen);

    private async Task<TbDanhMucPhongKham?> TryAssignRoomAsync(
        string maCoSo, DateOnly ngayHen, string maKhungGio, string? excludeMaLichHen)
    {
        var rooms = await _db.TbDanhMucPhongKham
            .AsNoTracking()
            .Where(p =>
                p.MaCoSo == maCoSo &&
                p.TrangThai == ActiveStatus &&
                p.PhanLoaiPhong == RoomTypeScreening)
            .ToListAsync();

        if (rooms.Count == 0)
            return null;

        var counts = await GetRoomBookingCountsAsync(
            ngayHen, maKhungGio, rooms.Select(r => r.MaPhong).ToList(), excludeMaLichHen);
        return rooms
            .Select(r => new { Room = r, Count = counts.GetValueOrDefault(r.MaPhong) })
            .Where(x => x.Count < x.Room.SucChuaMoiCa)
            .OrderBy(x => x.Count)
            .ThenBy(x => x.Room.MaPhong)
            .Select(x => x.Room)
            .FirstOrDefault();
    }

    private async Task<Dictionary<string, int>> GetRoomBookingCountsAsync(
        DateOnly ngayHen, string maKhungGio, List<string> roomIds, string? excludeMaLichHen)
    {
        if (roomIds.Count == 0)
            return new Dictionary<string, int>();

        var query = _db.TbLichHen
            .AsNoTracking()
            .Where(x =>
                x.NgayHen == ngayHen &&
                x.MaKhungGio == maKhungGio &&
                roomIds.Contains(x.MaPhong) &&
                x.TrangThai != StatusCancelled);

        if (!string.IsNullOrWhiteSpace(excludeMaLichHen))
            query = query.Where(x => x.MaLichHen != excludeMaLichHen);

        return await query
            .GroupBy(x => x.MaPhong)
            .Select(g => new { MaPhong = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.MaPhong, x => x.Count);
    }

    private static ReceptionAppointmentListItemDto MapToListItem(TbLichHen x)
    {
        var slot = x.MaKhungGioNavigation;
        var room = x.MaPhongNavigation;
        var parent = x.MaHoSoTreNavigation?.MaKhachHangNavigation;

        return new ReceptionAppointmentListItemDto
        {
            MaLichHen = x.MaLichHen,
            MaHoSoTre = x.MaHoSoTre,
            TenTre = x.MaHoSoTreNavigation?.HoTen ?? string.Empty,
            MaKhachHang = parent?.MaKhachHang ?? string.Empty,
            TenPhuHuynh = parent?.HoTen ?? string.Empty,
            SdtPhuHuynh = parent?.Sdt,
            MaVacXin = x.MaVacXin,
            TenVacXin = x.MaVacXinNavigation?.TenVacXin ?? string.Empty,
            MaPhong = x.MaPhong,
            TenPhong = room?.TenPhong ?? string.Empty,
            MaCoSo = room?.MaCoSo ?? string.Empty,
            TenCoSo = room?.MaCoSoNavigation?.TenCoSo ?? string.Empty,
            NgayHen = x.NgayHen,
            MaKhungGio = x.MaKhungGio,
            TenKhungGio = slot == null
                ? x.MaKhungGio
                : $"{slot.CaLam} {slot.GioBatDau:HH:mm} - {slot.GioKetThuc:HH:mm}",
            KenhDat = x.KenhDat,
            TrangThai = x.TrangThai,
            LyDoHuy = x.LyDoHuy,
            NoiDungKhaiBaoSucKhoe = x.NoiDungKhaiBaoSucKhoe,
            CoTheXacNhan = x.TrangThai == StatusBooked,
            CoTheHuy = (x.TrangThai is StatusBooked or StatusConfirmed) && x.TbHoSoTiemChung == null,
            CoTheSua = (x.TrangThai is StatusBooked or StatusConfirmed) && x.TbHoSoTiemChung == null,
            CoTheTiepNhan = (x.TrangThai is StatusBooked or StatusConfirmed) && x.TbHoSoTiemChung == null
        };
    }

    private static string GetVietnameseDayLabel(DateOnly date) => date.DayOfWeek switch
    {
        DayOfWeek.Monday => "Thứ 2",
        DayOfWeek.Tuesday => "Thứ 3",
        DayOfWeek.Wednesday => "Thứ 4",
        DayOfWeek.Thursday => "Thứ 5",
        DayOfWeek.Friday => "Thứ 6",
        DayOfWeek.Saturday => "Thứ 7",
        _ => "Chủ nhật"
    };

    private static bool IsDayAllowed(string ngayApDung, string dayLabel)
    {
        if (string.IsNullOrWhiteSpace(ngayApDung))
            return true;

        var text = ngayApDung.Trim();
        if (text.Contains(dayLabel, StringComparison.OrdinalIgnoreCase))
            return true;

        var order = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            ["Thứ 2"] = 1, ["Thứ 3"] = 2, ["Thứ 4"] = 3, ["Thứ 5"] = 4,
            ["Thứ 6"] = 5, ["Thứ 7"] = 6, ["Chủ nhật"] = 7
        };

        if (!order.TryGetValue(dayLabel, out var current))
            return false;

        var parts = text.Split('-', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        return parts.Length == 2 &&
               order.TryGetValue(parts[0], out var from) &&
               order.TryGetValue(parts[1], out var to) &&
               current >= from && current <= to;
    }
}
