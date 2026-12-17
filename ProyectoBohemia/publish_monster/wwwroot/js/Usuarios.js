function abrirModalNuevoUsuario() {
    const form = $('#formUsuario');
    form[0].reset();

    const localSeleccionado = form.data('local-seleccionado');
    if (localSeleccionado) {
        $('#usuarioLocalID').val(localSeleccionado);
    }

    new bootstrap.Modal(document.getElementById('UsuarioModal')).show();
}

function toggleUsuarioActivo(id) {
    const token = $('#formUsuario input[name="__RequestVerificationToken"]').val();
    $.ajax({
        url: '/Usuarios/ToggleActivo',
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
            Swal.fire({ icon: 'error', title: 'Error', text: 'No se pudo actualizar el estado del usuario.' });
        }
    });
}

$(document).ready(function () {
    const form = $('#formUsuario');

    form.on('submit', function (e) {
        e.preventDefault();
        if ($('#usuarioPassword').val() !== $('#usuarioConfirmPassword').val()) {
            Swal.fire({ icon: 'warning', title: 'Atención', text: 'Las contraseñas no coinciden.' });
            return;
        }
        $.ajax({
            url: '/Usuarios/Crear',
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
                Swal.fire({ icon: 'error', title: 'Error', text: 'No se pudo crear el usuario.' });
            }
        });
    });

    if (form.data('abrir-modal-nuevo') === true || form.data('abrir-modal-nuevo') === 'true') {
        abrirModalNuevoUsuario();
    }
});
