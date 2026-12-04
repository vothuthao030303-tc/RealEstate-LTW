
(function () {
    "use strict";

    document.addEventListener("DOMContentLoaded", function () {

        const config = document.getElementById("hvFavoriteConfig");

        if (!config) return;

        const authenticated =
            config.dataset.authenticated === "true";

        const token = config.querySelector(
            'input[name="__RequestVerificationToken"]'
        )?.value;

        let favoriteIds = new Set();

        let busy = false;
        let ready = !authenticated;
        let redirecting = false;

        const buttonSelector = "[data-favorite-id]";

        function notify(message, type = "info") {
            window.HomeVietToast?.show(message, type);
        }

        // Chuyển đến đăng nhập và quay lại trang hiện tại
        function requireLogin() {

            if (redirecting) return;

            redirecting = true;

            notify(
                "Vui lòng đăng nhập để sử dụng chức năng yêu thích.",
                "warning"
            );

            const loginUrl = new URL(
                config.dataset.loginUrl,
                window.location.origin
            );

            loginUrl.searchParams.set(
                "returnUrl",
                window.location.pathname
                + window.location.search
            );

            setTimeout(function () {
                window.location.assign(loginUrl.href);
            }, 700);
        }

        // Cập nhật một nút yêu thích
        function renderButton(button) {

            const id = Number(button.dataset.favoriteId);

            const active = favoriteIds.has(id);

            button.classList.toggle("is-favorite", active);

            button.setAttribute(
                "aria-pressed",
                String(active)
            );

            const label = active
                ? "Bỏ yêu thích"
                : "Thêm vào danh sách yêu thích";

            button.setAttribute("aria-label", label);
            button.title = label;

            const text = button.querySelector(
                ".hv-favorite-label"
            );

            if (text) {
                text.textContent = active
                    ? "Đã yêu thích"
                    : "Lưu yêu thích";
            }

            button.disabled = busy || !ready;
        }

        // Đồng bộ tất cả icon trái tim
        function renderButtons() {

            document.querySelectorAll(buttonSelector)
                .forEach(renderButton);
        }

        // Đồng bộ bộ đếm Header và trang yêu thích
        function renderCount(count = favoriteIds.size) {

            document.querySelectorAll("[data-favorite-count]")
                .forEach(function (element) {

                    element.textContent =
                        count > 99 ? "99+" : String(count);

                    element.hidden = count === 0;

                    const link = element.closest("a");

                    link?.setAttribute(
                        "aria-label",
                        "Bất động sản yêu thích: " + count
                    );
                });

            document.querySelectorAll(
                "[data-favorite-page-count]"
            ).forEach(function (element) {
                element.textContent = String(count);
            });
        }

        // Đồng bộ danh sách yêu thích hiện tại
        function renderFavoritePage() {

            const grid = document.getElementById(
                "favoriteGrid"
            );

            const empty = document.getElementById(
                "favoriteEmpty"
            );

            if (!grid || !empty) return;

            const cards = grid.querySelectorAll(
                "[data-favorite-card]"
            );

            cards.forEach(function (card) {

                const id = Number(
                    card.dataset.favoriteCard
                );

                if (!favoriteIds.has(id)) {
                    card.remove();
                }
            });

            const remaining = grid.querySelectorAll(
                "[data-favorite-card]"
            ).length;

            grid.hidden = remaining === 0;
            empty.hidden = remaining !== 0;
        }

        // Gửi request và kiểm tra phản hồi
        async function request(url, options = {}) {

            const response = await fetch(url, {
                credentials: "same-origin",
                cache: "no-store",
                ...options
            });

            // Cookie hết hạn hoặc bị thu hồi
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

        // Lấy toàn bộ trạng thái bằng một request
        async function loadFavorites() {

            if (!authenticated || busy || redirecting) return;

            busy = true;
            renderButtons();

            try {

                const data = await request(
                    config.dataset.idsUrl
                );

                if (!data) return;

                if (!data.success
                    || !Array.isArray(data.propertyIds)) {

                    throw new Error(
                        "Không thể tải danh sách yêu thích."
                    );
                }

                favoriteIds = new Set(
                    data.propertyIds.filter(
                        id => Number.isInteger(id) && id > 0
                    )
                );

                ready = true;

                renderCount();
                renderFavoritePage();

            } catch (error) {

                notify(
                    error.message
                    || "Không thể tải dữ liệu yêu thích.",
                    "error"
                );

            } finally {

                busy = false;
                renderButtons();
            }
        }

        // Thêm hoặc bỏ yêu thích
        async function toggleFavorite(id) {

            if (!authenticated) {
                requireLogin();
                return;
            }

            if (!ready || busy || redirecting) return;

            if (!Number.isInteger(id) || id <= 0) {
                notify("Bất động sản không hợp lệ.", "error");
                return;
            }

            if (!token) {
                notify(
                    "Phiên làm việc không hợp lệ. Vui lòng tải lại trang.",
                    "error"
                );
                return;
            }

            const wasFavorite = favoriteIds.has(id);

            const url = wasFavorite
                ? config.dataset.removeUrl
                : config.dataset.addUrl;

            busy = true;
            renderButtons();

            try {

                const body = new URLSearchParams();

                body.set("propertyId", String(id));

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
                    || typeof result.isFavorite !== "boolean"
                    || result.propertyId !== id
                    || !Number.isInteger(result.favoriteCount)
                    || result.favoriteCount < 0) {

                    throw new Error(
                        "Kết quả yêu thích không hợp lệ."
                    );
                }

                // Dùng trạng thái do máy chủ trả về
                if (result.isFavorite) {
                    favoriteIds.add(id);
                } else {
                    favoriteIds.delete(id);
                }

                renderCount(result.favoriteCount);
                renderFavoritePage();

                notify(
                    result.message || "Đã xử lý yêu cầu.",
                    result.success ? "success" : "warning"
                );

            } catch (error) {

                notify(
                    error.message
                    || "Không thể thực hiện yêu cầu.",
                    "error"
                );

            } finally {

                busy = false;
                renderButtons();

                // Đồng bộ lại nếu request thất bại giữa chừng
                // hoặc dữ liệu thay đổi ở một tab khác
                await loadFavorites();
            }
        }

        // Event delegation: dùng chung cho tất cả PropertyCard
        document.addEventListener("click", function (event) {

            const button = event.target.closest(
                buttonSelector
            );

            if (!button) return;

            event.preventDefault();

            toggleFavorite(
                Number(button.dataset.favoriteId)
            );
        });

        // Đồng bộ khi quay lại tab
        document.addEventListener(
            "visibilitychange",
            function () {

                if (!document.hidden) {
                    loadFavorites();
                }
            }
        );

        // Đồng bộ khi sử dụng nút Back/Forward
        window.addEventListener("pageshow", function (event) {

            if (event.persisted) {
                loadFavorites();
            }
        });

        renderButtons();

        if (authenticated) {
            loadFavorites();
        } else {
            renderCount(0);
        }
    });
})();
