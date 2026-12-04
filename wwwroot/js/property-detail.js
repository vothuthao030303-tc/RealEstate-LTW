/* Property image gallery */
document.addEventListener("DOMContentLoaded", function () {
    "use strict";
    // Lấy các thành phần Gallery
    const gallery = document.getElementById("propertyGallery");
    if (!gallery) return;
    const mainImage = document.getElementById("propertyMainImage");
    const galleryLoading = document.getElementById("galleryLoading");
    const counter = document.getElementById("galleryCounter");
    const thumbnailList = document.getElementById("galleryThumbnails");
    const thumbnails = Array.from(gallery.querySelectorAll("[data-gallery-index]"));
    const prevButton = document.getElementById("galleryPrev");
    const nextButton = document.getElementById("galleryNext");
    const modal = document.getElementById("propertyGalleryModal");
    const modalImage = document.getElementById("galleryModalImage");
    const modalCounter = document.getElementById("galleryModalCounter");
    const modalPrev = document.getElementById("galleryModalPrev");
    const modalNext = document.getElementById("galleryModalNext");
    const modalBody = document.getElementById("galleryModalBody");
    const fallback = gallery.dataset.fallback;
    if (!mainImage || thumbnails.length === 0) {
        return;
    }

    // Xây dựng danh sách ảnh
    const images = thumbnails.map(function (button) {
        return {
            url: button.dataset.imageUrl || fallback,
            alt: button.dataset.imageAlt || "Hình ảnh bất động sản"
        };

    });
    const totalImages = images.length;
    let currentIndex = 0;
    const reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)");

    // Cập nhật hình ảnh và Loading State
    function setImage(element, image) {
        if (!element || !image) return;
        const url = image.url || fallback;
        const isMainImage = element === mainImage;
        element.alt = image.alt;
        // Hiển thị Loading cho ảnh chính
        if (isMainImage && galleryLoading) {
            galleryLoading.hidden = false;
        }
        function finishLoading() {
            if (isMainImage && galleryLoading) {
                galleryLoading.hidden = true;
            }
        }
        // Tải ảnh thành công
        element.onload = function () {
            finishLoading();
        };
        // Xử lý ảnh lỗi
        element.onerror = function () {
            element.onerror = function () {
                // Ảnh dự phòng cũng bị lỗi
                element.onerror = null;
                finishLoading();
            };

            if (fallback && element.src !== new URL(fallback, document.baseURI).href) {
                element.src = fallback;
            } else {
                finishLoading();
            }
        };
        element.src = url;
        // Ảnh đã có trong bộ nhớ đệm
        if (element.complete && element.naturalWidth > 0) {
            finishLoading();
        }
    }

    // Cuộn ảnh thu nhỏ đang được chọn
    function scrollActiveThumbnail() {
        if (!thumbnailList || totalImages <= 1) {
            return;
        }
        const active = thumbnails[currentIndex];
        if (!active) return;
        const listRect = thumbnailList.getBoundingClientRect();
        const activeRect = active.getBoundingClientRect();
        const leftOverflow = activeRect.left - listRect.left;
        const rightOverflow = activeRect.right - listRect.right;
        let distance = 0;
        if (leftOverflow < 0) {
            distance = leftOverflow - 4;
        } else if (rightOverflow > 0) {
            distance = rightOverflow + 4;
        }
        if (distance !== 0) {
            thumbnailList.scrollBy({
                left: distance,
                behavior: reducedMotion.matches ? "auto" : "smooth"
            });
        }
    }

    // Cập nhật ảnh chính
    function showImage(index, shouldScroll = true) {
        if (totalImages === 0) return;
        // Cho phép chuyển ảnh theo vòng lặp
        currentIndex = (index + totalImages) % totalImages;
        const image = images[currentIndex];
        setImage(mainImage, image);
        // Cập nhật bộ đếm
        const counterText = `${currentIndex + 1} / ${totalImages}`;
        if (counter) {
            counter.textContent = counterText;
        }
        if (modalCounter) {
            modalCounter.textContent = counterText;
        }
        // Cập nhật thumbnail đang được chọn
        thumbnails.forEach(function (button, i) {
            const isActive = i === currentIndex;
            button.classList.toggle("is-active", isActive);
            button.setAttribute("aria-pressed", isActive ? "true" : "false");
        });
        // Đồng bộ ảnh trong Modal
        if (modal && modal.classList.contains("show")) {
            setImage(modalImage, image);
        }
        if (shouldScroll) {
            scrollActiveThumbnail();
        }
    }
    // Chuyển ảnh trước
    function showPrevious() {
        if (totalImages <= 1) return;
        showImage(currentIndex - 1);
    }
    // Chuyển ảnh tiếp theo
    function showNext() {
        if (totalImages <= 1) return;
        showImage(currentIndex + 1);
    }
    // Click vào thumbnail
    thumbnails.forEach(function (button, index) {
        button.addEventListener("click", function () {
            showImage(index);
        });
    });
    // Nút điều hướng ảnh chính
    prevButton?.addEventListener("click", showPrevious);
    nextButton?.addEventListener("click", showNext);

    // Nút điều hướng trong Modal
    modalPrev?.addEventListener("click", showPrevious);
    modalNext?.addEventListener("click", showNext);

    // Đồng bộ khi mở Modal
    modal?.addEventListener("show.bs.modal",
        function () {
            setImage(modalImage, images[currentIndex]);
            if (modalCounter) {
                modalCounter.textContent = `${currentIndex + 1} / ${totalImages}`;
            }
        }
    );

    // Điều hướng bằng bàn phím
    document.addEventListener("keydown",
        function (event) {
            const modalIsOpen = modal?.classList.contains("show");
            const galleryHasFocus = gallery.contains(document.activeElement);
            if (!modalIsOpen && !galleryHasFocus) {
                return;
            }
            if (totalImages <= 1) return;
            if (event.key === "ArrowLeft") {
                event.preventDefault();
                showPrevious();
            } else if (event.key === "ArrowRight") {
                event.preventDefault();
                showNext();
            }
        }
    );

    // Hỗ trợ vuốt ảnh trên Mobile
    function enableSwipe(element) {
        if (!element || totalImages <= 1) {
            return;
        }
        let startX = 0;
        let startY = 0;
        let tracking = false;
        element.addEventListener("touchstart",
            function (event) {
                if (event.touches.length !== 1 || event.target.closest("button")) {
                    tracking = false;
                    return;
                }
                startX = event.touches[0].clientX;
                startY = event.touches[0].clientY;
                tracking = true;
            },
            { passive: true }
        );
        element.addEventListener("touchmove",
            function (event) {
                if (event.touches.length !== 1) {
                    tracking = false;
                }
            },
            { passive: true }
        );
        element.addEventListener("touchend",
            function (event) {
                if (!tracking) return;
                tracking = false;
                const touch = event.changedTouches[0];
                if (!touch) return;
                const deltaX = touch.clientX - startX;
                const deltaY = touch.clientY - startY;
                // Chỉ chuyển ảnh khi vuốt ngang
                if (Math.abs(deltaX) < 50) {
                    return;
                }
                if (Math.abs(deltaX)
                    <= Math.abs(deltaY) * 1.5) {
                    return;
                }
                if (deltaX < 0) {
                    showNext();
                } else {
                    showPrevious();
                }
            },
            { passive: true }
        );
        element.addEventListener("touchcancel",
            function () {
                tracking = false;
            },
            { passive: true }
        );
    }
    enableSwipe(gallery.querySelector(".hv-detail-main-image"));
    enableSwipe(modalBody);

    // Khởi tạo bộ đếm
    if (counter) {
        counter.textContent = `1 / ${totalImages}`;
    }
});
