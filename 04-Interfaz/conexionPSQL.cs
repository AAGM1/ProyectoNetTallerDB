using Npgsql;

namespace Interfaz;

public static class ConexionPSQL
{
    private const string variableconexion =
    "Host=localhost;" +
    "Port=5432;" +
    "Database=pedidos_cliente;" +
    "Username=postgres;" +
    "Password=root;";

    public static NpgsqlConnection obtener()
    {
        return new NpgsqlConnection(variableconexion);
    }

    public static bool Probar(out string mensaje)
    {
        try
        {
            using var conexion = obtener();
            conexion.Open();
            mensaje = $"CONECTADO A POSTGRESQL {conexion.ServerVersion}";
            return true;
        }
        catch (NpgsqlException ex)
        {
            mensaje = $"ERROR AL CONECTAR A POSTGRESQL: {ex.Message}";
            return false;
        }
    }
}