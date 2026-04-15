using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class UC_Servicios : UserControl
    {
        Servicio servicioSeleccionado;

        public UC_Servicios()
        {
            InitializeComponent();

            if (dgvServicios != null)
            {
                dgvServicios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvServicios.MultiSelect = false;
                dgvServicios.SelectionChanged += dgvServicios_SelectionChanged;
            }

            CargarServicios();
        }

        private void btnAgregar_Click_1(object sender, EventArgs e)
        {
            decimal precio;

            if (!decimal.TryParse(txtPrecio.Text, out precio))
            {
                MessageBox.Show("Ingrese un precio válido");
                return;
            }

            Servicio s = new Servicio()
            {
                Nombre = txtNombre.Text,
                Precio = precio
            };

            Datos.listaServicios.Add(s);
            CargarServicios();

            txtNombre.Text = string.Empty;
            txtPrecio.Text = string.Empty;
        }

        private void CargarServicios()
        {
            dgvServicios.DataSource = null;
            dgvServicios.AutoGenerateColumns = true;
            dgvServicios.DataSource = Datos.listaServicios;
            dgvServicios.Refresh();

            if (dgvServicios.Rows.Count > 0)
                dgvServicios.ClearSelection();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Servicio toRemove = null;

            if (dgvServicios != null && dgvServicios.CurrentRow != null)
            {
                toRemove = dgvServicios.CurrentRow.DataBoundItem as Servicio;
            }

            if (toRemove == null)
            {
                toRemove = servicioSeleccionado;
            }

            if (toRemove != null)
            {
                var res = MessageBox.Show($"¿Eliminar servicio '{toRemove.Nombre}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (res == DialogResult.Yes)
                {
                    Datos.listaServicios.Remove(toRemove);
                    CargarServicios();
                    servicioSeleccionado = null;
                    txtNombre.Text = string.Empty;
                    txtPrecio.Text = string.Empty;
                }
            }
            else
            {
                MessageBox.Show("Seleccione un servicio para eliminar.");
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Servicio toEdit = null;

            if (dgvServicios != null && dgvServicios.CurrentRow != null)
            {
                toEdit = dgvServicios.CurrentRow.DataBoundItem as Servicio;
            }

            if (toEdit == null)
                toEdit = servicioSeleccionado;

            if (toEdit != null)
            {
                decimal precio;

                if (!decimal.TryParse(txtPrecio.Text, out precio))
                {
                    MessageBox.Show("Ingrese un precio válido");
                    return;
                }

                toEdit.Nombre = txtNombre.Text;
                toEdit.Precio = precio;

                CargarServicios();
                servicioSeleccionado = toEdit;
            }
            else
            {
                MessageBox.Show("Seleccione un servicio para editar.");
            }
        }

        private void dgvServicios_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvServicios.CurrentRow == null)
            {
                servicioSeleccionado = null;
                return;
            }

            var item = dgvServicios.CurrentRow.DataBoundItem as Servicio;
            servicioSeleccionado = item;

            if (servicioSeleccionado != null)
            {
                txtNombre.Text = servicioSeleccionado.Nombre;
                txtPrecio.Text = servicioSeleccionado.Precio.ToString();
            }
        }
    }
}