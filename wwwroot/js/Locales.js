function abrirModalNuevoLocal() {
    $('#LocalID').val(0);
    $('#localNombre').val('');
    $('#localDireccion').val('');
    $('#localTelefono').val('');
    $('#localCuit').val('');
    $('#localActivo').prop('checked', true);
    $('#contenedorLocalActivo').addClass('d-none');
    $('#localModalLabel').text('Nuevo Local');
    new bootstrap.Modal(document.getElementById('LocalModal')).show();
}

function abrirModalEditarLocal(btn) {
    $('#LocalID').val($(btn).data('id'));
    $('#localNombre').val($(btn).data('nombre'));
    $('#localDireccion').val($(btn).data('direccion'));
    $('#localTelefono').val($(btn).data('telefono'));
    $('#localCuit').val($(btn).data('cuit'));
    $('#localActivo').prop('checked', $(btn).data('activo') === true || $(btn).data('activo') === 'true');
    $('#contenedorLocalActivo').removeClass('d-none');
    $('#localModalLabel').text('Editar Local');
    new bootstrap.Modal(document.getElementById('LocalModal')).show();
}

function toggleLocalActivo(id) {
    const token = $('#formLocal input[name="__RequestVerificationToken"]').val();
    $.ajax({
        url: '/Locales/ToggleActivo',
        type: 'POST',
        data: { id: id, __RequestVerificationToken: token },
        success: function (res) {
            if (res.success) {
                Swal.fire({ icon: 'success', title: 'Actualizado', text: res.message, timer: 1300, showConfirmButton: false })
                    .then(() => location.reload());
            } else {
                Swal.fire({ icon: 'error', title: 'Error', text: res.message });
            }
        },
        error: function () {
            Swal.fire({ icon: 'error', title: 'Error', text: 'No se pudo actualizar el estado del local.' });
        }
    });
}

$(document).ready(function () {
    $('#formLocal').on('submit', function (e) {
        e.preventDefault();
        $.ajax({
            url: '/Locales/Guardar',
            type: 'POST',
            data: $(this).serialize(),
            success: function (res) {
                if (res.success) {
                    Swal.fire({ icon: 'success', title: 'Listo', text: res.message, timer: 1500, showConfirmButton: false })
                        .then(() => location.reload());
                } else {
                    Swal.fire({ icon: 'error', title: 'Error', text: res.message });
                }
            },
            error: function () {
                Swal.fire({ icon: 'error', title: 'Error', text: 'No se pudo guardar el local.' });
            }
        });
    });
});
