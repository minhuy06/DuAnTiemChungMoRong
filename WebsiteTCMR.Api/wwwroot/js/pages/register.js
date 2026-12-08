import { apiFetch } from "../apiClient.js";
import { ROUTES } from "../config.js";
import { renderNavbar, renderFooter } from "../components/navbar.js";

renderNavbar();
renderFooter();

const form = document.getElementById("register-form");
const alertBox = document.getElementById("reg-alert");

form.addEventListener("submit", async (e) => {
    e.preventDefault();

    const dto = {
        tenDangNhap: document.getElementById("tenDangNhap").value.trim(),
        matKhau: document.getElementById("matKhau").value,
        hoTen: document.getElementById("hoTen").value.trim(),
        ngaySinh: document.getElementById("ngaySinh").value,
        gioiTinh: document.getElementById("gioiTinh").value,
        soCCCD: document.getElementById("soCCCD").value.trim(),
        sdt: document.getElementById("sdt").value.trim(),
        email: document.getElementById("email").value.trim(),
        diaChi: document.getElementById("diaChi").value.trim()
    };

    const { ok, body } = await apiFetch("/auth/register", {
        method: "POST",
        body: JSON.stringify(dto)
    });

    if (!ok || !body?.success) {
        alertBox.className = "alert alert-danger py-2 small";
        alertBox.textContent = body?.message || "Đăng ký thất bại.";
        return;
    }

    alertBox.className = "alert alert-success py-2 small";
    alertBox.textContent = "Đăng ký thành công! Đang chuyển sang trang đăng nhập...";
    setTimeout(() => (window.location.href = ROUTES.login), 1500);
});