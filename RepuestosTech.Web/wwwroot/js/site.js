//Muestra un aviso pequeno abajo a la derecha
function mostrarAviso(texto) {
    document.getElementById("avisoTexto").textContent = texto;
    bootstrap.Toast.getOrCreateInstance(document.getElementById("aviso")).show();
}
