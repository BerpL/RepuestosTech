//Muestra un aviso pequeno abajo a la derecha
function mostrarAviso(texto) {
    document.getElementById("avisoTexto").textContent = texto;
    bootstrap.Toast.getOrCreateInstance(document.getElementById("aviso")).show();
}

//Actualiza el numero del carrito en la isla con un pequeño salto
function actualizarContador(cantidad) {
    const c = document.getElementById("contadorCarrito");
    c.textContent = cantidad;
    c.classList.remove("salta"); void c.offsetWidth; c.classList.add("salta");
}

//Isla de navegacion arriba: una sola forma verde que se estira hacia abajo para mostrar los modulos o la cuenta
(function () {
    const isla = document.getElementById("isla");
    if (!isla) return;

    const svg = isla.querySelector(".isla-forma"), forma = document.getElementById("islaForma");
    const tab = document.getElementById("islaTab"), capa = document.getElementById("capaCerrada");
    const velo = document.getElementById("islaVelo"), titulo = document.getElementById("islaTitulo");
    const panelModulos = document.getElementById("panelModulos"), panelCuenta = document.getElementById("panelCuenta");
    const buscar = document.getElementById("islaBuscar"), vacio = document.getElementById("islaVacio");
    const quieto = matchMedia("(prefers-reduced-motion: reduce)").matches;
    const esMac = /Mac|iPhone|iPad/.test(navigator.platform);
    document.querySelectorAll("[data-atajo]").forEach(k => k.textContent = esMac ? "⌘K" : "Ctrl K");

    const TH = 56, R = 28, UNION = 16, SH = 720, ANCHO_CUENTA = 300;
    let TW = 0, BW = 0, PW = 0, abierta = false, panel = "", actual = null, animacion = 0;

    //Cuerpo arriba con esquinas de 28, union concava de 16 y la pestaña abajo, el CSS voltea el SVG y queda la pestaña arriba.
    //Cerrada es la misma ruta con el cuerpo del ancho de la pestaña: una pildora.
    function ruta(p) {
        const cx = BW / 2, H = p.bh + p.th, y0 = SH - H, yb = y0 + p.bh;
        const bl = cx + p.ox - p.bw / 2, br = cx + p.ox + p.bw / 2, tl = cx - TW / 2, tr = cx + TW / 2;
        const gR = br - tr, gL = tl - bl;
        const rr = Math.min(R, p.bw / 2, Math.abs(gR) <= .5 ? H / 2 : p.bh);
        const rl = Math.min(R, p.bw / 2, Math.abs(gL) <= .5 ? H / 2 : p.bh);
        let a, c, f, R2;
        let d = `M${bl + rl} ${y0}L${br - rr} ${y0}Q${br} ${y0} ${br} ${y0 + rr}`;
        if (gR > .5) { R2 = Math.min(R, gR / 2, p.bh / 2); f = Math.min(UNION, gR / 2); d += `L${br} ${yb - R2}Q${br} ${yb} ${br - R2} ${yb}L${tr + f} ${yb}Q${tr} ${yb} ${tr} ${yb + f}`; }
        else if (gR < -.5) { a = -gR; c = Math.min(R, a / 2, p.th / 2); f = Math.min(UNION, a / 2, p.bh / 2); d += `L${br} ${yb - f}Q${br} ${yb} ${br + f} ${yb}L${tr - c} ${yb}Q${tr} ${yb} ${tr} ${yb + c}`; }
        d += `L${tr} ${SH - R}Q${tr} ${SH} ${tr - R} ${SH}L${tl + R} ${SH}Q${tl} ${SH} ${tl} ${SH - R}`;
        if (gL > .5) { R2 = Math.min(R, gL / 2, p.bh / 2); f = Math.min(UNION, gL / 2); d += `L${tl} ${yb + f}Q${tl} ${yb} ${tl - f} ${yb}L${bl + R2} ${yb}Q${bl} ${yb} ${bl} ${yb - R2}`; }
        else if (gL < -.5) { a = -gL; c = Math.min(R, a / 2, p.th / 2); f = Math.min(UNION, a / 2, p.bh / 2); d += `L${tl} ${yb + c}Q${tl} ${yb} ${tl + c} ${yb}L${bl - f} ${yb}Q${bl} ${yb} ${bl} ${yb - f}`; }
        return d + `L${bl} ${y0 + rl}Q${bl} ${y0} ${bl + rl} ${y0}Z`;
    }

    //Resorte amortiguado para abrir y una curva suave sin rebote para cerrar
    const resorte = t => { const z = .72, w = 11.5, wd = w * Math.sqrt(1 - z * z); return 1 - Math.exp(-z * w * t) * (Math.cos(wd * t) + z * w / wd * Math.sin(wd * t)); };
    const suave = t => 1 - Math.pow(1 - Math.min(1, t / .9), 3);

    function animar(destino, tipo, alFinal) {
        cancelAnimationFrame(animacion);
        if (!actual || quieto) { actual = alFinal || destino; forma.setAttribute("d", ruta(actual)); return; }
        const desde = actual, t0 = performance.now(), dura = tipo === "resorte" ? 1.2 : .9;
        (function paso() {
            const t = (performance.now() - t0) / 1000, k = tipo === "resorte" ? resorte(t) : suave(t), p = {};
            for (const key in destino) p[key] = desde[key] + (destino[key] - desde[key]) * k;
            actual = p; forma.setAttribute("d", ruta(p));
            if (t < dura) animacion = requestAnimationFrame(paso);
            else { actual = alFinal || destino; forma.setAttribute("d", ruta(actual)); }
        })();
    }

    const pildora = () => ({ bw: TW, bh: TH / 2, th: TH / 2, ox: 0 });
    const pildoraCuenta = () => ({ bw: ANCHO_CUENTA, bh: 0, th: TH, ox: (TW - ANCHO_CUENTA) / 2 });

    function medir() {
        TW = Math.ceil(capa.scrollWidth);
        PW = Math.min(innerWidth - 24, Math.max(TW + 180, 760));
        BW = Math.max(TW, PW, ANCHO_CUENTA);
        isla.style.setProperty("--tw", TW + "px");
        isla.style.setProperty("--bw", BW + "px");
        svg.setAttribute("width", BW); svg.setAttribute("height", SH); svg.setAttribute("viewBox", `0 0 ${BW} ${SH}`);
        svg.style.height = SH + "px";
        panelCuenta.style.width = ANCHO_CUENTA + "px";
        panelCuenta.style.left = (BW / 2 + TW / 2 - ANCHO_CUENTA) + "px";
        panelModulos.style.width = PW + "px"; panelModulos.style.left = (BW - PW) / 2 + "px";
    }

    function dibujar() {
        const esCuenta = panel === "cuenta";
        const el = esCuenta ? panelCuenta : panelModulos;
        const BH = abierta ? Math.ceil(el.scrollHeight) : 0;
        isla.style.setProperty("--h", (abierta ? TH + BH : TH) + "px");
        if (abierta && esCuenta) {
            if (actual && actual.ox === 0 && actual.bw === TW) actual = pildoraCuenta();
            animar({ bw: ANCHO_CUENTA, bh: BH, th: TH, ox: (TW - ANCHO_CUENTA) / 2 }, "resorte");
        } else if (abierta) {
            if (actual && actual.bh === 0) actual = pildora();
            animar({ bw: PW, bh: BH, th: TH, ox: 0 }, "resorte");
        } else if (esCuenta && actual && actual.bw < TW) {
            animar(pildoraCuenta(), "suave", pildora());
        } else {
            animar(pildora(), "suave");
        }
    }

    function abrir(cual) {
        if (abierta && panel === cual) return cerrar();
        panel = cual; abierta = true;
        isla.dataset.panel = cual; isla.dataset.abierta = "true";
        titulo.textContent = cual === "cuenta" ? "Mi cuenta" : "Modulos";
        velo.classList.add("visible");
        if (buscar) { buscar.value = ""; filtrar(); }
        dibujar();
        if (cual === "modulos") setTimeout(() => buscar.focus(), 150);
    }

    function cerrar() {
        if (!abierta) return;
        abierta = false; isla.dataset.abierta = "false";
        velo.classList.remove("visible");
        buscar?.blur();
        dibujar();
    }

    //Buscador de modulos: filtra mientras escribes, flechas para elegir y Enter para ir
    let elegido = 0;
    function filtrar() {
        const q = buscar.value.trim().toLowerCase();
        const visibles = [];
        panelModulos.querySelectorAll(".isla-areas > div").forEach(area => {
            let alguno = false;
            area.querySelectorAll(".isla-mod").forEach(m => {
                const texto = m.dataset.texto ??= m.textContent.trim();
                const i = texto.toLowerCase().indexOf(q);
                const ve = !q || i >= 0;
                m.style.display = ve ? "" : "none";
                const icono = m.querySelector(".ico");
                const etiqueta = document.createElement("span");
                if (ve && q) {
                    const b = document.createElement("b"); b.textContent = texto.slice(i, i + q.length);
                    etiqueta.append(texto.slice(0, i), b, texto.slice(i + q.length));
                } else etiqueta.textContent = texto;
                m.replaceChildren(icono, etiqueta);
                if (ve) { alguno = true; visibles.push(m); }
            });
            area.style.display = alguno ? "" : "none";
        });
        vacio.style.display = visibles.length ? "none" : "block";
        elegido = Math.min(elegido, Math.max(0, visibles.length - 1));
        visibles.forEach((m, i) => m.classList.toggle("elegido", !!q && i === elegido));
        if (abierta) dibujar();
        return visibles;
    }
    buscar?.addEventListener("input", () => { elegido = 0; filtrar(); });

    document.addEventListener("click", e => {
        const b = e.target.closest("[data-abrir],[data-cerrar]");
        if (b?.dataset.abrir) abrir(b.dataset.abrir);
        else if (b && "cerrar" in b.dataset) cerrar();
    });
    velo.addEventListener("click", cerrar);

    document.addEventListener("keydown", e => {
        if ((e.metaKey || e.ctrlKey) && e.key.toLowerCase() === "k") {
            e.preventDefault(); abierta && panel === "modulos" ? cerrar() : abrir("modulos"); return;
        }
        if (!abierta) return;
        if (e.key === "Escape") return cerrar();
        if (panel !== "modulos" || !buscar.value.trim()) return;
        const visibles = filtrar();
        if (!visibles.length) return;
        if (e.key === "ArrowDown" || e.key === "ArrowUp") {
            e.preventDefault();
            elegido = (elegido + (e.key === "ArrowDown" ? 1 : -1) + visibles.length) % visibles.length;
            filtrar();
        }
        if (e.key === "Enter") { e.preventDefault(); location.href = visibles[elegido].href; }
    });

    let espera;
    addEventListener("resize", () => { clearTimeout(espera); espera = setTimeout(() => { cerrar(); medir(); actual = null; dibujar(); }, 120); });

    //Al entrar desde el login, el verde que cubre la pantalla se recoge hasta la pildora de la isla
    function entrada() {
        if (!document.body.classList.contains("entrada")) return;
        const caja = tab.getBoundingClientRect();
        if (quieto) { document.body.classList.add("recogiendo"); return; }
        const W = innerWidth, H = innerHeight, cx = caja.left + caja.width / 2, w = caja.width;
        const capaSvg = document.createElementNS("http://www.w3.org/2000/svg", "svg");
        capaSvg.setAttribute("class", "entrada-forma");
        capaSvg.style.transform = "scaleY(-1)";
        capaSvg.setAttribute("viewBox", `0 0 ${W} ${H}`);
        const p = document.createElementNS("http://www.w3.org/2000/svg", "path");
        capaSvg.append(p); document.body.append(capaSvg);

        const figura = q => {
            const bw = Math.max(w, q.bw), bh = Math.max(0, q.bh), th = q.th, y0 = q.sh - bh - th, yb = y0 + bh;
            const bl = cx - bw / 2, br = cx + bw / 2, tl = cx - w / 2, tr = cx + w / 2, g = (bw - w) / 2;
            const R2 = Math.min(R, g / 2, bh / 2), f = Math.min(UNION, g / 2), rb = Math.min(R, g < .5 ? (bh + th) / 2 : bh, bw / 2), r = Math.min(R, th);
            return `M${bl + rb} ${y0}L${br - rb} ${y0}Q${br} ${y0} ${br} ${y0 + rb}L${br} ${yb - R2}Q${br} ${yb} ${br - R2} ${yb}` +
                `L${tr + f} ${yb}Q${tr} ${yb} ${tr} ${yb + f}L${tr} ${q.sh - r}Q${tr} ${q.sh} ${tr - r} ${q.sh}L${tl + r} ${q.sh}Q${tl} ${q.sh} ${tl} ${q.sh - r}` +
                `L${tl} ${yb + f}Q${tl} ${yb} ${tl - f} ${yb}L${bl + R2} ${yb}Q${bl} ${yb} ${bl} ${yb - R2}L${bl} ${y0 + rb}Q${bl} ${y0} ${bl + rb} ${y0}Z`;
        };
        //Se dibuja volteado como la isla: el borde de la pildora queda en H - caja.top
        const lleno = { bw: W * 2 + 160, bh: H + 120, th: TH, sh: H - caja.top + 80 };
        const fin = { bw: w, bh: TH / 2, th: TH / 2, sh: H - caja.top };
        const curva = t => t >= 1 ? 1 : (t < .5 ? 4 * t * t * t : 1 - Math.pow(-2 * t + 2, 3) / 2) * .35 + (1 - Math.pow(1 - t, 3)) * .65;
        p.setAttribute("d", figura(lleno));
        document.body.classList.add("recogiendo");
        const t0 = performance.now(), dura = 1100;
        (function paso() {
            const k = curva(Math.min(1, (performance.now() - t0) / dura)), q = {};
            for (const key in lleno) q[key] = lleno[key] + (fin[key] - lleno[key]) * k;
            p.setAttribute("d", figura(q));
            if (k < 1) requestAnimationFrame(paso);
            else { capaSvg.remove(); isla.classList.add("aterriza"); setTimeout(() => isla.classList.remove("aterriza"), 600); }
        })();
    }

    function iniciar() {
        medir(); dibujar();
        requestAnimationFrame(() => isla.classList.add("lista"));
        entrada();
    }
    iniciar();
    //Cuando carga la fuente cambia el ancho de los textos, se vuelve a medir la isla
    document.fonts?.ready.then(() => { if (!abierta) { medir(); actual = null; dibujar(); } });
})();
