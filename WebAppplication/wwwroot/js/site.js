// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.
(() => {
    const nav = document.getElementById("mainNav");
    if (!nav) return;
    // Write your JavaScript code.
    const onScroll = () => {
        nav.classList.toggle("is-scrolled", window.scrollY > 24);
    };
    onScroll();
    window.addEventListener("scroll", onScroll, { passive: true });
})();