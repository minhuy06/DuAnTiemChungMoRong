import { getCurrentUser, clearAuthSession } from "./apiClient.js";

const $ = (id) => document.getElementById(id);
const money = (value) => new Intl.NumberFormat("vi-VN").format(value || 0) + " đ";
function renderAuthNav() {
  const host = $("navAuth");
  if (!host) return;
  const user = getCurrentUser();
  if (!user) {
    host.innerHTML = '<a href="/login.html" class="nav-login">Đăng nhập</a><a href="/register.html" class="nav-register">Đăng ký</a>';
    return;
  }
  host.innerHTML = `<a href="/profile.html" class="nav-register">Hồ sơ: ${escapeHtml(user.hoTen || "Phụ huynh")}</a><button id="publicLogout" class="nav-login" type="button">Đăng xuất</button>`;
  $("publicLogout")?.addEventListener("click", () => { clearAuthSession(); window.location.reload(); });
}
async function request(path) {
  const response = await fetch(`/api/catalog/${path}`);
  if (!response.ok) throw new Error("Không thể tải dữ liệu. Vui lòng thử lại.");
  return response.json();
}
function showError(target, message) { $(target).innerHTML = `<div class="item">${message}</div>`; }
async function loadVaccines() {
  const params = new URLSearchParams();
  ["keyword","age","group","minPrice","maxPrice"].forEach(id => {
    const value = $(id).value.trim();
    if (value) params.set(({keyword:"keyword",age:"age",group:"group",minPrice:"minPrice",maxPrice:"maxPrice"})[id], value);
  });
  try {
    const result = await request(`vaccines?${params.toString()}`);
    $("vaccineResults").innerHTML = result.data.length ? result.data.map(v => `
      <article class="item"><span class="tag">${v.nhomChuongTrinh}</span><h3>${escapeHtml(v.tenVacXin)}</h3>
      <p>${escapeHtml(v.moTa || "")}</p><p><b>Nhà sản xuất:</b> ${escapeHtml(v.nhaSanXuat)}</p>
      <p><b>Độ tuổi:</b> ${escapeHtml(v.doTuoiChiDinh)}</p><p><b>Số mũi cơ bản:</b> ${v.soMuiCoBan}</p>
      <p class="price">${money(v.donGia)}</p></article>`).join("") : `<p class="muted">Không tìm thấy vắc-xin phù hợp.</p>`;
  } catch(e) { showError("vaccineResults", e.message); }
}
function escapeHtml(value) {
  return String(value ?? "").replace(/[&<>"']/g, c => ({"&":"&amp;","<":"&lt;",">":"&gt;",'"':"&quot;","'":"&#39;"}[c]));
}
async function loadFacilities() {
  try {
    const result = await request("facilities");
    $("facilityResults").innerHTML = result.data.map(f => `<article class="item"><h3>${escapeHtml(f.tenCoSo)}</h3>
      <span class="tag">${escapeHtml(f.loaiCoSo)}</span><p>${escapeHtml(f.diaChi || "Chưa cập nhật địa chỉ")}</p>
      <p><b>Điện thoại:</b> ${escapeHtml(f.sdt || "Chưa cập nhật")}</p><p><b>Giờ làm việc:</b> ${escapeHtml(f.gioLamViec || "Liên hệ cơ sở")}</p></article>`).join("") || `<p>Chưa có dữ liệu cơ sở.</p>`;
  } catch(e) { showError("facilityResults", e.message); }
}
async function loadGuides() {
  try {
    const result = await request("guides");
    $("guideResults").innerHTML = result.data.map(g => `<article class="item"><span class="tag">${escapeHtml(g.category)}</span><h3>${escapeHtml(g.title)}</h3><p>${escapeHtml(g.summary)}</p></article>`).join("");
  } catch(e) { showError("guideResults", e.message); }
}
renderAuthNav();
$("searchVaccines").addEventListener("click", loadVaccines);
loadVaccines(); loadFacilities(); loadGuides();

async function loadTimeSlots() {
  try {
    const result = await request("time-slots");
    $("timeSlotResults").innerHTML = result.data.map(t => `<article class="item"><span class="tag">${escapeHtml(t.caLam)}</span><h3>${escapeHtml(String(t.gioBatDau).slice(0,5))} – ${escapeHtml(String(t.gioKetThuc).slice(0,5))}</h3><p><b>Ngày áp dụng:</b> ${escapeHtml(t.ngayApDung)}</p><p><b>Sức tiếp nhận:</b> ${t.soCaToiDa} ca</p><p><b>Khóa đặt lịch:</b> trước ${t.khoaDatLich} ngày</p></article>`).join("") || `<p class="muted">Chưa có khung giờ hoạt động.</p>`;
  } catch(e) { showError("timeSlotResults", e.message); }
}
loadTimeSlots();
