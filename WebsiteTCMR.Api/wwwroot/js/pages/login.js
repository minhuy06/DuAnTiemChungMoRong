import { apiFetch, saveAuthSession } from "../apiClient.js";
import { ROUTES } from "../config.js";
import { renderNavbar, renderFooter } from "../components/navbar.js";

renderNavbar();
renderFooter();

const form = document.getElementById("login-form");
const alertBox = document.getElementById("login-alert");

function showAlert(msg, type = "danger") {
    alertBox.className = `alert alert-${type} py-2 small`;
    alertBox.textContent = msg;
}

form.addEventListener("submit", async (e) => {
    e.preventDefault();
    alertBox.classList.add("d-none");

    const dto = {
        tenDangNhap: document.getElementById("tenDangNhap").value.trim(),
        matKhau: document.getElementById("matKhau").value
    };

    const { ok, body } = await apiFetch("/auth/login", {
        method: "POST",
        body: JSON.stringify(dto)
    });

    if (!ok || !body?.success) {
        showAlert(body?.message || "Đăng nhập thất bại.");
        return;
    }

    if (body.data.user.maVaiTro !== "VT_PHUHUYNH") {
        showAlert("Tài khoản nhân sự nội bộ vui lòng đăng nhập tại cổng Nội bộ Y tế.");
        return;
    }

    saveAuthSession(body.data);
    window.location.href = ROUTES.appointments;
});