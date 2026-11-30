using System.Data;
using MySqlConnector;
using Npgsql;

namespace Interfaz;

public class FormActualizar : Form
{
    private readonly ComboBox cmbTipo;
    private readonly DataGridView dgvDatos;
    private readonly Panel pnlCliente;
    private readonly Panel pnlProducto;

    private readonly TextBox txtNombreCliente;
    private readonly TextBox txtTelefono;
    private readonly NumericUpDown nudPuntos;

    private readonly TextBox txtNombreProducto;
    private readonly NumericUpDown nudCosto;
    private readonly NumericUpDown nudExistencias;

    private int idSeleccionado = -1;

    // Indica si en el combo esta elegido CLIENTES
    private bool EsCliente => cmbTipo.SelectedIndex == 0;

    // Arma la ventana con el combo, la tabla y los paneles de cliente y producto
    public FormActualizar()
    {
        Text = "ACTUALIZAR DATOS";
        ClientSize = new Size(700, 500);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        Controls.Add(new Label
        {
            Text = "SELECCIONA LO QUE QUIERAS ACTUALIZAR",
            Location = new Point(20, 20),
            AutoSize = true,
            Font = new Font("Arial", 10, FontStyle.Bold)
        });

        cmbTipo = new ComboBox
        {
            Location = new Point(20, 45),
            Width = 200,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbTipo.Items.AddRange(new[] { "CLIENTES", "PRODUCTOS" });
        Controls.Add(cmbTipo);

        dgvDatos = new DataGridView
        {
            Location = new Point(20, 85),
            Size = new Size(660, 220),
            ReadOnly = true,
            AllowUserToAddRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        dgvDatos.SelectionChanged += (s, e) => CargarSeleccion();
        Controls.Add(dgvDatos);

        pnlCliente = new Panel { Location = new Point(20, 320), Size = new Size(370, 110) };
        txtNombreCliente = FormInsertar.AgregarCampo(pnlCliente, "NOMBRE *", 0, new TextBox { MaxLength = 100 });
        txtTelefono = FormInsertar.AgregarCampo(pnlCliente, "TELEFONO *", 35, new TextBox { MaxLength = 20 });
        nudPuntos = FormInsertar.AgregarCampo(pnlCliente, "PUNTOS", 70, new NumericUpDown
        {
            Minimum = 0,
            Maximum = 1_000_000
        });
        Controls.Add(pnlCliente);

        pnlProducto = new Panel { Location = new Point(20, 320), Size = new Size(370, 110) };
        txtNombreProducto = FormInsertar.AgregarCampo(pnlProducto, "NOMBRE *", 0, new TextBox { MaxLength = 100 });
        nudCosto = FormInsertar.AgregarCampo(pnlProducto, "COSTO *", 35, new NumericUpDown
        {
            DecimalPlaces = 2,
            Minimum = 0,
            Maximum = 99_999_999.99m,
            Increment = 0.50m,
            ThousandsSeparator = true
        });
        nudExistencias = FormInsertar.AgregarCampo(pnlProducto, "EXISTENCIAS", 70, new NumericUpDown
        {
            Minimum = 0,
            Maximum = 1_000_000
        });
        Controls.Add(pnlProducto);

        Button btnGuardar = CrearBoton("GUARDAR", 20, 450);
        Button btnCerrar = CrearBoton("CERRAR", 130, 450);
        btnGuardar.Click += (s, e) => Guardar();
        btnCerrar.Click += (s, e) => Close();
        CancelButton = btnCerrar;

        cmbTipo.SelectedIndexChanged += (s, e) =>
        {
            pnlCliente.Visible = EsCliente;
            pnlProducto.Visible = !EsCliente;
            CargarDatos();
        };
        cmbTipo.SelectedIndex = 0;
    }

    // Pasa los datos de la fila seleccionada a los campos para poder editarlos
    private void CargarSeleccion()
    {
        DataGridViewRow? fila = dgvDatos.CurrentRow;
        if (fila == null)
        {
            idSeleccionado = -1;
            return;
        }

        if (EsCliente && dgvDatos.Columns.Contains("idCliente"))
        {
            idSeleccionado = Convert.ToInt32(fila.Cells["idCliente"].Value);
            txtNombreCliente.Text = fila.Cells["nombre"].Value?.ToString();
            txtTelefono.Text = fila.Cells["telefono"].Value?.ToString();
            nudPuntos.Value = Ajustar(nudPuntos, fila.Cells["puntosTotales"].Value);
        }
        else if (!EsCliente && dgvDatos.Columns.Contains("idProducto"))
        {
            idSeleccionado = Convert.ToInt32(fila.Cells["idProducto"].Value);
            txtNombreProducto.Text = fila.Cells["nombre"].Value?.ToString();
            nudCosto.Value = Ajustar(nudCosto, fila.Cells["costo"].Value);
            nudExistencias.Value = Ajustar(nudExistencias, fila.Cells["existencias"].Value);
        }
    }

    // Evita que un valor nulo o fuera de rango truene el selector numerico
    private static decimal Ajustar(NumericUpDown nud, object? valor)
    {
        decimal v = valor is null or DBNull ? 0 : Convert.ToDecimal(valor);
        return Math.Clamp(v, nud.Minimum, nud.Maximum);
    }

    // Valida que haya un registro seleccionado y manda a actualizar cliente o producto
    private void Guardar()
    {
        if (idSeleccionado <= 0)
        {
            Aviso("SELECCIONA UN REGISTRO DE LA TABLA", dgvDatos);
            return;
        }

        try
        {
            int filas = EsCliente ? ActualizarCliente() : ActualizarProducto();
            if (filas < 0)
            {
                return;
            }

            MessageBox.Show(filas > 0 ? $"REGISTRO {idSeleccionado} ACTUALIZADO" : "NO SE ENCONTRO EL REGISTRO", "EXITO");
            CargarDatos();
        }
        catch (MySqlException ex)
        {
            MessageBox.Show($"ERROR AL GUARDAR EN MYSQL: {ex.Message}", "ERROR",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (NpgsqlException ex)
        {
            MessageBox.Show($"ERROR AL GUARDAR EN POSTGRESQL: {ex.Message}", "ERROR",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Muestra un mensaje de validacion y pone el cursor en el campo con problema
    private static int Aviso(string mensaje, Control control)
    {
        MessageBox.Show(mensaje, "VALIDACION", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        control.Focus();
        return -1;
    }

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

    // SQL: Llena la tabla con clientes o productos desde la base seleccionada en el menu
    private void CargarDatos()
    {
        string sql = EsCliente ? "SELECT * FROM clientes" : "SELECT * FROM productos";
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
            MessageBox.Show($"ERROR AL CONSULTAR LOS DATOS: {ex.Message}", "ERROR",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // SQL: Valida los campos del cliente y arma el UPDATE
    private int ActualizarCliente()
    {
        string nombre = txtNombreCliente.Text.Trim();
        string telefono = txtTelefono.Text.Trim();

        if (nombre.Length == 0)
        {
            return Aviso("EL NOMBRE DEL CLIENTE ES OBLIGATORIO", txtNombreCliente);
        }
        if (telefono.Length == 0)
        {
            return Aviso("EL TELEFONO ES OBLIGATORIO", txtTelefono);
        }

        const string sql = "UPDATE clientes SET nombre = @nombre, telefono = @telefono, " +
                           "puntosTotales = @puntos WHERE idCliente = @id";

        return Ejecutar(sql, new Dictionary<string, object>
        {
            ["@nombre"] = nombre,
            ["@telefono"] = telefono,
            ["@puntos"] = (int)nudPuntos.Value,
            ["@id"] = idSeleccionado
        });
    }

    // SQL: Valida los campos del producto y arma el UPDATE
    private int ActualizarProducto()
    {
        string nombre = txtNombreProducto.Text.Trim();

        if (nombre.Length == 0)
        {
            return Aviso("EL NOMBRE DEL PRODUCTO ES OBLIGATORIO", txtNombreProducto);
        }
        if (nudCosto.Value <= 0)
        {
            return Aviso("EL COSTO DEBE DE SER MAYOR A 0", nudCosto);
        }

        const string sql = "UPDATE productos SET nombre = @nombre, costo = @costo, " +
                           "existencias = @existencias WHERE idProducto = @id";

        return Ejecutar(sql, new Dictionary<string, object>
        {
            ["@nombre"] = nombre,
            ["@costo"] = nudCosto.Value,
            ["@existencias"] = (int)nudExistencias.Value,
            ["@id"] = idSeleccionado
        });
    }

    // SQL: Ejecuta el UPDATE en MySQL o PostgreSQL segun lo elegido en el menu y regresa las filas afectadas
    private static int Ejecutar(string sql, Dictionary<string, object> parametros)
    {
        if (Form1.UsarPostgres)
        {
            using var conexion = ConexionPSQL.obtener();
            conexion.Open();

            using var cmd = new NpgsqlCommand(sql, conexion);
            foreach (var p in parametros)
            {
                cmd.Parameters.AddWithValue(p.Key, p.Value);
            }
            return cmd.ExecuteNonQuery();
        }
        else
        {
            using var conexion = Conexion.obtener();
            conexion.Open();

            using var cmd = new MySqlCommand(sql, conexion);
            foreach (var p in parametros)
            {
                cmd.Parameters.AddWithValue(p.Key, p.Value);
            }
            return cmd.ExecuteNonQuery();
        }
    }
}