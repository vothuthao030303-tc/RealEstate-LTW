document.addEventListener("DOMContentLoaded", () => {
    const form = document.querySelector(".hv-filter");
    if (!form) return;
    const low = form.querySelector("#priceLow"), high = form.querySelector("#priceHigh");
    const min = form.querySelector("#MinPrice"), max = form.querySelector("#MaxPrice");
    low.addEventListener("input", () => { low.value = Math.min(Number(low.value), max.value === "" ? Number(low.max) : Number(max.value)); min.value = Math.round(Number(low.value)); });
    high.addEventListener("input", () => { high.value = Math.max(Number(high.value), Number(min.value || 0)); max.value = Math.round(Number(high.value)); });
    min.addEventListener("input", () => { low.value = min.value || 0; });
    max.addEventListener("input", () => { high.value = max.value || high.max; });
    form.addEventListener("submit", e => {
        for (const [a,b] of [[min,max],[form.querySelector("#MinArea"),form.querySelector("#MaxArea")]]) {
            if (a.value !== "" && b.value !== "" && Number(a.value) > Number(b.value)) {
                e.preventDefault(); b.setCustomValidity("Giá trị tối đa phải lớn hơn hoặc bằng tối thiểu."); b.reportValidity();
                b.setCustomValidity(""); const loading = document.getElementById("pageLoading"); if (loading) loading.hidden = true; return;
            }
        }
    });
});
