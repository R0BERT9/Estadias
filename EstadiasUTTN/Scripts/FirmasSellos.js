// =============================
// FUNCIONES AUXILIARES
// =============================

// Decodificar texto con acentos que viene de TempData
function decodeHtml(html) {
    if (!html) return '';
    var txt = document.createElement('textarea');
    txt.innerHTML = html;
    return txt.value;
}

// Prepara el combo de carreras para el modal NUEVO:
// deshabilita las que ya tienen configuracion y selecciona la primera disponible.
function prepararComboCarrerasParaNuevo() {
    $('#IdAreaNuevo').prop('disabled', false);
    $('#IdAreaNuevo option').prop('disabled', false);

    $('#IdAreaNuevo option').each(function () {
        var val = parseInt($(this).val());
        if (areasConConfig.indexOf(val) !== -1) {
            // Ya existe configuracion para esta carrera
            $(this).prop('disabled', true);
        }
    });

    var firstDisponible = $('#IdAreaNuevo option:not(:disabled)').first().val();
    if (firstDisponible) {
        $('#IdAreaNuevo').val(firstDisponible);
    } else {
        $('#IdAreaNuevo').val('');
    }
}

// Limpia modal NUEVO
function limpiarModalNuevo() {
    $('#IdFirmaSelloNuevo').val(0);
    $('#msgErrorModalNuevo').hide().text('');

    prepararComboCarrerasParaNuevo();

    // Valores por defecto (los mismos que usas en la tabla / PDF)
    $('#FirmaTopNuevo').val('22');
    $('#FirmaLeftNuevo').val('6');
    $('#FirmaHeightNuevo').val('150');

    $('#SelloTopNuevo').val('21');
    $('#SelloLeftNuevo').val('14');
    $('#SelloHeightNuevo').val('150');

    $('#ActivoNuevo').prop('checked', true);

    $('#archivoFirmaNuevo').val('');
    $('#archivoSelloNuevo').val('');

    // Mini-preview
    $('#previewFirmaNuevo').hide().attr('src', '');
    $('#previewSelloNuevo').hide().attr('src', '');

    // Vista previa de carta
    $('#previewCartaNuevoFirma').hide().attr('src', '');
    $('#previewCartaNuevoSello').hide().attr('src', '');
}

// Limpia modal EDITAR
function limpiarModalEditar() {
    $('#IdFirmaSelloEditar').val(0);
    $('#IdAreaEditar').val('');
    $('#NombreAreaEditar').val('');
    $('#msgErrorModalEditar').hide().text('');

    // Valores por defecto
    $('#FirmaTopEditar').val('22');
    $('#FirmaLeftEditar').val('6');
    $('#FirmaHeightEditar').val('150');

    $('#SelloTopEditar').val('21');
    $('#SelloLeftEditar').val('14');
    $('#SelloHeightEditar').val('150');

    $('#ActivoEditar').prop('checked', true);

    $('#archivoFirmaEditar').val('');
    $('#archivoSelloEditar').val('');

    // Mini-preview
    $('#previewFirmaEditar').hide().attr('src', '');
    $('#previewSelloEditar').hide().attr('src', '');

    // Vista previa de carta
    $('#previewCartaEditarFirma').hide().attr('src', '');
    $('#previewCartaEditarSello').hide().attr('src', '');
}

// =============================
// VISTA PREVIA (ajustada al PDF)
// =============================
function actualizarVistaPrevia(prefix) {
    // OFFSET que tiene el PDF real (padding-top: 3cm)
    var OFFSET_TOP_CM = 4.6;
    var OFFSET_LEFT_CM = 4.0;

    // Factor para compensar diferencia de escala navegador vs PDF
    var SCALE_HEIGHT = 0.80;

    // Valores reales del formulario
    var fTop = parseFloat($('#FirmaTop' + prefix).val()) || 0;
    var fLeft = parseFloat($('#FirmaLeft' + prefix).val()) || 0;
    var fHeight = parseFloat($('#FirmaHeight' + prefix).val()) || 0;

    var sTop = parseFloat($('#SelloTop' + prefix).val()) || 0;
    var sLeft = parseFloat($('#SelloLeft' + prefix).val()) || 0;
    var sHeight = parseFloat($('#SelloHeight' + prefix).val()) || 0;

    var firmaSelector = (prefix === 'Nuevo')
        ? '#previewCartaNuevoFirma'
        : '#previewCartaEditarFirma';

    var selloSelector = (prefix === 'Nuevo')
        ? '#previewCartaNuevoSello'
        : '#previewCartaEditarSello';

    // 🔥 CALCULAR POSICIÓN REAL EN LA PREVIEW
    var fTopPreview = fTop - OFFSET_TOP_CM;
    var fLeftPreview = fLeft - OFFSET_LEFT_CM;

    var sTopPreview = sTop - OFFSET_TOP_CM;
    var sLeftPreview = sLeft - OFFSET_LEFT_CM;

    // Evitar negativos
    fTopPreview = Math.max(0, fTopPreview);
    fLeftPreview = Math.max(0, fLeftPreview);

    sTopPreview = Math.max(0, sTopPreview);
    sLeftPreview = Math.max(0, sLeftPreview);

    // 🔥 AHORA SÍ usamos los valores PREVIEW
    $(firmaSelector).css({
        position: 'absolute',
        top: fTopPreview + 'cm',
        left: fLeftPreview + 'cm',
        height: (fHeight * SCALE_HEIGHT) + 'px'
    });

    $(selloSelector).css({
        position: 'absolute',
        top: sTopPreview + 'cm',
        left: sLeftPreview + 'cm',
        height: (sHeight * SCALE_HEIGHT) + 'px'
    });
}






// Helper para abrir el modal de edición desde cualquier punto (click o error)
function abrirModalEditarPorArea(idArea, mensajeError) {
    $.get(urlObtenerPorArea, { idArea: idArea }, function (data) {

        limpiarModalEditar();

        if (data) {
            $('#IdFirmaSelloEditar').val(data.IdFirmaSello);
            $('#IdAreaEditar').val(data.IdArea);
            $('#NombreAreaEditar').val(data.NombreArea);

            $('#FirmaTopEditar').val(data.FirmaTop);
            $('#FirmaLeftEditar').val(data.FirmaLeft);
            $('#FirmaHeightEditar').val(data.FirmaHeight);

            $('#SelloTopEditar').val(data.SelloTop);
            $('#SelloLeftEditar').val(data.SelloLeft);
            $('#SelloHeightEditar').val(data.SelloHeight);

            $('#ActivoEditar').prop('checked', data.Activo);

            if (data.RutaFirmaWeb) {
                // mini
                $('#previewFirmaEditar')
                    .attr('src', data.RutaFirmaWeb)
                    .show();
                // carta
                $('#previewCartaEditarFirma')
                    .attr('src', data.RutaFirmaWeb)
                    .show();
            }

            if (data.RutaSelloWeb) {
                // mini
                $('#previewSelloEditar')
                    .attr('src', data.RutaSelloWeb)
                    .show();
                // carta
                $('#previewCartaEditarSello')
                    .attr('src', data.RutaSelloWeb)
                    .show();
            }

            // Posicionar en la carta con los valores de BD
            actualizarVistaPrevia('Editar');
        }

        if (mensajeError) {
            var msg = decodeHtml(mensajeError);
            $('#msgErrorModalEditar').text(msg).show();
        }

        $('#modalEditar').modal('show');
    });
}


// =============================
// DOCUMENT READY
// =============================
$(document).ready(function () {

    // Quitar "Vinculacion" del combo del modal NUEVO
    $('#IdAreaNuevo option').filter(function () {
        return $(this).text().toUpperCase().indexOf('VINCULACIÓN') !== -1;
    }).remove();

    // DataTable con scroll horizontal
    $('#tblFirmasSellos').DataTable({
        order: [[1, "asc"]],
        scrollX: true,
        language: {
            url: "//cdn.datatables.net/plug-ins/1.10.16/i18n/Spanish.json"
        }
    });

    // =======================
    // BOTON NUEVO
    // =======================
    $('#btnNuevo').click(function () {
        limpiarModalNuevo();
        $('#modalNuevo').modal('show');
        actualizarVistaPrevia('Nuevo'); // con los valores por defecto
    });

    // =======================
    // BOTONES EDITAR
    // =======================
    $('.btnEditar').click(function () {
        var idArea = $(this).data('idarea');
        abrirModalEditarPorArea(idArea, null);
    });

    // =======================
    // PREVISUALIZACION NUEVO
    // =======================
    $('#archivoFirmaNuevo').change(function () {
        if (this.files && this.files[0]) {
            let reader = new FileReader();
            reader.onload = function (e) {
                // mini
                $('#previewFirmaNuevo')
                    .attr('src', e.target.result)
                    .show();
                // carta
                $('#previewCartaNuevoFirma')
                    .attr('src', e.target.result)
                    .show();
                actualizarVistaPrevia('Nuevo');
            };
            reader.readAsDataURL(this.files[0]);
        }
    });

    $('#archivoSelloNuevo').change(function () {
        if (this.files && this.files[0]) {
            let reader = new FileReader();
            reader.onload = function (e) {
                // mini
                $('#previewSelloNuevo')
                    .attr('src', e.target.result)
                    .show();
                // carta
                $('#previewCartaNuevoSello')
                    .attr('src', e.target.result)
                    .show();
                actualizarVistaPrevia('Nuevo');
            };
            reader.readAsDataURL(this.files[0]);
        }
    });

    // =======================
    // PREVISUALIZACION EDITAR
    // =======================
    $('#archivoFirmaEditar').change(function () {
        if (this.files && this.files[0]) {
            let reader = new FileReader();
            reader.onload = function (e) {
                // mini
                $('#previewFirmaEditar')
                    .attr('src', e.target.result)
                    .show();
                // carta
                $('#previewCartaEditarFirma')
                    .attr('src', e.target.result)
                    .show();
                actualizarVistaPrevia('Editar');
            };
            reader.readAsDataURL(this.files[0]);
        }
    });

    $('#archivoSelloEditar').change(function () {
        if (this.files && this.files[0]) {
            let reader = new FileReader();
            reader.onload = function (e) {
                // mini
                $('#previewSelloEditar')
                    .attr('src', e.target.result)
                    .show();
                // carta
                $('#previewCartaEditarSello')
                    .attr('src', e.target.result)
                    .show();
                actualizarVistaPrevia('Editar');
            };
            reader.readAsDataURL(this.files[0]);
        }
    });

    // =======================
    // CAMBIO EN CAMPOS NUMÉRICOS
    // =======================
    $('#FirmaTopNuevo, #FirmaLeftNuevo, #FirmaHeightNuevo, ' +
        '#SelloTopNuevo, #SelloLeftNuevo, #SelloHeightNuevo')
        .on('input change', function () {
            actualizarVistaPrevia('Nuevo');
        });

    $('#FirmaTopEditar, #FirmaLeftEditar, #FirmaHeightEditar, ' +
        '#SelloTopEditar, #SelloLeftEditar, #SelloHeightEditar')
        .on('input change', function () {
            actualizarVistaPrevia('Editar');
        });

    // Cuando el modal NUEVO ya se terminó de mostrar,
    // recalculamos la vista previa con los valores actuales
    $('#modalNuevo').on('shown.bs.modal', function () {
        actualizarVistaPrevia('Nuevo');
    });

    // Igual para EDITAR (usa los valores que vienen de BD)
    $('#modalEditar').on('shown.bs.modal', function () {
        actualizarVistaPrevia('Editar');
    });
    // =============================
    // REABRIR MODAL SI HUBO ERROR
    // =============================
    if (typeof modalError !== 'undefined' && modalError && modalError.length > 0) {

        var msgDecodificado = decodeHtml(modalError);

        var esEdicion = (modalEsEdicion === 'True'
            || modalEsEdicion === 'true'
            || modalEsEdicion === true);

        if (esEdicion && modalIdArea) {
            // Error al EDITAR -> reabrir modalEditar con mensaje
            abrirModalEditarPorArea(modalIdArea, msgDecodificado);
        } else {
            // Error al crear NUEVO -> abrir modalNuevo con mensaje
            limpiarModalNuevo();
            $('#msgErrorModalNuevo').text(msgDecodificado).show();
            $('#modalNuevo').modal('show');
            actualizarVistaPrevia('Nuevo');
        }
    }
});