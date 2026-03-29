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
            { orderable: true, searchable: true },   // Grado
            { orderable: true, searchable: true },   // Grupo
            { orderable: true, searchable: true },   // Parque Industrial
            { orderable: true, searchable: true },   // Teléfono
            { orderable: true, searchable: true },   // Colonia
            { orderable: true, searchable: true }    // Estado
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

    setTimeout(function() {
        var $info = $('.dataTables_info');
        var $paginate = $('.dataTables_paginate');
        if ($info.length && $paginate.length && !$info.parent().hasClass('dataTables_footer-flex')) {
            $info.add($paginate).wrapAll('<div class="dataTables_footer-flex"></div>');
        }
    }, 0);

    function actualizarTotalRegistrosYEstados() {
        var info = table.page.info();
        var texto = 'Mostrando ' + (info.end - info.start) + ' de ' + info.recordsDisplay + ' registros';
        var dataFiltrada = table.rows({ search: 'applied' }).data();
        var dataTotal = table.rows().data(); // Todos los datos, sin filtro
        var totalGeneral = dataTotal.length;
        var requiereApoyo = 0, cuentaPropia = 0, colocado = 0;
        for (var i = 0; i < totalGeneral; i++) {
            var estado = (dataTotal[i][6] || '').toLowerCase(); // Estado ahora es la columna 6
            if (estado.indexOf('requiere apoyo') !== -1 || estado.indexOf('con ayuda') !== -1) requiereApoyo++;
            else if (estado.indexOf('cuenta propia') !== -1 || estado.indexOf('sin ayuda') !== -1) cuentaPropia++;
            else if (estado.indexOf('colocado') !== -1) colocado++;
        }
        function pct(val) { return totalGeneral > 0 ? ((val / totalGeneral * 100).toFixed(1) + '%') : '0%'; }
        var textoEstados = `Requiere apoyo: ${requiereApoyo} (${pct(requiereApoyo)}) | Cuenta propia: ${cuentaPropia} (${pct(cuentaPropia)}) | Colocado: ${colocado} (${pct(colocado)})`;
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
                flex: 1 1 0;
                max-width: 260px;
                font-weight: bold;
                padding-left: 8px;
                white-space: nowrap;
                font-size: 1.3rem;
            }
            .info-estados-center {
                text-align: center;
                flex: 3 1 0;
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
        function(settings, data, dataIndex) {
            var grado = $('#filtroGrado').val().toLowerCase();
            var grupo = $('#filtroGrupo').val().toLowerCase();
            var rowGrado = (data[1] || '').toLowerCase(); // Grado ahora es la columna 1
            var rowGrupo = (data[2] || '').toLowerCase(); // Grupo ahora es la columna 2
            var coincideGrado = !grado || rowGrado === grado;
            var coincideGrupo = !grupo || rowGrupo === grupo;
            return coincideGrado && coincideGrupo;
        }
    );

    $('#filtroGrado, #filtroGrupo').on('change', function () {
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
                case 'requiere-apoyo': textoFiltro = 'Requiere apoyo'; break;
                case 'cuenta-propia': textoFiltro = 'Cuenta propia'; break;
                case 'colocado': textoFiltro = 'Colocado'; break;
            }
            table.column(6).search(textoFiltro).draw(); // Estado ahora es la columna 6
        }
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
});