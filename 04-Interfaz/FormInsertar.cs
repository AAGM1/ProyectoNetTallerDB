using MySqlConnector;
using Npgsql;

namespace Interfaz;

public class FormInsertar : Form
{
    private readonly ComboBox cmbTipo;
    private readonly Panel pnlCliente;
    private readonly Panel pnlProducto;

    //CLIENTE
    private readonly TextBox txtNombreCliente;
    private readonly TextBox txtTelefono;
    private readonly NumericUpDown nudPuntos;

    //PRODUCTO
    private readonly TextBox txtNombreProducto;
    private readonly NumericUpDown nudCosto;
    private readonly NumericUpDown nudExistencias;

    // ARMA LA VENTANA CON EL COMBO, LOS PANELES Y LOS BOTONES
    public FormInsertar()
    {
        Text = "REGISTRAR DATOS";
        Size = new Size(500, 400);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        Controls.Add(new Label
        {
            Text = "QUE DESEAS INSERTAR?",
            Location = new Point(20, 30),
            AutoSize = true,
            Font = new Font("Arial", 10, FontStyle.Bold)
        });

        cmbTipo = new ComboBox
        {
            Location = new Point(20, 55),
            Width = 200,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbTipo.Items.AddRange(new[] { "CLIENTES", "PRODUCTOS" });
        Controls.Add(cmbTipo);

        //PANEL CLIENTE
        pnlCliente = new Panel { Location = new Point(20, 85), Size = new Size(370, 120) };
        txtNombreCliente = AgregarCampo(pnlCliente, "NOMBRE *", 0, new TextBox { MaxLength = 100 });
        txtTelefono = AgregarCampo(pnlCliente, "TELÉFONO *", 35, new TextBox { MaxLength = 20 });
        nudPuntos = AgregarCampo(pnlCliente, "PUNTOS", 70, new NumericUpDown
        {
            Minimum = 0,
            Maximum = 1_000_000
        });
        Controls.Add(pnlCliente);

        //PANEL PRODUCTO
        pnlProducto = new Panel { Location = new Point(20, 85), Size = new Size(370, 120) };
        txtNombreProducto = AgregarCampo(pnlProducto, "NOMBRE *", 0, new TextBox { MaxLength = 100 });
        nudCosto = AgregarCampo(pnlProducto, "COSTO $ *", 35, new NumericUpDown
        {
            DecimalPlaces = 2,
            Minimum = 0,
            Maximum = 99_999_999.99m,
            Increment = 0.50m,
            ThousandsSeparator = true
        });
        nudExistencias = AgregarCampo(pnlProducto, "EXISTENCIAS", 70, new NumericUpDown
        {
            Minimum = 0,
            Maximum = 1_000_000m
        });
        Controls.Add(pnlProducto);

        Button btnGuardar = CrearBoton("GUARDAR", 20, 255);
        Button btnLimpiar = CrearBoton("LIMPIAR", 115, 255);
        Button btnCerrar = CrearBoton("CERRAR", 210, 255);

        btnGuardar.Click += (s, e) => Guardar();
        btnLimpiar.Click += (s, e) => Limpiar();
        btnCerrar.Click += (s, e) => Close();

        AcceptButton = btnGuardar;
        CancelButton = btnCerrar;

        cmbTipo.SelectedIndexChanged += (s, e) =>
        {
            bool esCliente = cmbTipo.SelectedIndex == 0;
            pnlCliente.Visible = esCliente;
            pnlProducto.Visible = !esCliente;
            Limpiar();
        };
        cmbTipo.SelectedIndex = 0;
    }

    // MANDA A INSERTAR CLIENTE O PRODUCTO Y MUESTRA EL ID GENERADO
    private void Guardar()
    {
        try
        {
            bool esCliente = cmbTipo.SelectedIndex == 0;
            long id = esCliente ? InsertarCliente() : InsertarProducto();
            if (id <= 0)
            {
                return;
            }

            string tipo = esCliente ? "CLIENTE" : "PRODUCTO";
            MessageBox.Show($"{tipo} REGISTRADO CON ID {id}", "EXITO");
            Limpiar();
        }
        //ERROR DE MYSQL
        catch (MySqlException ex)
        {
            MessageBox.Show($"ERROR AL INSERTAR EN MYSQL: {ex.Message}", "ERROR",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        //ERROR DE POSTGRESQL
        catch (NpgsqlException ex)
        {
            MessageBox.Show($"ERROR AL INSERTAR EN POSTGRESQL: {ex.Message}", "ERROR",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // DEJA TODOS LOS CAMPOS EN BLANCO
    private void Limpiar()
    {
        txtNombreCliente.Clear();
        txtTelefono.Clear();
        nudPuntos.Value = 0;
        txtNombreProducto.Clear();
        nudCosto.Value = 0;
        nudExistencias.Value = 0;
    }

    // MUESTRA UN MENSAJE DE VALIDACION Y PONE EL CURSOR EN EL CAMPO
    private static long Aviso(string mensaje, Control control)
    {
        MessageBox.Show(mensaje, "VALIDACION", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        control.Focus();
        return -1;
    }

    //FUNCION PARA AGREGAR CAMPO
    public static T AgregarCampo<T>(Panel panel, string etiqueta, int y, T control) where T : Control
    {
        panel.Controls.Add(new Label
        {
            Text = etiqueta,
            Location = new Point(0, y + 3),
            AutoSize = true
        });

        control.Location = new Point(110, y);
        control.Width = 240;
        panel.Controls.Add(control);
        return control;
    }

    // FUNCION PARA CREAR EL BOTON
    private Button CrearBoton(string texto, int x, int y)
    {
        Button boton = new Button
        {
            Text = texto,
            Location = new Point(x, y),
            Size = new Size(85, 30)
        };
        Controls.Add(boton);
        return boton;
    }

    // SQL: VALIDA E INSERTA UN CLIENTE EN LA TABLA clientes
    private long InsertarCliente()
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

        const string sql = "INSERT INTO clientes (nombre, telefono, puntosTotales) " +
                           "VALUES (@nombre, @telefono, @puntos)";

        return Ejecutar(sql, "idCliente", new Dictionary<string, object>
        {
            ["@nombre"] = nombre,
            ["@telefono"] = telefono,
            ["@puntos"] = (int)nudPuntos.Value
        });
    }

    // SQL: VALIDA E INSERTA UN PRODUCTO EN LA TABLA productos
    private long InsertarProducto()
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

        const string sql = "INSERT INTO productos (nombre, costo, existencias) " +
                           "VALUES (@nombre, @costo, @existencias)";

        return Ejecutar(sql, "idProducto", new Dictionary<string, object>
        {
            ["@nombre"] = nombre,
            ["@costo"] = nudCosto.Value,
            ["@existencias"] = (int)nudExistencias.Value
        });
    }

    // SQL: EJECUTA EL INSERT EN LA BASE SELECCIONADA Y REGRESA EL ID GENERADO
    private static long Ejecutar(string sql, string columnaId, Dictionary<string, object> parametros)
    {
        if (Form1.UsarPostgres)
        {
            // ================= POSTGRESQL =================
            using var conexion = ConexionPSQL.obtener();
            conexion.Open();

            // EN POSTGRESQL EL ID SE PIDE CON RETURNING
            using var cmd = new NpgsqlCommand(sql + $" RETURNING {columnaId}", conexion);
            foreach (var p in parametros)
            {
                cmd.Parameters.AddWithValue(p.Key, p.Value);
            }
            return Convert.ToInt64(cmd.ExecuteScalar());
        }
        else
        {
            // =================== MYSQL ====================
            using var conexion = Conexion.obtener();
            conexion.Open();

            using var cmd = new MySqlCommand(sql, conexion);
            foreach (var p in parametros)
            {
                cmd.Parameters.AddWithValue(p.Key, p.Value);
            }
            cmd.ExecuteNonQuery();

            // EN MYSQL EL ID SE OBTIENE CON LastInsertedId
            return cmd.LastInsertedId;
        }
    }
}