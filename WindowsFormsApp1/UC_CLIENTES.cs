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
    public partial class UC_CLIENTES : UserControl
    {
      

        public UC_CLIENTES()
        {
            InitializeComponent();

            dataGridView1.DataSource = Datos.clientesBello;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var nombre = txtNombre.Text ?? string.Empty;
            var sede = comboSede.SelectedItem != null ? comboSede.SelectedItem.ToString() : string.Empty;

            var c = new Cliente { Nombre = nombre, Sede = sede };
            if (sede == "Bello")
                Datos.clientesBello.Add(c);
            else if (sede == "Itagüí")
                Datos.clientesItagui.Add(c);
            else if (sede == "Envigado")
                Datos.clientesEnvigado.Add(c);


            txtNombre.Text = string.Empty;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                var cliente = dataGridView1.CurrentRow.DataBoundItem as Cliente;
                if (cliente != null)
                    if (cliente.Sede == "Bello")
                        Datos.clientesBello.Remove(cliente);
                    else if (cliente.Sede == "Itagüí")
                        Datos.clientesItagui.Remove(cliente);
                    else if (cliente.Sede == "Envigado")
                        Datos.clientesEnvigado.Remove(cliente);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
