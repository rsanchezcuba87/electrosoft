// Electrosoft: pequeños ayudantes de interfaz.

// Selector de cliente (ventas y servicios): al elegir un cliente registrado
// se completan su nombre y teléfono; al volver a "Cliente nuevo" se vacían para escribirlos.
document.querySelectorAll('[data-cliente-selector]').forEach(selector => {
    const nombre = document.getElementById('ClienteNombre');
    const telefono = document.getElementById('ClienteTelefono');
    if (!nombre || !telefono) return;

    const aplicar = (limpiar) => {
        const opcion = selector.selectedOptions[0];
        const registrado = selector.value !== '';
        if (registrado) {
            nombre.value = opcion.dataset.nombre || '';
            telefono.value = opcion.dataset.telefono || '';
        } else if (limpiar) {
            nombre.value = '';
            telefono.value = '';
        }
        nombre.readOnly = registrado;
        telefono.readOnly = registrado;
    };

    selector.addEventListener('change', () => {
        aplicar(true);
        if (selector.value === '') nombre.focus();
    });
    aplicar(false);
});

// Botones con confirmación: <button data-confirmar="¿Seguro?">
document.querySelectorAll('[data-confirmar]').forEach(boton => {
    boton.addEventListener('click', e => {
        if (!confirm(boton.dataset.confirmar)) e.preventDefault();
    });
});
