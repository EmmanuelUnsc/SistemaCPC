// Comportamiento común de las pantallas "lista + formulario" del directorio.
// - Al elegir una fila de una tabla .seleccionable, sus data-* llenan los campos f-<nombre>.
// - [data-titulo-form]: título del formulario; cambia entre data-titulo-nuevo y data-titulo-editar ({etiqueta} = data-etiqueta de la fila).
// - [data-solo-editar]: se ve solo con una fila elegida (acciones como Quitar o Retirar).
// - [data-requiere-seleccion]: queda deshabilitado hasta elegir una fila.
// - [data-formulario]: al elegir una fila, la pantalla baja hasta él si no está a la vista.
// - [data-limpiar]: vuelve el formulario al modo "nuevo".
// - input[data-filtrar="#tabla"]: filtra las filas por texto; data-limite muestra solo las primeras N.

function cpcModo(fila) {
    const editando = Boolean(fila);

    document.querySelectorAll("[data-titulo-form]").forEach(titulo => {
        titulo.textContent = editando
            ? (titulo.dataset.tituloEditar || "").replace("{etiqueta}", fila.dataset.etiqueta || "")
            : titulo.dataset.tituloNuevo || titulo.textContent;
    });
    document.querySelectorAll("[data-solo-editar]").forEach(control => control.hidden = !editando);
    document.querySelectorAll("[data-solo-nuevo]").forEach(control => control.hidden = editando);
    document.querySelectorAll("[data-requiere-seleccion]").forEach(control => control.disabled = !editando);
    document.querySelectorAll("[data-solo-al-crear]").forEach(control => control.readOnly = editando);
}

// Pestañas: [data-panel="a b"] se ve solo en las pestañas a y b; los botones de .cpc-pestanas con data-pestana las eligen.
function cpcMostrarPestana(pestana) {
    document.querySelectorAll("[data-panel]").forEach(panel =>
        panel.hidden = !panel.dataset.panel.split(" ").includes(pestana));
    document.querySelectorAll(".cpc-pestanas [data-pestana]").forEach(boton => {
        const activa = boton.dataset.pestana === pestana;
        boton.classList.toggle("active", activa);
        if (activa) boton.setAttribute("aria-current", "page"); else boton.removeAttribute("aria-current");
    });
}

function cpcElegir(fila, bajar = true) {
    fila.closest("tbody").querySelectorAll("tr").forEach(f => f.classList.remove("seleccionada"));
    fila.classList.add("seleccionada");

    for (const [campo, valor] of Object.entries(fila.dataset)) {
        const control = document.getElementById("f-" + campo);
        if (!control) continue;
        if (control.type === "checkbox") {
            control.checked = valor === "true";
        } else {
            control.value = valor;
        }
    }

    cpcModo(fila);

    const formulario = document.querySelector("[data-formulario]");
    if (bajar && formulario && !formulario.hidden) {
        const caja = formulario.getBoundingClientRect();
        if (caja.top > window.innerHeight - 80 || caja.bottom < 0) {
            formulario.scrollIntoView({ behavior: "smooth", block: "start" });
        }
    }
}

function cpcLimpiar() {
    document.querySelectorAll("tr.seleccionada").forEach(f => f.classList.remove("seleccionada"));
    document.querySelectorAll("[id^='f-']").forEach(control => {
        if (control.type === "checkbox") {
            control.checked = false;
        } else if (control.tagName === "SELECT") {
            control.selectedIndex = 0;
        } else {
            control.value = "";
        }
    });

    cpcModo(null);
}

document.querySelectorAll("table.seleccionable tbody tr").forEach(fila => {
    fila.addEventListener("click", () => cpcElegir(fila));
});

document.querySelectorAll("[data-limpiar]").forEach(boton => {
    boton.addEventListener("click", cpcLimpiar);
});

if (document.querySelector("[data-titulo-form], [data-solo-editar], [data-solo-nuevo], [data-requiere-seleccion]")) {
    cpcModo(null);
}

document.querySelectorAll("input[data-filtrar]").forEach(campo => {
    const tabla = document.querySelector(campo.dataset.filtrar);
    if (!tabla) return;
    const limite = Number(campo.dataset.limite) || Infinity;
    const info = document.querySelector(`[data-filtro-info="${campo.dataset.filtrar}"]`);
    const filas = [...tabla.querySelectorAll("tbody tr")];

    const filtrar = () => {
        const texto = campo.value.trim().toLowerCase();
        let coinciden = 0;
        let visibles = 0;
        filas.forEach(fila => {
            const coincide = !texto || fila.textContent.toLowerCase().includes(texto);
            if (coincide) coinciden++;
            const mostrar = coincide && visibles < limite;
            if (mostrar) visibles++;
            fila.hidden = !mostrar;
        });
        if (info) {
            info.textContent = coinciden > visibles
                ? `Se muestran ${visibles} de ${coinciden}. Escriba en el buscador para encontrar las demás.`
                : `${coinciden} ${coinciden === 1 ? "resultado" : "resultados"}.`;
        }
    };

    campo.addEventListener("input", filtrar);
    filtrar();
});

// Si la API rechazó el formulario (FormularioRechazado.cs), vuelve a la pestaña y a la fila que se estaban usando,
// repone lo escrito y muestra cada error debajo de su campo.
function cpcRestaurar({ accion, pestana, clave, valor, campos, errores }) {
    if (pestana) {
        document.querySelector(`[data-pestana="${pestana}"]`)?.click();
    }

    if (clave && valor) {
        [...document.querySelectorAll("table.seleccionable tbody tr")]
            .find(fila => fila.dataset[clave] === valor)?.click();
    }

    const ruta = direccion => new URL(direccion, location.href).pathname.toLowerCase();
    const formulario = [...document.forms].find(f => f.method === "post" &&
        (ruta(f.getAttribute("action") || "") === accion.toLowerCase() ||
            [...f.querySelectorAll("[formaction]")].some(b => ruta(b.getAttribute("formaction")) === accion.toLowerCase())));
    if (!formulario) return;

    for (const control of formulario.elements) {
        if (!control.name || ["hidden", "file", "password", "submit", "button"].includes(control.type)) continue;
        if (control.type === "checkbox") {
            control.checked = control.name in campos;
        } else if (control.name in campos) {
            control.value = campos[control.name];
            control.dispatchEvent(new Event("input", { bubbles: true }));
            control.dispatchEvent(new Event("change", { bubbles: true }));
        }
    }

    Object.entries(errores).forEach(([nombre, mensaje]) => {
        const control = [...formulario.elements].find(c => c.name === nombre && c.type !== "hidden");
        if (!control) return;
        const aviso = document.createElement("div");
        aviso.className = "invalid-feedback";
        aviso.id = "error-" + nombre;
        aviso.textContent = mensaje;
        control.after(aviso);
        control.classList.add("is-invalid");
        control.setAttribute("aria-invalid", "true");
        control.setAttribute("aria-describedby", aviso.id);
        control.closest("details")?.setAttribute("open", "");
        control.addEventListener("input", () => {
            control.classList.remove("is-invalid");
            control.removeAttribute("aria-invalid");
            aviso.remove();
        }, { once: true });
    });

    const primero = formulario.querySelector(".is-invalid");
    if (primero) {
        primero.focus({ preventScroll: true });
        setTimeout(() => primero.scrollIntoView({ block: "center" }), 0);
    }
}

// Se espera a que termine de cargar la página, porque cada pantalla agrega sus propias pestañas.
document.addEventListener("DOMContentLoaded", () => {
    const rechazado = document.getElementById("formulario-rechazado");
    if (rechazado) cpcRestaurar(JSON.parse(rechazado.textContent));
});

// [data-confirmar]: pide confirmación antes de una acción que no se deshace.
document.querySelectorAll("[data-confirmar]").forEach(boton => {
    boton.addEventListener("click", evento => {
        if (!window.confirm(boton.dataset.confirmar)) {
            evento.preventDefault();
        }
    });
});

// Evita envíos repetidos de un mismo formulario.
const formulariosEnviados = new Map();

window.addEventListener("submit", evento => {
    const formulario = evento.target;

    if (!(formulario instanceof HTMLFormElement)) return;
    if (evento.defaultPrevented) return;

    if (formulariosEnviados.has(formulario)) {
        evento.preventDefault();
        return;
    }

    const botones = [];
    formulariosEnviados.set(formulario, botones);

    // Espera a que el navegador procese el botón de envío.
    setTimeout(() => {
        if (evento.defaultPrevented) {
            formulariosEnviados.delete(formulario);
            return;
        }

        document.querySelectorAll(
            "button, input[type='submit'], input[type='image']"
        ).forEach(boton => {
            if (boton.form === formulario &&
                (boton.type === "submit" || boton.type === "image") &&
                !boton.disabled) {

                botones.push(boton);
                boton.disabled = true;
            }
        });
    }, 0);
});

// Restablece los botones al regresar a una página anterior.
window.addEventListener("pageshow", () => {
    formulariosEnviados.forEach(botones => {
        botones.forEach(boton => boton.disabled = false);
    });

    formulariosEnviados.clear();
});
