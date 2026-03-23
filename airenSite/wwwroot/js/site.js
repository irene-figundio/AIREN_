// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

document.addEventListener('DOMContentLoaded', () => {
    // Minimal interaction to simulate glitch on click
    document.querySelectorAll('.glitch-text').forEach(el => {
        el.addEventListener('click', () => {
            el.style.transform = 'translateX(' + (Math.random() * 4 - 2) + 'px)';
            setTimeout(() => el.style.transform = 'none', 50);
        });
    });
});
