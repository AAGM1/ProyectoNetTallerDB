using System.Data;
using MySqlConnector;
using Npgsql;

namespace Interfaz;

public class FormVender : Form
{
    private readonly ComboBox cmbCliente;
    private readonly ComboBox cmbProducto;
    private readonly NumericUpDown nudUnidades;
    private readonly Label lblInfo;
    private readonly Label lblTotal;

    // Arma la ventana con los combos de cliente y producto, las unidades y los botones
    public FormVender()
    {
        Text = "VENDER";
        ClientSize = new Size(420, 280);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        Panel pnl = new Panel { Location = new Point(20, 20), Size = new Size(380, 110) };
        cmbCliente = FormInsertar.AgregarCampo(pnl, "CLIENTE *", 0, new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList });
        cmbProducto = FormInsertar.AgregarCampo(pnl, "PRODUCTO *", 35, new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList });
        nudUnidades = FormInsertar.AgregarCampo(pnl, "UNIDADES *", 70, new NumericUpDown { Minimum = 1, Maximum = 1_000_000 });
        Controls.Add(pnl);

        lblInfo = new Label { Location = new Point(20, 145), AutoSize = true };
        lblTotal = new Label
        {
            Location = new Point(20, 170),
            AutoSize = true,
            Font = new Font("Arial", 11, FontStyle.Bold)
        };
        Controls.Add(lblInfo);
        Controls.Add(lblTotal);

        Button btnVender = CrearBoton("VENDER", 20, 220, Color.FromArgb(22, 163, 74));
        Button btnCerrar = CrearBoton("CERRAR", 140, 220, Color.FromArgb(100, 116, 139));
        btnVender.Click += (s, e) => Vender();
        btnCerrar.Click += (s, e) => Close();
        CancelButton = btnCerrar;

        cmbProducto.SelectedIndexChanged += (s, e) => ActualizarTotal();
        cmbCliente.SelectedIndexChanged += (s, e) => ActualizarTotal();
        nudUnidades.ValueChanged += (s, e) => ActualizarTotal();
        Load += (s, e) => CargarCombos();
    }

    // Muestra el precio, las existencias, los puntos y el total con descuento antes de vender
    private void ActualizarTotal()
    {
        if (cmbProducto.SelectedItem is not DataRowView fila)
        {
            lblInfo.Text = "";
            lblTotal.Text = "";
            return;
        }

        decimal costo = Convert.ToDecimal(fila["costo"]);
        int stock = Convert.ToInt32(fila["existencias"]);
        decimal subtotal = costo * nudUnidades.Value;

        int puntos = 0;
        if (cmbCliente.SelectedItem is DataRowView cli && cli["puntosTotales"] != DBNull.Value)
        {
            puntos = Convert.ToInt32(cli["puntosTotales"]);
        }

        // MISMA REGLA QUE EL TRIGGER trg_descuento_puntos: CADA 10 PUNTOS = $1, SIN PASARSE DEL TOTAL
        decimal descuento = Math.Min(puntos / 10, Math.Floor(subtotal));
        decimal total = subtotal - descuento;

        lblInfo.Text = $"PRECIO: {costo:C}     EXISTENCIAS: {stock}     PUNTOS: {puntos}";
        lblTotal.Text = descuento > 0
            ? $"TOTAL: {total:C}  (DESCUENTO -{descuento:C})"
            : $"TOTAL: {total:C}";
        lblTotal.ForeColor = nudUnidades.Value > stock ? Color.Red : Color.Black;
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

    // SQL: Llena los combos de clientes y productos con los datos de la base seleccionada
    private void CargarCombos()
    {
        try
        {
            DataTable clientes = Consultar("SELECT idCliente, nombre, puntosTotales FROM clientes ORDER BY nombre");
            cmbCliente.DisplayMember = "nombre";
            cmbCliente.ValueMember = "idCliente";
            cmbCliente.DataSource = clientes;

            DataTable productos = Consultar("SELECT idProducto, nombre, costo, existencias FROM productos ORDER BY nombre");
            cmbProducto.DisplayMember = "nombre";
            cmbProducto.ValueMember = "idProducto";
            cmbProducto.DataSource = productos;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"ERROR AL CARGAR LOS DATOS: {ex.Message}", "ERROR",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // SQL: Ejecuta un SELECT en MySQL o PostgreSQL y regresa el resultado en una tabla
    private static DataTable Consultar(string sql)
    {
        DataTable datos = new DataTable();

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

        return datos;
    }

    // SQL: Revisa el stock y registra la venta dentro de una transaccion (en ambas bases)
    private void Vender()
    {
        if (cmbCliente.SelectedValue == null || cmbProducto.SelectedValue == null)
        {
            MessageBox.Show("SELECCIONA CLIENTE Y PRODUCTO", "VALIDACION",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        object cliente = cmbCliente.SelectedValue;
        object producto = cmbProducto.SelectedValue;
        int unidades = (int)nudUnidades.Value;

        // FOR UPDATE BLOQUEA EL PRODUCTO HASTA QUE TERMINE LA TRANSACCION
        const string sqlStock = "SELECT existencias FROM productos WHERE idProducto = @producto FOR UPDATE";
        const string sqlVenta = "INSERT INTO pedidos (idCliente, idProducto, unidades) " +
                                "VALUES (@cliente, @producto, @unidades)";

        try
        {
            int stock;
            long folio;

            if (Form1.UsarPostgres)
            {
                using var conexion = ConexionPSQL.obtener();
                conexion.Open();

                // INICIA LA TRANSACCION
                using var transaccion = conexion.BeginTransaction();

                try
                {
                    using (var cmdStock = new NpgsqlCommand(sqlStock, conexion, transaccion))
                    {
                        cmdStock.Parameters.AddWithValue("@producto", producto);
                        stock = Convert.ToInt32(cmdStock.ExecuteScalar());
                    }

                    if (unidades > stock)
                    {
                        transaccion.Rollback();
                        MessageBox.Show($"EXISTENCIAS INSUFICIENTES, SOLO HAY {stock}\n\nSE HIZO ROLLBACK",
                            "VALIDACION", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    using var cmd = new NpgsqlCommand(sqlVenta + " RETURNING idPedido", conexion, transaccion);
                    cmd.Parameters.AddWithValue("@cliente", cliente);
                    cmd.Parameters.AddWithValue("@producto", producto);
                    cmd.Parameters.AddWithValue("@unidades", unidades);
                    folio = Convert.ToInt64(cmd.ExecuteScalar());

                    // TODO SALIO BIEN, SE GUARDA
                    transaccion.Commit();
                }
                catch
                {
                    // ALGO FALLO, SE DESHACE TODO
                    transaccion.Rollback();
                    throw;
                }
            }
            else
            {
                using var conexion = Conexion.obtener();
                conexion.Open();

                // INICIA LA TRANSACCION
                using var transaccion = conexion.BeginTransaction();

                try
                {
                    using (var cmdStock = new MySqlCommand(sqlStock, conexion, transaccion))
                    {
                        cmdStock.Parameters.AddWithValue("@producto", producto);
                        stock = Convert.ToInt32(cmdStock.ExecuteScalar());
                    }

                    if (unidades > stock)
                    {
                        transaccion.Rollback();
                        MessageBox.Show($"EXISTENCIAS INSUFICIENTES, SOLO HAY {stock}\n\nSE HIZO ROLLBACK",
                            "VALIDACION", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    using var cmd = new MySqlCommand(sqlVenta, conexion, transaccion);
                    cmd.Parameters.AddWithValue("@cliente", cliente);
                    cmd.Parameters.AddWithValue("@producto", producto);
                    cmd.Parameters.AddWithValue("@unidades", unidades);
                    cmd.ExecuteNonQuery();
                    folio = cmd.LastInsertedId;

                    // TODO SALIO BIEN, SE GUARDA
                    transaccion.Commit();
                }
                catch
                {
                    // ALGO FALLO, SE DESHACE TODO
                    transaccion.Rollback();
                    throw;
                }
            }

            MessageBox.Show($"VENTA REGISTRADA CON FOLIO {folio}", "EXITO");

            int indice = cmbProducto.SelectedIndex;
            int indiceCliente = cmbCliente.SelectedIndex;
            CargarCombos();
            cmbProducto.SelectedIndex = indice;
            cmbCliente.SelectedIndex = indiceCliente;
            nudUnidades.Value = 1;
        }
        catch (MySqlException ex)
        {
            MessageBox.Show($"NO SE PUDO VENDER EN MYSQL: {ex.Message}", "ERROR",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (NpgsqlException ex)
        {
            MessageBox.Show($"NO SE PUDO VENDER EN POSTGRESQL: {ex.Message}", "ERROR",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}