function applyPosterFallback(img) {
    const fallback = img.dataset.fallbackSrc || "https://placehold.co/400x600/131c31/e2e8f0?text=No+Poster";
    if (img.src !== fallback) {
        img.src = fallback;
    }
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
});

const searchType = document.getElementById("globalSearchType");
const searchForm = document.getElementById("globalSearchForm");
if (searchType && searchForm) {
    searchType.addEventListener("change", function () {
        searchForm.action = this.value;
    });
}