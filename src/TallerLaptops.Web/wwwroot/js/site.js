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

// Formulario de piezas: muestra solo los campos del tipo elegido (RAM, disco, pantalla, cargador...)
// y calcula la ganancia por unidad al escribir los precios.
(() => {
    const tipos = document.querySelectorAll('[data-categoria-pieza]');
    if (tipos.length === 0) return;

    const aplicarTipo = () => {
        const elegido = document.querySelector('[data-categoria-pieza]:checked')?.value;
        document.querySelectorAll('[data-solo-para]').forEach(campo => {
            campo.hidden = !campo.dataset.soloPara.split(' ').includes(elegido);
        });
    };
    tipos.forEach(t => t.addEventListener('change', aplicarTipo));
    aplicarTipo();

    const compra = document.querySelector('[data-precio-compra]');
    const venta = document.querySelector('[data-precio-venta]');
    const salida = document.querySelector('[data-ganancia-pieza]');
    if (!compra || !venta || !salida) return;

    const calcular = () => {
        const c = parseFloat(compra.value) || 0;
        const v = parseFloat(venta.value) || 0;
        if (v === 0) { salida.textContent = ''; return; }
        const ganancia = v - c;
        const margen = Math.round(ganancia / v * 1000) / 10;
        salida.textContent = 'Ganancia por unidad: $' + ganancia.toFixed(2) + ' (' + margen + ' %)';
        salida.className = 'form-text fw-semibold ' + (ganancia >= 0 ? 'text-success' : 'text-danger');
    };
    compra.addEventListener('input', calcular);
    venta.addEventListener('input', calcular);
    calcular();
})();

// Galería de fotos de una laptop: al pulsar una miniatura se muestra en grande con su crédito.
document.querySelectorAll('[data-foto]').forEach(boton => {
    boton.addEventListener('click', () => {
        const grande = document.getElementById('foto-grande');
        const credito = document.getElementById('foto-credito');
        if (!grande) return;
        grande.src = boton.dataset.foto;
        if (credito) {
            credito.textContent = boton.dataset.credito || '';
            if (boton.dataset.fuente) {
                credito.append(' · ');
                const enlace = document.createElement('a');
                enlace.href = boton.dataset.fuente;
                enlace.target = '_blank';
                enlace.rel = 'noopener';
                enlace.textContent = 'fuente';
                credito.append(enlace);
            }
        }
    });
});

// Antes de subir fotos se reducen en el navegador (máx. 1600 px, JPEG): las del móvil pasan de ~5 MB a ~300 KB.
document.querySelectorAll('[data-reducir-fotos]').forEach(input => {
    const estado = input.form?.querySelector('[data-estado-fotos]');
    const boton = input.form?.querySelector('button');
    const LADO_MAXIMO = 1600;

    const reducir = async archivo => {
        if (!archivo.type.startsWith('image/') || typeof createImageBitmap !== 'function') return archivo;
        try {
            const imagen = await createImageBitmap(archivo);
            const escala = Math.min(1, LADO_MAXIMO / Math.max(imagen.width, imagen.height));
            if (escala === 1 && archivo.size < 1.5 * 1024 * 1024) return archivo;
            const lienzo = document.createElement('canvas');
            lienzo.width = Math.round(imagen.width * escala);
            lienzo.height = Math.round(imagen.height * escala);
            lienzo.getContext('2d').drawImage(imagen, 0, 0, lienzo.width, lienzo.height);
            const blob = await new Promise(ok => lienzo.toBlob(ok, 'image/jpeg', 0.85));
            if (!blob || blob.size >= archivo.size) return archivo;
            return new File([blob], archivo.name.replace(/\.\w+$/, '') + '.jpg', { type: 'image/jpeg' });
        } catch {
            return archivo; // si el navegador no puede procesarla, se sube tal cual
        }
    };

    input.addEventListener('change', async () => {
        if (!input.files?.length || typeof DataTransfer !== 'function') return;
        if (boton) boton.disabled = true;
        if (estado) estado.textContent = 'Preparando fotos...';
        const lista = new DataTransfer();
        for (const archivo of input.files) lista.items.add(await reducir(archivo));
        input.files = lista.files;
        const totalKb = Math.round([...input.files].reduce((s, f) => s + f.size, 0) / 1024);
        if (estado) estado.textContent = `${input.files.length} foto(s) lista(s) para subir (${totalKb} KB).`;
        if (boton) boton.disabled = false;
    });
});

// Reparación con pieza del inventario: al elegir la pieza se completan descripción y costo (precio de compra × unidades).
document.querySelectorAll('[data-form-pieza]').forEach(form => {
    const selector = form.querySelector('[data-selector-pieza]');
    const cantidad = form.querySelector('[data-cantidad-pieza]');
    const descripcion = form.querySelector('[data-descripcion-pieza]');
    const costo = form.querySelector('[data-costo-pieza]');
    if (!selector) return;

    const actualizar = () => {
        const opcion = selector.selectedOptions[0];
        const hayPieza = selector.value !== '';
        if (cantidad) {
            cantidad.disabled = !hayPieza;
            if (hayPieza) cantidad.max = opcion.dataset.stock;
        }
        if (descripcion) descripcion.required = !hayPieza;
        if (costo) costo.required = !hayPieza;
        if (!hayPieza) return;
        const unidades = Math.max(1, parseInt(cantidad?.value || '1', 10));
        if (descripcion) descripcion.value = 'Instalada: ' + opcion.dataset.nombre + (unidades > 1 ? ` (x${unidades})` : '');
        if (costo) costo.value = (parseFloat(opcion.dataset.costo) * unidades).toFixed(2);
    };
    selector.addEventListener('change', actualizar);
    cantidad?.addEventListener('input', actualizar);
    actualizar();
});
