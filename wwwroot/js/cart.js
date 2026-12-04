
(function () {
    "use strict";

    document.addEventListener("DOMContentLoaded", function () {

        const config = document.getElementById("hvCartConfig");

        if (!config) return;

        const authenticated =
            config.dataset.authenticated === "true";

        const token = config.querySelector(
            'input[name="__RequestVerificationToken"]'
        )?.value;

        const cartPage =
            document.getElementById("cartPage");

        const buttonSelector = "[data-cart-id]";
        const removeSelector = "[data-cart-remove]";

        let cartIds = new Set();

        let busy = false;
        let ready = !authenticated;
        let redirecting = false;

        function notify(message, type = "info") {
            window.HomeVietToast?.show(message, type);
        }

        // Yêu cầu đăng nhập
        function requireLogin() {

            if (redirecting) return;

            redirecting = true;

            notify(
                "Vui lòng đăng nhập để sử dụng giỏ hàng.",
                "warning"
            );

            const url = new URL(
                config.dataset.loginUrl,
                window.location.origin
            );

            url.searchParams.set(
                "returnUrl",
                window.location.pathname
                + window.location.search
            );

            setTimeout(function () {
                window.location.assign(url.href);
            }, 700);
        }

        // Kiểm tra PropertyId
        function validId(id) {
            return Number.isInteger(id)
                && id > 0
                && id <= 2147483647;
        }

        // Cập nhật tất cả nút giỏ hàng
        function renderButtons() {

            document.querySelectorAll(buttonSelector)
                .forEach(function (button) {

                    const id = Number(
                        button.dataset.cartId
                    );

                    const inCart = cartIds.has(id);

                    button.classList.toggle(
                        "is-in-cart",
                        inCart
                    );

                    button.setAttribute(
                        "aria-pressed",
                        String(inCart)
                    );

                    const label = inCart
                        ? "Đã có trong giỏ hàng"
                        : "Thêm vào giỏ hàng";

                    button.title = label;

                    button.setAttribute(
                        "aria-label",
                        label
                    );

                    const text = button.querySelector(
                        ".hv-cart-label"
                    );

                    if (text) {
                        text.textContent = label;
                    }

                    button.disabled =
                        busy || !ready || redirecting;
                });

            document.querySelectorAll(removeSelector)
                .forEach(function (button) {

                    button.disabled =
                        busy || !ready || redirecting;
                });
            const checkout = document.getElementById("cartCheckout");

            if (checkout) {

                checkout.disabled =
                    busy
                    || !ready
                    || redirecting
                    || checkout.dataset.canCheckout !== "true";
            }
        }

        // Cập nhật nội dung theo selector
        function setText(selector, value) {

            document.querySelectorAll(selector)
                .forEach(function (element) {
                    element.textContent = String(value);
                });
        }

        // Cập nhật bộ đếm
        function renderCount(count = cartIds.size) {

            document.querySelectorAll("[data-cart-count]")
                .forEach(function (element) {

                    element.textContent =
                        count > 99 ? "99+" : String(count);

                    element.hidden = count === 0;

                    element.closest("a")?.setAttribute(
                        "aria-label",
                        "Giỏ hàng: " + count + " bất động sản"
                    );
                });

            setText("[data-cart-page-count]", count);
        }

        // Cập nhật tổng quan giỏ hàng
        function renderSummary(data) {
            if (!cartPage) return;
            setText(
                "[data-cart-available]",
                data.availableCount
            );

            setText(
                "[data-cart-unavailable]",
                data.unavailableCount
            );

            setText(
                "[data-cart-total]",
                Number(data.totalPrice)
                    .toLocaleString("vi-VN") + " đ"
            );

            const warning = document.getElementById(
                "cartUnavailableWarning"
            );

            if (warning) {
                warning.hidden =
                    data.unavailableCount === 0;
            }

            // Lưu trạng thái cho giai đoạn 5.5
            const checkout = document.getElementById(
                "cartCheckout"
            );

            if (checkout) {

                checkout.dataset.canCheckout =
                    String(data.canCheckout);

                checkout.disabled = !data.canCheckout;
            }
        }

        // Xóa các card không còn trong giỏ
        function renderCartPage() {

            if (!cartPage) return;

            const list = document.getElementById(
                "cartList"
            );

            const layout = document.getElementById(
                "cartLayout"
            );

            const empty = document.getElementById(
                "cartEmpty"
            );

            if (!list || !layout || !empty) return;

            list.querySelectorAll("[data-cart-item]")
                .forEach(function (item) {

                    const id = Number(
                        item.dataset.cartItem
                    );

                    if (!cartIds.has(id)) {
                        item.remove();
                    }
                });

            layout.hidden = cartIds.size === 0;
            empty.hidden = cartIds.size !== 0;
        }

        // Kiểm tra dữ liệu tổng hợp
        function validSummary(data) {

            return Number.isInteger(data.cartCount)
                && data.cartCount >= 0
                && Number.isInteger(data.availableCount)
                && data.availableCount >= 0
                && Number.isInteger(data.unavailableCount)
                && data.unavailableCount >= 0
                && data.availableCount
                + data.unavailableCount === data.cartCount
                && typeof data.totalPrice === "number"
                && Number.isFinite(data.totalPrice)
                && data.totalPrice >= 0
                && typeof data.canCheckout === "boolean";
        }

        // Gửi request
        async function request(url, options = {}) {

            const response = await fetch(url, {

                credentials: "same-origin",
                cache: "no-store",

                ...options
            });

            if (response.status === 401
                || response.redirected) {

                requireLogin();
                return null;
            }

            if (response.status === 403) {

                throw new Error(
                    "Bạn không có quyền thực hiện thao tác này."
                );
            }

            if (response.status === 400) {

                throw new Error(
                    "Yêu cầu không hợp lệ. Vui lòng tải lại trang."
                );
            }

            if (!response.ok) {

                throw new Error(
                    "Máy chủ đang gặp sự cố. Vui lòng thử lại."
                );
            }

            const contentType =
                response.headers.get("content-type") || "";

            if (!contentType.includes("application/json")) {

                throw new Error(
                    "Phản hồi từ máy chủ không hợp lệ."
                );
            }

            return await response.json();
        }

        // Đồng bộ trạng thái từ Database
        async function loadCart() {

            if (!authenticated || busy || redirecting)
                return;

            busy = true;

            renderButtons();

            try {

                // Trang Cart cần cả tổng giá trị.
                // Trang khác chỉ cần danh sách ID.
                const url = cartPage
                    ? config.dataset.summaryUrl
                    : config.dataset.idsUrl;

                const data = await request(url);

                if (!data) return;

                if (!data.success
                    || !Array.isArray(data.propertyIds)
                    || !data.propertyIds.every(validId)
                    || !Number.isInteger(data.cartCount)
                    || data.cartCount < 0
                    || new Set(data.propertyIds).size
                    !== data.cartCount) {

                    throw new Error(
                        "Dữ liệu giỏ hàng không hợp lệ."
                    );
                }

                if (cartPage && !validSummary(data)) {

                    throw new Error(
                        "Không thể tải tổng quan giỏ hàng."
                    );
                }

                cartIds = new Set(data.propertyIds);

                // Nếu tab khác thêm BĐS mới,
                // tải lại View để lấy card mới.
                if (cartPage) {

                    const visibleIds = new Set(
                        Array.from(
                            document.querySelectorAll(
                                "[data-cart-item]"
                            )
                        ).map(item =>
                            Number(item.dataset.cartItem)
                        )
                    );

                    const hasNewItems =
                        Array.from(cartIds).some(
                            id => !visibleIds.has(id)
                        );

                    if (hasNewItems) {

                        window.location.reload();
                        return;
                    }
                }

                ready = true;

                renderCount(data.cartCount);

                if (cartPage) {
                    renderSummary(data);
                    renderCartPage();
                }

            } catch (error) {

                ready = false;

                notify(
                    error.message
                    || "Không thể tải dữ liệu giỏ hàng.",
                    "error"
                );

            } finally {

                busy = false;
                renderButtons();
            }
        }

        // Thêm hoặc xóa giỏ hàng
        async function changeCart(id, remove = false) {

            if (!authenticated) {
                requireLogin();
                return;
            }

            if (!ready || busy || redirecting)
                return;

            if (!validId(id)) {

                notify(
                    "Bất động sản không hợp lệ.",
                    "error"
                );

                return;
            }

            if (!token) {

                notify(
                    "Phiên làm việc không hợp lệ. Vui lòng tải lại trang.",
                    "error"
                );

                return;
            }

            const url = remove
                ? config.dataset.removeUrl
                : config.dataset.addUrl;

            busy = true;

            renderButtons();

            try {

                const body = new URLSearchParams();

                body.set(
                    "propertyId",
                    String(id)
                );

                body.set(
                    "__RequestVerificationToken",
                    token
                );

                const result = await request(url, {

                    method: "POST",
                    body: body
                });

                if (!result) return;

                if (typeof result.success !== "boolean"
                    || typeof result.isInCart !== "boolean"
                    || result.propertyId !== id
                    || !validSummary(result)) {

                    throw new Error(
                        "Kết quả giỏ hàng không hợp lệ."
                    );
                }

                if (result.isInCart) {

                    cartIds.add(id);

                } else {

                    cartIds.delete(id);
                }

                renderCount(result.cartCount);

                if (cartPage) {

                    renderSummary(result);
                    renderCartPage();
                }

                notify(
                    result.message
                    || "Đã xử lý yêu cầu.",

                    result.success
                        ? "success"
                        : "warning"
                );

            } catch (error) {

                notify(
                    error.message
                    || "Không thể thực hiện yêu cầu.",
                    "error"
                );

            } finally {

                busy = false;

                // Đồng bộ lại dữ liệu thật từ máy chủ
                await loadCart();

                renderButtons();
            }
        }

        // Xử lý click tập trung
        document.addEventListener(
            "click",
            function (event) {

                const removeButton =
                    event.target.closest(removeSelector);

                if (removeButton) {

                    event.preventDefault();

                    changeCart(
                        Number(
                            removeButton.dataset.cartRemove
                        ),
                        true
                    );

                    return;
                }

                const addButton =
                    event.target.closest(buttonSelector);

                if (!addButton) return;

                event.preventDefault();

                if (!authenticated) {
                    requireLogin();
                    return;
                }

                if (!ready || busy || redirecting)
                    return;

                const id = Number(
                    addButton.dataset.cartId
                );

                // Đã có trong giỏ thì mở trang giỏ hàng
                if (cartIds.has(id)) {

                    window.location.assign(
                        config.dataset.indexUrl
                    );

                    return;
                }

                changeCart(id);
            }
        );

        // Đồng bộ khi quay lại tab
        document.addEventListener(
            "visibilitychange",
            function () {

                if (!document.hidden) {
                    loadCart();
                }
            }
        );

        // Đồng bộ khi Back hoặc Forward
        window.addEventListener(
            "pageshow",
            function (event) {

                if (event.persisted) {
                    loadCart();
                }
            }
        );

        // Khởi tạo
        renderButtons();

        if (authenticated) {

            loadCart();

        } else {

            renderCount(0);
        }
    });
})();
