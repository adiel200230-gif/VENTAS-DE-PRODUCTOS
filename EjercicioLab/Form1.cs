using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace EjercicioLab
{
    public partial class Form1 : Form
    {
        private List<Venta> listaVentas = new List<Venta>();

        private class Venta
        {
            public string Producto { get; set; }
            public int Cantidad { get; set; }
            public decimal PrecioUnitario { get; set; }
            public decimal Subtotal { get; set; }
        }

        // ── Controles ──────────────────────────────────────────────
        private Label lblProducto = new Label();
        private Label lblCantidad = new Label();
        private Label lblPrecio = new Label();
        private TextBox txtProducto = new TextBox();
        private TextBox txtCantidad = new TextBox();
        private TextBox txtPrecio = new TextBox();
        private Button btnAgregar = new Button();
        private Button btnCalcular = new Button();
        private Button btnLimpiar = new Button();
        private DataGridView dgvVentas = new DataGridView();
        private Label lblValorVenta = new Label();
        private Label lblIGV = new Label();
        private Label lblTotal = new Label();
        private TextBox txtValorVenta = new TextBox();
        private TextBox txtIGV = new TextBox();
        private TextBox txtTotal = new TextBox();

        public Form1()
        {
            InitializeComponent();
            ConfigurarFormulario();
        }

        private void ConfigurarFormulario()
        {
            // Formulario
            this.Text = "Registro de Ventas";
            this.Size = new Size(520, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            // Labels entrada
            lblProducto.Text = "Ingresar nombre del producto";
            lblProducto.Location = new Point(20, 20);
            lblProducto.AutoSize = true;

            lblCantidad.Text = "Ingresar cantidad";
            lblCantidad.Location = new Point(20, 55);
            lblCantidad.AutoSize = true;

            lblPrecio.Text = "Ingresar precio unitario";
            lblPrecio.Location = new Point(20, 90);
            lblPrecio.AutoSize = true;

            // TextBoxes entrada
            txtProducto.Location = new Point(240, 17);
            txtProducto.Width = 130;

            txtCantidad.Location = new Point(240, 52);
            txtCantidad.Width = 130;

            txtPrecio.Location = new Point(240, 87);
            txtPrecio.Width = 130;

            // Botones
            btnAgregar.Text = "Agregar";
            btnAgregar.Location = new Point(20, 125);
            btnAgregar.Width = 85;
            btnAgregar.Click += btnAgregar_Click;

            btnCalcular.Text = "Calcular";
            btnCalcular.Location = new Point(115, 125);
            btnCalcular.Width = 85;
            btnCalcular.Click += btnCalcular_Click;

            btnLimpiar.Text = "Limpiar";
            btnLimpiar.Location = new Point(210, 125);
            btnLimpiar.Width = 85;
            btnLimpiar.Click += btnLimpiar_Click;

            // DataGridView
            dgvVentas.Location = new Point(20, 165);
            dgvVentas.Size = new Size(460, 185);
            dgvVentas.AllowUserToAddRows = false;
            dgvVentas.ReadOnly = true;
            dgvVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVentas.Columns.Add("Producto", "Producto");
            dgvVentas.Columns.Add("Cantidad", "Cantidad");
            dgvVentas.Columns.Add("PrecioUnitario", "PrecioUnitario");
            dgvVentas.Columns.Add("Subtotal", "Subtotal");
            dgvVentas.Columns[0].Width = 130;
            dgvVentas.Columns[1].Width = 80;
            dgvVentas.Columns[2].Width = 120;
            dgvVentas.Columns[3].Width = 100;

            // Labels resultado
            lblValorVenta.Text = "Mostrar valor venta";
            lblValorVenta.Location = new Point(20, 368);
            lblValorVenta.AutoSize = true;

            lblIGV.Text = "Mostrar IGV";
            lblIGV.Location = new Point(20, 398);
            lblIGV.AutoSize = true;

            lblTotal.Text = "Mostrar total";
            lblTotal.Location = new Point(20, 428);
            lblTotal.AutoSize = true;

            // TextBoxes resultado
            txtValorVenta.Location = new Point(170, 365);
            txtValorVenta.Width = 100;
            txtValorVenta.ReadOnly = true;
            txtValorVenta.BackColor = Color.White;

            txtIGV.Location = new Point(170, 395);
            txtIGV.Width = 100;
            txtIGV.ReadOnly = true;
            txtIGV.BackColor = Color.White;

            txtTotal.Location = new Point(170, 425);
            txtTotal.Width = 100;
            txtTotal.ReadOnly = true;
            txtTotal.BackColor = Color.White;

            // Agregar controles al formulario
            this.Controls.AddRange(new Control[] {
                lblProducto, lblCantidad, lblPrecio,
                txtProducto, txtCantidad, txtPrecio,
                btnAgregar, btnCalcular, btnLimpiar,
                dgvVentas,
                lblValorVenta, lblIGV, lblTotal,
                txtValorVenta, txtIGV, txtTotal
            });
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Validar campos vacíos
            if (string.IsNullOrWhiteSpace(txtProducto.Text) ||
                string.IsNullOrWhiteSpace(txtCantidad.Text) ||
                string.IsNullOrWhiteSpace(txtPrecio.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar cantidad
            if (!int.TryParse(txtCantidad.Text, out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("La cantidad debe ser un número entero mayor a cero.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar precio
            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio <= 0)
            {
                MessageBox.Show("El precio unitario debe ser mayor a cero.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal subtotal = cantidad * precio;

            listaVentas.Add(new Venta
            {
                Producto = txtProducto.Text.Trim(),
                Cantidad = cantidad,
                PrecioUnitario = precio,
                Subtotal = subtotal
            });

            ActualizarGrid();
            CalcularTotales();
            LimpiarCampos();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            CalcularTotales();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea limpiar todos los registros?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                listaVentas.Clear();
                dgvVentas.Rows.Clear();
                txtValorVenta.Text = "";
                txtIGV.Text = "";
                txtTotal.Text = "";
                LimpiarCampos();
            }
        }

        private void ActualizarGrid()
        {
            dgvVentas.Rows.Clear();
            foreach (var v in listaVentas)
                dgvVentas.Rows.Add(v.Producto, v.Cantidad, v.PrecioUnitario, v.Subtotal);
        }

        private void CalcularTotales()
        {
            decimal total = 0;
            foreach (var v in listaVentas)
                total += v.Subtotal;

            decimal valorVenta = total / 1.18m;
            decimal igv = total - valorVenta;

            txtValorVenta.Text = valorVenta.ToString("F2");
            txtIGV.Text = igv.ToString("F2");
            txtTotal.Text = total.ToString("F2");
        }

        private void LimpiarCampos()
        {
            txtProducto.Text = "";
            txtCantidad.Text = "";
            txtPrecio.Text = "";
            txtProducto.Focus();
        }
    }
}

