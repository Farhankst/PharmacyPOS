// Delegated listener works for static SSR and enhanced navigation.
document.addEventListener("change", event => {
    const select = event.target;
    if (!(select instanceof HTMLSelectElement) || !select.matches("[data-pagination-url-select]")) return;
    const url = new URL(select.value, document.baseURI);
    if (url.origin === window.location.origin) window.location.assign(url.href);
});
