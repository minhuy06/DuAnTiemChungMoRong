using Microsoft.EntityFrameworkCore;
using WebsiteTCMR.Data.Context;
using WebsiteTCMR.Data.Entities;
using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.DTOs.Appointments;

namespace WebsiteTCMR.Data.Services.Appointments;

public class AppointmentService : IAppointmentService
{
    private const string StatusBooked = "Đã đặt";
    private const string StatusConfirmed = "Đã xác nhận";
    private const string StatusCancelled = "Đã hủy";
    private const string ChannelOnline = "Trực tuyến";
    private const string RoomTypeScreening = "Khám sàng lọc";
    private const string ActiveStatus = "Hoạt động";

    private static readonly HashSet<string> CancellableStatuses = new(StringComparer.Ordinal)
    {
        StatusBooked,
        StatusConfirmed
    };

    private static readonly HashSet<string> EditableStatuses = new(StringComparer.Ordinal)
    {
        StatusBooked,
        StatusConfirmed
    };

    private readonly AppDbContext _db;

    public AppointmentService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ServiceResult<List<AppointmentDto>>> GetMyAppointmentsAsync(string maTk)
    {
        var maKh = await ResolveMaKhachHangAsync(maTk);
        if (maKh == null)
            return ServiceResult<List<AppointmentDto>>.NotFound("Không tìm thấy hồ sơ phụ huynh.");

        var list = await _db.TbLichHen
            .AsNoTracking()
            .Include(x => x.MaHoSoTreNavigation)
            .Include(x => x.MaVacXinNavigation)
            .Include(x => x.MaKhungGioNavigation)
            .Include(x => x.MaPhongNavigation).ThenInclude(p => p.MaCoSoNavigation)
            .Where(x => x.MaHoSoTreNavigation.MaKhachHang == maKh)
            .OrderByDescending(x => x.NgayHen)
            .ThenByDescending(x => x.NgayTao)
            .ToListAsync();

        return ServiceResult<List<AppointmentDto>>.Ok(list.Select(MapToDto).ToList());
    }

    public async Task<ServiceResult<List<VaccineOptionDto>>> GetVaccinesAsync()
    {
        var list = await _db.TbDanhMucVacXin
            .AsNoTracking()
            .Where(x => x.TrangThai == ActiveStatus)
            .OrderBy(x => x.NhomChuongTrinh)
            .ThenBy(x => x.TenVacXin)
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

    public async Task<ServiceResult<List<SlotOptionDto>>> GetSlotsAsync(DateTime ngayHen)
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
            .Where(x => date >= today.AddDays(x.KhoaDatLich))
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
        var slot = await _db.TbDanhMucKhungGio.AsNoTracking()
            .FirstOrDefaultAsync(x => x.MaKhungGio == maKhungGio && x.TrangThai == ActiveStatus);
        if (slot == null)
            return ServiceResult<List<FacilityOptionDto>>.BadRequest("Khung giờ không hợp lệ.");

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

        var roomIds = rooms.Select(x => x.Room.MaPhong).ToList();
        var counts = await GetRoomBookingCountsAsync(date, maKhungGio, roomIds, excludeMaLichHen: null);

        var result = facilities.Select(f =>
        {
            var facilityRooms = rooms.Where(r => r.MaCoSo == f.MaCoSo).Select(r => r.Room).ToList();
            var hasAvailable = facilityRooms.Any(r =>
                counts.GetValueOrDefault(r.MaPhong) < r.SucChuaMoiCa);

            return new FacilityOptionDto
            {
                MaCoSo = f.MaCoSo,
                TenCoSo = f.TenCoSo,
                DiaChi = f.DiaChi,
                SDT = f.Sdt,
                ConPhongTrong = hasAvailable
            };
        })
        .Where(x => rooms.Any(r => r.MaCoSo == x.MaCoSo))
        .ToList();

        return ServiceResult<List<FacilityOptionDto>>.Ok(result);
    }

    public async Task<ServiceResult<AppointmentDto>> CreateAsync(string maTk, CreateAppointmentDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.MaHoSoTre) ||
            string.IsNullOrWhiteSpace(dto.MaVacXin) ||
            string.IsNullOrWhiteSpace(dto.MaKhungGio) ||
            string.IsNullOrWhiteSpace(dto.MaCoSo))
        {
            return ServiceResult<AppointmentDto>.BadRequest("Vui lòng chọn đủ trẻ, vắc-xin, khung giờ và cơ sở.");
        }

        var maKh = await ResolveMaKhachHangAsync(maTk);
        if (maKh == null)
            return ServiceResult<AppointmentDto>.NotFound("Không tìm thấy hồ sơ phụ huynh.");

        var child = await _db.TbHoSoTre
            .FirstOrDefaultAsync(x => x.MaHoSoTre == dto.MaHoSoTre && x.MaKhachHang == maKh);
        if (child == null)
            return ServiceResult<AppointmentDto>.BadRequest("Hồ sơ trẻ không hợp lệ hoặc không thuộc tài khoản của bạn.");

        var vaccine = await _db.TbDanhMucVacXin.AsNoTracking()
            .FirstOrDefaultAsync(x => x.MaVacXin == dto.MaVacXin && x.TrangThai == ActiveStatus);
        if (vaccine == null)
            return ServiceResult<AppointmentDto>.BadRequest("Vắc-xin không hợp lệ hoặc đã tạm ngưng.");

        var date = DateOnly.FromDateTime(dto.NgayHen);
        var today = DateOnly.FromDateTime(DateTime.Today);
        if (date < today)
            return ServiceResult<AppointmentDto>.BadRequest("Ngày hẹn không được nhỏ hơn ngày hiện tại.");

        var slot = await _db.TbDanhMucKhungGio.AsNoTracking()
            .FirstOrDefaultAsync(x => x.MaKhungGio == dto.MaKhungGio && x.TrangThai == ActiveStatus);
        if (slot == null)
            return ServiceResult<AppointmentDto>.BadRequest("Khung giờ không hợp lệ.");

        var dayLabel = GetVietnameseDayLabel(date);
        if (!IsDayAllowed(slot.NgayApDung, dayLabel))
            return ServiceResult<AppointmentDto>.BadRequest($"Khung giờ này không áp dụng vào {dayLabel}.");

        if (date < today.AddDays(slot.KhoaDatLich))
            return ServiceResult<AppointmentDto>.BadRequest($"Khung giờ này cần đặt trước ít nhất {slot.KhoaDatLich} ngày.");

        var facility = await _db.TbCoSoYte.AsNoTracking()
            .FirstOrDefaultAsync(x => x.MaCoSo == dto.MaCoSo);
        if (facility == null)
            return ServiceResult<AppointmentDto>.BadRequest("Cơ sở y tế không hợp lệ.");

        var hasActiveSameDay = await _db.TbLichHen.AnyAsync(x =>
            x.MaHoSoTre == dto.MaHoSoTre &&
            x.NgayHen == date &&
            x.TrangThai != StatusCancelled);
        if (hasActiveSameDay)
            return ServiceResult<AppointmentDto>.Conflict("Trẻ đã có lịch hẹn khác trong ngày này. Vui lòng chọn ngày khác hoặc hủy lịch cũ.");

        var assignedRoom = await TryAssignRoomAsync(dto.MaCoSo, date, dto.MaKhungGio);
        if (assignedRoom == null)
        {
            return ServiceResult<AppointmentDto>.Conflict(
                "Hiện không còn phòng trống tại cơ sở này cho khung giờ đã chọn. Vui lòng liên hệ Lễ tân để được hỗ trợ xếp phòng, hoặc chọn cơ sở/khung giờ khác.");
        }

        // Kiểm tra lại sức chứa toàn hệ thống theo SoCaToiDa của khung giờ tại cơ sở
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
        {
            return ServiceResult<AppointmentDto>.Conflict(
                "Khung giờ tại cơ sở này đã đủ số ca. Vui lòng liên hệ Lễ tân để được hỗ trợ xếp phòng, hoặc chọn khung giờ/cơ sở khác.");
        }

        var health = string.IsNullOrWhiteSpace(dto.NoiDungKhaiBaoSucKhoe)
            ? null
            : dto.NoiDungKhaiBaoSucKhoe.Trim();
        if (health != null && health.Length > 500)
            return ServiceResult<AppointmentDto>.BadRequest("Nội dung khai báo sức khỏe tối đa 500 ký tự.");

        var entity = new TbLichHen
        {
            MaLichHen = $"LH_{DateTime.UtcNow:yyMMddHHmmssfff}",
            MaHoSoTre = dto.MaHoSoTre.Trim(),
            MaVacXin = dto.MaVacXin.Trim(),
            MaPhong = assignedRoom.MaPhong,
            NgayHen = date,
            MaKhungGio = dto.MaKhungGio.Trim(),
            NoiDungKhaiBaoSucKhoe = health,
            KenhDat = ChannelOnline,
            TrangThai = StatusBooked,
            NgayTao = DateTime.Now
        };

        _db.TbLichHen.Add(entity);
        await _db.SaveChangesAsync();

        var created = await _db.TbLichHen
            .AsNoTracking()
            .Include(x => x.MaHoSoTreNavigation)
            .Include(x => x.MaVacXinNavigation)
            .Include(x => x.MaKhungGioNavigation)
            .Include(x => x.MaPhongNavigation).ThenInclude(p => p.MaCoSoNavigation)
            .FirstAsync(x => x.MaLichHen == entity.MaLichHen);

        return ServiceResult<AppointmentDto>.Ok(MapToDto(created), "Đặt lịch hẹn thành công.");
    }

    public async Task<ServiceResult<AppointmentDto>> UpdateAsync(string maTk, string maLichHen, UpdateAppointmentDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.MaHoSoTre) ||
            string.IsNullOrWhiteSpace(dto.MaVacXin) ||
            string.IsNullOrWhiteSpace(dto.MaKhungGio) ||
            string.IsNullOrWhiteSpace(dto.MaCoSo))
        {
            return ServiceResult<AppointmentDto>.BadRequest("Vui lòng chọn đủ trẻ, vắc-xin, khung giờ và cơ sở.");
        }

        var maKh = await ResolveMaKhachHangAsync(maTk);
        if (maKh == null)
            return ServiceResult<AppointmentDto>.NotFound("Không tìm thấy hồ sơ phụ huynh.");

        var entity = await _db.TbLichHen
            .Include(x => x.MaHoSoTreNavigation)
            .Include(x => x.MaVacXinNavigation)
            .Include(x => x.MaKhungGioNavigation)
            .Include(x => x.MaPhongNavigation).ThenInclude(p => p.MaCoSoNavigation)
            .FirstOrDefaultAsync(x => x.MaLichHen == maLichHen && x.MaHoSoTreNavigation.MaKhachHang == maKh);

        if (entity == null)
            return ServiceResult<AppointmentDto>.NotFound("Không tìm thấy lịch hẹn hoặc bạn không có quyền sửa.");

        if (!EditableStatuses.Contains(entity.TrangThai))
            return ServiceResult<AppointmentDto>.BadRequest($"Không thể sửa lịch ở trạng thái \"{entity.TrangThai}\".");

        var child = await _db.TbHoSoTre
            .FirstOrDefaultAsync(x => x.MaHoSoTre == dto.MaHoSoTre && x.MaKhachHang == maKh);
        if (child == null)
            return ServiceResult<AppointmentDto>.BadRequest("Hồ sơ trẻ không hợp lệ hoặc không thuộc tài khoản của bạn.");

        var vaccine = await _db.TbDanhMucVacXin.AsNoTracking()
            .FirstOrDefaultAsync(x => x.MaVacXin == dto.MaVacXin && x.TrangThai == ActiveStatus);
        if (vaccine == null)
            return ServiceResult<AppointmentDto>.BadRequest("Vắc-xin không hợp lệ hoặc đã tạm ngưng.");

        var date = DateOnly.FromDateTime(dto.NgayHen);
        var today = DateOnly.FromDateTime(DateTime.Today);
        if (date < today)
            return ServiceResult<AppointmentDto>.BadRequest("Ngày hẹn không được nhỏ hơn ngày hiện tại.");

        var slot = await _db.TbDanhMucKhungGio.AsNoTracking()
            .FirstOrDefaultAsync(x => x.MaKhungGio == dto.MaKhungGio && x.TrangThai == ActiveStatus);
        if (slot == null)
            return ServiceResult<AppointmentDto>.BadRequest("Khung giờ không hợp lệ.");

        var dayLabel = GetVietnameseDayLabel(date);
        if (!IsDayAllowed(slot.NgayApDung, dayLabel))
            return ServiceResult<AppointmentDto>.BadRequest($"Khung giờ này không áp dụng vào {dayLabel}.");

        if (date < today.AddDays(slot.KhoaDatLich))
            return ServiceResult<AppointmentDto>.BadRequest($"Khung giờ này cần đặt trước ít nhất {slot.KhoaDatLich} ngày.");

        var facility = await _db.TbCoSoYte.AsNoTracking()
            .FirstOrDefaultAsync(x => x.MaCoSo == dto.MaCoSo);
        if (facility == null)
            return ServiceResult<AppointmentDto>.BadRequest("Cơ sở y tế không hợp lệ.");

        var hasActiveSameDay = await _db.TbLichHen.AnyAsync(x =>
            x.MaLichHen != maLichHen &&
            x.MaHoSoTre == dto.MaHoSoTre &&
            x.NgayHen == date &&
            x.TrangThai != StatusCancelled);
        if (hasActiveSameDay)
            return ServiceResult<AppointmentDto>.Conflict("Trẻ đã có lịch hẹn khác trong ngày này. Vui lòng chọn ngày khác hoặc hủy lịch cũ.");

        var scheduleChanged =
            entity.NgayHen != date ||
            entity.MaKhungGio != dto.MaKhungGio.Trim() ||
            (entity.MaPhongNavigation?.MaCoSo ?? string.Empty) != dto.MaCoSo.Trim();

        string maPhong = entity.MaPhong;
        if (scheduleChanged)
        {
            var assignedRoom = await TryAssignRoomAsync(dto.MaCoSo, date, dto.MaKhungGio, excludeMaLichHen: maLichHen);
            if (assignedRoom == null)
            {
                return ServiceResult<AppointmentDto>.Conflict(
                    "Hiện không còn phòng trống tại cơ sở này cho khung giờ đã chọn. Vui lòng liên hệ Lễ tân hoặc chọn cơ sở/khung giờ khác.");
            }

            var facilityRoomIds = await _db.TbDanhMucPhongKham
                .AsNoTracking()
                .Where(p => p.MaCoSo == dto.MaCoSo && p.PhanLoaiPhong == RoomTypeScreening)
                .Select(p => p.MaPhong)
                .ToListAsync();

            var facilityBooked = await _db.TbLichHen.CountAsync(x =>
                x.MaLichHen != maLichHen &&
                x.NgayHen == date &&
                x.MaKhungGio == dto.MaKhungGio &&
                facilityRoomIds.Contains(x.MaPhong) &&
                x.TrangThai != StatusCancelled);

            if (facilityBooked >= slot.SoCaToiDa)
            {
                return ServiceResult<AppointmentDto>.Conflict(
                    "Khung giờ tại cơ sở này đã đủ số ca. Vui lòng chọn khung giờ/cơ sở khác.");
            }

            maPhong = assignedRoom.MaPhong;
        }

        var health = string.IsNullOrWhiteSpace(dto.NoiDungKhaiBaoSucKhoe)
            ? null
            : dto.NoiDungKhaiBaoSucKhoe.Trim();
        if (health != null && health.Length > 500)
            return ServiceResult<AppointmentDto>.BadRequest("Nội dung khai báo sức khỏe tối đa 500 ký tự.");

        entity.MaHoSoTre = dto.MaHoSoTre.Trim();
        entity.MaVacXin = dto.MaVacXin.Trim();
        entity.NgayHen = date;
        entity.MaKhungGio = dto.MaKhungGio.Trim();
        entity.MaPhong = maPhong;
        entity.NoiDungKhaiBaoSucKhoe = health;
        entity.LyDoHuy = null;
        // Sửa sau khi Lễ tân đã xác nhận → về Đã đặt để xác nhận lại
        entity.TrangThai = StatusBooked;

        await _db.SaveChangesAsync();

        await _db.Entry(entity).Reference(x => x.MaHoSoTreNavigation).LoadAsync();
        await _db.Entry(entity).Reference(x => x.MaVacXinNavigation).LoadAsync();
        await _db.Entry(entity).Reference(x => x.MaKhungGioNavigation).LoadAsync();
        await _db.Entry(entity).Reference(x => x.MaPhongNavigation).LoadAsync();
        if (entity.MaPhongNavigation != null)
            await _db.Entry(entity.MaPhongNavigation).Reference(p => p.MaCoSoNavigation).LoadAsync();

        return ServiceResult<AppointmentDto>.Ok(MapToDto(entity), "Cập nhật lịch hẹn thành công.");
    }

    public async Task<ServiceResult<AppointmentDto>> CancelAsync(string maTk, string maLichHen, CancelAppointmentDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.LyDoHuy))
            return ServiceResult<AppointmentDto>.BadRequest("Vui lòng nhập lý do hủy lịch.");

        var lyDo = dto.LyDoHuy.Trim();
        if (lyDo.Length > 500)
            return ServiceResult<AppointmentDto>.BadRequest("Lý do hủy tối đa 500 ký tự.");

        var maKh = await ResolveMaKhachHangAsync(maTk);
        if (maKh == null)
            return ServiceResult<AppointmentDto>.NotFound("Không tìm thấy hồ sơ phụ huynh.");

        var entity = await _db.TbLichHen
            .Include(x => x.MaHoSoTreNavigation)
            .Include(x => x.MaVacXinNavigation)
            .Include(x => x.MaKhungGioNavigation)
            .Include(x => x.MaPhongNavigation).ThenInclude(p => p.MaCoSoNavigation)
            .FirstOrDefaultAsync(x => x.MaLichHen == maLichHen && x.MaHoSoTreNavigation.MaKhachHang == maKh);

        if (entity == null)
            return ServiceResult<AppointmentDto>.NotFound("Không tìm thấy lịch hẹn hoặc bạn không có quyền hủy.");

        if (!CancellableStatuses.Contains(entity.TrangThai))
            return ServiceResult<AppointmentDto>.BadRequest($"Không thể hủy lịch ở trạng thái \"{entity.TrangThai}\".");

        entity.TrangThai = StatusCancelled;
        entity.LyDoHuy = lyDo;
        await _db.SaveChangesAsync();

        return ServiceResult<AppointmentDto>.Ok(MapToDto(entity), "Đã hủy lịch hẹn.");
    }

    private async Task<TbDanhMucPhongKham?> TryAssignRoomAsync(
        string maCoSo,
        DateOnly ngayHen,
        string maKhungGio,
        string? excludeMaLichHen = null)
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
        DateOnly ngayHen,
        string maKhungGio,
        List<string> roomIds,
        string? excludeMaLichHen = null)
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

    private async Task<string?> ResolveMaKhachHangAsync(string maTk)
    {
        if (string.IsNullOrWhiteSpace(maTk))
            return null;

        return await _db.TbKhachHangPhuHuynh
            .AsNoTracking()
            .Where(x => x.MaTaiKhoan == maTk)
            .Select(x => x.MaKhachHang)
            .FirstOrDefaultAsync();
    }

    private static AppointmentDto MapToDto(TbLichHen x)
    {
        var slot = x.MaKhungGioNavigation;
        var room = x.MaPhongNavigation;
        var coSo = room?.MaCoSoNavigation;

        return new AppointmentDto
        {
            MaLichHen = x.MaLichHen,
            MaHoSoTre = x.MaHoSoTre,
            TenTre = x.MaHoSoTreNavigation?.HoTen ?? string.Empty,
            MaVacXin = x.MaVacXin,
            TenVacXin = x.MaVacXinNavigation?.TenVacXin ?? string.Empty,
            MaPhong = x.MaPhong,
            TenPhong = room?.TenPhong ?? string.Empty,
            MaCoSo = room?.MaCoSo ?? string.Empty,
            TenCoSo = coSo?.TenCoSo ?? string.Empty,
            NgayHen = x.NgayHen,
            MaKhungGio = x.MaKhungGio,
            TenKhungGio = slot == null
                ? x.MaKhungGio
                : $"{slot.CaLam} {slot.GioBatDau:HH:mm} - {slot.GioKetThuc:HH:mm}",
            NoiDungKhaiBaoSucKhoe = x.NoiDungKhaiBaoSucKhoe,
            KenhDat = x.KenhDat,
            TrangThai = x.TrangThai,
            LyDoHuy = x.LyDoHuy,
            NgayTao = x.NgayTao,
            CoTheHuy = CancellableStatuses.Contains(x.TrangThai),
            CoTheSua = EditableStatuses.Contains(x.TrangThai)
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

        // VD: "Thứ 2 - Thứ 7", "Thứ 2 - Thứ 6"
        var text = ngayApDung.Trim();
        if (text.Contains(dayLabel, StringComparison.OrdinalIgnoreCase))
            return true;

        var order = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            ["Thứ 2"] = 1,
            ["Thứ 3"] = 2,
            ["Thứ 4"] = 3,
            ["Thứ 5"] = 4,
            ["Thứ 6"] = 5,
            ["Thứ 7"] = 6,
            ["Chủ nhật"] = 7
        };

        if (!order.TryGetValue(dayLabel, out var current))
            return false;

        var parts = text.Split('-', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 2 &&
            order.TryGetValue(parts[0], out var from) &&
            order.TryGetValue(parts[1], out var to))
        {
            return current >= from && current <= to;
        }

        return false;
    }
}
