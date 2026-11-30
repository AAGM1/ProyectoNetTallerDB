using System.Data;
using MySqlConnector;
using Npgsql;

namespace Interfaz;

public class FormConsulta : Form
{

    private ComboBox cmbTablas;
    private DataGridView dgvDatos;

    // Arma la ventana con el combo de tablas y la tabla de datos
    public FormConsulta()
    {
        Text = "CONSULTA DE DATOS";
        Size = new Size(700, 450);
        // BackColor = Color.FromArgb(30, 41, 59); //PINTAR EL FONDO DE UN COLOR ESPECIFICO EN RGB
        StartPosition = FormStartPosition.CenterScreen;
        cmbTablas = new ComboBox
        {
            Location = new Point(20, 20),
            Width = 200,
            DropDownStyle = ComboBoxStyle.DropDownList

        };


        cmbTablas.Items.AddRange(new[] { "CLIENTES", "PRODUCTOS", "PEDIDOS" });
        cmbTablas.SelectedIndexChanged += (s, e) => CargarDatos();
        Controls.Add(cmbTablas);



        dgvDatos = new DataGridView
        {

            Location = new Point(20, 60),
            Size = new Size(650, 320),
            ReadOnly = true,
            AllowUserToAddRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        };
        Controls.Add(dgvDatos);
        cmbTablas.SelectedIndex = 0;



    }

    // SQL: Llena la tabla con todos los registros de la tabla elegida en el combo
    private void CargarDatos()
    {
        // EN MINUSCULAS PARA QUE COINCIDA CON EL NOMBRE REAL DE LA TABLA
        string tabla = cmbTablas.SelectedItem!.ToString()!.ToLower();
        string sql = $"SELECT * FROM {tabla}";
        DataTable datos = new DataTable();

        try
        {
            if (Form1.UsarPostgres)
            {
                // ================= POSTGRESQL =================
                using var conexion = ConexionPSQL.obtener();
                using var data = new NpgsqlDataAdapter(sql, conexion);
                data.Fill(datos);
            }
            else
            {
                // =================== MYSQL ====================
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
}