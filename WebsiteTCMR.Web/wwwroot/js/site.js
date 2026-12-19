// Display dates in a consistent Vietnamese format while keeping ISO values for model binding.
(() => {
    const pad = value => String(value).padStart(2, "0");

    function toDisplayDate(isoDate) {
        const match = /^(\d{4})-(\d{2})-(\d{2})$/.exec(isoDate ?? "");
        return match ? `${match[3]}/${match[2]}/${match[1]}` : "";
    }

    function toIsoDate(displayDate) {
        const match = /^(\d{1,2})\/(\d{1,2})\/(\d{4})$/.exec(displayDate.trim());
        if (!match) return "";
        const day = Number(match[1]);
        const month = Number(match[2]);
        const year = Number(match[3]);
        const date = new Date(Date.UTC(year, month - 1, day));
        if (date.getUTCFullYear() !== year || date.getUTCMonth() !== month - 1 || date.getUTCDate() !== day) return "";
        return `${year}-${pad(month)}-${pad(day)}`;
    }

    function toDisplayDateTime(isoDateTime) {
        const match = /^(\d{4})-(\d{2})-(\d{2})T(\d{2}):(\d{2})/.exec(isoDateTime ?? "");
        return match ? `${match[3]}/${match[2]}/${match[1]} ${match[4]}:${match[5]}` : "";
    }

    function toIsoDateTime(displayDateTime) {
        const match = /^(\d{1,2})\/(\d{1,2})\/(\d{4})\s+(\d{1,2}):(\d{2})$/.exec(displayDateTime.trim());
        if (!match) return "";
        const [, day, month, year, hour, minute] = match;
        const date = toIsoDate(`${day}/${month}/${year}`);
        if (!date || Number(hour) > 23 || Number(minute) > 59) return "";
        return `${date}T${pad(hour)}:${pad(minute)}`;
    }

    function formatDateInputs() {
        document.querySelectorAll('input[type="date"], input[type="datetime-local"]').forEach(original => {
            if (original.dataset.displayDateReady === "true") return;

            const isDateTime = original.type === "datetime-local";
            const originalValue = original.value;
            const originalId = original.id;
            const display = document.createElement("input");
            display.type = "text";
            display.className = original.className;
            display.placeholder = isDateTime ? "dd/MM/yyyy HH:mm" : "dd/MM/yyyy";
            display.autocomplete = "off";
            display.inputMode = "numeric";
            display.required = original.required;
            display.disabled = original.disabled;
            display.readOnly = original.readOnly;
            display.value = isDateTime ? toDisplayDateTime(originalValue) : toDisplayDate(originalValue);
            display.setAttribute("aria-label", original.getAttribute("aria-label") || "Ngày (dd/MM/yyyy)");

            if (originalId) {
                display.id = `${originalId}Display`;
                document.querySelectorAll(`label[for="${CSS.escape(originalId)}"]`).forEach(label => {
                    label.htmlFor = display.id;
                });
            }

            original.type = "hidden";
            original.value = originalValue;
            original.required = false;
            original.removeAttribute("min");
            original.removeAttribute("max");
            original.dataset.displayDateReady = "true";
            original.insertAdjacentElement("afterend", display);

            const updateStoredValue = () => {
                const iso = isDateTime ? toIsoDateTime(display.value) : toIsoDate(display.value);
                original.value = iso;
                display.setCustomValidity(display.value && !iso
                    ? (isDateTime ? "Nhập ngày giờ theo định dạng dd/MM/yyyy HH:mm." : "Nhập ngày theo định dạng dd/MM/yyyy.")
                    : "");
                original.dispatchEvent(new Event("change", { bubbles: true }));
            };

            display.addEventListener("input", updateStoredValue);
            display.addEventListener("change", updateStoredValue);
            display.addEventListener("blur", () => {
                if (display.value && !display.validity.customError) {
                    display.value = isDateTime
                        ? toDisplayDateTime(original.value)
                        : toDisplayDate(original.value);
                }
            });
        });
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", formatDateInputs);
    } else {
        formatDateInputs();
    }
})();
