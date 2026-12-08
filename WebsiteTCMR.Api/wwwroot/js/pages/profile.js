import {
    apiFetch,
    requireParentAuth,
    getCurrentUser,
    getAccessToken,
    saveAuthSession,
    clearAuthSession
} from "../apiClient.js";
import { ROUTES } from "../config.js";
import { renderNavbar, renderFooter } from "../components/navbar.js";

const profileForm = document.getElementById("profile-form");
const passwordForm = document.getElementById("password-form");
const profileAlert = document.getElementById("profile-alert");
const pwdAlert = document.getElementById("pwd-alert");
const btnSaveProfile = document.getElementById("btn-save-profile");
const btnChangePwd = document.getElementById("btn-change-pwd");
const vneidBadge = document.getElementById("vneid-badge");

function showAlert(box, message, type = "danger") {
    box.className = `alert alert-${type} py-2 small`;
    box.textContent = message;
}

function hideAlert(box) {
    box.classList.add("d-none");
}

function populateProfileForm(d) {
    document.getElementById("tenDangNhap").value = d.tenDangNhap || "";
    document.getElementById("maKhachHang").value = d.maKhachHang || "";
    document.getElementById("hoTen").value = d.hoTen || "";
    document.getElementById("ngaySinh").value = d.ngaySinh ? String(d.ngaySinh).substring(0, 10) : "";
    document.getElementById("gioiTinh").value = d.gioiTinh || "Khác";
    document.getElementById("soCCCD").value = d.soCCCD || "";
    document.getElementById("sdt").value = d.sdt || "";
    document.getElementById("email").value = d.email || "";
    document.getElementById("diaChi").value = d.diaChi || "";

    const trangThai = d.trangThaiVNeID || "Chưa xác thực";
    vneidBadge.textContent = `VNeID: ${trangThai}`;
    vneidBadge.className = trangThai === "Đã xác thực"
        ? "badge bg-success px-3 py-2"
        : "badge bg-warning text-dark px-3 py-2";
}

async function loadProfile() {
    hideAlert(profileAlert);

    try {
        const { ok, body } = await apiFetch("/profile");
        if (!ok || !body?.success) {
            showAlert(profileAlert, body?.message || "Không thể tải thông tin hồ sơ phụ huynh.");
            return;
        }

        populateProfileForm(body.data);
    } catch (err) {
        showAlert(profileAlert, err.message || "Lỗi kết nối máy chủ khi tải hồ sơ.");
    }
}

profileForm.addEventListener("submit", async (e) => {
    e.preventDefault();
    hideAlert(profileAlert);

    const dto = {
        hoTen: document.getElementById("hoTen").value.trim(),
        ngaySinh: document.getElementById("ngaySinh").value,
        gioiTinh: document.getElementById("gioiTinh").value,
        soCCCD: document.getElementById("soCCCD").value.trim(),
        sdt: document.getElementById("sdt").value.trim(),
        email: document.getElementById("email").value.trim(),
        diaChi: document.getElementById("diaChi").value.trim()
    };

    btnSaveProfile.disabled = true;
    btnSaveProfile.textContent = "Đang lưu...";

    try {
        const { ok, body } = await apiFetch("/profile", {
            method: "PUT",
            body: JSON.stringify(dto)
        });

        if (!ok || !body?.success) {
            showAlert(profileAlert, body?.message || "Cập nhật thông tin thất bại.");
            return;
        }

        populateProfileForm(body.data);
        showAlert(profileAlert, "Cập nhật thông tin cá nhân thành công!", "success");

        const currentUser = getCurrentUser();
        if (currentUser && body.data?.hoTen) {
            currentUser.hoTen = body.data.hoTen;
            saveAuthSession({ accessToken: getAccessToken(), user: currentUser });
            renderNavbar();
        }
    } catch (err) {
        showAlert(profileAlert, err.message || "Không thể kết nối máy chủ.");
    } finally {
        btnSaveProfile.disabled = false;
        btnSaveProfile.textContent = "Lưu thay đổi";
    }
});

passwordForm.addEventListener("submit", async (e) => {
    e.preventDefault();
    hideAlert(pwdAlert);

    const matKhauHienTai = document.getElementById("matKhauHienTai").value;
    const matKhauMoi = document.getElementById("matKhauMoi").value;
    const xacNhanMatKhauMoi = document.getElementById("xacNhanMatKhauMoi").value;

    if (matKhauMoi !== xacNhanMatKhauMoi) {
        showAlert(pwdAlert, "Mật khẩu xác nhận không khớp với mật khẩu mới.");
        return;
    }

    btnChangePwd.disabled = true;
    btnChangePwd.textContent = "Đang xử lý...";

    try {
        const { ok, body } = await apiFetch("/profile/change-password", {
            method: "PUT",
            body: JSON.stringify({ matKhauHienTai, matKhauMoi, xacNhanMatKhauMoi })
        });

        if (!ok || !body?.success) {
            showAlert(pwdAlert, body?.message || "Đổi mật khẩu thất bại.");
            return;
        }

        showAlert(pwdAlert, body.message || "Đổi mật khẩu thành công!", "success");
        passwordForm.reset();
    } catch (err) {
        showAlert(pwdAlert, err.message || "Không thể kết nối máy chủ.");
    } finally {
        btnChangePwd.disabled = false;
        btnChangePwd.textContent = "Cập nhật mật khẩu";
    }
});

// Khởi tạo trang khi đã xác thực tài khoản Phụ huynh
if (requireParentAuth()) {
    const user = getCurrentUser();
    if (user?.maVaiTro && user.maVaiTro !== "VT_PHUHUYNH") {
        clearAuthSession();
        window.location.href = ROUTES.login;
    } else {
        renderNavbar();
        renderFooter();
        loadProfile();
    }
}
