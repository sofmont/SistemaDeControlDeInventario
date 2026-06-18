using Newtonsoft.Json;
using System.IO;
using SistemaDeControlDeInventario.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaDeControlDeInventario
{
    public partial class FrmPrincipal : Form
    {
        List<Producto> productos = new List<Producto>();

        private string archivo = "productos.json";
        public FrmPrincipal()
        {
            InitializeComponent();
            CargarDatos();
        }
        private void GuardarDatos()
        {
            string json = JsonConvert.SerializeObject(productos, Newtonsoft.Json.Formatting.Indented);
            File.WriteAllText(archivo, json);
        }
        private void CargarDatos()
        {
            if (File.Exists(archivo))
            {
                string json = File.ReadAllText(archivo);

                productos = JsonConvert.DeserializeObject<List<Producto>>(json);

                if (productos == null)
                    productos = new List<Producto>();
            }

            ActualizarGrid();
        }
        private void ActualizarGrid()
        {
            dgvProductos.DataSource = null;
            dgvProductos.DataSource = productos;
        }
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            double precio;
            int cantidad;

            if (!double.TryParse(txtPrecio.Text, out precio))
            {
                MessageBox.Show("Precio inválido.");
                return;
            }

            if (!int.TryParse(txtCantidad.Text, out cantidad))
            {
                MessageBox.Show("Cantidad inválida.");
                return;
            }

            Producto producto = new Producto(
                txtNombre.Text,
                precio,
                cantidad);

            productos.Add(producto);

            GuardarDatos();

            ActualizarGrid();

            txtNombre.Clear();
            txtPrecio.Clear();
            txtCantidad.Clear();
        }
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto.");
                return;
            }

            int indice = dgvProductos.CurrentRow.Index;

            if (indice < 0 || indice >= productos.Count)
            {
                MessageBox.Show("Seleccione un producto válido.");
                return;
            }

            productos.RemoveAt(indice);

            GuardarDatos();

            ActualizarGrid();
        }
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto.");
                return;
            }

            int indice = dgvProductos.CurrentRow.Index;

            if (indice < 0 || indice >= productos.Count)
            {
                MessageBox.Show("Seleccione un producto válido.");
                return;
            }

            double precio;
            int cantidad;

            if (!double.TryParse(txtPrecio.Text, out precio))
            {
                MessageBox.Show("Precio inválido.");
                return;
            }

            if (!int.TryParse(txtCantidad.Text, out cantidad))
            {
                MessageBox.Show("Cantidad inválida.");
                return;
            }

            productos[indice].Nombre = txtNombre.Text;
            productos[indice].Precio = precio;
            productos[indice].Cantidad = cantidad;

            GuardarDatos();

            ActualizarGrid();
        }
        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            txtNombre.Text = dgvProductos.Rows[e.RowIndex].Cells["Nombre"].Value?.ToString();
            txtPrecio.Text = dgvProductos.Rows[e.RowIndex].Cells["Precio"].Value?.ToString();
            txtCantidad.Text = dgvProductos.Rows[e.RowIndex].Cells["Cantidad"].Value?.ToString();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.Trim().ToLower();

            var resultado = productos.Where(p =>
                p.Nombre.ToLower().Contains(filtro) ||
                p.Precio.ToString().Contains(filtro) ||
                p.Cantidad.ToString().Contains(filtro)
            ).ToList();

            dgvProductos.DataSource = null;
            dgvProductos.DataSource = resultado;
        }
    }
}
