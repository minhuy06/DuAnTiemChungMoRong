import { apiFetch, requireParentAuth } from "../apiClient.js";
import { renderNavbar, renderFooter } from "../components/navbar.js";
import { createPager, statusClass } from "../pager.js";

const tbody = document.getElementById("appointments-tbody");
const pageAlert = document.getElementById("appointments-alert");
const pagerHost = document.getElementById("appointments-pager");
const countEl = document.getElementById("appointments-count");
const bookForm = document.getElementById("book-form");
const bookAlert = document.getElementById("book-alert");
const cancelForm = document.getElementById("cancel-form");
const cancelAlert = document.getElementById("cancel-alert");
const btnSaveBook = document.getElementById("btn-save-book");
const btnConfirmCancel = document.getElementById("btn-confirm-cancel");
const facilityHint = document.getElementById("facility-hint");

const selChild = document.getElementById("maHoSoTre");
const selVaccine = document.getElementById("maVacXin");
const inputDate = document.getElementById("ngayHen");
const selSlot = document.getElementById("maKhungGio");
const selFacility = document.getElementById("maCoSo");
const editIdInput = document.getElementById("edit-maLichHen");
const bookModalTitle = document.getElementById("bookModalTitle");
const editHint = document.getElementById("edit-hint");

let bookModal = null;
let cancelModal = null;
let appointmentCache = [];

const pager = createPager({
    pageSize: 10,
    onChange: (state) => {
        renderAppointmentRows(state.items, state.totalItems);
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

function escapeHtml(value) {
    return String(value ?? "")
        .replaceAll("&", "&amp;")
        .replaceAll("<", "&lt;")
        .replaceAll(">", "&gt;")
        .replaceAll('"', "&quot;")
        .replaceAll("'", "&#39;");
}

function formatDate(value) {
    if (!value) return "—";
    const raw = String(value).substring(0, 10);
    const [y, m, d] = raw.split("-");
    return y && m && d ? `${d}/${m}/${y}` : raw;
}

function formatMoney(value) {
    const n = Number(value || 0);
    if (!n) return "Miễn phí";
    return n.toLocaleString("vi-VN") + " đ";
}

function statusBadge(trangThai) {
    const text = trangThai || "—";
    return `<span class="tcmr-status ${statusClass(text)}">${escapeHtml(text)}</span>`;
}

function renderAppointmentRows(items, totalItems) {
    countEl.textContent = String(totalItems);
    if (!totalItems) {
        tbody.innerHTML = `<tr><td colspan="7">
            <div class="tcmr-empty border-0 shadow-none py-5">
                <div class="tcmr-empty-title">Chưa có lịch hẹn</div>
                <p class="mb-0 small">Nhấn <strong>Đặt lịch</strong> để đăng ký tiêm chủng.</p>
            </div>
        </td></tr>`;
        pagerHost.innerHTML = "";
        return;
    }

    tbody.innerHTML = items.map((a) => `
        <tr>
            <td class="fw-semibold">${escapeHtml(a.tenTre)}</td>
            <td>${escapeHtml(a.tenVacXin)}</td>
            <td>${formatDate(a.ngayHen)}</td>
            <td>${escapeHtml(a.tenKhungGio)}</td>
            <td>
                <div>${escapeHtml(a.tenCoSo)}</div>
                <div class="small text-muted">${escapeHtml(a.tenPhong)}</div>
            </td>
            <td>${statusBadge(a.trangThai)}</td>
            <td class="text-end text-nowrap">
                ${a.coTheSua
                    ? `<button type="button" class="btn btn-outline-primary btn-sm btn-edit" data-id="${escapeHtml(a.maLichHen)}">Sửa</button>`
                    : ""}
                ${a.coTheHuy
                    ? `<button type="button" class="btn btn-outline-danger btn-sm btn-cancel" data-id="${escapeHtml(a.maLichHen)}">Hủy</button>`
                    : (!a.coTheSua ? `<span class="text-muted small">—</span>` : "")}
            </td>
        </tr>
    `).join("");

    tbody.querySelectorAll(".btn-edit").forEach((btn) => {
        btn.addEventListener("click", () => openEdit(btn.getAttribute("data-id")));
    });

    tbody.querySelectorAll(".btn-cancel").forEach((btn) => {
        btn.addEventListener("click", () => {
            document.getElementById("cancel-maLichHen").value = btn.getAttribute("data-id") || "";
            document.getElementById("lyDoHuy").value = "";
            hideAlert(cancelAlert);
            cancelModal.show();
        });
    });
}

function setMinDate() {
    const d = new Date();
    d.setDate(d.getDate() + 2); // khớp KhoaDatLich mặc định = 2
    inputDate.min = d.toISOString().substring(0, 10);
    if (!inputDate.value || inputDate.value < inputDate.min) {
        inputDate.value = inputDate.min;
    }
}

function fillSelect(select, items, placeholder, mapFn) {
    select.innerHTML = `<option value="">${placeholder}</option>`;
    for (const item of items) {
        const opt = document.createElement("option");
        const mapped = mapFn(item);
        opt.value = mapped.value;
        opt.textContent = mapped.label;
        if (mapped.disabled) opt.disabled = true;
        select.appendChild(opt);
    }
}

async function loadAppointments() {
    hideAlert(pageAlert);
    try {
        const { ok, status, body } = await apiFetch("/appointments");
        if (!ok || !body?.success) {
            const detail = body?.message
                || (status === 404 ? "API lịch hẹn chưa được nạp. Hãy Restart WebsiteTCMR.Api rồi tải lại trang." : null)
                || `Không tải được lịch hẹn (HTTP ${status}).`;
            countEl.textContent = "0";
            tbody.innerHTML = `<tr><td colspan="7" class="text-center text-danger py-4">${escapeHtml(detail)}</td></tr>`;
            pagerHost.innerHTML = "";
            return;
        }

        appointmentCache = Array.isArray(body.data) ? body.data : [];
        pager.setItems(appointmentCache);
    } catch (err) {
        countEl.textContent = "0";
        appointmentCache = [];
        tbody.innerHTML = `<tr><td colspan="7" class="text-center text-danger py-4">${escapeHtml(err.message || "Lỗi kết nối.")}</td></tr>`;
        pagerHost.innerHTML = "";
    }
}

async function loadChildrenOptions() {
    const { ok, body } = await apiFetch("/children");
    if (!ok || !body?.success) {
        fillSelect(selChild, [], "-- Không tải được hồ sơ trẻ --", () => ({ value: "", label: "" }));
        return;
    }
    fillSelect(
        selChild,
        body.data || [],
        "-- Chọn hồ sơ trẻ --",
        (c) => ({ value: c.maHoSoTre, label: c.hoTen })
    );
}

async function loadVaccineOptions() {
    const { ok, body } = await apiFetch("/appointments/options/vaccines");
    if (!ok || !body?.success) {
        fillSelect(selVaccine, [], "-- Không tải được vắc-xin --", () => ({ value: "", label: "" }));
        return;
    }
    fillSelect(
        selVaccine,
        body.data || [],
        "-- Chọn vắc-xin --",
        (v) => ({
            value: v.maVacXin,
            label: `${v.tenVacXin} (${v.nhomChuongTrinh}) — ${formatMoney(v.donGia)}`
        })
    );
}

async function loadSlotOptions() {
    const ngayHen = inputDate.value;
    selSlot.disabled = true;
    selFacility.disabled = true;
    fillSelect(selFacility, [], "-- Chọn khung giờ trước --", () => ({ value: "", label: "" }));
    facilityHint.classList.add("d-none");

    if (!ngayHen) {
        fillSelect(selSlot, [], "-- Chọn ngày trước --", () => ({ value: "", label: "" }));
        return;
    }

    fillSelect(selSlot, [], "-- Đang tải khung giờ --", () => ({ value: "", label: "" }));
    const { ok, body } = await apiFetch(`/appointments/options/slots?ngayHen=${encodeURIComponent(ngayHen)}`);
    if (!ok || !body?.success) {
        fillSelect(selSlot, [], `-- ${body?.message || "Không có khung giờ"} --`, () => ({ value: "", label: "" }));
        return;
    }

    const slots = body.data || [];
    fillSelect(
        selSlot,
        slots,
        slots.length ? "-- Chọn khung giờ --" : "-- Không còn khung giờ phù hợp --",
        (s) => ({ value: s.maKhungGio, label: s.tenHienThi })
    );
    selSlot.disabled = slots.length === 0;
}

async function loadFacilityOptions() {
    const ngayHen = inputDate.value;
    const maKhungGio = selSlot.value;
    selFacility.disabled = true;
    facilityHint.classList.add("d-none");

    if (!ngayHen || !maKhungGio) {
        fillSelect(selFacility, [], "-- Chọn khung giờ trước --", () => ({ value: "", label: "" }));
        return;
    }

    fillSelect(selFacility, [], "-- Đang tải cơ sở --", () => ({ value: "", label: "" }));
    const qs = `ngayHen=${encodeURIComponent(ngayHen)}&maKhungGio=${encodeURIComponent(maKhungGio)}`;
    const { ok, body } = await apiFetch(`/appointments/options/facilities?${qs}`);
    if (!ok || !body?.success) {
        fillSelect(selFacility, [], `-- ${body?.message || "Không tải được cơ sở"} --`, () => ({ value: "", label: "" }));
        return;
    }

    const facilities = body.data || [];
    fillSelect(
        selFacility,
        facilities,
        facilities.length ? "-- Chọn cơ sở --" : "-- Không có cơ sở phù hợp --",
        (f) => ({
            value: f.maCoSo,
            label: f.conPhongTrong
                ? `${f.tenCoSo}`
                : `${f.tenCoSo} (hết phòng — liên hệ Lễ tân)`,
            disabled: !f.conPhongTrong
        })
    );
    selFacility.disabled = facilities.filter((f) => f.conPhongTrong).length === 0;

    if (facilities.length && facilities.every((f) => !f.conPhongTrong)) {
        facilityHint.textContent = "Tất cả cơ sở đã hết phòng cho khung giờ này. Vui lòng liên hệ Lễ tân để được hỗ trợ xếp phòng.";
        facilityHint.classList.remove("d-none");
        facilityHint.classList.add("text-danger");
    }
}

function resetBookForm() {
    bookForm.reset();
    editIdInput.value = "";
    bookModalTitle.textContent = "Đặt lịch hẹn";
    btnSaveBook.textContent = "Xác nhận đặt lịch";
    editHint.classList.add("d-none");
    setMinDate();
    hideAlert(bookAlert);
    facilityHint.classList.add("d-none");
    fillSelect(selSlot, [], "-- Chọn ngày trước --", () => ({ value: "", label: "" }));
    fillSelect(selFacility, [], "-- Chọn khung giờ trước --", () => ({ value: "", label: "" }));
    selSlot.disabled = true;
    selFacility.disabled = true;
}

async function openEdit(maLichHen) {
    const item = appointmentCache.find((a) => a.maLichHen === maLichHen);
    if (!item) {
        showAlert(pageAlert, "Không tìm thấy lịch hẹn để sửa.");
        return;
    }

    resetBookForm();
    editIdInput.value = item.maLichHen;
    bookModalTitle.textContent = "Sửa lịch hẹn";
    btnSaveBook.textContent = "Lưu thay đổi";
    editHint.classList.remove("d-none");
    hideAlert(bookAlert);

    await Promise.all([loadChildrenOptions(), loadVaccineOptions()]);

    const ngay = item.ngayHen ? String(item.ngayHen).substring(0, 10) : "";
    if (ngay && (!inputDate.min || ngay >= inputDate.min)) {
        inputDate.value = ngay;
    } else if (ngay) {
        // Cho phép giữ ngày cũ nếu vẫn còn trong quá khứ gần — nhưng API sẽ chặn nếu < hôm nay
        inputDate.min = ngay < inputDate.min ? ngay : inputDate.min;
        inputDate.value = ngay;
    }

    selChild.value = item.maHoSoTre || "";
    selVaccine.value = item.maVacXin || "";
    document.getElementById("noiDungKhaiBaoSucKhoe").value = item.noiDungKhaiBaoSucKhoe || "";

    await loadSlotOptions();
    if (item.maKhungGio) {
        selSlot.value = item.maKhungGio;
        selSlot.disabled = false;
    }
    await loadFacilityOptions();
    if (item.maCoSo) {
        // Cho phép giữ cơ sở hiện tại kể cả khi API đánh dấu hết phòng (vì đang sửa lịch cũ)
        if (![...selFacility.options].some((o) => o.value === item.maCoSo)) {
            const opt = document.createElement("option");
            opt.value = item.maCoSo;
            opt.textContent = item.tenCoSo || item.maCoSo;
            selFacility.appendChild(opt);
        }
        selFacility.value = item.maCoSo;
        selFacility.disabled = false;
    }

    bookModal.show();
}

inputDate.addEventListener("change", () => loadSlotOptions());
selSlot.addEventListener("change", () => loadFacilityOptions());

document.getElementById("btn-book-appointment")?.addEventListener("click", async () => {
    resetBookForm();
    hideAlert(bookAlert);
    await Promise.all([loadChildrenOptions(), loadVaccineOptions()]);
    await loadSlotOptions();
});

bookForm.addEventListener("submit", async (e) => {
    e.preventDefault();
    hideAlert(bookAlert);

    const editId = (editIdInput.value || "").trim();
    const dto = {
        maHoSoTre: selChild.value,
        maVacXin: selVaccine.value,
        ngayHen: inputDate.value,
        maKhungGio: selSlot.value,
        maCoSo: selFacility.value,
        noiDungKhaiBaoSucKhoe: document.getElementById("noiDungKhaiBaoSucKhoe").value.trim()
    };

    if (!dto.maHoSoTre || !dto.maVacXin || !dto.ngayHen || !dto.maKhungGio || !dto.maCoSo) {
        showAlert(bookAlert, "Vui lòng chọn đủ trẻ, vắc-xin, ngày, khung giờ và cơ sở.");
        return;
    }

    btnSaveBook.disabled = true;
    const old = btnSaveBook.textContent;
    btnSaveBook.textContent = editId ? "Đang lưu..." : "Đang đặt...";

    try {
        const { ok, body } = await apiFetch(
            editId ? `/appointments/${encodeURIComponent(editId)}` : "/appointments",
            {
                method: editId ? "PUT" : "POST",
                body: JSON.stringify(dto)
            }
        );

        if (!ok || !body?.success) {
            showAlert(bookAlert, body?.message || (editId ? "Cập nhật lịch thất bại." : "Đặt lịch thất bại."));
            return;
        }

        bookModal.hide();
        showAlert(pageAlert, body.message || (editId ? "Cập nhật lịch thành công." : "Đặt lịch thành công."), "success");
        await loadAppointments();
    } catch (err) {
        showAlert(bookAlert, err.message || "Không thể kết nối máy chủ.");
    } finally {
        btnSaveBook.disabled = false;
        btnSaveBook.textContent = old;
    }
});

cancelForm.addEventListener("submit", async (e) => {
    e.preventDefault();
    hideAlert(cancelAlert);

    const maLichHen = document.getElementById("cancel-maLichHen").value;
    const lyDoHuy = document.getElementById("lyDoHuy").value.trim();
    if (!lyDoHuy) {
        showAlert(cancelAlert, "Vui lòng nhập lý do hủy lịch.");
        return;
    }

    btnConfirmCancel.disabled = true;
    try {
        const { ok, body } = await apiFetch(`/appointments/${encodeURIComponent(maLichHen)}/cancel`, {
            method: "PUT",
            body: JSON.stringify({ lyDoHuy })
        });

        if (!ok || !body?.success) {
            showAlert(cancelAlert, body?.message || "Hủy lịch thất bại.");
            return;
        }

        cancelModal.hide();
        showAlert(pageAlert, body.message || "Đã hủy lịch hẹn.", "success");
        await loadAppointments();
    } catch (err) {
        showAlert(cancelAlert, err.message || "Không thể kết nối máy chủ.");
    } finally {
        btnConfirmCancel.disabled = false;
    }
});

if (requireParentAuth()) {
    renderNavbar();
    renderFooter();
    bookModal = new bootstrap.Modal(document.getElementById("bookModal"));
    cancelModal = new bootstrap.Modal(document.getElementById("cancelModal"));
    setMinDate();
    loadAppointments();
}
