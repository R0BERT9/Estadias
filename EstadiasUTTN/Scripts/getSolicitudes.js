$(document).ready(function () {
    $('#table_id').dataTable({
        dom: 'Bfrtip',
        "ordering": true,
        "paging": true,
        "pageLength": 20,
        "pagingType": "numbers",
        "info": true,
        "columns": [
            { orderable: true, searchable: true },   // Nombre
            { orderable: true, searchable: true },   // Carrera
            { orderable: true, searchable: true },   // Parque Industrial
            { orderable: true, searchable: true },   // Teléfono
            { orderable: true, searchable: true },   // Colonia
            { orderable: true, searchable: true },   // Estado
            { orderable: false, searchable: false },  // Acciones (vacío)
            { orderable: false, searchable: true, visible: false }, // Grado (oculto)
            { orderable: false, searchable: true, visible: false }, // Grupo (oculto)
            { orderable: false, searchable: true, visible: false }  // CarreraFiltro (oculto)
        ],
        "columnDefs": [
            { "targets": [7, 8, 9], "visible": false, "searchable": true }
        ],
        "language": {
            "url": "//cdn.datatables.net/plug-ins/1.13.7/i18n/es-ES.json"
        },
        "buttons": {
            dom: {
                container: {
                    tag: 'div',
                    className: 'flexcontent'
                },
                buttonLiner: {
                    tag: null
                }
            },
            "buttons": []
        }
    });

    var table = $('#table_id').DataTable();

    setTimeout(function () {
        var $info = $('.dataTables_info');
        var $paginate = $('.dataTables_paginate');
        if ($info.length && $paginate.length && !$info.parent().hasClass('dataTables_footer-flex')) {
            $info.add($paginate).wrapAll('<div class="dataTables_footer-flex"></div>');
        }
    }, 0);

    function actualizarTotalRegistros() {
        var info = table.page.info();
        var texto = 'Mostrando ' + (info.end - info.start) + ' de ' + info.recordsDisplay + ' registros';
        $('.dataTables_info').html('<strong style="margin-left: 4px;">' + texto + '</strong>');
    }
    actualizarTotalRegistros();
    table.on('draw', function () {
        actualizarTotalRegistros();
    });

    function actualizarTotalRegistrosYEstados() {
        var info = table.page.info();
        var texto = 'Mostrando ' + (info.end - info.start) + ' de ' + info.recordsDisplay + ' registros';

        var dataFiltrada = table.rows({ search: 'applied' }).data();
        var requiereApoyo = 0, cuentaPropia = 0, colocado = 0;
        for (var i = 0; i < dataFiltrada.length; i++) {
            var estado = (dataFiltrada[i][5] || '').toLowerCase();
            if (estado.indexOf('requiere apoyo') !== -1 || estado.indexOf('con ayuda') !== -1) requiereApoyo++;
            else if (estado.indexOf('cuenta propia') !== -1 || estado.indexOf('sin ayuda') !== -1) cuentaPropia++;
            else if (estado.indexOf('colocado') !== -1) colocado++;
        }
        var textoEstados = 'Requiere apoyo: ' + requiereApoyo + ' | Cuenta propia: ' + cuentaPropia + ' | Colocado: ' + colocado;

        var $info = $('.dataTables_info');
        var layout = `<div class="info-estados-layout">
            <div class="info-estados-left"><strong>${texto}</strong></div>
            <div class="info-estados-center"><strong class="estados-resumen">${textoEstados}</strong></div>
        </div>`;
        $info.html(layout);
    }

    if (!document.getElementById('info-estados-flex-style')) {
        var style = document.createElement('style');
        style.id = 'info-estados-flex-style';
        style.innerHTML = `
            .dataTables_footer-flex {
                display: flex;
                align-items: center;
                justify-content: space-between;
                width: 100%;
                margin-bottom: 8px;
                flex-wrap: nowrap;
                gap: 16px;
            }
            .dataTables_info {
                flex: 1 1 0;
                min-width: 0;
            }
            .dataTables_paginate {
                flex: 0 0 auto;
                white-space: nowrap;
                text-align: right;
                margin-left: 16px;
            }
            @media (max-width: 700px) {
                .dataTables_footer-flex {
                    flex-direction: column;
                    align-items: stretch;
                    gap: 0;
                }
                .dataTables_paginate {
                    text-align: left;
                    margin-top: 8px;
                    margin-left: 0;
                }
            }
            .info-estados-layout {
                display: flex;
                align-items: center;
                justify-content: space-between;
                width: 100%;
                min-height: 32px;
            }
            .info-estados-left {
                text-align: left;
                flex: 1;
                font-weight: bold;
                padding-left: 8px;
                white-space: nowrap;
                font-size: 1.3rem;
            }
            .info-estados-center {
                text-align: center;
                flex: 2;
                white-space: nowrap;
                font-size: 1.3rem;
            }
            .info-estados-right {
                flex: 1;
                display: flex;
                justify-content: flex-end;
                align-items: center;
                white-space: nowrap;
            }
            .estados-resumen {
                font-size: 1.3rem;
                font-weight: bold;
                display: inline-block;
            }
            .dataTables_info {
                width: 100%;
                padding: 0;
                background: none;
            }
            .dataTables_paginate {
                margin: 0;
            }
        `;
        document.head.appendChild(style);
    }

    table.on('draw', function () { actualizarTotalRegistrosYEstados(); });
    setTimeout(actualizarTotalRegistrosYEstados, 0);

    $.fn.dataTable.ext.search.push(
        function (settings, data, dataIndex) {
            var grado = $('#filtroGrado').val().toLowerCase();
            var grupo = $('#filtroGrupo').val().toLowerCase();
            var carrera = $('#filtroCarrera').val().toLowerCase();

            var rowGrado = (data[7] || '').toLowerCase();
            var rowGrupo = (data[8] || '').toLowerCase();
            var rowCarrera = (data[9] || '').toLowerCase();

            var coincideGrado = !grado || rowGrado === grado;
            var coincideGrupo = !grupo || rowGrupo === grupo;
            var coincideCarrera = !carrera || rowCarrera === carrera;

            return coincideGrado && coincideGrupo && coincideCarrera;
        }
    );

    $('#filtroGrado, #filtroGrupo, #filtroCarrera').on('change', function () {
        table.draw();
    });

    $('.filter-chip').on('click', function () {
        $('.filter-chip').removeClass('active');

        $(this).addClass('active');

        var filtro = $(this).data('filter');

        if (filtro === 'todos') {
            table.search('').columns().search('').draw();
        } else {
            var textoFiltro = '';
            switch (filtro) {
                case 'requiere-apoyo':
                    textoFiltro = 'Requiere apoyo';
                    break;
                case 'cuenta-propia':
                    textoFiltro = 'Cuenta propia';
                    break;
                case 'colocado':
                    textoFiltro = 'Colocado';
                    break;
            }

            table.column(5).search(textoFiltro).draw();
        }
    });

    $('#filtrosModal').on('show.bs.modal', function () {
        $(this).find('.modal-dialog').removeClass('fadeOut').addClass('fadeIn');
    });

    $('#filtrosModal').on('hide.bs.modal', function () {
        $(this).find('.modal-dialog').removeClass('fadeIn').addClass('fadeOut');
    });

    $('#customSearchInput').on('keyup', function () {
        var searchValue = this.value;
        table.search(searchValue).draw();

        if (searchValue.length > 0) {
            $('#clearSearch').show();
        } else {
            $('#clearSearch').hide();
        }
    });

    $('#clearSearch').on('click', function () {
        $('#customSearchInput').val('');
        table.search('').draw();
        $(this).hide();
    });

    $(document).on('click', '#estadoChipActual', function (e) {
        e.stopPropagation();
        $('#estadoDropdown').toggle();
    });

    $(document).on('click', '.estado-option', function (e) {
        e.stopPropagation();

        const nuevoEstado = $(this).data('estado');
        const estadoChip = $(this).find('.estado-chip');
        const estadoTexto = estadoChip.text();
        const estadoClase = estadoChip.attr('class');

        $('#estadoChipActual').attr('class', estadoClase);
        $('#estadoChipActual').attr('data-estado-actual', nuevoEstado);
        $('#estadoTexto').text(estadoTexto);

        $('#estadoDropdown').hide();
    });

    $(document).on('click', function () {
        $('#estadoDropdown').hide();
    });

    $(document).on('click', '#guardarCambiosModal', function () {
        const solicitudId = $('#estadoChipActual').attr('data-solicitud-id');
        const nuevoEstado = $('#estadoChipActual').attr('data-estado-actual');
        const empresa = $('#empresasAlumno').val();
        const observaciones = $('#observacionesAlumno').val();

        const boton = $(this);
        const textoOriginal = boton.html();
        boton.html('<i class="fa fa-spinner fa-spin"></i> Guardando...');
        boton.prop('disabled', true);

        $.ajax({
            url: urlActualizarSolicitudCompleta,
            type: 'POST',
            data: {
                idSolicitud: solicitudId,
                idEstado: nuevoEstado,
                preferencias: empresa,
                observaciones: observaciones
            },
            success: function (response) {
                if (response.success) {
                    actualizarFilaTabla(solicitudId, nuevoEstado, empresa, observaciones);

                    showToast('¡Cambios guardados exitosamente!', 'Los datos del alumno han sido actualizados correctamente.', 'success');

                    $('#detallesAlumnoModal').modal('hide');
                } else {
                    showErrorToast(response.message || 'Error desconocido al guardar los cambios');
                }
            },
            error: function (xhr, status, error) {
                console.error('Error al guardar cambios:', error);
                showErrorToast('Error al guardar los cambios. Por favor, inténtalo de nuevo.');
            },
            complete: function () {
                boton.html(textoOriginal);
                boton.prop('disabled', false);
            }
        });
    });
});

function applyFilters() {
    $('#filtrosForm').submit();
    $('#filtrosModal').modal('hide');
}

function clearFilters() {
    document.getElementById('IdNivel').selectedIndex = 0;
    document.getElementById('IdEstado').selectedIndex = 0;
    document.getElementById('IdCarrera').selectedIndex = 0;
    document.getElementById('IdGrado').selectedIndex = 0;
    document.getElementById('IdGrupo').selectedIndex = 0;
    document.getElementById('currentOp').selectedIndex = 0;
}

function setTSUFilter() {
    clearFilters();
    document.getElementById('IdNivel').value = '1';
}

function setIngenieriaFilter() {
    clearFilters();
    document.getElementById('IdNivel').value = '2';
}

function toggleActionsMenu(event, solicitudId) {
    event.stopPropagation();

    document.querySelectorAll('.actions-menu.show').forEach(menu => {
        if (menu.id !== 'actions-menu-' + solicitudId) {
            menu.classList.remove('show');
        }
    });

    const menu = document.getElementById('actions-menu-' + solicitudId);
    menu.classList.toggle('show');
}

document.addEventListener('click', function (event) {
    if (!event.target.closest('.actions-dropdown')) {
        document.querySelectorAll('.actions-menu.show').forEach(menu => {
            menu.classList.remove('show');
        });
    }
});

function verDetalles(solicitudId) {
    const form = document.createElement('form');
    form.method = 'POST';
    form.action = urlDetallesAlumno;

    const input = document.createElement('input');
    input.type = 'hidden';
    input.name = 'id';
    input.value = solicitudId;

    form.appendChild(input);
    document.body.appendChild(form);
    form.submit();
}

function mostrarDetallesModal(solicitudId) {
    try {
        const fila = document.querySelector(`tr[onclick*="${solicitudId}"]`);
        if (!fila) {
            console.error('No se encontró la fila con ID:', solicitudId);
            return;
        }

        const nombre = fila.getAttribute('data-nombre') || '';
        const paterno = fila.getAttribute('data-paterno') || '';
        const materno = fila.getAttribute('data-materno') || '';
        const username = fila.getAttribute('data-username') || '';
        const correo = fila.getAttribute('data-correo') || '';
        const carrera = fila.getAttribute('data-carrera') || '';
        const nivel = fila.getAttribute('data-nivel') || '';
        const estado = fila.getAttribute('data-estado') || '';
        const idEstado = fila.getAttribute('data-id-estado') || '';
        const alternativas = fila.getAttribute('data-alternativas') || '';
        const observaciones = fila.getAttribute('data-observaciones') || '';
        const cvEspanol = fila.getAttribute('data-cv-espanol') || '';
        const cvIngles = fila.getAttribute('data-cv-ingles') || '';
        const constanciaImss = fila.getAttribute('data-constancia-imss') || '';
        const celular = fila.getAttribute('data-celular') || '';
        const telefono = fila.getAttribute('data-telefono') || '';
        const colonia = fila.getAttribute('data-colonia') || '';
        const ciudad = fila.getAttribute('data-ciudad') || '';
        const notas = fila.getAttribute('data-notas') || '';

        let contactoInfo = `<strong>Correo:</strong> <a href="mailto:${correo}">${correo}</a><br>`;
        if (celular || telefono) {
            contactoInfo += `<strong>Teléfonos:</strong> `;
            if (celular && telefono) {
                contactoInfo += `${celular}, ${telefono}`;
            } else if (celular) {
                contactoInfo += celular;
            } else if (telefono) {
                contactoInfo += telefono;
            }
            contactoInfo += `<br>`;
        } else {
            contactoInfo += `<strong>Teléfonos:</strong> No disponible<br>`;
        }

        if (colonia || ciudad) {
            contactoInfo += `<strong>Ubicación:</strong> `;
            if (colonia && ciudad) {
                contactoInfo += `${colonia}, ${ciudad}`;
            } else if (colonia) {
                contactoInfo += colonia;
            } else if (ciudad) {
                contactoInfo += ciudad;
            }
        } else {
            contactoInfo += `<strong>Ubicación:</strong> No disponible`;
        }

        document.getElementById('nombreAlumno').textContent = `Alumno: ${nombre} ${paterno} ${materno}`;
        document.getElementById('contactoAlumno').innerHTML = contactoInfo;
        document.getElementById('matriculaAlumno').textContent = username || 'N/A';
        document.getElementById('carreraAlumno').textContent = carrera || 'N/A';
        document.getElementById('nivelAlumno').textContent = nivel || 'N/A';

        let estadoTexto = estado;
        let estadoClase = '';
        let estadoIdActual = idEstado;

        switch (estado) {
            case 'Colocados':
            case 'Colocado':
                estadoTexto = 'Colocado';
                estadoClase = 'estado-colocado';
                estadoIdActual = '1';
                break;
            case 'En proceso (Con ayuda)':
            case 'Requiere apoyo':
                estadoTexto = 'Requiere apoyo';
                estadoClase = 'estado-requiere-apoyo';
                estadoIdActual = '2';
                break;
            case 'En proceso (Sin ayuda)':
            case 'Cuenta propia':
                estadoTexto = 'Cuenta propia';
                estadoClase = 'estado-cuenta-propia';
                estadoIdActual = '3';
                break;
        }

        const estadoChip = document.getElementById('estadoChipActual');
        const estadoTextoElement = document.getElementById('estadoTexto');

        estadoChip.className = `estado-chip ${estadoClase}`;
        estadoTextoElement.textContent = estadoTexto;

        estadoChip.setAttribute('data-estado-actual', estadoIdActual);
        estadoChip.setAttribute('data-solicitud-id', solicitudId);

        const prefTxt = (alternativas || '').trim();
        document.getElementById('empresasAlumno').value =
            prefTxt && prefTxt.toLowerCase() !== 'no se han asignado parques' ? prefTxt : '';

        document.getElementById('observacionesAlumno').value = observaciones || '';

        const gradoGrupoInfo = document.querySelector(`tr[onclick*="${solicitudId}"]`);
        const grado = (gradoGrupoInfo.getAttribute('data-grado') || '').trim();
        const grupo = (gradoGrupoInfo.getAttribute('data-grupo') || '').trim();

        document.getElementById('gradoAlumno').textContent = grado !== '' ? grado : 'N/A';
        document.getElementById('grupoAlumno').textContent = grupo !== '' ? grupo : 'N/A';

        const cvEspanolElement = document.getElementById('cvEspañolAlumno');
        if (cvEspanol && cvEspanol.length > 1) {
            cvEspanolElement.innerHTML = `<a target="_blank" href="../${cvEspanol}">Descargar CV Español</a>`;
        } else {
            cvEspanolElement.textContent = 'Pendiente';
        }

        const cvInglesElement = document.getElementById('cvInglesAlumno');
        if (cvIngles && cvIngles.length > 1) {
            cvInglesElement.innerHTML = `<a target="_blank" href="../${cvIngles}">Descargar CV Inglés</a>`;
        } else {
            cvInglesElement.textContent = 'Pendiente';
        }

        const constanciaElement = document.getElementById('constanciaIMSSAlumno');
        if (constanciaImss && constanciaImss.length > 1) {
            constanciaElement.innerHTML = `<a target="_blank" href="../${constanciaImss}">Descargar Constancia IMSS</a>`;
        } else {
            constanciaElement.textContent = 'Pendiente';
        }

        const textareaNotas = document.getElementById('notasAlumno');
        textareaNotas.value = notas;

        let timeoutNotas;
        textareaNotas.addEventListener('input', function () {
            clearTimeout(timeoutNotas);
            timeoutNotas = setTimeout(function () {
                guardarNotas(solicitudId, textareaNotas.value);
            }, 1000);
        });

        $('#detallesAlumnoModal').modal('show');

    } catch (error) {
        console.error('Error al mostrar detalles:', error);
        alert('Error al cargar los detalles del alumno');
    }
}

function closeActionsMenu(solicitudId) {
    const menu = document.getElementById('actions-menu-' + solicitudId);
    menu.classList.remove('show');
}

function editarSolicitud(solicitudId) {
    const fila = document.querySelector(`tr[onclick*="${solicitudId}"]`);
    if (!fila) return;
    document.getElementById('edit_IdSolicitud').value = solicitudId;
    document.getElementById('edit_IdEstado').value = fila.getAttribute('data-id-estado') || '';
    document.getElementById('edit_Preferencias').value = fila.getAttribute('data-preferencias') || '';
    document.getElementById('edit_Observaciones').value = fila.getAttribute('data-observaciones') || '';
    $('#editarSolicitudModal').modal('show');
}

function guardarNotas(solicitudId, notas) {
    $.ajax({
        url: urlActualizarNotas,
        type: 'POST',
        data: {
            idSolicitud: solicitudId,
            notas: notas
        },
        success: function (response) {
            if (response.success) {
                const fila = document.querySelector(`tr[onclick*="${solicitudId}"]`);
                if (fila) {
                    fila.setAttribute('data-notas', notas);
                }
                console.log('Notas guardadas exitosamente');
            } else {
                console.error('Error al guardar notas:', response.message);
            }
        },
        error: function (xhr, status, error) {
            console.error('Error AJAX al guardar notas:', error);
        }
    });
}

function mostrarModalEliminar(solicitudId, nombre, paterno, materno) {
    $('#eliminar-' + solicitudId).modal('show');
}

function generarReporte() {
    const tipoReporte = document.querySelector('input[name="tipoReporte"]:checked').value;
    const incluirFiltros = false;
    const incluirFecha = document.getElementById('incluirFecha').checked;

    // Mostrar loading
    const reporteModal = document.getElementById('reporteModal');
    const originalContent = reporteModal.querySelector('.modal-body').innerHTML;
    reporteModal.querySelector('.modal-body').innerHTML = '<div class="text-center"><i class="fa fa-spinner fa-spin fa-2x"></i><br><br>Generando reporte...</div>';

    const form = document.createElement('form');
    form.method = 'POST';

    switch (tipoReporte) {
        case 'excel':
            form.action = urlGenerarExcel;
            break;
        case 'pdf':
            form.action = urlGenerarPDF;
            break;
        case 'imprimir':
            form.action = urlGenerarPDFImprimir;
            break;
    }

    // Agregar parámetros
    const inputTipo = document.createElement('input');
    inputTipo.type = 'hidden';
    inputTipo.name = 'tipoReporte';
    inputTipo.value = tipoReporte;
    form.appendChild(inputTipo);

    const inputFiltros = document.createElement('input');
    inputFiltros.type = 'hidden';
    inputFiltros.name = 'incluirFiltros';
    inputFiltros.value = incluirFiltros;
    form.appendChild(inputFiltros);

    const inputFecha = document.createElement('input');
    inputFecha.type = 'hidden';
    inputFecha.name = 'incluirFecha';
    inputFecha.value = incluirFecha;
    form.appendChild(inputFecha);


    document.body.appendChild(form);

    if (tipoReporte === 'imprimir') {
        form.target = '_blank';
    }

    try {
        form.submit();

        setTimeout(function () {
            $('#reporteModal').modal('hide');
            reporteModal.querySelector('.modal-body').innerHTML = originalContent;
        }, 2000);

        if (tipoReporte === 'imprimir') {
            showSuccessToast('¡Reporte generado!', 'Se abrirá una nueva ventana para imprimir el reporte.');
        } else if (tipoReporte === 'pdf') {
            showSuccessToast('¡PDF generado exitosamente!', 'El reporte detallado se está descargando.');
        } else {
            showSuccessToast('¡Reporte generado!', 'La descarga comenzará en breve.');
        }
    } catch (error) {
        console.error('Error al generar reporte:', error);
        showErrorToast('Ocurrió un error al generar el reporte. Por favor, inténtalo de nuevo.');
        reporteModal.querySelector('.modal-body').innerHTML = originalContent;
    } finally {
        document.body.removeChild(form);
    }
}

function actualizarFilaTabla(solicitudId, nuevoEstado, empresa, observaciones) {
    const fila = document.querySelector(`tr[onclick*="${solicitudId}"]`);
    if (!fila) return;

    fila.setAttribute('data-id-estado', nuevoEstado);
    fila.setAttribute('data-preferencias', empresa || '');
    fila.setAttribute('data-observaciones', observaciones || '');

    let estadoTexto = '';
    let estadoClase = '';
    switch (nuevoEstado) {
        case '1':
            estadoTexto = 'Colocado';
            estadoClase = 'estado-colocado';
            fila.setAttribute('data-estado', 'Colocado');
            break;
        case '2':
            estadoTexto = 'Requiere apoyo';
            estadoClase = 'estado-requiere-apoyo';
            fila.setAttribute('data-estado', 'En proceso (Con ayuda)');
            break;
        case '3':
            estadoTexto = 'Cuenta propia';
            estadoClase = 'estado-cuenta-propia';
            fila.setAttribute('data-estado', 'En proceso (Sin ayuda)');
            break;
    }

    const celdas = fila.querySelectorAll('td');
    if (celdas.length >= 6) {
        const celdaEstado = celdas[5];
        celdaEstado.innerHTML = `<span class="estado-chip ${estadoClase}">${estadoTexto}</span>`;
    }

    if (celdas.length >= 3) {
        const celdaParques = celdas[2];
        const parques = (fila.getAttribute('data-parques') || '').trim();
        celdaParques.textContent = parques !== '' ? parques : 'No se han asignado parques';
    }
}

function showToast(title, message, type = 'success') {
    const container = document.getElementById('toastContainer');

    const toast = document.createElement('div');
    toast.className = 'toast-notification';

    let icon = 'fa-check-circle';
    if (type === 'error') icon = 'fa-times-circle';
    if (type === 'warning') icon = 'fa-exclamation-triangle';
    if (type === 'info') icon = 'fa-info-circle';

    toast.innerHTML = `
            <div class="toast-icon">
                <i class="fa ${icon}"></i>
            </div>
            <div class="toast-content">
                <div class="toast-title">${title}</div>
                <div class="toast-message">${message}</div>
            </div>
            <button class="toast-close" onclick="hideToast(this.parentElement)">
                <i class="fa fa-times"></i>
            </button>
        `;

    container.appendChild(toast);

    setTimeout(() => {
        toast.classList.add('show');
    }, 100);

    setTimeout(() => {
        hideToast(toast);
    }, 4000);
}

function hideToast(toastElement) {
    toastElement.classList.remove('show');
    toastElement.classList.add('hide');

    setTimeout(() => {
        if (toastElement.parentNode) {
            toastElement.parentNode.removeChild(toastElement);
        }
    }, 400);
}

function showErrorToast(message) {
    showToast('Error', message, 'error');
}

function showSuccessToast(title, message) {
    showToast(title, message, 'success');
}