namespace RepuestosTech.Web.Helpers;

public static class Vista
{
    //Clase del chip segun el estado del pedido o de la garantia
    public static string ColorEstado(string estado) => estado switch
    {
        "Pendiente" => "chip-pendiente",
        "Confirmado" => "chip-confirmado",
        "Despachado" => "chip-despachado",
        "Entregado" or "Aprobada" => "chip-entregado",
        "Anulado" or "Rechazada" => "chip-anulado",
        _ => "chip-neutro"
    };

    //Icono de Bootstrap Icons para cada categoria
    public static string IconoCategoria(string categoria) => categoria switch
    {
        "Pantallas" => "bi-display",
        "Baterias" => "bi-battery-half",
        "Teclados" => "bi-keyboard",
        "Cargadores" => "bi-plug",
        "Memorias RAM" => "bi-memory",
        "Almacenamiento" => "bi-device-ssd",
        "Perifericos" => "bi-mouse",
        _ => "bi-backpack"
    };

    //Fondo suave y color del icono de cada categoria
    public static (string fondo, string forma, string color) TonoCategoria(string categoria) => categoria switch
    {
        "Pantallas" => ("#EEF2FA", "#D9E3F6", "#2B57A8"),
        "Baterias" => ("#EEF6F0", "#D6EBDD", "#0B6B4E"),
        "Teclados" => ("#F4F0FA", "#E5DBF4", "#6A3EB8"),
        "Cargadores" => ("#FBF2EC", "#F5DDCD", "#C2571F"),
        "Memorias RAM" => ("#ECF6F6", "#D2EBEA", "#0F7570"),
        "Almacenamiento" => ("#F2F2EF", "#E2E1DB", "#45474C"),
        "Perifericos" => ("#FBEFEF", "#F4D9D8", "#B03A35"),
        _ => ("#FAF4E6", "#F1E3BF", "#8A5A00")
    };
}
