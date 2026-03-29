document.addEventListener('DOMContentLoaded', function () {
    document.querySelectorAll('.etapas').forEach(function (grupo) {
        const etapas = grupo.querySelectorAll('.etapa');
        const idIndex = etapas[0].getAttribute('data-id');
        let horaDiv = grupo.closest('td').querySelector('.hora-etapa');

        if (!horaDiv || !horaDiv.classList.contains('hora-etapa')) {
            horaDiv = document.createElement('div');
            horaDiv.className = 'hora-etapa';
            horaDiv.style.marginTop = '6px';
            horaDiv.style.fontSize = '12px';
            horaDiv.style.color = '#555';
            grupo.parentNode.appendChild(horaDiv);
        }

        etapas.forEach(function (etapa, index) {
            etapa.addEventListener('click', function () {
                const etapaValue = parseInt(this.getAttribute('data-value'));
                const isActive = this.classList.contains('active');

                // Verificar si la etapa anterior está completada
                if (index > 0 && !etapas[index - 1].classList.contains('active')) {
                    alert('¡NECESITAS VALIDAR LA ETAPA ANTERIOR!');
                    return;
                }

                // Si ya está activa, no hacer nada
                if (isActive) {
                    return;
                }

                // Enviar datos al servidor
                $.post('@Url.Action("UpdateEtapa", "IndexAsesorAlumno")', {
                    IdIndex: idIndex,
                    Etapa: etapaValue
                }, function (response) {
                    if (response.success) {
                        // Actualizar UI
                        etapas.forEach((e, i) => {
                            if (i <= index) {
                                e.classList.add('active');
                            } else {
                                e.classList.remove('active');
                            }
                        });

                        // Actualizar la fecha
                        if (response.fechaActualizacion) {
                            horaDiv.textContent = `Último cambio: ${response.fechaActualizacion}`;
                        } else {
                            const now = new Date();
                            const fecha = now.toLocaleDateString('es-MX');
                            const hora = now.toLocaleTimeString('es-MX', { hour12: false });
                            horaDiv.textContent = `Último cambio: ${fecha} ${hora}`;
                        }
                    } else {
                        alert(response.message || 'Error al actualizar la etapa');
                    }
                }).fail(function () {
                    alert('Error en la comunicación con el servidor');
                });
            });
        });
    });
});