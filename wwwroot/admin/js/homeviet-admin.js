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

    /* ==========================================
       HOMEVIET - PROPERTY FILTER SELECT
       ========================================== */

    document.addEventListener("DOMContentLoaded", function () {

        if (typeof TomSelect === "undefined") {
            return;
        }

        const selects = document.querySelectorAll(
            ".homeviet-property-page .hv-property-filter select"
        );

        selects.forEach(function (select) {

            if (select.tomselect) {
                return;
            }

            new TomSelect(select, {
                wrapperClass: "ts-wrapper",
                controlClass: "ts-control",
                create: false,
                maxItems: 1,
                allowEmptyOption: true,
                closeAfterSelect: true,
                hideSelected: false,
                dropdownParent: "body",
                maxOptions: 100,

                plugins: select.name === "categoryId"
                    ? ["dropdown_input"]
                    : [],

                controlInput: null,

                render: {
                    no_results: function () {
                        return '<div class="no-results">' +
                            'Không tìm thấy kết quả' +
                            '</div>';
                    }
                },

                onInitialize: function () {
                    this.wrapper.classList.add(
                        "hv-property-select"
                    );

                    this.dropdown.classList.add(
                        "hv-property-dropdown"
                    );
                }
            });
        });
    });

    /* ==========================================
       HOMEVIET - PROPERTY FORM
       ========================================== */

    document.addEventListener("DOMContentLoaded", function () {

        const form = document.querySelector(".hv-property-form");

        if (!form) {
            return;
        }

        // Hiển thị giá tiền theo định dạng Việt Nam
        const priceInput = form.querySelector("#Price");
        const pricePreview = form.querySelector("#propertyPricePreview");

        function updatePricePreview() {

            if (!priceInput || !pricePreview) {
                return;
            }

            const price = Number(priceInput.value);

            if (!Number.isFinite(price) || price <= 0) {
                pricePreview.textContent = "";
                return;
            }

            pricePreview.textContent = new Intl.NumberFormat(
                "vi-VN",
                {
                    style: "currency",
                    currency: "VND",
                    maximumFractionDigits: 2
                }
            ).format(price);
        }

        priceInput?.addEventListener("input", updatePricePreview);

        updatePricePreview();

        // Trạng thái nổi bật
        const featuredInput = form.querySelector("#IsFeatured");
        const featuredLabel = form.querySelector("#propertyFeaturedLabel");

        featuredInput?.addEventListener("change", function () {

            if (featuredLabel) {
                featuredLabel.textContent = this.checked
                    ? "Nổi bật"
                    : "Không nổi bật";
            }

        });

        // Dropdown danh mục
        const categorySelect = form.querySelector(
            ".hv-property-form-select"
        );

        if (
            categorySelect &&
            !categorySelect.tomselect &&
            typeof TomSelect !== "undefined"
        ) {

            new TomSelect(categorySelect, {

                create: false,
                maxItems: 1,
                closeAfterSelect: true,
                dropdownParent: "body",

                onInitialize: function () {

                    this.wrapper.classList.remove(
                        "form-select",
                        "hv-form-control"
                    );

                    this.wrapper.classList.add(
                        "hv-property-select"
                    );

                    this.dropdown.classList.add(
                        "hv-property-dropdown"
                    );

                },

                render: {
                    no_results: function () {
                        return '<div class="no-results">' +
                            'Không tìm thấy danh mục' +
                            '</div>';
                    }
                }

            });

        }

    });

    /* ==========================================
       HOMEVIET - DELETE PROPERTY CONFIRMATION
       ========================================== */

    document.addEventListener("submit", async function (event) {

        const form = event.target;

        if (!form.matches(".hv-property-delete-form")) {
            return;
        }

        event.preventDefault();

        const button = form.querySelector(
            'button[type="submit"]'
        );

        if (!button || button.disabled) {
            return;
        }

        const propertyName = form.dataset.propertyName
            || "bất động sản này";

        if (typeof Swal === "undefined") {
            if (window.confirm(
                `Bạn có chắc muốn xóa "${propertyName}"?`
            )) {
                button.disabled = true;
                form.submit();
            }

            return;
        }

        const result = await Swal.fire({

            title: "Xác nhận xóa",

            text: `Bạn có chắc muốn xóa "${propertyName}"? ` +
                "Thao tác này không thể hoàn tác.",

            icon: "warning",

            showCancelButton: true,

            confirmButtonText: "Xóa bất động sản",

            cancelButtonText: "Hủy bỏ",

            confirmButtonColor: "#dc2626",

            cancelButtonColor: "#64748b",

            reverseButtons: true,

            focusCancel: true,

            customClass: {
                popup: "hv-property-delete-popup"
            }

        });

        if (result.isConfirmed) {

            button.disabled = true;

            form.submit();

        }

    });

/* ==========================================
   HOMEVIET - PROPERTY STATUS
   ========================================== */

document.addEventListener("change", async function (event) {

    const select = event.target;

    if (!select.matches(".hv-property-status-select")) {
        return;
    }

    const form = select.closest("form");

    const originalStatus = select.dataset.originalStatus;
    const newStatus = select.value;

    if (newStatus === originalStatus) {
        return;
    }

    const statusName =
        select.options[select.selectedIndex].text.trim();

    const propertyName =
        form.dataset.propertyName || "Bất động sản";

    select.disabled = true;

    let confirmed = false;

    if (typeof Swal !== "undefined") {

        const result = await Swal.fire({

            title: "Thay đổi trạng thái",

            text: `${propertyName}: chuyển sang "${statusName}"?`,

            icon: "question",

            showCancelButton: true,

            confirmButtonText: "Xác nhận",

            cancelButtonText: "Hủy bỏ",

            confirmButtonColor: "#0b747b",

            cancelButtonColor: "#64748b",

            reverseButtons: true,

            focusCancel: true,

            customClass: {
                popup: "hv-property-delete-popup"
            }

        });

        confirmed = result.isConfirmed;

    } else {

        confirmed = window.confirm(
            `Chuyển trạng thái sang "${statusName}"?`
        );

    }

    select.disabled = false;

    if (confirmed) {

        form.submit();

    } else {

        select.value = originalStatus;

    }

});

})();

// Thumbnail and gallery: one initializer, shared validation.
document.addEventListener("DOMContentLoaded", () => {
    const valid = file => file.size > 0 && file.size <= 2097152 && /\.(jpe?g|png|webp)$/i.test(file.name);
    const input = document.getElementById("ThumbnailFile");
    const img = document.getElementById("hvThumbnailPreview");
    if (input && img) {
        const flag = document.getElementById("RemoveThumbnail");
        const remove = document.getElementById("hvThumbnailRemove");
        const restore = document.getElementById("hvThumbnailRestore");
        const notice = document.getElementById("hvThumbnailNotice");
        const error = document.getElementById("hvThumbnailError");
        const original = img.src, hasOriginal = !remove.hidden;
        let url;
        const release = () => { if (url) URL.revokeObjectURL(url); url = null; };
        const reset = (removed = false) => {
            release(); input.value = ""; flag.value = String(removed && hasOriginal);
            img.src = removed ? img.dataset.fallback : original;
            remove.hidden = removed || !hasOriginal; restore.hidden = !removed;
            notice.hidden = !removed || !hasOriginal; error.hidden = true;
        };
        img.addEventListener("error", () => { if (img.src !== new URL(img.dataset.fallback, document.baseURI).href) img.src = img.dataset.fallback; });
        input.addEventListener("change", () => {
            const file = input.files[0]; if (!file) return;
            if (!valid(file)) { reset(flag.value === "true"); error.textContent = "Ảnh không hợp lệ hoặc vượt 2 MB."; error.hidden = false; return; }
            release(); url = URL.createObjectURL(file); img.src = url;
            flag.value = "false"; remove.hidden = false; restore.hidden = false; notice.hidden = true; error.hidden = true;
        });
        remove.addEventListener("click", () => reset(hasOriginal));
        restore.addEventListener("click", () => reset());
        window.addEventListener("pagehide", release);
    }
    const gallery = document.getElementById("galleryFiles"), preview = document.getElementById("galleryPreview");
    if (gallery && preview) {
        let urls = [];
        const clear = () => { urls.forEach(u => URL.revokeObjectURL(u)); urls = []; preview.replaceChildren(); };
        gallery.addEventListener("change", () => {
            clear(); const files = Array.from(gallery.files);
            if (files.length > Number(gallery.dataset.remaining) || files.some(f => !valid(f))) {
                gallery.value = ""; gallery.setCustomValidity("Ảnh không hợp lệ hoặc vượt số lượng còn lại."); gallery.reportValidity(); gallery.setCustomValidity(""); return;
            }
            files.forEach(file => { const image = document.createElement("img"); const url = URL.createObjectURL(file); urls.push(url); image.src = url; image.alt = file.name; preview.append(image); });
        });
        window.addEventListener("pagehide", clear);
    }
});

// Remote amenity icon fallback (no HTML injection).
(function(){ function fallback(img){ const span=document.createElement('span'); span.className='hv-online-amenity'; span.textContent='✓'; span.setAttribute('aria-hidden','true'); img.replaceWith(span); } function init(){document.querySelectorAll('img[data-amenity-online]').forEach(img=>{img.addEventListener('error',()=>fallback(img),{once:true});if(img.complete&&!img.naturalWidth)fallback(img);});} if(document.readyState==='loading')document.addEventListener('DOMContentLoaded',init);else init(); })();
