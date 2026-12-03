
document.addEventListener("DOMContentLoaded", () => {
    const form = document.querySelector(".hv-filter");
    if (!form)
        return;
    const low = form.querySelector("#priceLow");
    const high = form.querySelector("#priceHigh");
    const min = form.querySelector("#MinPrice");
    const max = form.querySelector("#MaxPrice");
    const minDisplay = form.querySelector("#minPriceDisplay");
    const maxDisplay = form.querySelector("#maxPriceDisplay");
    const minText = form.querySelector("#minPriceText");
    const maxText = form.querySelector("#maxPriceText");
    const minArea = form.querySelector("#MinArea");
    const maxArea = form.querySelector("#MaxArea");
    const ceilingText = form.querySelector("#priceCeilingText");
    const ceiling = Number(high.max);
    // Định dạng tiền Việt Nam
    function formatPrice(value) {
        return Number(value).toLocaleString("vi-VN");
    }
    // Chuyển chuỗi tiền thành số nguyên
    function parsePrice(value) {
        return value.replace(/\D/g, "");
    }
    // Hiển thị giá theo triệu hoặc tỷ đồng
    function shortPrice(value) {
        value = Number(value);
        if (value >= 1000000000)
            return formatPrice(value / 1000000000) + " tỷ đồng";
        if (value >= 1000000)
            return formatPrice(value / 1000000) + " triệu đồng";
        return formatPrice(value) + " đồng";
    }
    // Cập nhật giá tối thiểu
    function renderMin() {
        minDisplay.value = min.value === "" ? "" : formatPrice(min.value);
        minText.textContent = min.value === "" ? "Không giới hạn" : shortPrice(min.value);
        low.value = min.value || 0;
    }
    // Cập nhật giá tối đa
    function renderMax() {
        maxDisplay.value = max.value === "" ? "" : formatPrice(max.value);
        maxText.textContent = max.value === "" ? "Không giới hạn" : shortPrice(max.value);
        high.value = max.value || ceiling;
    }
    // Kéo thanh giá tối thiểu
    low.addEventListener("input", () => {
        const upper = max.value === "" ? ceiling : Number(max.value);
        min.value = Math.min(Number(low.value), upper);
        renderMin();
    });
    // Kéo thanh giá tối đa
    high.addEventListener("input", () => {
        max.value = Math.max(Number(high.value), Number(min.value || 0));
        renderMax();
    });
    // Nhập giá tối thiểu bằng bàn phím
    minDisplay.addEventListener("input", () => {
        min.value = parsePrice(minDisplay.value);
        renderMin();
    });
    // Nhập giá tối đa bằng bàn phím
    maxDisplay.addEventListener("input", () => {
        max.value = parsePrice(maxDisplay.value);
        renderMax();
    });

    // Kiểm tra dữ liệu không hợp lệ
    function showError(event, input, message) {
        event.preventDefault();
        input.setCustomValidity(message);
        input.reportValidity();
        input.setCustomValidity("");
        const loading = document.getElementById("pageLoading");
        if (loading)
            loading.hidden = true;
    }
    // Kiểm tra trước khi áp dụng bộ lọc
    form.addEventListener("submit", event => {
        if (min.value !== "" && max.value !== "" && Number(min.value) > Number(max.value)) {
            showError(event, maxDisplay, "Giá tối đa phải lớn hơn hoặc bằng giá tối thiểu.");
            return;
        }
        if (minArea.value !== "" && maxArea.value !== "" && Number(minArea.value) > Number(maxArea.value)) {
            showError(event, maxArea, "Diện tích tối đa phải lớn hơn hoặc bằng diện tích tối thiểu.");
            return;
        }
    });
    // Khởi tạo khi tải trang
    ceilingText.textContent = shortPrice(ceiling);
    renderMin();
    renderMax();
});

// Bật/tắt bộ lọc trên Mobile
document.addEventListener("DOMContentLoaded", function () {
    const filterToggle = document.getElementById("filterToggle");
    const filterToggleText = document.getElementById("filterToggleText");
    const wrapper = document.querySelector(".hv-filter-wrapper");
    if (!filterToggle || !filterToggleText || !wrapper)
        return;
    function setFilterOpen(isOpen) {
        wrapper.classList.toggle("is-open", isOpen);
        filterToggle.setAttribute("aria-expanded", String(isOpen));
        filterToggleText.textContent = isOpen ? "Ẩn bộ lọc" : "Bộ lọc tìm kiếm";
    }
    filterToggle.addEventListener("click", function () {
        const isOpen = filterToggle.getAttribute("aria-expanded") === "true";
        setFilterOpen(!isOpen);
    });
    // Thu gọn khi tải trang
    setFilterOpen(false);
    // Reset khi chuyển kích thước màn hình
    window.matchMedia("(max-width: 767px)").addEventListener("change", function () {
        setFilterOpen(false);
    });
});
