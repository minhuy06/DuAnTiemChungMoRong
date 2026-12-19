/** Client-side pagination helper for parent FE lists */
export function createPager({ pageSize = 10, onChange } = {}) {
    let items = [];
    let page = 1;

    function totalPages() {
        return Math.max(1, Math.ceil(items.length / pageSize));
    }

    function slice() {
        const start = (page - 1) * pageSize;
        return items.slice(start, start + pageSize);
    }

    function setItems(nextItems, resetPage = true) {
        items = Array.isArray(nextItems) ? nextItems : [];
        if (resetPage) page = 1;
        if (page > totalPages()) page = totalPages();
        onChange?.(getState());
    }

    function goTo(nextPage) {
        const max = totalPages();
        const p = Number(nextPage);
        if (!Number.isFinite(p) || p < 1 || p > max || p === page) return;
        page = p;
        onChange?.(getState());
    }

    function getState() {
        return {
            items: slice(),
            page,
            pageSize,
            totalItems: items.length,
            totalPages: totalPages(),
            allItems: items
        };
    }

    function render(host) {
        if (!host) return;
        const state = getState();
        if (state.totalItems === 0) {
            host.innerHTML = "";
            return;
        }

        if (state.totalPages <= 1) {
            host.innerHTML = `<div class="tcmr-pager"><div class="tcmr-pager-meta">Hiển thị <strong>${state.totalItems}</strong> mục</div></div>`;
            return;
        }

        const from = (state.page - 1) * state.pageSize + 1;
        const to = Math.min(state.page * state.pageSize, state.totalItems);
        let start = Math.max(1, state.page - 2);
        let end = Math.min(state.totalPages, start + 4);
        start = Math.max(1, end - 4);

        let pages = "";
        for (let i = start; i <= end; i++) {
            pages += `<li class="page-item ${i === state.page ? "active" : ""}">
                <button type="button" class="page-link" data-page="${i}">${i}</button></li>`;
        }

        host.innerHTML = `
            <div class="tcmr-pager">
                <div class="tcmr-pager-meta">Hiển thị <strong>${from}–${to}</strong> / <strong>${state.totalItems}</strong> mục</div>
                <nav aria-label="Phân trang">
                    <ul class="pagination pagination-sm mb-0 tcmr-pagination">
                        <li class="page-item ${state.page <= 1 ? "disabled" : ""}">
                            <button type="button" class="page-link" data-page="${state.page - 1}" ${state.page <= 1 ? "disabled" : ""}>‹</button>
                        </li>
                        ${pages}
                        <li class="page-item ${state.page >= state.totalPages ? "disabled" : ""}">
                            <button type="button" class="page-link" data-page="${state.page + 1}" ${state.page >= state.totalPages ? "disabled" : ""}>›</button>
                        </li>
                    </ul>
                </nav>
            </div>`;

        host.querySelectorAll("[data-page]").forEach((btn) => {
            btn.addEventListener("click", () => goTo(btn.getAttribute("data-page")));
        });
    }

    return { setItems, goTo, getState, render, slice };
}

export function statusClass(trangThai) {
    const map = {
        "Đã đặt": "tcmr-status-booked",
        "Đã xác nhận": "tcmr-status-confirmed",
        "Đã tiếp nhận": "tcmr-status-received",
        "Đã hủy": "tcmr-status-cancelled",
        "Vắng mặt": "tcmr-status-cancelled",
        "Đã xác minh": "tcmr-status-paid",
        "Chưa xác minh": "tcmr-status-warning"
    };
    return map[trangThai] || "tcmr-status-muted";
}
