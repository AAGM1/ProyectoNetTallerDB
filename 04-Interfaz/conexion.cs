using MySqlConnector;

namespace Interfaz;

public static class Conexion
{

    private const string variableconexion =
    "Server = localhost;" +
    "Port = 3306;" +
    "Database = pedidos_cliente;" +
    "UserID= root;" +
    "Password=root;"
    ;


    public static MySqlConnection obtener()
    {
        return new MySqlConnection(variableconexion);

    }

    public static bool Probar(out string mensaje)
    {

        try
        {

            using var Conexion = obtener();
            Conexion.Open();
            mensaje = $"Conectado a MySql {Conexion.ServerVersion}";
            return true;

        }
        catch (MySqlException ex)
        {

            mensaje = $"NO SE PUDO CONECTAR PORQUE :  {ex.Message}";
            return false;


        }

    }




}