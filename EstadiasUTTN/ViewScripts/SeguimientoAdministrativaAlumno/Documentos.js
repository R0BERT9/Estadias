document.addEventListener('DOMContentLoaded', function () {
    // Desvanecer mensajes de alerta después de 5 segundos
    setTimeout(function () {
        var alerts = document.querySelectorAll('.fade-message');
        alerts.forEach(function (el) {
            el.style.transition = "opacity 0.5s";
            el.style.opacity = 0;
            setTimeout(function () { el.style.display = "none"; }, 500);
        });
    }, 5000);

    // Modal de confirmación para eliminar documento
    var formToDelete = null;
    document.querySelectorAll('.doc-delete-btn').forEach(function (btn) {
        btn.addEventListener('click', function (e) {
            e.preventDefault();
            formToDelete = document.getElementById(this.getAttribute('data-form-id'));
            // Si usas Bootstrap 4, asegúrate de que jQuery y Bootstrap estén cargados
            $('#modalEliminarDocumento').modal('show');
        });
    });
    var btnEliminar = document.getElementById('btnConfirmarEliminar');
    if (btnEliminar) {
        btnEliminar.addEventListener('click', function () {
            if (formToDelete) {
                formToDelete.submit();
                $('#modalEliminarDocumento').modal('hide');
            }
        });
    }
});
