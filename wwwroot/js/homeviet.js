document.addEventListener("DOMContentLoaded", function () {
    // Menu mobile
    const mobileToggle = document.getElementById("mobileToggle");
    const mainMenu = document.getElementById("mainMenu");
    if (mobileToggle && mainMenu) {
        mobileToggle.addEventListener("click", function () {
            const isOpen = mainMenu.classList.toggle("is-open");
            mobileToggle.setAttribute("aria-expanded", isOpen);
            mobileToggle.textContent = isOpen ? "✕" : "☰";

        });
    }

    // Menu danh mục cấp 2
    const dropdownButtons = document.querySelectorAll(".dropdown-toggle");
    dropdownButtons.forEach(function (button) {
        button.addEventListener("click", function () {
            const parent = button.closest(".has-dropdown");
            if (parent) {
                const isOpen = parent.classList.toggle("is-open");
                button.setAttribute("aria-expanded", isOpen);
            }
        });
    });

    // Đóng menu khi bấm ra ngoài
    document.addEventListener("click", function (event) {
        if (!event.target.closest(".has-dropdown")) {
            document.querySelectorAll(".has-dropdown.is-open")
                .forEach(function (item) {
                    item.classList.remove("is-open");
                });
            dropdownButtons.forEach(function (button) {
                button.setAttribute("aria-expanded", "false");
            });
        }
    });

    // Đóng menu bằng phím Escape
    document.addEventListener("keydown", function (event) {
        if (event.key === "Escape") {
            document.querySelectorAll(".has-dropdown.is-open")
                .forEach(function (item) {
                    item.classList.remove("is-open");
                });
            dropdownButtons.forEach(function (button) {
                button.setAttribute("aria-expanded", "false");
            });
            if (mainMenu && mobileToggle) {
                mainMenu.classList.remove("is-open");
                mobileToggle.setAttribute("aria-expanded", "false");
                mobileToggle.textContent = "☰";
            }
        }
    });

    // Loading khi tìm kiếm
    const loading = document.getElementById("pageLoading");
    document.querySelectorAll(".property-search").forEach(function (form) {
        form.addEventListener("submit", function (event) {
            if (!event.defaultPrevented && loading) {
                loading.hidden = false;
            }
        });
    });

    // Ấn loading khi quay lại trang
    window.addEventListener("pageshow", function () {
        if (loading) {
            loading.hidden = true;
        }
    });
});
