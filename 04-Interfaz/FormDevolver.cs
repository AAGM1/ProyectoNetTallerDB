using System.Data;
using MySqlConnector;
using Npgsql;

namespace Interfaz;

public class FormDevolver : Form
{
    private readonly DataGridView dgvPedidos;

    // Arma la ventana con la tabla de pedidos y los botones
    public FormDevolver()
    {
        Text = "DEVOLVER PEDIDO";
        ClientSize = new Size(700, 430);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        Controls.Add(new Label
        {
            Text = "SELECCIONA EL PEDIDO A DEVOLVER",
            Location = new Point(20, 20),
            AutoSize = true,
            Font = new Font("Arial", 10, FontStyle.Bold)
        });

        dgvPedidos = new DataGridView
        {
            Location = new Point(20, 50),
            Size = new Size(660, 310),
            ReadOnly = true,
            AllowUserToAddRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        Controls.Add(dgvPedidos);

        Button btnDevolver = CrearBoton("DEVOLVER", 20, 375, Color.FromArgb(147, 51, 234));
        Button btnCerrar = CrearBoton("CERRAR", 140, 375, Color.FromArgb(100, 116, 139));
        btnDevolver.Click += (s, e) => Devolver();
        btnCerrar.Click += (s, e) => Close();
        CancelButton = btnCerrar;

        Load += (s, e) => CargarPedidos();
    }

    // Crea un boton con color en la posicion indicada
    private Button CrearBoton(string texto, int x, int y, Color color)
    {
        Button boton = new Button
        {
            Text = texto,
            Location = new Point(x, y),
            Size = new Size(110, 35),
            BackColor = color,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Arial", 9, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        boton.FlatAppearance.BorderSize = 0;
        Controls.Add(boton);
        return boton;
    }

    // SQL: Llena la tabla con los pedidos (PostgreSQL usa fn_listar_pedidos, MySQL usa sp_listar_pedidos)
    private void CargarPedidos()
    {
        DataTable datos = new DataTable();

        try
        {
            if (Form1.UsarPostgres)
            {
                using var conexion = ConexionPSQL.obtener();
                using var da = new NpgsqlDataAdapter("SELECT * FROM fn_listar_pedidos()", conexion);
                da.Fill(datos);
            }
            else
            {
                using var conexion = Conexion.obtener();
                using var da = new MySqlDataAdapter("CALL sp_listar_pedidos()", conexion);
                da.Fill(datos);
            }

            dgvPedidos.DataSource = datos;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"ERROR AL CARGAR PEDIDOS: {ex.Message}", "ERROR",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // SQL: Devuelve el pedido llamando al procedimiento sp_devolver_pedido (en ambas bases)
    private void Devolver()
    {
        if (dgvPedidos.CurrentRow == null)
        {
            MessageBox.Show("SELECCIONA UN PEDIDO", "VALIDACION",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int folio = Convert.ToInt32(dgvPedidos.CurrentRow.Cells["FOLIO"].Value);
        string producto = dgvPedidos.CurrentRow.Cells["PRODUCTO"].Value?.ToString() ?? "";

        DialogResult r = MessageBox.Show(
            $"¿DEVOLVER EL PEDIDO {folio} ({producto})?\n\n" +
            "SE REGRESARÁ EL STOCK Y SE QUITARÁN LOS PUNTOS AL CLIENTE.",
            "CONFIRMAR", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (r != DialogResult.Yes)
        {
            return;
        }

        // SI EL PEDIDO NO EXISTE, EL PROCEDIMIENTO LANZA ERROR
        const string sql = "CALL sp_devolver_pedido(@id)";

        try
        {
            if (Form1.UsarPostgres)
            {
                using var conexion = ConexionPSQL.obtener();
                conexion.Open();
                using var cmd = new NpgsqlCommand(sql, conexion);
                cmd.Parameters.AddWithValue("@id", folio);
                cmd.ExecuteNonQuery();
            }
            else
            {
                using var conexion = Conexion.obtener();
                conexion.Open();
                using var cmd = new MySqlCommand(sql, conexion);
                cmd.Parameters.AddWithValue("@id", folio);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show($"PEDIDO {folio} DEVUELTO", "RESULTADO");
            CargarPedidos();
        }
        catch (MySqlException ex)
        {
            MessageBox.Show($"NO SE PUDO DEVOLVER EN MYSQL: {ex.Message}", "ERROR",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (NpgsqlException ex)
        {
            MessageBox.Show($"NO SE PUDO DEVOLVER EN POSTGRESQL: {ex.Message}", "ERROR",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}