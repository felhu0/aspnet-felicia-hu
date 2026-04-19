document.addEventListener("DOMContentLoaded", function () {
    const button = document.getElementById("mobile-menu-button");
    const menu = document.getElementById("mobile-dropdown-menu");

    if (!button || !menu) return;

    button.addEventListener("click", function () {
        const isOpen = menu.classList.toggle("show");
        button.setAttribute("aria-expanded", isOpen.toString());
    });
});