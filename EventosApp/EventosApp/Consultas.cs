using Npgsql;

namespace EventosApp;

// Consultas de lectura: opciones 1 a 4 del menú
public static class Consultas
{
    // Opción 1: listar la tabla principal
    public static void ListarEventos()
    {
        const string sql = @"SELECT id_evento AS ""ID"", nombre AS ""Evento"",
                                    categoria AS ""Categoría"", fecha AS ""Fecha"", precio AS ""Precio""
                             FROM eventos
                             ORDER BY id_evento";
        MostrarTabla(sql);
    }

    // Opción 2: buscar con un parámetro (categoría)
    public static void BuscarPorCategoria()
    {
        Console.Write("Categoría a buscar (ej. Taller, Concierto): ");
        string? texto = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(texto))
        {
            Console.WriteLine("Error: el campo no puede estar vacío.");
            return;
        }

        const string sql = @"SELECT id_evento AS ""ID"", nombre AS ""Evento"",
                                    categoria AS ""Categoría"", fecha AS ""Fecha"", precio AS ""Precio""
                             FROM eventos
                             WHERE categoria ILIKE @categoria
                             ORDER BY fecha";

        MostrarTabla(sql, cmd => cmd.Parameters.AddWithValue("@categoria", "%" + texto + "%"));
    }

    // Opción 3: consulta con JOIN (eventos + lugares)
    public static void EventosConLugar()
    {
        const string sql = @"SELECT e.nombre AS ""Evento"", l.nombre AS ""Lugar"",
                                    l.ciudad AS ""Ciudad"", e.fecha AS ""Fecha""
                             FROM eventos e
                             INNER JOIN lugares l ON e.id_lugar = l.id_lugar
                             ORDER BY e.fecha";
        MostrarTabla(sql);
    }

    // Opción 4: estadística (COUNT + GROUP BY)
    public static void InscritosPorEvento()
    {
        const string sql = @"SELECT e.nombre AS ""Evento"", COUNT(i.id_inscripcion) AS ""Inscritos""
                             FROM eventos e
                             LEFT JOIN inscripciones i ON e.id_evento = i.id_evento
                             GROUP BY e.nombre
                             ORDER BY ""Inscritos"" DESC, e.nombre";
        MostrarTabla(sql);
    }

    // Ejecuta un SELECT e imprime el resultado como tabla
    private static void MostrarTabla(string sql, Action<NpgsqlCommand>? parametros = null)
    {
        try
        {
            using var conn = Conexion.Crear();
            conn.Open();
            using var cmd = new NpgsqlCommand(sql, conn);
            parametros?.Invoke(cmd);
            using var reader = cmd.ExecuteReader();

            if (!reader.HasRows)
            {
                Console.WriteLine("No se encontraron resultados.");
                return;
            }

            const int ancho = 28;
            for (int i = 0; i < reader.FieldCount; i++)
                Console.Write(reader.GetName(i).PadRight(ancho));
            Console.WriteLine();
            Console.WriteLine(new string('-', ancho * reader.FieldCount));

            while (reader.Read())
            {
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    string valor = reader.IsDBNull(i) ? "-" : reader.GetValue(i) switch
                    {
                        DateTime d => d.ToString("yyyy-MM-dd"),
                        DateOnly d => d.ToString("yyyy-MM-dd"),
                        decimal m => m.ToString("N2"),
                        var v => v.ToString() ?? "-"
                    };
                    if (valor.Length > ancho - 2) valor = valor[..(ancho - 2)];
                    Console.Write(valor.PadRight(ancho));
                }
                Console.WriteLine();
            }
        }
        catch (NpgsqlException ex)
        {
            Console.WriteLine($"Error de base de datos: {ex.Message}");
        }
    }
}