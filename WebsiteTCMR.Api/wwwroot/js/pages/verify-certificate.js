import { apiFetch } from "../apiClient.js";
import { renderNavbar } from "../components/navbar.js";

const form = document.getElementById("verify-form");
const input = document.getElementById("qr-code-input");
const alertBox = document.getElementById("verify-alert");
const resultHost = document.getElementById("verify-result");

function escapeHtml(value) {
    return String(value ?? "")
        .replaceAll("&", "&amp;")
        .replaceAll("<", "&lt;")
        .replaceAll(">", "&gt;")
        .replaceAll("\"", "&quot;")
        .replaceAll("'", "&#39;");
}

function formatDate(iso) {
    if (!iso) return "-";
    const d = new Date(iso);
    if (Number.isNaN(d.getTime())) return iso;
    return d.toLocaleDateString("vi-VN");
}

function formatDateTime(iso) {
    if (!iso) return "-";
    const d = new Date(iso);
    if (Number.isNaN(d.getTime())) return iso;
    return `${d.toLocaleDateString("vi-VN")} ${d.toLocaleTimeString("vi-VN", { hour: "2-digit", minute: "2-digit" })}`;
}

async function verifyCode(code) {
    alertBox.classList.add("d-none");
    resultHost.innerHTML = `<div class="text-center text-muted py-3">Đang kiểm tra chứng nhận...</div>`;

    try {
        const { ok, body } = await apiFetch(`/immunization-book/verify-qr?code=${encodeURIComponent(code)}`);
        if (!ok || !body?.success) {
            resultHost.innerHTML = "";
            alertBox.className = "alert alert-danger py-2 small";
            alertBox.textContent = body?.message || "Không tìm thấy thông tin giấy chứng nhận.";
            return;
        }

        const d = body.data;
        const badgeClass = d.isValid ? "bg-success" : "bg-danger";
        const alertClass = d.isValid ? "alert-success" : "alert-warning";

        resultHost.innerHTML = `
            <div class="card shadow-sm border-0 p-4">
                <div class="alert ${alertClass} py-2 small fw-semibold mb-3">
                    ${escapeHtml(d.message)}
                </div>
                <div class="row g-3 align-items-center">
                    <div class="col-md-8 small">
                        <h5 class="fw-bold mb-2">
                            ${escapeHtml(d.soGcn)}
                            <span class="badge ${badgeClass} ms-2">${escapeHtml(d.trangThaiGcn)}</span>
                        </h5>
                        <div><strong>Phiên bản:</strong> v${d.phienBan} ${d.soGcnThayThe ? `(Thay thế cho ${escapeHtml(d.soGcnThayThe)})` : ""}</div>
                        <div><strong>Họ tên trẻ:</strong> ${escapeHtml(d.tenTre)} (Sinh: ${formatDate(d.ngaySinhTre)})</div>
                        <div><strong>Vắc-xin:</strong> ${escapeHtml(d.tenVacXin)} — Mũi ${d.thuTuMuiTiem}</div>
                        <div><strong>Số lô vắc-xin:</strong> ${escapeHtml(d.soLoVacXin)}</div>
                        <div><strong>Thời điểm tiêm:</strong> ${formatDateTime(d.thoiDiemTiem)}</div>
                        <div><strong>Cơ sở tiêm chủng:</strong> ${escapeHtml(d.tenCoSo)}</div>
                        <div><strong>Bác sĩ tiêm:</strong> ${escapeHtml(d.tenBacSiTiem)} • <strong>BS ký số:</strong> ${escapeHtml(d.tenBacSiKySo)}</div>
                        <div><strong>Điều dưỡng phát hành:</strong> ${escapeHtml(d.tenDieuDuongIn)} • <strong>Ngày cấp:</strong> ${formatDateTime(d.ngayCap)}</div>
                    </div>
                    <div class="col-md-4 text-center">
                        ${d.qrDataUri ? `<img src="${d.qrDataUri}" alt="QR" class="img-fluid border rounded p-2 bg-white" style="max-width: 170px;" />` : ""}
                        <div class="small text-muted mt-1">${escapeHtml(d.qrDinhDanh)}</div>
                    </div>
                </div>
            </div>
        `;
    } catch (err) {
        resultHost.innerHTML = "";
        alertBox.className = "alert alert-danger py-2 small";
        alertBox.textContent = err.message || "Lỗi kết nối máy chủ.";
    }
}

form.addEventListener("submit", (e) => {
    e.preventDefault();
    const code = input.value.trim();
    if (code) verifyCode(code);
});

renderNavbar();
const initialCode = new URLSearchParams(window.location.search).get("code");
if (initialCode) {
    input.value = initialCode;
    verifyCode(initialCode);
}
