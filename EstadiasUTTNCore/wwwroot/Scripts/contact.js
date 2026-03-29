document.addEventListener('DOMContentLoaded', function () {
    var contactButton = document.getElementById('contactButton');
    var supportModal = document.getElementById('supportModal');
    var modalClose = document.getElementById('modalClose');
    contactButton.addEventListener('click', function () {
        supportModal.style.display = 'block';
    });
    modalClose.addEventListener('click', function () {
        supportModal.style.display = 'none';
    });
    window.addEventListener('click', function (event) {
        if (event.target === supportModal) {
            supportModal.style.display = 'none';
        }
    });
});