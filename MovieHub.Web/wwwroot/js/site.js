function applyPosterFallback(img) {
    const fallback = img.dataset.fallbackSrc || "https://placehold.co/400x600/131c31/e2e8f0?text=No+Poster";
    if (img.src !== fallback) {
        img.src = fallback;
    }
}

const searchType = document.getElementById("globalSearchType");
const searchForm = document.getElementById("globalSearchForm");
if (searchType && searchForm) {
    searchType.addEventListener("change", function () {
        searchForm.action = this.value;
    });
}

const submitBtn = document.getElementById("submitBtn");
const requiredFields = Array.from(document.querySelectorAll(".required-field"));

function checkInputs() {
    if (!(submitBtn instanceof HTMLButtonElement)) return;

    const allFilled = requiredFields.every(function (el) {
        if (el instanceof HTMLInputElement || el instanceof HTMLSelectElement || el instanceof HTMLTextAreaElement) {
            return el.value.trim() !== "";
        }
        return true;
    });

    submitBtn.disabled = !allFilled;
}

requiredFields.forEach(function (el) {
    if (!(el instanceof HTMLInputElement || el instanceof HTMLSelectElement || el instanceof HTMLTextAreaElement)) {
        return;
    }

    el.addEventListener("input", function () {
        checkInputs();
    });

    el.addEventListener("change", function () {
        checkInputs();
    });
});

function initMovieGalleryPreview() {
    const input = document.getElementById("movieImagesInput");
    const preview = document.getElementById("movieImagesPreview");

    if (!(input instanceof HTMLInputElement) || !(preview instanceof HTMLElement)) {
        return;
    }

    function syncInputFiles(filesArray) {
        const dt = new DataTransfer();
        for (const file of filesArray) {
            dt.items.add(file);
        }
        input.files = dt.files;
    }

    function renderPreview() {
        preview.querySelectorAll("img").forEach(function (img) {
            if (img instanceof HTMLImageElement && img.src.startsWith("blob:")) {
                URL.revokeObjectURL(img.src);
            }
        });

        preview.innerHTML = "";

        const files = input.files ? Array.from(input.files) : [];
        if (files.length === 0) {
            return;
        }

        files.forEach(function (file, index) {
            const col = document.createElement("div");
            col.className = "col-4";

            const wrapper = document.createElement("div");
            wrapper.className = "gallery-thumb-card";

            const img = document.createElement("img");
            img.className = "gallery-thumb border border-secondary-subtle";
            img.alt = file.name;
            img.title = file.name;
            img.src = URL.createObjectURL(file);

            const removeBtn = document.createElement("button");
            removeBtn.type = "button";
            removeBtn.className = "remove-image-btn";
            removeBtn.title = "Remove image";
            removeBtn.setAttribute("aria-label", "Remove " + file.name);
            removeBtn.textContent = "×";

            removeBtn.addEventListener("click", function () {
                const remaining = files.filter(function (_, i) {
                    return i !== index;
                });
                syncInputFiles(remaining);
                renderPreview();
            });

            wrapper.appendChild(img);
            wrapper.appendChild(removeBtn);
            col.appendChild(wrapper);
            preview.appendChild(col);
        });
    }

    input.addEventListener("change", renderPreview);
}

function initDateRangeValidationFix() {
    if (!window.jQuery || !window.jQuery.validator) {
        return;
    }

    function parseDateParts(raw) {
        if (!raw) return null;
        const str = String(raw).trim();

        // yyyy-MM-dd (стандартен value на <input type="date">)
        let m = /^(\d{4})-(\d{2})-(\d{2})/.exec(str);
        if (m) {
            return { y: Number(m[1]), m: Number(m[2]), d: Number(m[3]) };
        }

        // dd.MM.yyyy или dd/MM/yyyy или dd-MMM-yyyy
        const parsed = new Date(str);
        if (!Number.isNaN(parsed.getTime())) {
            return {
                y: parsed.getFullYear(),
                m: parsed.getMonth() + 1,
                d: parsed.getDate()
            };
        }

        return null;
    }

    function toComparableNumber(parts) {
        if (!parts) return NaN;
        return parts.y * 10000 + parts.m * 100 + parts.d;
    }

    const originalRange = window.jQuery.validator.methods.range;

    window.jQuery.validator.methods.range = function (value, element, param) {
        if (this.optional(element)) {
            return true;
        }

        if (element instanceof HTMLInputElement && element.type === "date") {
            const valNum = toComparableNumber(parseDateParts(value));
            if (Number.isNaN(valNum)) {
                return false;
            }

            const minNum = Array.isArray(param) ? toComparableNumber(parseDateParts(param[0])) : NaN;
            const maxNum = Array.isArray(param) ? toComparableNumber(parseDateParts(param[1])) : NaN;

            if (!Number.isNaN(minNum) && valNum < minNum) {
                return false;
            }
            if (!Number.isNaN(maxNum) && valNum > maxNum) {
                return false;
            }
            return true;
        }

        return originalRange.call(this, value, element, param);
    };
}

document.addEventListener("DOMContentLoaded", function () {

    document.querySelectorAll("img.js-poster-fallback").forEach(function (img) {
        img.addEventListener("error", function () {
            applyPosterFallback(img);
        }, { once: true });

        if (img.complete && img.naturalWidth === 0) {
            applyPosterFallback(img);
        }
    });

    checkInputs();

    initMovieGalleryPreview();

    initDateRangeValidationFix()
});