using System.Data;
using MySqlConnector;
using Npgsql;

namespace Interfaz;

public class FormEliminar : Form
{
    private readonly ComboBox cmbTabla;
    private readonly DataGridView dgvDatos;

    // Relaciona el texto del combo con su tabla y su columna id
    private static readonly Dictionary<string, (string Tabla, string ColumnaId)> tablas = new()
    {
        ["CLIENTES"] = ("clientes", "idCliente"),
        ["PRODUCTOS"] = ("productos", "idProducto")
    };

    // Arma la ventana con el combo de tablas, la tabla de datos y los botones
    public FormEliminar()
    {
        Text = "ELIMINAR DATOS";
        ClientSize = new Size(700, 430);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        cmbTabla = new ComboBox
        {
            Location = new Point(20, 20),
            Width = 200,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbTabla.Items.AddRange(tablas.Keys.ToArray());
        cmbTabla.SelectedIndexChanged += (s, e) => CargarDatos();
        Controls.Add(cmbTabla);

        dgvDatos = new DataGridView
        {
            Location = new Point(20, 60),
            Size = new Size(660, 300),
            ReadOnly = true,
            AllowUserToAddRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        Controls.Add(dgvDatos);

        Button btnEliminar = CrearBoton("ELIMINAR", 20, 380);
        Button btnCerrar = CrearBoton("CERRAR", 130, 380);
        btnEliminar.Click += (s, e) => Eliminar();
        btnCerrar.Click += (s, e) => Close();
        CancelButton = btnCerrar;

        cmbTabla.SelectedIndex = 0;
    }

    // Regresa la tabla y la columna id de lo que esta elegido en el combo
    private (string Tabla, string ColumnaId) Actual => tablas[cmbTabla.SelectedItem!.ToString()!];

    // Crea un boton en la posicion indicada
    private Button CrearBoton(string texto, int x, int y)
    {
        Button boton = new Button
        {
            Text = texto,
            Location = new Point(x, y),
            Size = new Size(100, 30)
        };
        Controls.Add(boton);
        return boton;
    }

    // SQL: Llena la tabla con los registros desde la base seleccionada en el menu
    private void CargarDatos()
    {
        string sql = $"SELECT * FROM {Actual.Tabla}";
        DataTable datos = new DataTable();

        try
        {
            if (Form1.UsarPostgres)
            {
                using var conexion = ConexionPSQL.obtener();
                using var data = new NpgsqlDataAdapter(sql, conexion);
                data.Fill(datos);
            }
            else
            {
                using var conexion = Conexion.obtener();
                using var data = new MySqlDataAdapter(sql, conexion);
                data.Fill(datos);
            }

            dgvDatos.DataSource = datos;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"ERROR AL CONSULTAR: {ex.Message}", "ERROR",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // SQL: Pide confirmacion y borra el registro seleccionado en MySQL o PostgreSQL
    private void Eliminar()
    {
        if (dgvDatos.CurrentRow == null)
        {
            MessageBox.Show("SELECCIONA UN REGISTRO", "VALIDACION",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var (tabla, columnaId) = Actual;
        int id = Convert.ToInt32(dgvDatos.CurrentRow.Cells[columnaId].Value);

        DialogResult r = MessageBox.Show(
            $"¿ELIMINAR EL REGISTRO CON ID {id} DE {tabla.ToUpper()}?\n\n" +
            "OJO: TAMBIÉN SE BORRARÁN SUS PEDIDOS.",
            "CONFIRMAR", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

        if (r != DialogResult.Yes)
        {
            return;
        }

        string sql = $"DELETE FROM {tabla} WHERE {columnaId} = @id";

        try
        {
            int filas;

            if (Form1.UsarPostgres)
            {
                using var conexion = ConexionPSQL.obtener();
                conexion.Open();
                using var cmd = new NpgsqlCommand(sql, conexion);
                cmd.Parameters.AddWithValue("@id", id);
                filas = cmd.ExecuteNonQuery();
            }
            else
            {
                using var conexion = Conexion.obtener();
                conexion.Open();
                using var cmd = new MySqlCommand(sql, conexion);
                cmd.Parameters.AddWithValue("@id", id);
                filas = cmd.ExecuteNonQuery();
            }

            MessageBox.Show(filas > 0 ? $"REGISTRO {id} ELIMINADO" : "NO SE ENCONTRÓ EL REGISTRO", "EXITO");
            CargarDatos();
        }
        catch (MySqlException ex)
        {
            MessageBox.Show($"ERROR AL ELIMINAR EN MYSQL: {ex.Message}", "ERROR",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (NpgsqlException ex)
        {
            MessageBox.Show($"ERROR AL ELIMINAR EN POSTGRESQL: {ex.Message}", "ERROR",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}