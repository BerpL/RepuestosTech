//Animaciones del login y del registro
(function () {
    const formas = document.getElementById("formas");
    const panel = document.querySelector(".cuenta-panel");
    const velo = document.getElementById("velo");
    const form = document.querySelector(".form-cuenta");
    const quieto = matchMedia("(prefers-reduced-motion: reduce)").matches;

    //El logo grande se mueve un poco con el mouse, asi el panel se siente vivo
    if (formas && !quieto) {
        document.addEventListener("pointermove", e => {
            const dx = e.clientX / innerWidth - .5, dy = e.clientY / innerHeight - .5;
            formas.style.translate = (-dx * 22) + "px " + (-dy * 16) + "px";
        });
    }

    //Si el servidor devolvio un error el formulario tiembla
    const alerta = form?.querySelector(".validation-summary-errors");
    if (alerta) {
        alerta.classList.add("temblar");
        document.body.classList.add("sin-intro");
    }

    //Al ingresar el verde del panel cubre la pantalla y luego se envia el formulario
    form?.addEventListener("submit", e => {
        if (window.jQuery && jQuery(form).valid && !jQuery(form).valid()) return;
        if (form.dataset.enviando) return;
        e.preventDefault();
        form.dataset.enviando = "1";
        form.querySelector("[type=submit]").classList.add("ocupado");
        if (quieto) { form.submit(); return; }

        velo.style.setProperty("--ancho", panel.getBoundingClientRect().width + "px");
        document.body.classList.add("saliendo");
        setTimeout(() => form.submit(), 650);
    });

    //Si el navegador vuelve atras desde el inicio, la pantalla no se queda verde
    addEventListener("pageshow", ev => {
        if (ev.persisted) {
            document.body.classList.remove("saliendo");
            delete form?.dataset.enviando;
            form?.querySelector(".ocupado")?.classList.remove("ocupado");
        }
    });
})();
