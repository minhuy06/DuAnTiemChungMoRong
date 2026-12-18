import { apiFetch, requireParentAuth, getCurrentUser, clearAuthSession } from "../apiClient.js";
import { renderNavbar } from "../components/navbar.js";

const alertBox = document.getElementById("history-alert");
const childrenCards = document.getElementById("children-cards");
const filterForm = document.getElementById("filter-form");
const filterChild = document.getElementById("filter-child");
const filterFrom = document.getElementById("filter-from");
const filterTo = document.getElementById("filter-to");
const filterVaccine = document.getElementById("filter-vaccine");
const btnResetFilter = document.getElementById("btn-reset-filter");
const historyTbody = document.getElementById("history-tbody");
const resultCount = document.getElementById("result-count");
const listView = document.getElementById("list-view");
const detailView = document.getElementById("detail-view");
const detailContent = document.getElementById("detail-content");
const btnBackList = document.getElementById("btn-back-list");

function escapeHtml(value) {
    return String(value ?? "")
        .replaceAll("&", "&amp;")
        .replaceAll("<", "&lt;")
        .replaceAll(">", "&gt;")
        .replaceAll("\"", "&quot;")
        .replaceAll("'", "&#39;");
}

function showAlert(msg, type = "danger") {
    alertBox.className = `alert alert-${type} py-2 small`;
    alertBox.textContent = msg;
}

function hideAlert() {
    alertBox.classList.add("d-none");
}

function formatDate(iso) {
    if (!iso) return "Chưa cập nhật";
    const d = new Date(iso);
    if (Number.isNaN(d.getTime())) {
        const parts = String(iso).substring(0, 10).split("-");
        return parts.length === 3 ? `${parts[2]}/${parts[1]}/${parts[0]}` : iso;
    }
    return d.toLocaleDateString("vi-VN");
}

function formatDateTime(iso) {
    if (!iso) return "Chưa cập nhật";
    const d = new Date(iso);
    if (Number.isNaN(d.getTime())) return iso;
    return `${d.toLocaleDateString("vi-VN")} ${d.toLocaleTimeString("vi-VN", { hour: "2-digit", minute: "2-digit" })}`;
}

function gcnBadgeClass(status) {
    if (status === "Đang hiệu lực") return "bg-success";
    if (status === "Đã thu hồi") return "bg-danger";
    return "bg-secondary";
}

async function loadChildrenAndVaccines() {
    const [childRes, vaccineRes] = await Promise.all([
        apiFetch("/immunization-book/children"),
        apiFetch("/immunization-book/vaccines")
    ]);

    if (childRes.ok && childRes.body?.success) {
        const children = childRes.body.data || [];
        filterChild.innerHTML = `<option value="">-- Tất cả trẻ thuộc giám hộ --</option>` +
            children.map(c => `<option value="${escapeHtml(c.maHoSoTre)}">${escapeHtml(c.hoTen)} (${formatDate(c.ngaySinh)})</option>`).join("");

        childrenCards.innerHTML = children.length === 0
            ? `<div class="col-12"><div class="alert alert-info small mb-0">Tài khoản chưa có hồ sơ trẻ em nào.</div></div>`
            : children.map(c => `
                <div class="col-md-4">
                    <div class="card border-0 shadow-sm p-3 h-100 child-card" data-child-id="${escapeHtml(c.maHoSoTre)}" style="cursor:pointer;">
                        <div class="d-flex justify-content-between align-items-start">
                            <div>
                                <div class="fw-bold text-primary">${escapeHtml(c.hoTen)}</div>
                                <small class="text-muted">${escapeHtml(c.quanHeVoiTre)} • Sinh ${formatDate(c.ngaySinh)}</small>
                            </div>
                            <span class="badge bg-primary rounded-pill">${c.tongSoMuiDaTiem} mũi</span>
                        </div>
                        ${c.tienSuDiUng ? `<div class="mt-2"><span class="badge bg-danger-subtle text-danger">Dị ứng: ${escapeHtml(c.tienSuDiUng)}</span></div>` : ""}
                    </div>
                </div>
            `).join("");

        childrenCards.querySelectorAll(".child-card").forEach(card => {
            card.addEventListener("click", () => {
                filterChild.value = card.dataset.childId || "";
                showListView();
                loadHistory();
            });
        });
    }

    if (vaccineRes.ok && vaccineRes.body?.success) {
        const vaccines = vaccineRes.body.data || [];
        filterVaccine.innerHTML = `<option value="">-- Tất cả vắc-xin --</option>` +
            vaccines.map(v => `<option value="${escapeHtml(v.maVacXin)}">${escapeHtml(v.tenVacXin)}</option>`).join("");
    }
}

async function loadHistory() {
    hideAlert();

    const tuNgay = filterFrom.value;
    const denNgay = filterTo.value;
    if (tuNgay && denNgay && tuNgay > denNgay) {
        showAlert("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
        return;
    }

    const params = new URLSearchParams();
    if (filterChild.value) params.set("maHoSoTre", filterChild.value);
    if (tuNgay) params.set("tuNgay", tuNgay);
    if (denNgay) params.set("denNgay", denNgay);
    if (filterVaccine.value) params.set("maVacXin", filterVaccine.value);

    const qs = params.toString();
    historyTbody.innerHTML = `<tr><td colspan="8" class="text-center text-muted py-4">Đang tải lịch sử tiêm chủng...</td></tr>`;

    try {
        const { ok, body } = await apiFetch(`/immunization-book/history${qs ? `?${qs}` : ""}`);
        if (!ok || !body?.success) {
            showAlert(body?.message || "Không tải được lịch sử tiêm chủng.");
            historyTbody.innerHTML = `<tr><td colspan="8" class="text-center text-muted py-4">Chưa thể tải dữ liệu.</td></tr>`;
            return;
        }

        const list = body.data || [];
        resultCount.textContent = `${list.length} mũi`;

        if (list.length === 0) {
            historyTbody.innerHTML = `<tr><td colspan="8" class="text-center text-muted py-4">Chưa có mũi tiêm đã thực hiện nào khớp với bộ lọc.</td></tr>`;
            return;
        }

        historyTbody.innerHTML = list.map(item => `
            <tr>
                <td class="small text-muted">${escapeHtml(item.maThucHienTiem)}</td>
                <td class="small">${formatDateTime(item.thoiDiemTiem)}</td>
                <td class="fw-semibold">${escapeHtml(item.tenTre)}</td>
                <td>
                    <div class="fw-semibold">${escapeHtml(item.tenVacXin)}</div>
                    <small class="text-muted">${escapeHtml(item.trangThaiTheoDoi)}</small>
                </td>
                <td class="text-center"><span class="badge bg-info text-dark">Mũi ${item.thuTuMuiTiem}</span></td>
                <td class="small">
                    <div>Lô: <strong>${escapeHtml(item.soLoVacXin)}</strong></div>
                    <div class="text-muted">${escapeHtml(item.tenCoSo)}</div>
                </td>
                <td>
                    ${item.soGcn
                        ? `<span class="badge ${gcnBadgeClass(item.trangThaiGcn)}">${escapeHtml(item.soGcn)}</span><div class="small text-muted">${escapeHtml(item.trangThaiGcn)}</div>`
                        : `<span class="text-muted small">Chưa cấp</span>`}
                </td>
                <td class="text-end">
                    <button type="button" class="btn btn-outline-primary btn-sm btn-view-detail" data-id="${escapeHtml(item.maThucHienTiem)}">
                        Xem chi tiết
                    </button>
                </td>
            </tr>
        `).join("");

        historyTbody.querySelectorAll(".btn-view-detail").forEach(btn => {
            btn.addEventListener("click", () => loadDetail(btn.dataset.id));
        });
    } catch (err) {
        showAlert(err.message || "Lỗi kết nối máy chủ.");
    }
}

async function loadDetail(maThucHienTiem) {
    hideAlert();
    try {
        const { ok, body } = await apiFetch(`/immunization-book/history/${encodeURIComponent(maThucHienTiem)}`);
        if (!ok || !body?.success) {
            showAlert(body?.message || "Không tải được chi tiết mũi tiêm.");
            return;
        }

        const d = body.data;
        listView.classList.add("d-none");
        detailView.classList.remove("d-none");

        detailContent.innerHTML = `
            <div class="card shadow-sm border-0 p-4">
                <div class="d-flex flex-wrap justify-content-between align-items-start gap-3 border-bottom pb-3 mb-3">
                    <div>
                        <h5 class="fw-bold text-primary mb-1">Chi tiết mũi tiêm: ${escapeHtml(d.tenVacXin)} (Mũi ${d.thuTuMuiTiem})</h5>
                        <div class="small text-muted">Mã mũi: ${escapeHtml(d.maThucHienTiem)} • Hồ sơ tiêm: ${escapeHtml(d.maHoSoTiemChung)}</div>
                    </div>
                    ${d.soGcn ? `<span class="badge ${gcnBadgeClass(d.trangThaiGcn)} px-3 py-2">${escapeHtml(d.soGcn)} (${escapeHtml(d.trangThaiGcn)})</span>` : ""}
                </div>

                <div class="row g-4">
                    <div class="col-lg-8">
                        <h6 class="fw-bold mb-2">Thông tin trẻ &amp; Mũi tiêm</h6>
                        <div class="row small g-2 border rounded p-3 bg-light mb-3">
                            <div class="col-md-6"><strong>Họ và tên trẻ:</strong> ${escapeHtml(d.tenTre)}</div>
                            <div class="col-md-6"><strong>Ngày sinh:</strong> ${formatDate(d.ngaySinhTre)}</div>
                            <div class="col-md-6"><strong>Người giám hộ:</strong> ${escapeHtml(d.tenPhuHuynh)}</div>
                            <div class="col-md-6"><strong>Mã định danh trẻ:</strong> ${escapeHtml(d.maDinhDanhTre || "Chưa cập nhật")}</div>
                            <div class="col-md-6"><strong>Thời điểm tiêm:</strong> ${formatDateTime(d.thoiDiemTiem)}</div>
                            <div class="col-md-6"><strong>Số lô vắc-xin:</strong> ${escapeHtml(d.soLoVacXin)} (HSD: ${formatDate(d.hsdLo)})</div>
                            <div class="col-md-6"><strong>Liều lượng / Đường tiêm:</strong> ${d.lieuLuong} ${escapeHtml(d.donVi)} (${escapeHtml(d.duongTiem)})</div>
                            <div class="col-md-6"><strong>Vị trí tiêm:</strong> ${escapeHtml(d.viTriTiem)}</div>
                            <div class="col-md-12"><strong>Cơ sở thực hiện:</strong> ${escapeHtml(d.tenCoSo)} ${d.diaChiCoSo ? `(${escapeHtml(d.diaChiCoSo)})` : ""}</div>
                        </div>

                        <h6 class="fw-bold mb-2">Chuyên môn &amp; Theo dõi sau tiêm</h6>
                        <div class="row small g-2 border rounded p-3">
                            <div class="col-md-6"><strong>Bác sĩ khám sàng lọc:</strong> ${escapeHtml(d.tenBacSiKham)}</div>
                            <div class="col-md-6"><strong>Bác sĩ thực hiện tiêm:</strong> ${escapeHtml(d.tenBacSiTiem)}</div>
                            <div class="col-md-6"><strong>Kết quả sàng lọc:</strong> ${escapeHtml(d.ketQuaSangLoc)}</div>
                            <div class="col-md-6"><strong>Sinh hiệu lúc khám:</strong> ${d.nhietDoSangLoc ?? "-"} °C • ${d.canNangSangLoc ?? "-"} kg</div>
                            <div class="col-md-6"><strong>Theo dõi sau tiêm:</strong> ${escapeHtml(d.ketQuaTheoDoiSauTiem)}</div>
                            <div class="col-md-6"><strong>Ghi nhận phản ứng:</strong> ${escapeHtml(d.phanUngSauTiem || "Chưa cập nhật")}</div>
                        </div>
                    </div>

                    <div class="col-lg-4">
                        <div class="border rounded p-3 text-center bg-light h-100 d-flex flex-column justify-content-between">
                            <div>
                                <h6 class="fw-bold text-primary mb-2">Giấy chứng nhận điện tử</h6>
                                ${d.soGcn
                                    ? `
                                        <div class="mb-2">
                                            ${d.qrDataUri ? `<img src="${d.qrDataUri}" alt="QR Chứng nhận" class="img-fluid border rounded bg-white p-2" style="max-width: 180px;" />` : ""}
                                        </div>
                                        <div class="small fw-bold">${escapeHtml(d.soGcn)} (Phiên bản v${d.phienBanGcn || 1})</div>
                                        <div class="small text-muted mb-2">Mã QR: ${escapeHtml(d.qrDinhDanh)}</div>
                                        <div class="small">Cấp lúc: ${formatDateTime(d.ngayCapGcn)}</div>
                                    `
                                    : `<div class="text-muted small py-4">Chưa có giấy chứng nhận điện tử cho mũi tiêm này.</div>`
                                }
                            </div>
                            ${(d.vacXinHenTiem || d.ngayHenTiep)
                                ? `<div class="alert alert-info py-2 small mt-3 mb-0 text-start">
                                        <strong>Nhắc lịch mũi tiếp theo:</strong><br/>
                                        ${escapeHtml(d.vacXinHenTiem || "Theo lịch")} ${d.ngayHenTiep ? `— ${formatDate(d.ngayHenTiep)}` : ""}
                                   </div>`
                                : ""}
                        </div>
                    </div>
                </div>
            </div>
        `;
    } catch (err) {
        showAlert(err.message || "Lỗi khi tải chi tiết mũi tiêm.");
    }
}

function showListView() {
    detailView.classList.add("d-none");
    listView.classList.remove("d-none");
}

filterForm.addEventListener("submit", (e) => {
    e.preventDefault();
    loadHistory();
});

btnResetFilter.addEventListener("click", () => {
    filterFrom.value = "";
    filterTo.value = "";
    filterVaccine.value = "";
    loadHistory();
});

btnBackList.addEventListener("click", showListView);

if (requireParentAuth()) {
    const user = getCurrentUser();
    if (user?.maVaiTro && user.maVaiTro !== "VT_PHUHUYNH") {
        clearAuthSession();
        window.location.href = "/login.html";
    } else {
        renderNavbar();
        loadChildrenAndVaccines().then(() => loadHistory());
    }
}
