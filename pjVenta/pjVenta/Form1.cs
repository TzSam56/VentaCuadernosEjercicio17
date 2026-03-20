using System.Globalization;

namespace pjVenta
{
    public partial class Form1 : Form
    {
        int num = 0;
        CultureInfo cultura = new CultureInfo("es-MX");
        public Form1()
        {
            InitializeComponent();
            CargarProductos();
        }
        private void CargarProductos()
        {
            cboProducto.Items.Add("Cuadernos Lyconsa");
            cboProducto.Items.Add("Cuadernos Justus");
            cboProducto.Items.Add("Cuadernos StanFord");
            cboProducto.Items.Add("Cuadernos David");
            cboProducto.Items.Add("Cuadernos College");
            cboProducto.Items.Add("Cuadernos Alpha");
            cboProducto.SelectedIndex = -1;

        }
        private int ObtenerIndiceProducto()
        {
            return cboProducto.SelectedIndex;
        }
        private String ObtenerDescripcionProducto()
        {
            return cboProducto.SelectedItem?.ToString() ?? "";
        }
        private int ObtenerCantidad()
        {
            return int.Parse(txtCantidad.Text);
        }
        private double AsignarPrecio(int indiceProducto)
        {
            switch (indiceProducto)
            {
                case 0: return 1.50;
                case 1: return 1.90;
                case 2: return 3.50;
                case 3: return 2.50;
                case 4: return 3.00;
                case 5: return 4.50;
                default: return 0;
            }
        }
        private double CalcularSubtotal(double precio, int cantidad)
        {
            return precio * cantidad;
        }
        private String ValidarDatos()
        {
            if (cboProducto.SelectedIndex == -1)
            {
                cboProducto.Focus();
                return "Descripcion del Producto";
            }
            if (string.IsNullOrEmpty(txtCantidad.Text) || !int.TryParse(txtCantidad.Text, out int cantidad) || cantidad < 1)
            {
                txtCantidad.Clear();
                txtCantidad.Focus();
                return "Cantidad comprada";
            }
            return "";
        }
        private void LimpiarControlesEntrada()
        {
            cboProducto.SelectedIndex = -1;
            txtCantidad.Clear();
            cboProducto.Focus();
        }
        private void ImprimirListas(double precio, double subtotal)
        {
            num++;
            listBox1.Items.Add(num.ToString());
            listBox2.Items.Add(ObtenerDescripcionProducto());
            listBox3.Items.Add(precio.ToString("C2", cultura));
            listBox4.Items.Add(ObtenerCantidad().ToString());
            listBox5.Items.Add(subtotal.ToString("C2", cultura));
            CalcularTotales();
        }
        private void CalcularTotales()
        {
            double subtotalAcumulado = 0;
            int cantidadItems = listBox5.Items.Count;
            //inicio de estructura for --------------------------------------------------------------------------------------
            for (int i = 0; i < cantidadItems; i++)
            {
                string valor = listBox5.Items[i].ToString().Replace("$", "").Replace(",", "");
                subtotalAcumulado += double.Parse(valor, cultura);
            }
            double descuento = subtotalAcumulado * 0.10;
            double neto = subtotalAcumulado - descuento;
            lblSubtotal.Text = subtotalAcumulado.ToString("C2", cultura);
            lblDescuento.Text = descuento.ToString("C2", cultura);
            lblNeto.Text = neto.ToString("C2", cultura);
        }
        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void listBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void lblSubtotal_Click(object sender, EventArgs e)
        {

        }

        private void btnComprar_Click(object sender, EventArgs e)
        {
            string error = ValidarDatos();
            if (string.IsNullOrEmpty(error))
            {
                int indice = ObtenerIndiceProducto();
                int cantidad = ObtenerCantidad();
                double precio = AsignarPrecio(indice);
                double subtotal = CalcularSubtotal(precio, cantidad);
                ImprimirListas(precio, subtotal);
                LimpiarControlesEntrada();
            }
            else
            {
                MessageBox.Show($"Error en {error}", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarControlesEntrada();
            listBox1.Items.Clear();
            listBox2.Items.Clear();
            listBox3.Items.Clear();
            listBox4.Items.Clear();
            listBox5.Items.Clear();
            lblSubtotal.Clear();
            lblDescuento.Clear();
            lblNeto.Clear();
            num = 0;

        }

        private void lblNeto_Click(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Estas seguro de salir?", "Sistema de Ventas",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
