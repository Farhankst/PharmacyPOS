export function openDialog(dialog, callback) {
    const previous = document.activeElement;
    dialog._previousFocus = previous;
    dialog.addEventListener("cancel", event => {
        event.preventDefault();
        callback.invokeMethodAsync("RequestClose").catch(() => {});
    });
    if (!dialog.open) dialog.showModal();
    const first = dialog.querySelector("input:not([disabled]), select:not([disabled]), textarea:not([disabled])");
    first?.focus();
}
export function closeDialog(dialog) {
    if (!dialog) return;
    if (dialog.open) dialog.close();
    if (dialog._previousFocus?.isConnected) dialog._previousFocus.focus();
}
