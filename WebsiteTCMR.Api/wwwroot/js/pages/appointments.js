import { requireParentAuth } from "../apiClient.js";
import { renderNavbar, renderFooter } from "../components/navbar.js";

if (!requireParentAuth()) {
    // Đã chuyển hướng sang login
} else {
    renderNavbar();
    renderFooter();
}
