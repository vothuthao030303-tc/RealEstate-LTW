document.addEventListener("DOMContentLoaded", function () {
    // Menu mobile
    const mobileToggle = document.getElementById("mobileToggle");
    const mainMenu = document.getElementById("mainMenu");
    function setMobileMenu(isOpen) {
        if (!mobileToggle || !mainMenu)
            return;
        mainMenu.classList.toggle("is-open", isOpen);
        mobileToggle.setAttribute("aria-expanded", String(isOpen));
        mobileToggle.setAttribute("aria-label", isOpen ? "Đóng menu" : "Mở menu");
    }
    if (mobileToggle && mainMenu) {
        mobileToggle.addEventListener("click", function () {
            const isOpen = mobileToggle.getAttribute("aria-expanded") === "true";
            setMobileMenu(!isOpen);
        });

        // Đóng menu khi bấm bên ngoài header
        document.addEventListener("click", function (event) {
            if (!event.target.closest(".site-header")) {
                setMobileMenu(false);
            }
        });

        // Reset menu khi chuyển sang Desktop
        window.matchMedia("(max-width: 991px)").addEventListener("change", function (event) {
            if (!event.matches) {
                setMobileMenu(false);
            }
        });
    }

    // Menu danh mục cấp 2
    const dropdownButtons = document.querySelectorAll(".has-dropdown > .dropdown-toggle");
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
            document.querySelectorAll(".has-dropdown.is-open").forEach(function (item) {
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
            document.querySelectorAll(".has-dropdown.is-open").forEach(function (item) {
                item.classList.remove("is-open");
            });
            dropdownButtons.forEach(function (button) {
                button.setAttribute("aria-expanded", "false");
            });
            setMobileMenu(false);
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

/* Account dropdown */
document.addEventListener("DOMContentLoaded", function () {
    const accountMenus = document.querySelectorAll(".hv-account-menu");
    if (!accountMenus.length) return;
    // Đóng khi nhấn bên ngoài
    document.addEventListener("click", function (event) {
        accountMenus.forEach(function (menu) {
            if (!menu.contains(event.target)) {
                menu.open = false;
            }
        });

    });
    // Đóng khi nhấn Escape
    document.addEventListener("keydown", function (event) {
        if (event.key !== "Escape") return;
        accountMenus.forEach(function (menu) {
            if (menu.open) {
                menu.open = false;
                menu.querySelector("summary")?.focus();
            }
        });
    });
});

// Remote amenity icon fallback (no HTML injection).
(function(){ function fallback(img){ const span=document.createElement('span'); span.className='hv-online-amenity'; span.textContent='✓'; span.setAttribute('aria-hidden','true'); img.replaceWith(span); } function init(){document.querySelectorAll('img[data-amenity-online]').forEach(img=>{img.addEventListener('error',()=>fallback(img),{once:true});if(img.complete&&!img.naturalWidth)fallback(img);});} if(document.readyState==='loading')document.addEventListener('DOMContentLoaded',init);else init(); })();
