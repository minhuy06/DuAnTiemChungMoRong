import { getCurrentUser, clearAuthSession } from "../apiClient.js";

export function renderNavbar() {
    const host = document.getElementById("app-navbar");
    if (!host) return;

    const user = getCurrentUser();
    const rightHtml = user
        ? `
            <a href="/immunization-history.html" class="btn btn-outline-success btn-sm">Sổ tiêm chủng</a>
            <a href="/verify-certificate.html" class="btn btn-outline-secondary btn-sm">Xác thực QR</a>
            <a href="/profile.html" class="btn btn-outline-primary btn-sm">Hồ sơ: <strong>${user.hoTen}</strong></a>
            <button id="btn-logout" class="btn btn-outline-danger btn-sm">Đăng xuất</button>
          `
        : `
            <a href="/verify-certificate.html" class="btn btn-outline-secondary btn-sm">Xác thực QR</a>
            <a href="/login.html" class="btn btn-outline-primary btn-sm">Đăng nhập</a>
            <a href="/register.html" class="btn btn-primary btn-sm">Đăng ký</a>
          `;

    host.innerHTML = `
        <nav class="navbar navbar-expand-lg navbar-light bg-white border-bottom shadow-sm mb-4">
            <div class="container">
                <a class="navbar-brand fw-bold text-primary" href="/index.html">Tiêm Chủng Trẻ Em Đà Nẵng</a>
                <div class="d-flex align-items-center gap-2 ms-auto">
                    ${rightHtml}
                </div>
            </div>
        </nav>
    `;

    document.getElementById("btn-logout")?.addEventListener("click", () => {
        clearAuthSession();
        window.location.href = "/login.html";
    });
}