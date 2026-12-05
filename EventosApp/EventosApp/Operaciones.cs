using Npgsql;

namespace EventosApp;

// Opciones 5, 6 y 7: INSERT, UPDATE y DELETE
public static class Operaciones
{
    private static readonly string[] Categorias =
        { "Conferencia", "Concierto", "Taller", "Deportivo", "Feria" };

    // ---------- Opción 5: INSERT ----------
    public static void AgregarEvento()
    {
        Console.WriteLine("--- Agregar evento ---");

        string? nombre = LeerTexto("Nombre del evento: ");
        if (nombre == null) return;

        string? categoria = LeerCategoria();
        if (categoria == null) return;

        DateOnly? fecha = LeerFecha("Fecha (yyyy-MM-dd): ");
        if (fecha == null) return;

        decimal? precio = LeerPrecio("Precio (0 si es gratis): ");
        if (precio == null) return;

        Console.WriteLine("\nLugares disponibles:");
        Consultas.MostrarTabla(@"SELECT id_lugar AS ""ID"", nombre AS ""Lugar"", ciudad AS ""Ciudad"" FROM lugares ORDER BY id_lugar");
        int? idLugar = LeerEntero("ID del lugar: ");
        if (idLugar == null) return;

        const string sql = @"INSERT INTO eventos (nombre, categoria, fecha, precio, id_lugar)
                             VALUES (@nombre, @categoria, @fecha, @precio, @id_lugar)";
        try
        {
            using var conn = Conexion.Crear();
            conn.Open();
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@categoria", categoria);
            cmd.Parameters.AddWithValue("@fecha", fecha.Value);
            cmd.Parameters.AddWithValue("@precio", precio.Value);
            cmd.Parameters.AddWithValue("@id_lugar", idLugar.Value);
            cmd.ExecuteNonQuery();
            Console.WriteLine("Evento agregado correctamente.");
        }
        catch (PostgresException ex) { Console.WriteLine(TraducirError(ex)); }
        catch (NpgsqlException ex) { Console.WriteLine($"Error de base de datos: {ex.Message}"); }
    }

    // ---------- Opción 6: UPDATE ----------
    public static void ActualizarEvento()
    {
        Console.WriteLine("--- Actualizar evento ---");
        Consultas.ListarEventos();

        int? id = LeerEntero("\nID del evento a actualizar: ");
        if (id == null) return;

        try
        {
            using var conn = Conexion.Crear();
            conn.Open();

            // 1) Leer los valores actuales
            string nombreActual;
            DateOnly fechaActual;
            decimal precioActual;

            using (var cmdSel = new NpgsqlCommand(
                "SELECT nombre, fecha, precio FROM eventos WHERE id_evento = @id", conn))
            {
                cmdSel.Parameters.AddWithValue("@id", id.Value);
                using var r = cmdSel.ExecuteReader();
                if (!r.Read())
                {
                    Console.WriteLine("No existe un evento con ese ID.");
                    return;
                }
                nombreActual = r.GetString(0);
                fechaActual = r.GetFieldValue<DateOnly>(1);
                precioActual = r.GetDecimal(2);
            }

            // 2) Pedir nuevos valores (Enter = conservar el actual)
            Console.WriteLine("Presione Enter para conservar el valor actual.");

            Console.Write($"Nombre [{nombreActual}]: ");
            string? entNombre = Console.ReadLine()?.Trim();
            string nuevoNombre = string.IsNullOrWhiteSpace(entNombre) ? nombreActual : entNombre;

            Console.Write($"Fecha [{fechaActual:yyyy-MM-dd}]: ");
            string? entFecha = Console.ReadLine()?.Trim();
            DateOnly nuevaFecha = fechaActual;
            if (!string.IsNullOrWhiteSpace(entFecha) &&
                !DateOnly.TryParseExact(entFecha, "yyyy-MM-dd", out nuevaFecha))
            {
                Console.WriteLine("Error: fecha inválida. Use el formato yyyy-MM-dd.");
                return;
            }

            Console.Write($"Precio [{precioActual:N2}]: ");
            string? entPrecio = Console.ReadLine()?.Trim();
            decimal nuevoPrecio = precioActual;
            if (!string.IsNullOrWhiteSpace(entPrecio) &&
                (!decimal.TryParse(entPrecio, out nuevoPrecio) || nuevoPrecio < 0))
            {
                Console.WriteLine("Error: el precio debe ser un número mayor o igual a 0.");
                return;
            }

            // 3) UPDATE con parámetros
            using var cmdUpd = new NpgsqlCommand(
                @"UPDATE eventos SET nombre = @nombre, fecha = @fecha, precio = @precio
                  WHERE id_evento = @id", conn);
            cmdUpd.Parameters.AddWithValue("@nombre", nuevoNombre);
            cmdUpd.Parameters.AddWithValue("@fecha", nuevaFecha);
            cmdUpd.Parameters.AddWithValue("@precio", nuevoPrecio);
            cmdUpd.Parameters.AddWithValue("@id", id.Value);
            cmdUpd.ExecuteNonQuery();
            Console.WriteLine("Evento actualizado correctamente.");
        }
        catch (PostgresException ex) { Console.WriteLine(TraducirError(ex)); }
        catch (NpgsqlException ex) { Console.WriteLine($"Error de base de datos: {ex.Message}"); }
    }

    // ---------- Opción 7: DELETE con confirmación ----------
    public static void EliminarEvento()
    {
        Console.WriteLine("--- Eliminar evento ---");
        Consultas.ListarEventos();

        int? id = LeerEntero("\nID del evento a eliminar: ");
        if (id == null) return;

        try
        {
            using var conn = Conexion.Crear();
            conn.Open();

            // Buscar el evento para mostrarlo en la confirmación
            string? nombre;
            using (var cmdSel = new NpgsqlCommand(
                "SELECT nombre FROM eventos WHERE id_evento = @id", conn))
            {
                cmdSel.Parameters.AddWithValue("@id", id.Value);
                nombre = cmdSel.ExecuteScalar() as string;
            }

            if (nombre == null)
            {
                Console.WriteLine("No existe un evento con ese ID.");
                return;
            }

            Console.Write($"¿Seguro que desea eliminar \"{nombre}\" y sus inscripciones? (s/n): ");
            string? resp = Console.ReadLine()?.Trim().ToLower();
            if (resp != "s")
            {
                Console.WriteLine("Eliminación cancelada.");
                return;
            }

            using var cmdDel = new NpgsqlCommand("DELETE FROM eventos WHERE id_evento = @id", conn);
            cmdDel.Parameters.AddWithValue("@id", id.Value);
            cmdDel.ExecuteNonQuery();
            Console.WriteLine("Evento eliminado correctamente.");
        }
        catch (PostgresException ex) { Console.WriteLine(TraducirError(ex)); }
        catch (NpgsqlException ex) { Console.WriteLine($"Error de base de datos: {ex.Message}"); }
    }

    // ---------- Validaciones de entrada ----------
    private static string? LeerTexto(string mensaje)
    {
        Console.Write(mensaje);
        string? t = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(t))
        {
            Console.WriteLine("Error: el campo no puede estar vacío.");
            return null;
        }
        return t;
    }

    private static string? LeerCategoria()
    {
        Console.Write($"Categoría ({string.Join(", ", Categorias)}): ");
        string? t = Console.ReadLine()?.Trim();
        string? valida = Categorias.FirstOrDefault(c => c.Equals(t, StringComparison.OrdinalIgnoreCase));
        if (valida == null)
            Console.WriteLine("Error: categoría inválida.");
        return valida;
    }

    private static DateOnly? LeerFecha(string mensaje)
    {
        Console.Write(mensaje);
        if (DateOnly.TryParseExact(Console.ReadLine()?.Trim(), "yyyy-MM-dd", out DateOnly f))
            return f;
        Console.WriteLine("Error: fecha inválida. Use el formato yyyy-MM-dd.");
        return null;
    }

    private static decimal? LeerPrecio(string mensaje)
    {
        Console.Write(mensaje);
        if (decimal.TryParse(Console.ReadLine()?.Trim(), out decimal p) && p >= 0)
            return p;
        Console.WriteLine("Error: el precio debe ser un número mayor o igual a 0.");
        return null;
    }

    private static int? LeerEntero(string mensaje)
    {
        Console.Write(mensaje);
        if (int.TryParse(Console.ReadLine()?.Trim(), out int n) && n > 0)
            return n;
        Console.WriteLine("Error: debe ingresar un número entero válido.");
        return null;
    }

    // Mensajes claros según el código de error de PostgreSQL
    private static string TraducirError(PostgresException ex) => ex.SqlState switch
    {
        "23503" => "Error: el registro está relacionado con otros datos (ej. el lugar no existe).",
        "23505" => "Error: ya existe un registro con ese valor único.",
        "23514" => "Error: un valor no cumple las restricciones de la base de datos.",
        "23502" => "Error: falta un campo obligatorio.",
        _ => $"Error de base de datos: {ex.MessageText}"
    };
}