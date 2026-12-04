
(function () {
    "use strict";

    function bindToast(toast) {
        if (toast.dataset.toastBound === "true") return;

        toast.dataset.toastBound = "true";

        let timer;
        let isClosing = false;

        function closeToast() {
            if (isClosing) return;

            isClosing = true;
            clearTimeout(timer);

            toast.classList.add("hv-toast-hide");

            setTimeout(function () {
                const container = toast.closest(
                    ".hv-toast-container"
                );

                toast.remove();

                if (container && !container.children.length) {
                    container.remove();
                }
            }, 300);
        }

        function startTimer() {
            clearTimeout(timer);
            timer = setTimeout(closeToast, 1700);
        }

        toast.querySelector(".hv-toast-close")
            ?.addEventListener("click", closeToast);

        toast.addEventListener("mouseenter", function () {
            clearTimeout(timer);
        });

        toast.addEventListener("mouseleave", startTimer);

        toast.addEventListener("focusin", function () {
            clearTimeout(timer);
        });

        toast.addEventListener("focusout", startTimer);

        startTimer();
    }

    // Toast được tạo từ TempData
    document.addEventListener("DOMContentLoaded", function () {
        document.querySelectorAll("[data-hv-toast]")
            .forEach(bindToast);
    });

    // Toast được tạo từ AJAX
    window.HomeVietToast = {
        show(message, type = "success", title = "") {

            const types = {
                success: {
                    title: "Thành công",
                    icon: "✓"
                },
                error: {
                    title: "Thất bại",
                    icon: "×"
                },
                warning: {
                    title: "Cảnh báo",
                    icon: "!"
                },
                info: {
                    title: "Thông báo",
                    icon: "i"
                }
            };

            if (!Object.hasOwn(types, type)) {
                type = "info";
            }

            let container = document.querySelector(
                ".hv-toast-container"
            );

            if (!container) {
                container = document.createElement("div");
                container.className = "hv-toast-container";
                document.body.appendChild(container);
            }

            const toast = document.createElement("div");

            toast.className = "hv-toast hv-toast-" + type;
            toast.setAttribute("data-hv-toast", "");
            toast.setAttribute(
                "role",
                type === "error" ? "alert" : "status"
            );

            const icon = document.createElement("div");
            icon.className = "hv-toast-icon";
            icon.setAttribute("aria-hidden", "true");
            icon.textContent = types[type].icon;

            const content = document.createElement("div");
            content.className = "hv-toast-content";

            const titleElement = document.createElement("div");
            titleElement.className = "hv-toast-title";
            titleElement.textContent = title || types[type].title;

            const messageElement = document.createElement("div");
            messageElement.className = "hv-toast-message";
            messageElement.textContent = String(message);

            const close = document.createElement("button");
            close.type = "button";
            close.className = "hv-toast-close";
            close.setAttribute("aria-label", "Đóng thông báo");
            close.textContent = "×";

            content.append(titleElement, messageElement);
            toast.append(icon, content, close);

            // Giới hạn số Toast hiển thị cùng lúc
            while (container.children.length >= 3) {
                container.firstElementChild.remove();
            }

            container.appendChild(toast);

            bindToast(toast);
        }
    };
})();
