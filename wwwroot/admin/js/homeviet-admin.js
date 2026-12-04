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

})();
