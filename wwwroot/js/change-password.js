document.addEventListener("DOMContentLoaded", function () {
    const buttons = document.querySelectorAll(".hv-password-toggle[data-password-target]");
    buttons.forEach(function (button) {
        button.addEventListener("click", function () {
            const targetId = button.dataset.passwordTarget;
            const input = document.getElementById(targetId);
            if (!input)
                return;
            const isHidden = input.type === "password";
            input.type = isHidden ? "text" : "password";
            button.textContent = isHidden ? "Ẩn" : "Hiện";
            button.setAttribute("aria-label", isHidden ? "Ẩn mật khẩu" : "Hiện mật khẩu");
            button.setAttribute("aria-pressed", String(isHidden));
        });
    });
});
