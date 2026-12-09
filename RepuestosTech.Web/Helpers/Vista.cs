namespace RepuestosTech.Web.Helpers;

public static class Vista
{
    //Color del badge segun el estado del pedido o de la garantia
    public static string ColorEstado(string estado) => estado switch
    {
        "Pendiente" => "bg-warning text-dark",
        "Confirmado" => "bg-info text-dark",
        "Despachado" => "bg-primary",
        "Entregado" or "Aprobada" => "bg-success",
        "Anulado" or "Rechazada" => "bg-danger",
        _ => "bg-secondary"
    };

    //Color de fondo de la tarjeta del producto cuando no tiene imagen
    public static string ColorCategoria(string categoria) => categoria switch
    {
        "Pantallas" => "#3b5998",
        "Baterias" => "#2e7d32",
        "Teclados" => "#6a1b9a",
        "Cargadores" => "#ef6c00",
        "Memorias RAM" => "#00838f",
        "Almacenamiento" => "#455a64",
        "Perifericos" => "#c62828",
        _ => "#5d4037"
    };
}
