using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteTCMR.Data.Context;
using WebsiteTCMR.Data.Entities;
using WebsiteTCMR.Shared.Constants;

namespace WebsiteTCMR.Web.Controllers;

[Authorize(Roles = Roles.CatalogManager)]
[Route("AdminCatalog")]
public class AdminCatalogController : Controller
{
    private readonly AppDbContext _db;
    public AdminCatalogController(AppDbContext db) => _db = db;

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        ViewBag.Facilities = await _db.TbCoSoYte.CountAsync();
        ViewBag.Rooms = await _db.TbDanhMucPhongKham.CountAsync();
        ViewBag.Vaccines = await _db.TbDanhMucVacXin.CountAsync();
        ViewBag.Batches = await _db.TbLoVacXin.CountAsync();
        ViewBag.Inventory = await _db.TbCoSoLoVacXin.SumAsync(x => (int?)x.SoLuongTon) ?? 0;
        var today = DateOnly.FromDateTime(DateTime.Today);
        ViewBag.Expiring = await _db.TbLoVacXin.CountAsync(x => x.Hsd >= today && x.Hsd <= today.AddDays(90));
        ViewBag.Expired = await _db.TbLoVacXin.CountAsync(x => x.Hsd < today);
        ViewBag.TcmrVaccines = await _db.TbDanhMucVacXin.CountAsync(x => x.TrangThai == "Hoạt động" && x.NhomChuongTrinh == "TCMR");
        ViewBag.ServiceVaccines = await _db.TbDanhMucVacXin.CountAsync(x => x.TrangThai == "Hoạt động" && x.NhomChuongTrinh == "Dịch vụ");
        return View();
    }

    // CƠ SỞ Y TẾ
    [HttpGet("Facilities")]
    public async Task<IActionResult> Facilities()
    {
        var data = await _db.TbCoSoYte.AsNoTracking().OrderBy(x => x.TenCoSo).ToListAsync();
        return View(data);
    }

    [HttpGet("FacilityCreate")]
    public IActionResult FacilityCreate() => View("FacilityForm", new TbCoSoYte());

    [HttpPost("FacilityCreate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> FacilityCreate(TbCoSoYte model)
    {
        if (!ModelState.IsValid) return View("FacilityForm", model);
        if (await _db.TbCoSoYte.AnyAsync(x => x.MaCoSo == model.MaCoSo))
        {
            ModelState.AddModelError(nameof(model.MaCoSo), "Mã cơ sở đã tồn tại.");
            return View("FacilityForm", model);
        }
        _db.TbCoSoYte.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Đã thêm cơ sở y tế.";
        return RedirectToAction(nameof(Facilities));
    }

    [HttpGet("FacilityEdit/{id}")]
    public async Task<IActionResult> FacilityEdit(string id)
    {
        var item = await _db.TbCoSoYte.FindAsync(id);
        return item is null ? NotFound() : View("FacilityForm", item);
    }

    [HttpPost("FacilityEdit/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> FacilityEdit(string id, TbCoSoYte model)
    {
        if (id != model.MaCoSo) return BadRequest();
        if (!ModelState.IsValid) return View("FacilityForm", model);
        _db.TbCoSoYte.Update(model);
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateException) { ModelState.AddModelError("", "Không thể cập nhật cơ sở đang được dữ liệu khác tham chiếu."); return View("FacilityForm", model); }
        TempData["Success"] = "Đã cập nhật cơ sở y tế.";
        return RedirectToAction(nameof(Facilities));
    }

    [HttpPost("FacilityDelete/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> FacilityDelete(string id)
    {
        var item = await _db.TbCoSoYte.FindAsync(id);
        if (item is null) return NotFound();
        _db.TbCoSoYte.Remove(item);
        try { await _db.SaveChangesAsync(); TempData["Success"] = "Đã xóa cơ sở."; }
        catch (DbUpdateException) { TempData["Error"] = "Không thể xóa cơ sở đang có phòng khám hoặc tồn kho liên quan."; }
        return RedirectToAction(nameof(Facilities));
    }

    // PHÒNG KHÁM
    [HttpGet("Rooms")]
    public async Task<IActionResult> Rooms()
    {
        var data = await _db.TbDanhMucPhongKham.AsNoTracking()
            .Include(x => x.MaCoSoNavigation).OrderBy(x => x.MaCoSo).ThenBy(x => x.TenPhong).ToListAsync();
        return View(data);
    }

    [HttpGet("RoomCreate")]
    public async Task<IActionResult> RoomCreate()
    {
        await LoadFacilities();
        return View("RoomForm", new TbDanhMucPhongKham { TrangThai = "Hoạt động", SucChuaMoiCa = 10 });
    }

    [HttpPost("RoomCreate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RoomCreate(TbDanhMucPhongKham model)
    {
        if (!ModelState.IsValid) { await LoadFacilities(); return View("RoomForm", model); }
        _db.TbDanhMucPhongKham.Add(model);
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateException) { ModelState.AddModelError("", "Mã phòng đã tồn tại hoặc cơ sở không hợp lệ."); await LoadFacilities(); return View("RoomForm", model); }
        return RedirectToAction(nameof(Rooms));
    }

    [HttpGet("RoomEdit/{id}")]
    public async Task<IActionResult> RoomEdit(string id)
    {
        var item = await _db.TbDanhMucPhongKham.FindAsync(id);
        if (item is null) return NotFound();
        await LoadFacilities();
        return View("RoomForm", item);
    }

    [HttpPost("RoomEdit/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RoomEdit(string id, TbDanhMucPhongKham model)
    {
        if (id != model.MaPhong) return BadRequest();
        if (!ModelState.IsValid) { await LoadFacilities(); return View("RoomForm", model); }
        _db.TbDanhMucPhongKham.Update(model);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Rooms));
    }

    [HttpPost("RoomDelete/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RoomDelete(string id)
    {
        var item = await _db.TbDanhMucPhongKham.FindAsync(id);
        if (item is null) return NotFound();
        _db.TbDanhMucPhongKham.Remove(item);
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateException) { TempData["Error"] = "Phòng đang được sử dụng, hãy chuyển trạng thái ngừng hoạt động thay vì xóa."; }
        return RedirectToAction(nameof(Rooms));
    }

    // KHUNG GIỜ
    [HttpGet("TimeSlots")]
    public async Task<IActionResult> TimeSlots() =>
        View(await _db.TbDanhMucKhungGio.AsNoTracking().OrderBy(x => x.GioBatDau).ToListAsync());

    [HttpGet("TimeSlotCreate")]
    public IActionResult TimeSlotCreate() => View("TimeSlotForm", new TbDanhMucKhungGio { TrangThai = "Hoạt động", SoCaToiDa = 10 });

    [HttpPost("TimeSlotCreate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TimeSlotCreate(TbDanhMucKhungGio model)
    {
        if (model.GioKetThuc <= model.GioBatDau) ModelState.AddModelError(nameof(model.GioKetThuc), "Giờ kết thúc phải sau giờ bắt đầu.");
        if (model.SoCaToiDa <= 0) ModelState.AddModelError(nameof(model.SoCaToiDa), "Số ca tối đa phải lớn hơn 0.");
        if (!ModelState.IsValid) return View("TimeSlotForm", model);
        _db.TbDanhMucKhungGio.Add(model);
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateException) { ModelState.AddModelError("", "Mã khung giờ đã tồn tại hoặc dữ liệu không hợp lệ."); return View("TimeSlotForm", model); }
        return RedirectToAction(nameof(TimeSlots));
    }

    [HttpGet("TimeSlotEdit/{id}")]
    public async Task<IActionResult> TimeSlotEdit(string id)
    {
        var item = await _db.TbDanhMucKhungGio.FindAsync(id);
        return item is null ? NotFound() : View("TimeSlotForm", item);
    }

    [HttpPost("TimeSlotEdit/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TimeSlotEdit(string id, TbDanhMucKhungGio model)
    {
        if (id != model.MaKhungGio) return BadRequest();
        if (model.GioKetThuc <= model.GioBatDau)
            ModelState.AddModelError(nameof(model.GioKetThuc), "Giờ kết thúc phải sau giờ bắt đầu.");
        if (model.SoCaToiDa <= 0)
            ModelState.AddModelError(nameof(model.SoCaToiDa), "Số ca tối đa phải lớn hơn 0.");
        if (model.KhoaDatLich < 0)
            ModelState.AddModelError(nameof(model.KhoaDatLich), "Số ngày khóa đặt lịch không được âm.");
        if (!ModelState.IsValid) return View("TimeSlotForm", model);
        _db.TbDanhMucKhungGio.Update(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật khung giờ.";
        return RedirectToAction(nameof(TimeSlots));
    }

    [HttpPost("TimeSlotDelete/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TimeSlotDelete(string id)
    {
        var item = await _db.TbDanhMucKhungGio.FindAsync(id);
        if (item is null) return NotFound();
        item.TrangThai = "Ngừng hoạt động";
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(TimeSlots));
    }

    // DANH MỤC VẮC-XIN
    [HttpGet("Vaccines")]
    public async Task<IActionResult> Vaccines() =>
        View(await _db.TbDanhMucVacXin.AsNoTracking().OrderBy(x => x.TenVacXin).ToListAsync());

    [HttpGet("VaccineCreate")]
    public IActionResult VaccineCreate() => View("VaccineForm", new TbDanhMucVacXin { TrangThai = "Hoạt động", SoMuiCoBan = 1 });

    [HttpPost("VaccineCreate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VaccineCreate(TbDanhMucVacXin model)
    {
        if (model.DonGia < 0 || model.SoMuiCoBan < 1 || model.KhoangCachToiThieuNgay < 0)
            ModelState.AddModelError("", "Đơn giá không âm, số mũi từ 1 và khoảng cách không âm.");
        if (!ModelState.IsValid) return View("VaccineForm", model);
        _db.TbDanhMucVacXin.Add(model);
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateException) { ModelState.AddModelError("", "Mã vắc-xin đã tồn tại hoặc dữ liệu không hợp lệ."); return View("VaccineForm", model); }
        return RedirectToAction(nameof(Vaccines));
    }

    [HttpGet("VaccineEdit/{id}")]
    public async Task<IActionResult> VaccineEdit(string id)
    {
        var item = await _db.TbDanhMucVacXin.FindAsync(id);
        return item is null ? NotFound() : View("VaccineForm", item);
    }

    [HttpPost("VaccineEdit/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VaccineEdit(string id, TbDanhMucVacXin model)
    {
        if (id != model.MaVacXin) return BadRequest();
        if (!ModelState.IsValid) return View("VaccineForm", model);
        _db.TbDanhMucVacXin.Update(model);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Vaccines));
    }

    [HttpPost("VaccineDeactivate/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VaccineDeactivate(string id)
    {
        var item = await _db.TbDanhMucVacXin.FindAsync(id);
        if (item is null) return NotFound();
        item.TrangThai = "Ngừng hoạt động";
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Vaccines));
    }

    // LÔ VẮC-XIN VÀ TỒN KHO
    [HttpGet("Inventory")]
    public async Task<IActionResult> Inventory()
    {
        var data = await _db.TbCoSoLoVacXin.AsNoTracking()
            .Include(x => x.MaCoSoNavigation)
            .Include(x => x.SoLoVacXinNavigation).ThenInclude(x => x.MaVacXinNavigation)
            .OrderBy(x => x.SoLoVacXinNavigation.Hsd).ToListAsync();
        ViewBag.Facilities = await _db.TbCoSoYte.AsNoTracking().OrderBy(x => x.TenCoSo).ToListAsync();
        ViewBag.Batches = await _db.TbLoVacXin.AsNoTracking().OrderBy(x => x.SoLoVacXin).ToListAsync();
        return View(data);
    }

    [HttpGet("BatchCreate")]
    public async Task<IActionResult> BatchCreate()
    {
        ViewBag.Vaccines = await _db.TbDanhMucVacXin.AsNoTracking().OrderBy(x => x.TenVacXin).ToListAsync();
        return View("BatchForm", new TbLoVacXin { TrangThai = "Đang lưu hành", Hsd = DateOnly.FromDateTime(DateTime.Today.AddYears(1)) });
    }

    [HttpPost("BatchCreate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BatchCreate(TbLoVacXin model)
    {
        if (model.NgaySanXuat.HasValue && model.Hsd <= model.NgaySanXuat.Value)
            ModelState.AddModelError(nameof(model.Hsd), "Hạn sử dụng phải sau ngày sản xuất.");
        if (!ModelState.IsValid) { ViewBag.Vaccines = await _db.TbDanhMucVacXin.ToListAsync(); return View("BatchForm", model); }
        _db.TbLoVacXin.Add(model);
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateException) { ModelState.AddModelError("", "Số lô đã tồn tại hoặc mã vắc-xin không hợp lệ."); ViewBag.Vaccines = await _db.TbDanhMucVacXin.ToListAsync(); return View("BatchForm", model); }
        return RedirectToAction(nameof(Inventory));
    }

    [HttpGet("BatchEdit/{id}")]
    public async Task<IActionResult> BatchEdit(string id)
    {
        var item = await _db.TbLoVacXin.FindAsync(id);
        if (item is null) return NotFound();
        await LoadVaccines();
        return View("BatchForm", item);
    }

    [HttpPost("BatchEdit/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BatchEdit(string id, TbLoVacXin model)
    {
        if (id != model.SoLoVacXin) return BadRequest();
        if (model.NgaySanXuat.HasValue && model.Hsd <= model.NgaySanXuat.Value)
            ModelState.AddModelError(nameof(model.Hsd), "Hạn sử dụng phải sau ngày sản xuất.");
        if (model.Hsd < DateOnly.FromDateTime(DateTime.Today) && await _db.TbCoSoLoVacXin.AnyAsync(x => x.SoLoVacXin == id && x.SoLuongTon > 0))
            ModelState.AddModelError(nameof(model.Hsd), "Không thể đặt hạn sử dụng đã qua khi lô vẫn còn tồn kho.");
        if (!ModelState.IsValid) { await LoadVaccines(); return View("BatchForm", model); }
        var item = await _db.TbLoVacXin.FindAsync(id);
        if (item is null) return NotFound();
        item.MaVacXin = model.MaVacXin;
        item.NgaySanXuat = model.NgaySanXuat;
        item.Hsd = model.Hsd;
        item.TrangThai = model.TrangThai;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật thông tin lô vắc-xin.";
        return RedirectToAction(nameof(Inventory));
    }

    [HttpGet("StockHistory")]
    public async Task<IActionResult> StockHistory()
    {
        var data = await _db.TbLichSuKhoVacXin.AsNoTracking()
            .Include(x => x.MaLoCoSoNavigation)
                .ThenInclude(x => x.MaCoSoNavigation)
            .OrderByDescending(x => x.ThoiGian).Take(500).ToListAsync();
        return View(data);
    }

    private async Task LoadVaccines() =>
        ViewBag.Vaccines = await _db.TbDanhMucVacXin.AsNoTracking().OrderBy(x => x.TenVacXin).ToListAsync();

    [HttpPost("StockIn")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> StockIn(string maCoSo, string soLoVacXin, int soLuong)
    {
        if (soLuong <= 0) { TempData["Error"] = "Số lượng nhập phải lớn hơn 0."; return RedirectToAction(nameof(Inventory)); }
        var batch = await _db.TbLoVacXin.FindAsync(soLoVacXin);
        if (batch is null || batch.TrangThai != "Đang lưu hành" || batch.Hsd < DateOnly.FromDateTime(DateTime.Today))
        { TempData["Error"] = "Lô không tồn tại, đã ngừng lưu hành hoặc đã hết hạn."; return RedirectToAction(nameof(Inventory)); }
        if (!await _db.TbCoSoYte.AnyAsync(x => x.MaCoSo == maCoSo))
        { TempData["Error"] = "Cơ sở y tế không tồn tại."; return RedirectToAction(nameof(Inventory)); }

        await using var transaction = await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var row = await _db.TbCoSoLoVacXin.FirstOrDefaultAsync(x => x.MaCoSo == maCoSo && x.SoLoVacXin == soLoVacXin);
        if (row is null)
        {
            row = new TbCoSoLoVacXin { MaLoCoSo = "KHO" + Guid.NewGuid().ToString("N")[..20].ToUpperInvariant(), MaCoSo = maCoSo, SoLoVacXin = soLoVacXin, SoLuongNhap = soLuong, SoLuongTon = soLuong, TrangThai = "Đang sử dụng" };
            _db.TbCoSoLoVacXin.Add(row);
        }
        else
        {
            if (row.TrangThai == "Đã niêm phong") { await transaction.RollbackAsync(); TempData["Error"] = "Lô đã niêm phong, không thể nhập thêm."; return RedirectToAction(nameof(Inventory)); }
            if (row.TrangThai == "Hết hàng") row.TrangThai = "Đang sử dụng";
            row.SoLuongNhap += soLuong;
            row.SoLuongTon += soLuong;
        }
        var before = row.SoLuongTon - soLuong;
        _db.TbLichSuKhoVacXin.Add(new TbLichSuKhoVacXin { MaLoCoSo = row.MaLoCoSo, LoaiGiaoDich = "Nhập kho", SoLuong = soLuong, SoLuongTruoc = before, SoLuongSau = row.SoLuongTon, LyDo = "Nhập bổ sung vào cơ sở", NguoiThucHien = User.Identity?.Name, ThoiGian = DateTime.Now });
        try { await _db.SaveChangesAsync(); await transaction.CommitAsync(); TempData["Success"] = "Đã nhập kho và lưu lịch sử giao dịch."; }
        catch (DbUpdateException) { await transaction.RollbackAsync(); TempData["Error"] = "Không thể nhập kho. Hãy kiểm tra dữ liệu và ràng buộc CSDL."; }
        return RedirectToAction(nameof(Inventory));
    }

    [HttpPost("StockOut")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> StockOut(string maLoCoSo, int soLuong)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var row = await _db.TbCoSoLoVacXin.FirstOrDefaultAsync(x => x.MaLoCoSo == maLoCoSo);
        if (row is null) return NotFound();
        var batch = await _db.TbLoVacXin.FindAsync(row.SoLoVacXin);
        if (soLuong <= 0 || soLuong > row.SoLuongTon || row.TrangThai != "Đang sử dụng" || batch is null || batch.Hsd < DateOnly.FromDateTime(DateTime.Today))
        {
            await transaction.RollbackAsync();
            TempData["Error"] = "Số lượng xuất không hợp lệ, vượt tồn, lô bị khóa hoặc đã hết hạn.";
            return RedirectToAction(nameof(Inventory));
        }
        var before = row.SoLuongTon;
        row.SoLuongTon -= soLuong;
        if (row.SoLuongTon == 0) row.TrangThai = "Hết hàng";
        _db.TbLichSuKhoVacXin.Add(new TbLichSuKhoVacXin { MaLoCoSo = row.MaLoCoSo, LoaiGiaoDich = "Xuất kho", SoLuong = soLuong, SoLuongTruoc = before, SoLuongSau = row.SoLuongTon, LyDo = "Xuất kho", NguoiThucHien = User.Identity?.Name, ThoiGian = DateTime.Now });
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["Success"] = "Đã xuất kho và lưu lịch sử giao dịch.";
        return RedirectToAction(nameof(Inventory));
    }

    [HttpPost("SealBatch")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SealBatch(string maLoCoSo, string lyDo)
    {
        var row = await _db.TbCoSoLoVacXin.FindAsync(maLoCoSo);
        if (row is null) return NotFound();
        if (string.IsNullOrWhiteSpace(lyDo)) { TempData["Error"] = "Cần nhập lý do niêm phong."; return RedirectToAction(nameof(Inventory)); }
        row.TrangThai = "Đã niêm phong";
        row.LyDoNiemPhong = lyDo.Trim();
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Inventory));
    }

    [HttpGet("Reports")]
    public async Task<IActionResult> Reports()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var items = await _db.TbCoSoLoVacXin.AsNoTracking()
            .Include(x => x.MaCoSoNavigation)
            .Include(x => x.SoLoVacXinNavigation).ThenInclude(x => x.MaVacXinNavigation)
            .ToListAsync();
        ViewBag.TotalStock = items.Sum(x => x.SoLuongTon);
        ViewBag.NearExpiry = items.Where(x => x.SoLoVacXinNavigation.Hsd >= today && x.SoLoVacXinNavigation.Hsd <= today.AddDays(90)).ToList();
        ViewBag.Expired = items.Where(x => x.SoLoVacXinNavigation.Hsd < today).ToList();
        ViewBag.ByFacility = items.GroupBy(x => x.MaCoSoNavigation.TenCoSo)
            .Select(g => new { Facility = g.Key, Stock = g.Sum(x => x.SoLuongTon), Batches = g.Count() }).ToList();
        return View();
    }

    [HttpGet("Reports/ExportInventory")]
    public async Task<IActionResult> ExportInventory()
    {
        var rows = await _db.TbCoSoLoVacXin.AsNoTracking()
            .Include(x => x.MaCoSoNavigation)
            .Include(x => x.SoLoVacXinNavigation).ThenInclude(x => x.MaVacXinNavigation)
            .OrderBy(x => x.MaCoSoNavigation.TenCoSo)
            .ThenBy(x => x.SoLoVacXinNavigation.Hsd)
            .ToListAsync();

        static string Csv(string? value) => "\"" + (value ?? "").Replace("\"", "\"\"") + "\"";
        var lines = new List<string>
        {
            "MaCoSo,TenCoSo,MaVacXin,TenVacXin,SoLoVacXin,NgaySanXuat,HSD,SoLuongNhap,SoLuongTon,TrangThai"
        };
        lines.AddRange(rows.Select(x => string.Join(",", new[]
        {
            Csv(x.MaCoSo), Csv(x.MaCoSoNavigation.TenCoSo), Csv(x.SoLoVacXinNavigation.MaVacXin),
            Csv(x.SoLoVacXinNavigation.MaVacXinNavigation.TenVacXin), Csv(x.SoLoVacXin),
            Csv(x.SoLoVacXinNavigation.NgaySanXuat?.ToString("yyyy-MM-dd")),
            Csv(x.SoLoVacXinNavigation.Hsd.ToString("yyyy-MM-dd")), x.SoLuongNhap.ToString(),
            x.SoLuongTon.ToString(), Csv(x.TrangThai)
        })));
        var content = "\uFEFF" + string.Join("\r\n", lines);
        return File(System.Text.Encoding.UTF8.GetBytes(content), "text/csv; charset=utf-8", $"BaoCaoTonKho_{DateTime.Now:yyyyMMdd_HHmm}.csv");
    }

    private async Task LoadFacilities() =>
        ViewBag.Facilities = await _db.TbCoSoYte.AsNoTracking().OrderBy(x => x.TenCoSo).ToListAsync();
}
