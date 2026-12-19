import { getCurrentUser, clearAuthSession } from "../apiClient.js";
import { APP_NAME, ROUTES } from "../config.js";

function isActive(path) {
    const current = window.location.pathname.toLowerCase();
    return current === path.toLowerCase() || current.endsWith(path.toLowerCase());
}

function navLink(href, label) {
    const active = isActive(href) ? " active" : "";
    return `<a class="nav-link${active}" href="${href}">${label}</a>`;
}

export function renderNavbar() {
    const host = document.getElementById("app-navbar");
    if (!host) return;

    const user = getCurrentUser();

    const parentLinks = user
        ? `
            <li class="nav-item">${navLink(ROUTES.children, "Hồ sơ trẻ")}</li>
            <li class="nav-item">${navLink(ROUTES.appointments, "Lịch hẹn")}</li>
          `
        : "";

    const rightHtml = user
        ? `
            <a href="/immunization-history.html" class="btn btn-outline-success btn-sm">Sổ tiêm chủng</a>
            <a href="/verify-certificate.html" class="btn btn-outline-secondary btn-sm">Xác thực QR</a>
            <a href="${ROUTES.profile}" class="btn btn-outline-primary btn-sm">Hồ sơ: <strong>${escapeHtml(user.hoTen || "Phụ huynh")}</strong></a>
            <button type="button" id="btn-logout" class="btn btn-outline-danger btn-sm">Đăng xuất</button>
          `
        : `
            <a href="/verify-certificate.html" class="btn btn-outline-secondary btn-sm">Xác thực QR</a>
            <a href="${ROUTES.login}" class="btn btn-outline-primary btn-sm">Đăng nhập</a>
            <a href="${ROUTES.register}" class="btn btn-primary btn-sm">Đăng ký</a>
          `;

    host.innerHTML = `
        <nav class="navbar navbar-expand-lg tcmr-navbar">
            <div class="container">
                <a class="navbar-brand" href="${ROUTES.home}">${APP_NAME}</a>
                <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#tcmrNavbar"
                        aria-controls="tcmrNavbar" aria-expanded="false" aria-label="Toggle navigation">
                    <span class="navbar-toggler-icon"></span>
                </button>
                <div class="collapse navbar-collapse" id="tcmrNavbar">
                    <ul class="navbar-nav me-auto mb-2 mb-lg-0 align-items-lg-center gap-lg-1">
                        <li class="nav-item">${navLink(ROUTES.home, "Trang chủ")}</li>
                        ${parentLinks}
                    </ul>
                    <div class="d-flex align-items-center gap-2">
                        ${rightHtml}
                    </div>
                </div>
            </div>
        </nav>
    `;

    document.getElementById("btn-logout")?.addEventListener("click", () => {
        clearAuthSession();
        window.location.href = ROUTES.login;
    });
}

export function renderFooter() {
    const host = document.getElementById("app-footer");
    if (!host) return;

    host.innerHTML = `
        <footer class="tcmr-footer">
            <div class="container d-flex flex-wrap justify-content-between gap-2">
                <span>&copy; 2026 — Hệ thống Quản lý Tiêm chủng Mở rộng &amp; Dịch vụ cho Trẻ em</span>
                <span>TP. Đà Nẵng</span>
            </div>
        </footer>
    `;
}

function escapeHtml(value) {
    return String(value)
        .replaceAll("&", "&amp;")
        .replaceAll("<", "&lt;")
        .replaceAll(">", "&gt;")
        .replaceAll('"', "&quot;")
        .replaceAll("'", "&#39;");
}
