import { apiFetch, requireParentAuth } from "../apiClient.js";
import { renderNavbar, renderFooter } from "../components/navbar.js";
import { createPager, statusClass } from "../pager.js";

const listHost = document.getElementById("children-list");
const listWrap = document.getElementById("children-wrap");
const emptyBox = document.getElementById("children-empty");
const pageAlert = document.getElementById("children-alert");
const pagerHost = document.getElementById("children-pager");
const countEl = document.getElementById("children-count");
const form = document.getElementById("child-form");
const formAlert = document.getElementById("child-form-alert");
const btnSave = document.getElementById("btn-save-child");
const modalEl = document.getElementById("childModal");
const modalTitle = document.getElementById("childModalTitle");
const btnAdd = document.getElementById("btn-add-child");

let childModal = null;
const pager = createPager({
    pageSize: 6,
    onChange: (state) => {
        renderChildren(state.items, state.totalItems);
        pager.render(pagerHost);
    }
});

function showAlert(box, message, type = "danger") {
    box.className = `alert alert-${type} py-2 small`;
    box.textContent = message;
}

function hideAlert(box) {
    box.classList.add("d-none");
    box.textContent = "";
}

function formatDate(value) {
    if (!value) return "—";
    const raw = String(value).substring(0, 10);
    const [y, m, d] = raw.split("-");
    return y && m && d ? `${d}/${m}/${y}` : raw;
}

function calcAge(ngaySinh) {
    if (!ngaySinh) return "";
    const birth = new Date(String(ngaySinh).substring(0, 10));
    if (Number.isNaN(birth.getTime())) return "";

    const today = new Date();
    let years = today.getFullYear() - birth.getFullYear();
    let months = today.getMonth() - birth.getMonth();
    if (today.getDate() < birth.getDate()) months -= 1;
    if (months < 0) {
        years -= 1;
        months += 12;
    }

    if (years <= 0) return `${Math.max(months, 0)} tháng`;
    if (months === 0) return `${years} tuổi`;
    return `${years} tuổi ${months} tháng`;
}

function statusBadge(trangThai) {
    const text = trangThai || "Chưa xác minh";
    return `<span class="tcmr-status ${statusClass(text)}">${escapeHtml(text)}</span>`;
}

function resetForm() {
    form.reset();
    document.getElementById("maHoSoTre").value = "";
    document.getElementById("gioiTinh").value = "Nam";
    document.getElementById("quanHeVoiTre").value = "Cha";
    hideAlert(formAlert);
    modalTitle.textContent = "Thêm hồ sơ trẻ";
    btnSave.textContent = "Lưu hồ sơ";
}

function fillForm(child) {
    document.getElementById("maHoSoTre").value = child.maHoSoTre || "";
    document.getElementById("hoTen").value = child.hoTen || "";
    document.getElementById("ngaySinh").value = child.ngaySinh ? String(child.ngaySinh).substring(0, 10) : "";
    document.getElementById("gioiTinh").value = child.gioiTinh || "Khác";

    const quanHe = child.quanHeVoiTre || "Khác";
    const select = document.getElementById("quanHeVoiTre");
    const hasOption = [...select.options].some((o) => o.value === quanHe);
    if (!hasOption) {
        const opt = document.createElement("option");
        opt.value = quanHe;
        opt.textContent = quanHe;
        select.appendChild(opt);
    }
    select.value = quanHe;

    document.getElementById("maDinhDanh").value = child.maDinhDanh || "";
    document.getElementById("tienSuDiUng").value = child.tienSuDiUng || "";
    modalTitle.textContent = "Cập nhật hồ sơ trẻ";
    btnSave.textContent = "Cập nhật";
    hideAlert(formAlert);
}

function renderChildren(items, totalItems = items.length) {
    listHost.innerHTML = "";
    countEl.textContent = String(totalItems);

    if (!totalItems) {
        emptyBox.classList.remove("d-none");
        listWrap.classList.add("d-none");
        return;
    }

    emptyBox.classList.add("d-none");
    listWrap.classList.remove("d-none");

    for (const child of items) {
        const col = document.createElement("div");
        col.className = "col-md-6 col-xl-4";
        col.innerHTML = `
            <div class="tcmr-card tcmr-child-card h-100">
                <div class="p-3 p-md-4 h-100 d-flex flex-column">
                    <div class="d-flex justify-content-between align-items-start gap-2 mb-2">
                        <div class="fw-bold text-primary">${escapeHtml(child.hoTen)}</div>
                        ${statusBadge(child.trangThai)}
                    </div>
                    <dl class="row small mb-3 g-1">
                        <dt class="col-5 text-muted">Ngày sinh</dt>
                        <dd class="col-7 mb-0">${formatDate(child.ngaySinh)} <span class="text-muted">(${calcAge(child.ngaySinh)})</span></dd>
                        <dt class="col-5 text-muted">Giới tính</dt>
                        <dd class="col-7 mb-0">${escapeHtml(child.gioiTinh || "—")}</dd>
                        <dt class="col-5 text-muted">Quan hệ</dt>
                        <dd class="col-7 mb-0">${escapeHtml(child.quanHeVoiTre || "—")}</dd>
                        <dt class="col-5 text-muted">Mã ĐD</dt>
                        <dd class="col-7 mb-0">${escapeHtml(child.maDinhDanh || "—")}</dd>
                        <dt class="col-5 text-muted">Dị ứng</dt>
                        <dd class="col-7 mb-0">${escapeHtml(child.tienSuDiUng || "Không ghi nhận")}</dd>
                    </dl>
                    <button type="button" class="btn btn-outline-primary btn-sm mt-auto btn-edit-child" data-id="${escapeHtml(child.maHoSoTre)}">
                        Sửa hồ sơ
                    </button>
                </div>
            </div>
        `;
        listHost.appendChild(col);
    }

    listHost.querySelectorAll(".btn-edit-child").forEach((btn) => {
        btn.addEventListener("click", async () => {
            const id = btn.getAttribute("data-id");
            await openEdit(id);
        });
    });
}

async function loadChildren() {
    hideAlert(pageAlert);
    try {
        const { ok, body } = await apiFetch("/children");
        if (!ok || !body?.success) {
            showAlert(pageAlert, body?.message || "Không thể tải danh sách hồ sơ trẻ.");
            emptyBox.classList.add("d-none");
            listWrap.classList.add("d-none");
            listHost.innerHTML = "";
            return;
        }
        pager.setItems(Array.isArray(body.data) ? body.data : []);
    } catch (err) {
        showAlert(pageAlert, err.message || "Lỗi kết nối máy chủ.");
    }
}

async function openEdit(maHoSoTre) {
    hideAlert(formAlert);
    try {
        const { ok, body } = await apiFetch(`/children/${encodeURIComponent(maHoSoTre)}`);
        if (!ok || !body?.success) {
            showAlert(pageAlert, body?.message || "Không tải được hồ sơ trẻ.");
            return;
        }
        fillForm(body.data);
        childModal.show();
    } catch (err) {
        showAlert(pageAlert, err.message || "Lỗi kết nối máy chủ.");
    }
}

form.addEventListener("submit", async (e) => {
    e.preventDefault();
    hideAlert(formAlert);

    const maHoSoTre = document.getElementById("maHoSoTre").value.trim();
    const maDinhDanh = document.getElementById("maDinhDanh").value.trim();

    if (maDinhDanh && !/^\d{12}$/.test(maDinhDanh)) {
        showAlert(formAlert, "Mã định danh phải gồm đúng 12 chữ số (để trống nếu chưa có).");
        return;
    }

    const dto = {
        hoTen: document.getElementById("hoTen").value.trim(),
        ngaySinh: document.getElementById("ngaySinh").value,
        gioiTinh: document.getElementById("gioiTinh").value,
        quanHeVoiTre: document.getElementById("quanHeVoiTre").value,
        maDinhDanh,
        tienSuDiUng: document.getElementById("tienSuDiUng").value.trim()
    };

    btnSave.disabled = true;
    const oldText = btnSave.textContent;
    btnSave.textContent = "Đang lưu...";

    try {
        const isEdit = Boolean(maHoSoTre);
        const { ok, body } = await apiFetch(
            isEdit ? `/children/${encodeURIComponent(maHoSoTre)}` : "/children",
            {
                method: isEdit ? "PUT" : "POST",
                body: JSON.stringify(dto)
            }
        );

        if (!ok || !body?.success) {
            showAlert(formAlert, body?.message || "Lưu hồ sơ trẻ thất bại.");
            return;
        }

        childModal.hide();
        showAlert(pageAlert, body.message || (isEdit ? "Cập nhật thành công." : "Thêm hồ sơ thành công."), "success");
        await loadChildren();
    } catch (err) {
        showAlert(formAlert, err.message || "Không thể kết nối máy chủ.");
    } finally {
        btnSave.disabled = false;
        btnSave.textContent = oldText;
    }
});

btnAdd?.addEventListener("click", () => resetForm());
modalEl?.addEventListener("hidden.bs.modal", () => resetForm());

function escapeHtml(value) {
    return String(value ?? "")
        .replaceAll("&", "&amp;")
        .replaceAll("<", "&lt;")
        .replaceAll(">", "&gt;")
        .replaceAll('"', "&quot;")
        .replaceAll("'", "&#39;");
}

if (requireParentAuth()) {
    renderNavbar();
    renderFooter();
    childModal = new bootstrap.Modal(modalEl);
    loadChildren();
}
