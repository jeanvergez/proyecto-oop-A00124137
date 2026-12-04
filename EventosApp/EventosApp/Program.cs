using EventosApp;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Conexion.ConfigurarPassword();
if (!Conexion.Probar())
{
    Console.WriteLine("Revisa que PostgreSQL esté activo y la contraseña sea correcta.");
    return;
}

int opcion;
do
{
    MostrarMenu();
    opcion = LeerOpcion();

    switch (opcion)
    {
        case 1: Console.WriteLine("Listar eventos (pendiente)"); break;
        case 2: Console.WriteLine("Buscar evento (pendiente)"); break;
        case 3: Console.WriteLine("Consulta con JOIN (pendiente)"); break;
        case 4: Console.WriteLine("Estadística (pendiente)"); break;
        case 5: Console.WriteLine("Agregar evento (pendiente)"); break;
        case 6: Console.WriteLine("Actualizar evento (pendiente)"); break;
        case 7: Console.WriteLine("Eliminar evento (pendiente)"); break;
        case 0: Console.WriteLine("Saliendo del programa..."); break;
        default: Console.WriteLine("Opción inválida. Elija un número del 0 al 7."); break;
    }

    if (opcion != 0)
    {
        Console.WriteLine("\nPresione una tecla para continuar...");
        Console.ReadKey();
    }
} while (opcion != 0);

static void MostrarMenu()
{
    Console.Clear();
    Console.WriteLine("=== GESTIÓN DE EVENTOS ===");
    Console.WriteLine("1. Listar eventos");
    Console.WriteLine("2. Buscar evento por categoría");
    Console.WriteLine("3. Eventos con su lugar (JOIN)");
    Console.WriteLine("4. Estadísticas");
    Console.WriteLine("5. Agregar evento");
    Console.WriteLine("6. Actualizar evento");
    Console.WriteLine("7. Eliminar evento");
    Console.WriteLine("0. Salir");
    Console.Write("Seleccione una opción: ");
}

// Valida que la entrada sea un número; si no, devuelve -1
static int LeerOpcion()
{
    string? entrada = Console.ReadLine();
    return int.TryParse(entrada, out int n) ? n : -1;
}