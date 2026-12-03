
document.addEventListener("DOMContentLoaded", function () {
    const toasts = document.querySelectorAll("[data-hv-toast]");
    toasts.forEach(function (toast) {
        const closeButton = toast.querySelector(".hv-toast-close");
        let timer;
        let isClosing = false;
        function closeToast() {
            if (isClosing) return;
            isClosing = true;
            clearTimeout(timer);
            toast.classList.add("hv-toast-hide");
            setTimeout(function () {
                const container = toast.closest(".hv-toast-container");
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

        if (closeButton) {
            closeButton.addEventListener("click", closeToast);
        }

        // Tạm dừng khi di chuột vào thông báo
        toast.addEventListener("mouseenter", function () {
            clearTimeout(timer);
        });

        // Tiếp tục đếm khi di chuột ra ngoài
        toast.addEventListener("mouseleave", startTimer);

        // Tạm dừng khi thao tác bằng bàn phím
        toast.addEventListener("focusin", function () {
            clearTimeout(timer);
        });

        toast.addEventListener("focusout", startTimer);
        startTimer();
    });
});
