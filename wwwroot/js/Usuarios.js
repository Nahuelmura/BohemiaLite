function abrirModalNuevoUsuario() {
    const form = $('#formUsuario');
    form[0].reset();
    $('#usuarioEmpleadoID').val(0);

    $('#usuarioModalLabel').text('Crear Cuenta de Empleado / Administrador');
    $('#btnGuardarUsuario').html('<i class="fas fa-user-plus me-1"></i> Crear Usuario');

    $('#lblPassword').text('Contraseña *');
    $('#lblConfirmPassword').text('Confirmar Contraseña *');
    $('#usuarioPassword').prop('required', true);
    $('#usuarioConfirmPassword').prop('required', true);
    $('#hintPasswordEditar').addClass('d-none');

    const localSeleccionado = form.data('local-seleccionado');
    if (localSeleccionado) {
        $('#usuarioLocalID').val(localSeleccionado);
    }

    bootstrap.Modal.getOrCreateInstance(document.getElementById('UsuarioModal')).show();
}

function abrirModalEditarUsuario(empleadoId) {
    $.ajax({
        url: '/Usuarios/Obtener',
        type: 'GET',
        data: { id: empleadoId },
        success: function (res) {
            if (!res.success) {
                Swal.fire({ icon: 'error', title: 'Error', text: res.message || 'No se pudo cargar el usuario.' });
                return;
            }

            const u = res.usuario;
            $('#formUsuario')[0].reset();
            $('#usuarioEmpleadoID').val(u.empleadoID);
            $('#usuarioNombre').val(u.nombre);
            $('#usuarioApellido').val(u.apellido);
            $('#usuarioEmail').val(u.email);
            $('#usuarioRol').val(u.rol);
            if ($('#usuarioLocalID').length) {
                $('#usuarioLocalID').val(u.localID ?? '');
            }
            $('#usuarioDni').val(u.dni);
            $('#usuarioTelefono').val(u.telefono);
            $('#usuarioLocalidad').val(u.localidad);
            $('#usuarioDomicilio').val(u.domicilio);

            $('#usuarioPassword').val('').prop('required', false);
            $('#usuarioConfirmPassword').val('').prop('required', false);
            $('#lblPassword').text('Nueva Contraseña (opcional)');
            $('#lblConfirmPassword').text('Confirmar Nueva Contraseña');
            $('#hintPasswordEditar').removeClass('d-none');

            $('#usuarioModalLabel').text('Editar Usuario / Empleado');
            $('#btnGuardarUsuario').html('<i class="fas fa-save me-1"></i> Guardar Cambios');

            bootstrap.Modal.getOrCreateInstance(document.getElementById('UsuarioModal')).show();
        },
        error: function () {
            Swal.fire({ icon: 'error', title: 'Error', text: 'No se pudieron recuperar los datos del usuario.' });
        }
    });
}

function toggleUsuarioActivo(id) {
    const token = $('#formUsuario input[name="__RequestVerificationToken"]').val();
    $.ajax({
        url: '/Usuarios/ToggleActivo',
        type: 'POST',
        data: { id: id, __RequestVerificationToken: token },
        success: function (res) {
            if (res.success) {
                const url = new URL(window.location.href);
                url.searchParams.delete('nuevo');
                Swal.fire({ icon: 'success', title: 'Actualizado', text: res.message, timer: 1300, showConfirmButton: false })
                    .then(() => window.location.href = url.toString());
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
        const empleadoId = parseInt($('#usuarioEmpleadoID').val()) || 0;
        const esEdicion = empleadoId > 0;
        const pass = $('#usuarioPassword').val();
        const confirmPass = $('#usuarioConfirmPassword').val();

        if ((!esEdicion || pass.length > 0) && pass !== confirmPass) {
            Swal.fire({ icon: 'warning', title: 'Atención', text: 'Las contraseñas no coinciden.' });
            return;
        }

        const url = esEdicion ? '/Usuarios/Editar' : '/Usuarios/Crear';

        $.ajax({
            url: url,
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
                Swal.fire({ icon: 'error', title: 'Error', text: esEdicion ? 'No se pudo actualizar el usuario.' : 'No se pudo crear el usuario.' });
            }
        });
    });

    if (form.data('abrir-modal-nuevo') === true || form.data('abrir-modal-nuevo') === 'true') {
        // Quitar ?nuevo=true de la URL para que al recargar (ej. activar/desactivar) no vuelva a abrir el modal
        const url = new URL(window.location.href);
        url.searchParams.delete('nuevo');
        window.history.replaceState({}, '', url.toString());
        abrirModalNuevoUsuario();
    }
});
