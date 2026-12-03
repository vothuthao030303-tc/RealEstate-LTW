document.addEventListener("DOMContentLoaded", function () {
    const buttons = document.querySelectorAll("[data-password-toggle]");
    buttons.forEach(function (button) {
        button.addEventListener("click", function () {
            const inputId = button.dataset.passwordToggle;
            const input = document.getElementById(inputId);
            if (!input) return;
            const isHidden = input.type === "password";
            input.type = isHidden ? "text" : "password";
            button.textContent = isHidden ? "Ẩn" : "Hiện";
            button.setAttribute("aria-pressed", String(isHidden));
            button.setAttribute("aria-label", isHidden ? "Ẩn mật khẩu" : "Hiện mật khẩu");
        });
    });
});
