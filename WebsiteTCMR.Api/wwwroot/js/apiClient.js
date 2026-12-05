import { API_BASE_URL } from "./config.js";

const TOKEN_KEY = "tcmr_access_token";
const USER_KEY = "tcmr_current_user";

export function saveAuthSession(tokenData) {
    localStorage.setItem(TOKEN_KEY, tokenData.accessToken);
    localStorage.setItem(USER_KEY, JSON.stringify(tokenData.user));
}

export function clearAuthSession() {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(USER_KEY);
}

export function getAccessToken() {
    return localStorage.getItem(TOKEN_KEY);
}

export function getCurrentUser() {
    const raw = localStorage.getItem(USER_KEY);
    return raw ? JSON.parse(raw) : null;
}

export function requireParentAuth() {
    const token = getAccessToken();
    const user = getCurrentUser();
    if (!token || !user) {
        window.location.href = "/login.html";
        return false;
    }
    return true;
}

/**
 * Hàm gọi RESTful API tự động đính kèm JWT Bearer Token
 */
export async function apiFetch(endpoint, options = {}) {
    const token = getAccessToken();
    const headers = {
        "Content-Type": "application/json",
        ...(options.headers || {})
    };

    if (token) {
        headers["Authorization"] = `Bearer ${token}`;
    }

    const response = await fetch(`${API_BASE_URL}${endpoint}`, {
        ...options,
        headers
    });

    if (response.status === 401 && token) {
        clearAuthSession();
        window.location.href = "/login.html";
        throw new Error("Phiên đăng nhập đã hết hạn, vui lòng đăng nhập lại.");
    }

    const body = await response.json().catch(() => null);
    return { status: response.status, ok: response.ok, body };
}