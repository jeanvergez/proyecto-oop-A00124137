using Npgsql;

namespace EventosApp;

// Centraliza la conexión a PostgreSQL
public static class Conexion
{
    private static string? _password;

    // Lee la contraseña de una variable de entorno o la pide al iniciar
    public static void ConfigurarPassword()
    {
        _password = Environment.GetEnvironmentVariable("EVENTOS_DB_PASSWORD");
        if (string.IsNullOrWhiteSpace(_password))
        {
            Console.Write("Contraseña de PostgreSQL (usuario postgres): ");
            _password = Console.ReadLine() ?? "";
        }
    }

    public static NpgsqlConnection Crear()
    {
        string cadena = $"Host=localhost;Port=5432;Database=gestion_eventos;Username=postgres;Password={_password}";
        return new NpgsqlConnection(cadena);
    }

    // Prueba que la conexión funcione
    public static bool Probar()
    {
        try
        {
            using var conn = Crear();
            conn.Open();
            return true;
        }
        catch (NpgsqlException ex)
        {
            Console.WriteLine($"No se pudo conectar a la base de datos: {ex.Message}");
            return false;
        }
    }
}