namespace Interfaz;

public partial class Form1 : Form
{

    private int clics = 0;
    private Label lblMensaje;
    public static bool UsarPostgres = false;

    public Form1()
    {
        InitializeComponent();
        Text = "Mi primera interfaz";
        Size = new Size(500, 400); //LO HICE MAS GRANDE
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(30, 41, 59); //PINTAR EL FONDO DE UN COLOR ESPECIFICO EN RGB

        lblMensaje = new Label
        {
            Text = "PRESIONA UN BOTON",
            Location = new Point(20, 20),
            AutoSize = true,
            Font = new Font("Arial", 12, FontStyle.Bold),
            ForeColor = Color.White, // COLOR DE BOTON PARA DIFERENCIARSE EN LA INTERFAZ
            Anchor = AnchorStyles.Top // SE COLOCA EL ANCHO CON ESTILO

        };

        Controls.Add(lblMensaje);

        //LINEA DE ETIQUETA PARA TAMAÑO Y WIDTH

        lblMensaje.Location = new Point((ClientSize.Width - lblMensaje.PreferredWidth) / 2, 40);


        //COMBO BOX DE SELECCION PARA EL GESTOR DE BASE DE DATOS 
        lblMensaje.Location = new Point((ClientSize.Width - lblMensaje.PreferredWidth) / 2, 15);

        ComboBox cmbMotor = new ComboBox
        {
            Width = 150,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Anchor = AnchorStyles.Top
        };
        cmbMotor.Items.AddRange(new[] { "MySQL", "PostgreSQL" });
        cmbMotor.Location = new Point((ClientSize.Width - cmbMotor.Width) / 2, 45);
        cmbMotor.SelectedIndexChanged += (s, e) =>
        {
            UsarPostgres = cmbMotor.SelectedIndex == 1;
            lblMensaje.Text = UsarPostgres ? "BASE: POSTGRESQL" : "BASE: MYSQL";
            lblMensaje.Location = new Point((ClientSize.Width - lblMensaje.PreferredWidth) / 2, 15);
        };
        Controls.Add(cmbMotor);
        cmbMotor.SelectedIndex = 0;



        //CAMBIE LA CREACION DEL BOTON YA QUE AHORA NO OCUPAMOS EL EJE X 
        Button btnSaludar = CrearBoton("SALUDAR", 80, Color.FromArgb(100, 116, 139));
        Button btnInsertar = CrearBoton("INSERTAR", 120, Color.FromArgb(37, 99, 235));
        Button btnConsultar = CrearBoton("CONSULTAR", 160, Color.FromArgb(8, 145, 178));
        Button btnActualizar = CrearBoton("ACTUALIZAR", 200, Color.FromArgb(217, 119, 6));
        Button btnEliminar = CrearBoton("ELIMINAR", 240, Color.FromArgb(220, 38, 38));
        Button btnVender = CrearBoton("VENDER", 280, Color.FromArgb(22, 163, 74));
        Button btnDevolver = CrearBoton("DEVOLVER", 320, Color.FromArgb(147, 51, 234));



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


    private Button CrearBoton(string texto, int y, Color color)
    {
        Button boton = new Button
        {
            Text = texto,
            Size = new Size(120, 32),
            Anchor = AnchorStyles.Top,
            BackColor = color,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,          // SIN ESTO WINDOWS IGNORA EL BACKCOLOR
            Font = new Font("Arial", 9, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        boton.FlatAppearance.BorderSize = 0;
        boton.Location = new Point((ClientSize.Width - boton.Width) / 2, y);

        Controls.Add(boton);
        return boton;
    }
}
