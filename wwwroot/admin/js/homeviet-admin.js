(function () {
    "use strict";

    document.addEventListener("DOMContentLoaded", function () {
        // Tooltip và tên truy cập cho menu Sidebar.
        document.querySelectorAll("#adminSidebar .menu-item > a")
            .forEach(function (link) {

                const text = link.querySelector(".text");

                if (text) {
                    const name = text.textContent.trim();

                    link.setAttribute("title", name);
                    link.setAttribute("aria-label", name);
                }
            });
        // Ngăn menu cha nhảy lên đầu trang.
        document.querySelectorAll(".menu-item-button")
            .forEach(function (item) {

                item.addEventListener("click", function (event) {
                    event.preventDefault();
                });

            });

        // Đồng bộ trạng thái trợ năng với menu Admin4.
        document.querySelectorAll(".menu-item.has-children")
            .forEach(function (item) {

                const trigger = item.querySelector(
                    ".menu-item-button"
                );

                if (!trigger) {
                    return;
                }

                const updateState = function () {
                    trigger.setAttribute(
                        "aria-expanded",
                        String(item.classList.contains("active"))
                    );
                };

                const observer = new MutationObserver(updateState);

                observer.observe(item, {
                    attributes: true,
                    attributeFilter: ["class"]
                });

                updateState();
            });

        // Thông báo cho chức năng chưa triển khai.
        document.querySelectorAll("[data-coming-soon]")
            .forEach(function (item) {

                item.addEventListener("click", function (event) {

                    event.preventDefault();

                    if (typeof window.swal === "function") {

                        window.swal({
                            title: "Thông báo",
                            text: "Chức năng này đang được phát triển.",
                            icon: "info",
                            button: "Đóng"
                        });

                    } else {

                        window.alert(
                            "Chức năng này đang được phát triển."
                        );

                    }
                });

            });

    });

    /* ==========================================
       HOMEVIET - CONFIRM ADMIN ACTION
       ========================================== */

    document.addEventListener("submit", async function (event) {

        const form = event.target;

        if (!(form instanceof HTMLFormElement) ||
            !form.classList.contains("hv-confirm-form")) {
            return;
        }

        event.preventDefault();

        // Ngăn gửi yêu cầu nhiều lần
        if (form.dataset.pending === "true") {
            return;
        }

        form.dataset.pending = "true";

        const action = form.dataset.action || "";
        const title = form.dataset.title || "Xác nhận thao tác";
        const message = form.dataset.message || "Bạn có chắc chắn?";

        const isDelete = action === "delete";

        const confirmText = isDelete
            ? "Xóa danh mục"
            : "Xác nhận";

        const confirmColor = isDelete
            ? "#dc2626"
            : "#0b747b";

        let confirmed = false;

        try {

            // SweetAlert2
            if (window.Swal &&
                typeof window.Swal.fire === "function") {

                const result = await window.Swal.fire({
                    title: title,
                    text: message,
                    icon: "warning",
                    showCancelButton: true,
                    confirmButtonText: confirmText,
                    cancelButtonText: "Hủy bỏ",
                    confirmButtonColor: confirmColor,
                    cancelButtonColor: "#64748b",
                    reverseButtons: true,
                    focusCancel: true,
                    customClass: {
                        popup: "hv-swal-popup"
                    }
                });

                confirmed = result.isConfirmed === true;
            }

            // SweetAlert
            else if (typeof window.swal === "function") {

                confirmed = await window.swal({
                    title: title,
                    text: message,
                    icon: "warning",
                    buttons: {
                        cancel: {
                            text: "Hủy bỏ",
                            visible: true
                        },
                        confirm: {
                            text: confirmText,
                            className: isDelete
                                ? "hv-swal-delete"
                                : "hv-swal-confirm"
                        }
                    },
                    dangerMode: isDelete,
                    className: "hv-swal-popup"
                }) === true;
            }

            // Dự phòng khi SweetAlert không tải được
            else {
                confirmed = window.confirm(message);
            }

            if (confirmed) {

                const button = form.querySelector(
                    'button[type="submit"]'
                );

                if (button) {
                    button.disabled = true;
                    button.innerHTML =
                        '<i class="icon-loader hv-spin"></i>';
                }

                HTMLFormElement.prototype.submit.call(form);
            }

        } catch (error) {

            console.error("HomeViet confirm error:", error);

            form.dataset.pending = "false";

        } finally {

            if (!confirmed) {
                form.dataset.pending = "false";
            }

        }
    });


    /* ==========================================
       HOMEVIET - CATEGORY IMAGE PREVIEW
       ========================================== */

    document.addEventListener("DOMContentLoaded", function () {

        const input = document.getElementById("categoryImageInput");
        const preview = document.getElementById("categoryImagePreview");
        const placeholder = document.getElementById("categoryImagePlaceholder");
        const error = document.getElementById("categoryImageError");

        const removeInput = document.getElementById("categoryRemoveImage");
        const removeBtn = document.getElementById("categoryRemoveImageBtn");
        const restoreBtn = document.getElementById("categoryRestoreImageBtn");
        const notice = document.getElementById("categoryRemoveImageNotice");

        if (!input || !preview || !placeholder || !error || !removeInput)
            return;

        const originalImage = preview.getAttribute("src") || "";
        const maxSize = 2 * 1024 * 1024;
        const allowedExtensions = /\.(jpg|jpeg|png|webp)$/i;

        let previewUrl = null;

        function clearPreviewUrl() {
            preview.onerror = null;

            if (previewUrl) {
                URL.revokeObjectURL(previewUrl);
                previewUrl = null;
            }
        }

        function showPlaceholder() {
            preview.removeAttribute("src");
            preview.hidden = true;
            placeholder.hidden = false;
        }

        function updateActions(removed) {
            if (removeBtn) removeBtn.hidden = removed;
            if (restoreBtn) restoreBtn.hidden = !removed;
            if (notice) notice.hidden = !removed;
        }

        function resetPreview() {

            clearPreviewUrl();

            removeInput.value = "false";

            if (originalImage) {
                preview.src = originalImage;
                preview.hidden = false;
                placeholder.hidden = true;
            } else {
                showPlaceholder();
            }

            updateActions(false);
        }

        function markRemoved() {

            clearPreviewUrl();

            input.value = "";
            error.textContent = "";

            removeInput.value = "true";

            showPlaceholder();
            updateActions(true);
        }

        input.addEventListener("change", function () {

            error.textContent = "";

            const wasRemoved =
                removeInput.value.toLowerCase() === "true";

            const file = this.files[0];

            function restorePreviousState() {
                if (wasRemoved)
                    markRemoved();
                else
                    resetPreview();
            }

            if (!file) {
                restorePreviousState();
                return;
            }

            if (!allowedExtensions.test(file.name)) {

                this.value = "";
                restorePreviousState();

                error.textContent =
                    "Định dạng hình ảnh không hợp lệ.";

                return;
            }

            if (file.size > maxSize) {

                this.value = "";
                restorePreviousState();

                error.textContent =
                    "Dung lượng ảnh không được vượt quá 2 MB.";

                return;
            }

            clearPreviewUrl();

            removeInput.value = "false";

            updateActions(false);

            previewUrl = URL.createObjectURL(file);

            preview.onerror = function () {

                input.value = "";

                restorePreviousState();

                error.textContent = "Không thể đọc hình ảnh.";
            };

            preview.src = previewUrl;
            preview.hidden = false;
            placeholder.hidden = true;
        });

        removeBtn?.addEventListener("click", markRemoved);

        restoreBtn?.addEventListener("click", function () {

            input.value = "";
            error.textContent = "";

            resetPreview();
        });

        if (removeInput.value.toLowerCase() === "true") {
            markRemoved();
        } else {
            resetPreview();
        }

        window.addEventListener("pagehide", clearPreviewUrl);
    });


/* ==========================================
   HOMEVIET - ADMIN TOAST NOTIFICATION
   ========================================== */

window.HomeVietToast = function (type, message) {

    if (!message) return;

    if (typeof Swal === "undefined" ||
        typeof Swal.fire !== "function") {

        console.error("SweetAlert2 chưa được tải.");
        return;
    }

    return Swal.fire({

        toast: true,

        position: "top-end",

        icon: type,

        titleText: message,

        showConfirmButton: false,

        showCloseButton: true,

        timer: 3000,

        timerProgressBar: true,

        customClass: {
            popup: "hv-admin-toast",
            title: "hv-admin-toast-title",
            closeButton: "hv-admin-toast-close"
        },

        didOpen: function (toast) {

            toast.addEventListener(
                "mouseenter",
                Swal.stopTimer
            );

            toast.addEventListener(
                "mouseleave",
                Swal.resumeTimer
            );
        }

    });
};

document.addEventListener("DOMContentLoaded", async function () {

    const data = document.getElementById(
        "hv-admin-toast-data"
    );

    if (!data) return;

    const notifications = [
        ["success", data.dataset.success],
        ["error", data.dataset.error],
        ["warning", data.dataset.warning],
        ["info", data.dataset.info]
    ];

    for (const [type, message] of notifications) {

        if (message) {
            await window.HomeVietToast(type, message);
        }
    }

});
})();
