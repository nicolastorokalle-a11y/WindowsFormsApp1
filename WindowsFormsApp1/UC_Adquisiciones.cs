using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class UC_Adquisiciones : UserControl
    {
        public UC_Adquisiciones()
        {
            InitializeComponent();

            comboSede.Items.Add("Bello");
            comboSede.Items.Add("Itagüí");
            comboSede.Items.Add("Envigado");

            comboServicios.DataSource = Datos.listaServicios;
            comboServicios.DisplayMember = "Nombre";

            comboEstado.Items.Add("Pendiente");
            comboEstado.Items.Add("En proceso");
            comboEstado.Items.Add("Finalizado");

            dgvAdquisiciones.Dock = DockStyle.Fill;
            dgvAdquisiciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            MostrarTodo();
        }

        private void MostrarTodo()
        {
            List<Adquisicion> todas = new List<Adquisicion>();

            todas.AddRange(Datos.adquisicionesBello);
            todas.AddRange(Datos.adquisicionesItagui);
            todas.AddRange(Datos.adquisicionesEnvigado);

            dgvAdquisiciones.AutoGenerateColumns = false;
            dgvAdquisiciones.Columns.Clear();

            dgvAdquisiciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Cliente",
                DataPropertyName = "NombreCliente"
            });

            dgvAdquisiciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Servicio",
                DataPropertyName = "NombreServicio"
            });

            dgvAdquisiciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Estado",
                DataPropertyName = "Estado"
            });

            dgvAdquisiciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Sede",
                DataPropertyName = "Sede"
            });

            dgvAdquisiciones.DataSource = null;
            dgvAdquisiciones.DataSource = todas;
        }

        private void comboSede_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboClientes.DataSource = null;

            if (comboSede.Text == "Bello")
                comboClientes.DataSource = Datos.clientesBello;
            else if (comboSede.Text == "Itagüí")
                comboClientes.DataSource = Datos.clientesItagui;
            else if (comboSede.Text == "Envigado")
                comboClientes.DataSource = Datos.clientesEnvigado;

            comboClientes.DisplayMember = "Nombre";
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (comboClientes.SelectedItem == null || comboServicios.SelectedItem == null || comboSede.Text == "")
            {
                MessageBox.Show("Complete todos los campos");
                return;
            }

            Adquisicion nueva = new Adquisicion()
            {
                Cliente = (Cliente)comboClientes.SelectedItem,
                Servicio = (Servicio)comboServicios.SelectedItem,
                Estado = comboEstado.Text,
                Sede = comboSede.Text
            };

            if (comboSede.Text == "Bello")
                Datos.adquisicionesBello.Add(nueva);
            else if (comboSede.Text == "Itagüí")
                Datos.adquisicionesItagui.Add(nueva);
            else if (comboSede.Text == "Envigado")
                Datos.adquisicionesEnvigado.Add(nueva);

            MostrarTodo();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvAdquisiciones.CurrentRow == null) return;

            var a = dgvAdquisiciones.CurrentRow.DataBoundItem as Adquisicion;
            if (a == null) return;

            if (a.Sede == "Bello")
                Datos.adquisicionesBello.Remove(a);
            else if (a.Sede == "Itagüí")
                Datos.adquisicionesItagui.Remove(a);
            else if (a.Sede == "Envigado")
                Datos.adquisicionesEnvigado.Remove(a);

            MostrarTodo();
        }

        private void btnCambiarEstado_Click(object sender, EventArgs e)
        {
            if (dgvAdquisiciones.CurrentRow == null) return;

            var a = dgvAdquisiciones.CurrentRow.DataBoundItem as Adquisicion;
            if (a == null) return;

            a.Estado = "Finalizado";

            MostrarTodo();
        }

        private void comboEstado_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboServicios_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}