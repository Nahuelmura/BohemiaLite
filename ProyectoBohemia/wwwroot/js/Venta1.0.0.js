$(document).ready(function () {
    ListadoDetalleVenta();
});

// Toggle del dropdown de clientes para Cuenta Corriente
function toggleClienteDropdown() {
    let checked = document.getElementById('esCuentaCorriente').checked;
    let div = document.getElementById('divClienteSelect');
    if (checked) {
        div.style.display = 'block';
    } else {
        div.style.display = 'none';
        $('#ClienteSelect').val('0'); // Resetear selección
    }
}


$(document).ready(function () {
    $("#buscarventa, #fechabuscarventa, #descripcionbuscarventa").on("keyup change", function () {

        ListadoDetalleVenta();
    });
});

function ListadoDetalleVenta() {
    var codigobuscarVenta = $("#buscarventa").val();
    var fechabuscarventa = $("#fechabuscarventa").val();
    let descripcionbuscarventa = $("#descripcionbuscarventa").val();

    $.ajax(
        {

            url: '/Venta/ListadoDetalleVenta',
            data: { codigo: codigobuscarVenta, fecha: fechabuscarventa, Descripcionbuscarventa: descripcionbuscarventa || "0" },
            type: 'POST',
            dataType: 'json',


            success: function (listadoVentas) {
                let contenidoTabla = ``;

                $.each(listadoVentas, function (index, ventas) {

                    let claseCantidad = ventas.cantidad < 0 ? 'style="color: red; font-weight: bold;"' : '';
                    let claseTotal = ventas.total < 0 ? 'style="color: red; font-weight: bold;"' : '';


                    let observacion = (ventas.observacion === null || ventas.observacion === undefined || ventas.observacion.trim() === "")
                        ? "No definido"
                        : ventas.observacion;

                    contenidoTabla += `
                    <tr>
                        <td>${ventas.codigoProducto}</td>
                        <td  class="ocultar-en-768px">${ventas.descripcionProducto}</td>
                        <td>${observacion}</td> 
                        <td class="ocultar-en-768px">${ventas.fecha_Venta_string}</td>
                        <td> $ ${  ventas.precioUnitario}</td>
                    <td ${claseCantidad} class="ocultar-en-768px">${ventas.cantidad}</td>
                        <td ${claseTotal} class="ocultar-en-768px">$ ${ventas.total}</td> 
                          <td class="ocultar-en-768px">${ventas.forma_pagostring}</td>
                     
                    </tr>
                `;
                });


                document.getElementById("tbody-Carga_Venta").innerHTML = contenidoTabla;
            },
            error: function (xhr, status) {
                console.error("Error al cargar los datos de venta.");
            }

        }
    )
}

// // Definir la variable en el ámbito global
// let formaPagoCambiado = false;

// $(document).ready(function () {
//     $("#Forma_pago").one("change", function () {
//         if (!formaPagoCambiado) {
//             formaPagoCambiado = true;
//             $(this).prop("disabled", true);
//         }
//     });
// });

// // Cuando se cierra el modal, se habilita el select y se reinicia su valor
// $('#DetalleModal').on('hidden.bs.modal', function () {
//     const select = $("#Forma_pago");
//     select.prop("disabled", false);
//     select.prop("selectedIndex", 0); // Esto vuelve al primer valor
//     formaPagoCambiado = false;

//     // Permitir que vuelva a deshabilitarse al cambiar (reiniciar one)
//     select.off("change").one("change", function () {
//         if (!formaPagoCambiado) {
//             formaPagoCambiado = true;
//             $(this).prop("disabled", true);
//         }
//     });
// });

// function obtenerPorcentajeDescuentoPorValor(formaVal) {
//     switch (parseInt(formaVal, 10)) {
//         case 1: // Contado
//         case 3: // Descuento_10
//             return 0.10;
//         case 2: // financiacion
//             return 0.00;
//         case 4: return 0.20; // Descuento_20
//         case 5: return 0.30;
//         case 6: return 0.40;
//         case 7: return 0.50;
//         default: return 0.00;
//     }
// }

// function actualizarTotalConDescuento() {
//     let cantidad = parseInt($("#cantidad").val(), 10) || 0;
//     let precio = parseFloat($("#precioUnitario").val().replace(",", ".")) || 0;
//     let formaVal = $("#Forma_pago").val();

//     let porcentaje = obtenerPorcentajeDescuentoPorValor(formaVal);
//     let totalFinal = cantidad * precio * (1 - porcentaje);

//     $("#totalConDescuento").val(totalFinal.toFixed(2));
// }

// $(document).ready(function () {
    
//     $("#Forma_pago").on("change", actualizarTotalConDescuento);
//     $("#cantidad").on("input", actualizarTotalConDescuento);

//     $("#CodigoProducto").on("blur", function () {
      
//         actualizarTotalConDescuento();
//     });
// });


    // Función para obtener el porcentaje de descuento según la forma de pago
 function obtenerPorcentajeDescuentoPorValor(formaVal) {
    switch (parseInt(formaVal, 10)) {
        case 1:  // Contado
        case 3:  // Descuento_10
            return 0.10;
        case 2:  // Lista_financiacion
            return 0.00;
        case 4:  return 0.15; 
        case 5:  return 0.20; 
        case 6:  return 0.25; 
        case 7:  return 0.30; 
        case 8:  return 0.35; 
        case 9:  return 0.40; 
        case 10: return 0.45; 
        case 11: return 0.50; 
        case 12: return 0.55; 
        case 13: return 0.60; 
        case 14: return 0.70; 
        case 15: return 0.80; 
        case 16: return 0.90; 
        case 17: return 1.00; 
        default: return 0.00;
    }
}
    // Función que calcula el total con descuento
    function actualizarTotalConDescuento() {
        let cantidad = parseInt($("#cantidad").val(), 10) || 0;
        let precio = parseFloat(($("#precioUnitario").val() || "").toString().replace(",", ".")) || 0;
        let formaVal = $("#Forma_pago").val();

        let porcentaje = obtenerPorcentajeDescuentoPorValor(formaVal);
        let totalFinal = cantidad * precio * (1 - porcentaje);

        $("#totalConDescuento").val(totalFinal.toFixed(2));
    }

    $(document).ready(function () {
        // Permitir múltiples cambios de forma de pago
        $("#Forma_pago").on("change", actualizarTotalConDescuento);

        // También se actualiza el total cuando cambia la cantidad
        $("#cantidad").on("input", actualizarTotalConDescuento);

        // También cuando se completa el código del producto
        $("#CodigoProducto").on("blur", actualizarTotalConDescuento);
    });

    // Reiniciar select cuando se cierra el modal (opcional)
    $('#DetalleModal').on('hidden.bs.modal', function () {
        const select = $("#Forma_pago");
        select.prop("selectedIndex", 0); // Esto vuelve al primer valor
    });





// alerta verde. tostol 
document.addEventListener("DOMContentLoaded", function () {
    var delayModal = 2000;
    var delayOutside = 400;

    setTimeout(function () {
        var myToastModal = document.getElementById('myToastModal');
        if (myToastModal) {
            new bootstrap.Toast(myToastModal).show();
        }
    }, delayModal);

    setTimeout(function () {
        var myToastOutside = document.getElementById('myToastOutside');
        if (myToastOutside) {
            new bootstrap.Toast(myToastOutside).show();
        }
    }, delayOutside);
});

//funcion para buscar por codigo y traiga la informacion del producto
$(document).ready(function () {
    $("#CodigoProducto").on("blur", function () {
        let codigo = $(this).val().toUpperCase();

        if (codigo.trim() !== "") {
            $.ajax({
                url: '/Venta/ObtenerProductoInfo',
                type: 'GET',
                dataType: 'json',
                data: { codigoProducto: codigo },
                success: function (response) {
                    if (response.success) {
                        $("#precioUnitario").val(response.precio); // Asignar precio
                        $("#stockdisponible").val(response.stock); // Asignar stock disponible
                        $("#descripcion").val(response.descripcionProducto);
                        $("#Observacion").val(response.observacion);
                        actualizarTotalConDescuento();
                    } else {
                        $("#precioUnitario").val(""); // Limpiar si no existe
                        $("#stockdisponible").val(""); // Limpiar si no existe
                        $("#descripcion").val("")
                        $("#Observacion").val("");
                        alert(response.message);
                    }
                },
                error: function () {
                    alert("Error al obtener la información del producto");
                }
            });
        } else {
            $("#precioUnitario").val(""); // Limpiar si el código está vacío
            $("#stockdisponible").val("");
            $("#descripcion").val("");
            $("#Observacion").val("");
        }
    });
});

$(document).ready(function () {
    // Buscar sugerencias por observación
    $("#Observacion").on("input", function () {
        let texto = $(this).val().toUpperCase();

        if (texto.trim() !== "") {
            $.ajax({
                url: '/Venta/BuscarPorObservacion',
                type: 'GET',
                data: { texto },
                success: function (response) {
                    if (response.success) {
                        $("#sugerencias").empty().show();

                        response.productos.forEach(function (producto) {
                            $("#sugerencias").append(
                                `<li class="list-group-item list-group-item-action" 
                                    data-id="${producto.productoID}" 
                                    data-observacion="${producto.observacion}" 
                                    data-codigo="${producto.codigo}">
                                    ${producto.observacion}   ${producto.codigo}
                                </li>`
                            );
                        });
                    } else {
                        $("#sugerencias").hide();
                    }
                },
                error: function () {
                    alert("Error en la búsqueda");
                }
            });
        } else {
            $("#sugerencias").hide();
        }
    });

    // Al hacer clic en una sugerencia
    $(document).on("click", "#sugerencias li", function () {
        let productoID = $(this).data("id");
        let observacion = $(this).data("observacion");
        let codigo = $(this).data("codigo");

        $("#Observacion").val(observacion);
        $("#CodigoProducto").val(codigo);
        $("#sugerencias").hide();

        // Llamar a método que trae datos del producto por ID
        $.ajax({
            url: '/Venta/ObtenerProductoPorID',
            type: 'GET',
            data: { id: productoID },
            success: function (response) {
                if (response.success) {
                    $("#precioUnitario").val(response.precio);
                    $("#stockdisponible").val(response.stock);
                    $("#descripcion").val(response.descripcionProducto);
                    $("#CodigoProducto").val(response.codigo);
                    actualizarTotalConDescuento();
                } else {
                    alert(response.message);
                }
            },
            error: function () {
                alert("Error al obtener detalle del producto");
            }
        });
    });

    // Ocultar sugerencias al perder foco
    $("#Observacion").on("blur", function () {
        setTimeout(() => { $("#sugerencias").hide(); }, 200);
    });
});





let detallesVenta = [];

function AgregarProductoTemporal() {
    let codigoProducto = ($("#CodigoProducto").val() || "").trim().toUpperCase();
    let cantidad = parseInt($("#cantidad").val(), 10);
    let precioUnitario = parseFloat(($("#precioUnitario").val() || "").toString().replace(",", "."));
    let descripcion = $("#descripcion").val();
    let observacion = $("#Observacion").val() || "No definido";
    let stockDisponible = parseInt($("#stockdisponible").val(), 10) || 0;
    let forma_Pago = $("#Forma_pago option:selected").text();
    let forma_Pago_Valor = parseInt($("#Forma_pago").val(), 10) || 1;
    let totalConDescuento = parseFloat(($("#totalConDescuento").val() || "").toString().replace(",", ".")) || 0;

    if (!codigoProducto || isNaN(cantidad) || cantidad <= 0 || isNaN(precioUnitario)) {
        Swal.fire({ icon: 'warning', title: 'Datos inválidos', text: 'Ingresá un producto y una cantidad mayor a 0.' });
        return;
    }

    let yaEnCarrito = detallesVenta
        .filter(item => item.codigoProducto === codigoProducto)
        .reduce((sum, item) => sum + item.cantidad, 0);

    if (cantidad + yaEnCarrito > stockDisponible) {
        Swal.fire({
            icon: 'warning',
            title: 'Stock insuficiente',
            text: `Tienes ${stockDisponible} unidades disponibles (ya agregaste ${yaEnCarrito}).`
        });
        return;
    }

    detallesVenta.push({
        codigoProducto: codigoProducto,
        cantidad: cantidad,
        observacion: observacion,
        precioUnitario: precioUnitario,
        descripcion: descripcion,
        forma_Pago: forma_Pago,
        forma_Pago_Valor: forma_Pago_Valor,
        totalConDescuento: totalConDescuento
    });

    ActualizarTabla();
    ActualizarTotalCompra();
    limpiarCamposVistaTemporal();
}

function ActualizarTotalCompra() {
    // Sumar directamente los valores de totalConDescuento
    let total = detallesVenta.reduce((sum, item) => {
        return sum + parseFloat(item.totalConDescuento || 0);
    }, 0);

    $("#totalCompra").val(total.toFixed(2));
}


function ActualizarTabla() {
    let tabla = $("#detalleVentaTabla");
    tabla.empty();

    detallesVenta.forEach((producto, index) => {
        tabla.append(`
            <tr>
                <td>${producto.codigoProducto}</td>
                <td>${producto.descripcion}</td>
                <td class="ocultar-en-768px"  >${producto.observacion}</td> 
                <td class="ocultar-en-768px">${producto.cantidad}</td>
                <td class="ocultar-en-768px" >${producto.forma_Pago}</td>
                  <td class="ocultar-en-768px">${producto.totalConDescuento}</td>
                  

    
                <td class="ocultar-en-768px">${producto.precioUnitario.toFixed(2)}</td>
                <td><button class="btn btn-danger btn-sm" onclick="confirmarEliminar(${index})">Eliminar</button></td>
            </tr>
        `);
    });
}

function confirmarEliminar(index) {
    Swal.fire({
        title: '¿Estás seguro?',
        text: 'Esta acción no se puede deshacer',
        icon: 'warning',
        showCancelButton: true,
        confirmButtonText: 'Sí, eliminar',
        cancelButtonText: 'Cancelar'
    }).then((result) => {
        if (result.isConfirmed) {
            EliminarProducto(index);
        }
    });
}

function GuardarVenta() {
    if (detallesVenta.length === 0) {
        Swal.fire({
            icon: 'warning',
            title: '¡Oops!',
            text: 'Debe agregar al menos un producto antes de guardar la venta.',
            confirmButtonText: 'Entendido'
        });
        return;
    }

    let fecha_venta = new Date().toISOString();
    let total = detallesVenta.reduce((sum, prod) => sum + parseFloat(prod.totalConDescuento), 0);
    let usuarioID = $("#UserId").val().trim(); // Asegura que no esté vacío
    let formaPagoSeleccionada = $("#Forma_pago").val(); // 
    let esCuentaCorriente = $("#esCuentaCorriente").is(":checked");
    let clienteId = esCuentaCorriente ? ($("#ClienteSelect").val() || "0") : "0";

    // Validar que se seleccionó un cliente si es cuenta corriente
    if (esCuentaCorriente && (clienteId === "0" || clienteId === "")) {
        Swal.fire({
            icon: 'warning',
            title: 'Cliente requerido',
            text: 'Seleccioná un cliente para la cuenta corriente.',
            confirmButtonText: 'Entendido'
        });
        return;
    }

    if (!usuarioID) {
        alert("Error: Usuario no identificado.");
        return;
    }

    $.ajax({
        url: '/Venta/GuardarVenta',
        type: 'POST',
        dataType: 'json',
        data: { fecha_venta: fecha_venta, total: total, usuarioID: usuarioID, Forma_pago: formaPagoSeleccionada, clienteId: clienteId },
        success: function (response) {
            if (response.success) {
                let ventaId = response.ventaId;
                GuardarDetallesVenta(ventaId);
            } else {
                Swal.fire({ icon: 'error', title: 'Error', text: response.message });
            }
        },
        error: function () {
            Swal.fire({ icon: 'error', title: 'Error', text: 'Error al guardar la venta.' });
        }
    });
}

async function GuardarDetallesVenta(ventaId) {
    let usuarioID = $("#UserId").val().trim();

    if (!usuarioID) {
        alert("Error: Usuario no identificado.");
        return;
    }

    const errores = [];

    try {
        // Guardar secuencialmente para evitar conflictos de stock si se repite un mismo producto
        for (const producto of detallesVenta) {
            const res = await $.ajax({
                url: '/Venta/GuardarDetalleVenta',
                type: 'POST',
                dataType: 'json',
                data: {
                    ventaId: ventaId,
                    codigoProducto: producto.codigoProducto,
                    cantidad: producto.cantidad,
                    precioUnitario: producto.totalConDescuento,
                    forma_pago: producto.forma_Pago_Valor,
                    usuarioID: usuarioID
                }
            });

            if (!res.success) {
                errores.push(res.message || `Error en producto ${producto.codigoProducto}`);
            }
        }
    } catch (err) {
        Swal.fire({
            icon: 'error',
            title: 'Error',
            text: 'Ocurrió un error al guardar los detalles de la venta.'
        });
        return;
    }

    if (errores.length > 0) {
        Swal.fire({
            icon: 'warning',
            title: 'Atención',
            text: 'Algunos productos no se pudieron guardar: ' + errores.join(' | ')
        });
        return;
    }

    try {
        GenerarPDF();
    } catch (pdfErr) {
        console.error("Error al generar PDF:", pdfErr);
    }

    detallesVenta = [];
    $("#detalleVentaTabla").empty();
    limpiarCampos();
    const modalEl = document.getElementById('DetalleModal');
    if (modalEl) {
        bootstrap.Modal.getOrCreateInstance(modalEl).hide();
    }

    Swal.fire({
        icon: 'success',
        title: '¡Éxito!',
        text: 'Venta y detalles guardados correctamente',
        timer: 1500,
        showConfirmButton: false
    }).then(() => {
        location.reload();
    });
}
function GenerarPDF() {
    const { jsPDF } = window.jspdf;
    const doc = new jsPDF({
        orientation: "portrait",
        unit: "mm",
        format: [80, 200] // Ajustado al tamaño de un ticket térmico
    });

    let margenSuperior = 10; // Margen superior
    let margenInferior = 190; // Altura máxima antes de agregar una nueva página
    let espacioEntreCopias = 100; // Espacio entre copias
    let yInicial = margenSuperior; // Posición inicial

    function agregarTexto(texto, x, y) {
        if (y > margenInferior) {
            doc.addPage();
            y = margenSuperior;
        }
        doc.text(texto, x, y);
        return y + 5;
    }

    function agregarSeparador(y) {
        doc.setTextColor(0, 0, 0);
        y = agregarTexto(".", 40, y);
        y = agregarTexto(".", 40, y + 6.7);
        y = agregarTexto(".", 40, y + 6.7);
        y = agregarTexto(".", 40, y + 6.7);
        return y + 5; // Pequeño espacio extra después del separador
    }
    function agregarContenido(y) {
        doc.setTextColor(0, 102, 204);
        doc.setFontSize(12);
        y = agregarTexto("Bohemia Vintage", 10, y);

        doc.setFontSize(8);
        doc.setTextColor(0, 0, 0);
        y = agregarTexto("Generado el: " + new Date().toLocaleDateString(), 10, y);
        y = agregarTexto("Dirección: Galería la nueva local 7", 10, y);
        y = agregarTexto("Teléfono: 03526 - 15557661", 10, y);

        let totalCompra = 0;
        y += 5;

        if (Array.isArray(detallesVenta) && detallesVenta.length > 0) {
            doc.setFontSize(10);
            doc.setTextColor(0, 102, 204);
            y = agregarTexto("Detalles de la Venta:", 10, y);

            doc.setTextColor(0, 0, 0);
            doc.setFontSize(8);

            detallesVenta.forEach((item, index) => {
                let codigo = item.codigoProducto || "N/A";
                let descripcion = item.descripcion || "Sin descripción";
                let observacion = item.observacion || "";
                let cantidad = item.cantidad || 0;
                let totalItem = parseFloat(item.totalConDescuento) || 0;
            
                totalCompra += totalItem;
            
                let totalConFormato = `$${totalItem.toFixed(2)}`;
            
                y = agregarTexto(`${index + 1}. Código: ${codigo}`, 10, y);
                y = agregarTexto(`   ${descripcion} - ${observacion}`, 10, y);
                y = agregarTexto(`   Cantidad: ${cantidad}`, 10, y);
                y = agregarTexto(`   Total: ${totalConFormato}`, 10, y + 5);
            });
            
            doc.setTextColor(0, 100, 0);
            y = agregarTexto(`Total: $${totalCompra.toFixed(2)}`, 10, y + 5);

            doc.setTextColor(255, 0, 0);
            y = agregarTexto("Se aceptan devoluciones dentro de las 48 horas", 10, y + 5);
        } else {
            y = agregarTexto("No hay detalles de venta disponibles.", 10, y);
        }

        // Agregar separador de cuatro puntos en línea vertical
        y = agregarSeparador(y);

        return y + 5;
    }

    let ySegundaCopia = agregarContenido(yInicial);

    // Verifica si la segunda copia cabe en la misma página
    if (ySegundaCopia + espacioEntreCopias > margenInferior) {
        doc.addPage();
        ySegundaCopia = margenSuperior;
    } else {
        ySegundaCopia += espacioEntreCopias;
    }

    agregarContenido(ySegundaCopia);

    // Mostrar PDF
    window.open(doc.output('bloburl'), '_blank');
}


function EliminarProducto(index) {
    detallesVenta.splice(index, 1);
    ActualizarTabla();
    ActualizarTotalCompra();
}

function limpiarCamposVistaTemporal() {
    $("#ProductoID").val("");
    $("#CodigoProducto").val("");
    $("#cantidad").val("");
    $("#descripcion").val("");
    $("#stockdisponible").val("");
    $("#Observacion").val("");
    $("#precioUnitario").val("");
    $("#VentaID").val("");
    $("#totalConDescuento").val("");

}

function limpiarCampos() {
    $("#ProductoID").val("");
    $("#CodigoProducto").val("");
    $("#cantidad").val("");
    $("#descripcion").val("");
    $("#stockdisponible").val("");
    $("#Observacion").val("");
    $("#totalCompra").val("0.00");
    

    $("#precioUnitario").val("");
    $("#VentaID").val("");

}


function limpiarTabla() {
    detallesVenta = [];
    $("#detalleVentaTabla").empty();
}

function validarCantidad(input) {
    if (input.value === "0") {
        input.value = ""; // Borra el valor ingresado
        // Mostrar alerta con SweetAlert
        Swal.fire({
            icon: 'error',
            title: 'Oops...',
            text: 'La cantidad no puede ser 0.',
            confirmButtonText: 'Entendido'
        });
    }
}

