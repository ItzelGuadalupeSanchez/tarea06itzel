using System;

using System.Windows.Forms;



namespace MaquinaExpendedoraGUI
{
    public partial class Form1 : Form
    {
        Producto[] productos;

        public Form1()
        {
            InitializeComponent();
            CrearProductos();
            CargarComboBox();
            ActualizarVitrina();
        }

        private void CrearProductos()
        {
            productos = new Producto[5];

            productos[0] = new Producto("Sabritas", 18.50m, 10);
            productos[1] = new Producto("Coca-Cola", 22.00m, 8);
            productos[2] = new Producto("Galletas", 15.00m, 12);
            productos[3] = new Producto("Agua", 12.50m, 15);
            productos[4] = new Producto("Chocolate", 20.00m, 6);
        }

        private void CargarComboBox()
        {
            cmbProductos.Items.Clear();

            foreach (Producto producto in productos)
            {
                cmbProductos.Items.Add(producto);
            }

            cmbProductos.SelectedIndex = 0;
        }

        private void ActualizarVitrina()
        {
            lstVitrina.Items.Clear();

            foreach (Producto producto in productos)
            {
                lstVitrina.Items.Add(
                    producto.Nombre +
                    " | Precio: $" +
                    producto.Precio +
                    " | Stock: " +
                    producto.Existencia
                );
            }
        }

        private void btnComprar_Click(object sender, EventArgs e)
        {
            try
            {
                Producto productoSeleccionado = (Producto)cmbProductos.SelectedItem;
                int cantidad = Convert.ToInt32(nudCantidad.Value);

                decimal total = productoSeleccionado.Comprar(cantidad);

                MessageBox.Show(
                    "Compra realizada correctamente\n\n" +
                    "Producto: " + productoSeleccionado.Nombre +
                    "\nCantidad: " + cantidad +
                    "\nTotal a pagar: $" + total,
                    "Compra exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                ActualizarVitrina();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void lstVitrina_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }
    }

}
