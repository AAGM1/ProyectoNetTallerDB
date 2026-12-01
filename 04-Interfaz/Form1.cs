namespace Interfaz;

public partial class Form1 : Form
{
    private Label lblMensaje;
    public static bool UsarPostgres = false;

    public Form1()
    {
        InitializeComponent();

        // ESCALA TODA LA VENTANA SEGUN EL DPI DE LA PANTALLA (PARA QUE NO SE ENCIME EN LAPTOPS)
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;

        Text = "Mi primera interfaz";
        ClientSize = new Size(600, 470); //VENTANA PRINCIPAL MAS GRANDE
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(30, 41, 59); //PINTAR EL FONDO DE UN COLOR ESPECIFICO EN RGB

        lblMensaje = new Label
        {
            Text = "PRESIONA UN BOTON",
            AutoSize = true,
            Font = new Font("Arial", 14, FontStyle.Bold),
            ForeColor = Color.White, // COLOR DE BOTON PARA DIFERENCIARSE EN LA INTERFAZ
            Anchor = AnchorStyles.Top // SE COLOCA EL ANCHO CON ESTILO
        };

        Controls.Add(lblMensaje);
        lblMensaje.Location = new Point((ClientSize.Width - lblMensaje.PreferredWidth) / 2, 20);

        //COMBO BOX DE SELECCION PARA EL GESTOR DE BASE DE DATOS
        ComboBox cmbMotor = new ComboBox
        {
            Width = 180,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Arial", 10),
            Anchor = AnchorStyles.Top
        };
        cmbMotor.Items.AddRange(new[] { "MySQL", "PostgreSQL" });
        cmbMotor.Location = new Point((ClientSize.Width - cmbMotor.Width) / 2, 55);
        cmbMotor.SelectedIndexChanged += (s, e) =>
        {
            UsarPostgres = cmbMotor.SelectedIndex == 1;
            lblMensaje.Text = UsarPostgres ? "BASE: POSTGRESQL" : "BASE: MYSQL";
            lblMensaje.Location = new Point((ClientSize.Width - lblMensaje.PreferredWidth) / 2, 20);
        };
        Controls.Add(cmbMotor);
        cmbMotor.SelectedIndex = 0;

        //BOTONES DEL MENU, CADA UNO 48 PIXELES ABAJO DEL ANTERIOR
        Button btnSaludar = CrearBoton("SALUDAR", 100, Color.FromArgb(100, 116, 139));
        Button btnInsertar = CrearBoton("INSERTAR", 148, Color.FromArgb(37, 99, 235));
        Button btnConsultar = CrearBoton("CONSULTAR", 196, Color.FromArgb(8, 145, 178));
        Button btnActualizar = CrearBoton("ACTUALIZAR", 244, Color.FromArgb(217, 119, 6));
        Button btnEliminar = CrearBoton("ELIMINAR", 292, Color.FromArgb(220, 38, 38));
        Button btnVender = CrearBoton("VENDER", 340, Color.FromArgb(22, 163, 74));
        Button btnDevolver = CrearBoton("DEVOLVER", 388, Color.FromArgb(147, 51, 234));

        btnSaludar.Click += (s, e) =>
        {
            string msg;
            if (UsarPostgres)
            {
                ConexionPSQL.Probar(out msg);
            }
            else
            {
                Conexion.Probar(out msg);
            }
            MessageBox.Show(msg);
        };

        btnConsultar.Click += (s, e) => new FormConsulta().ShowDialog();
        btnInsertar.Click += (s, e) => new FormInsertar().ShowDialog(this);
        btnActualizar.Click += (s, e) => new FormActualizar().ShowDialog();

        //NUEVO BOTON CON METODO CLICK PARA ELIMINAR UN REGISTRO DE LA TABLA EN LA BASE DE DATOS DEL GESTOR CORRESPONDIENTE
        btnEliminar.Click += (s, e) => new FormEliminar().ShowDialog(this);
        btnVender.Click += (s, e) => new FormVender().ShowDialog(this);
        btnDevolver.Click += (s, e) => new FormDevolver().ShowDialog(this);
    }

    // Crea un boton centrado con color en la altura indicada
    private Button CrearBoton(string texto, int y, Color color)
    {
        Button boton = new Button
        {
            Text = texto,
            Size = new Size(200, 38),
            Anchor = AnchorStyles.Top,
            BackColor = color,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,          // SIN ESTO WINDOWS IGNORA EL BACKCOLOR
            Font = new Font("Arial", 10, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        boton.FlatAppearance.BorderSize = 0;
        boton.Location = new Point((ClientSize.Width - boton.Width) / 2, y);

        Controls.Add(boton);
        return boton;
    }
}