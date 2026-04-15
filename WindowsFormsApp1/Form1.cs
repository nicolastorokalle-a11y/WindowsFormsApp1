using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private DataGridView dataGridViewClientes;

        public Form1()
        {
            InitializeComponent();

            dataGridViewClientes = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = true
            };
        }

        private void button1_Click(object sender, EventArgs e)
        {
            panelContenido.Controls.Clear();
            UC_CLIENTES uc = new UC_CLIENTES();
            uc.Dock = DockStyle.Fill;
            panelContenido.Controls.Add(uc);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            panelContenido.Controls.Clear();
            UC_Servicios uc = new UC_Servicios();
            uc.Dock = DockStyle.Fill;
            panelContenido.Controls.Add(uc);
        }

        private void btnAdquisiciones_Click(object sender, EventArgs e)
        {
            panelContenido.Controls.Clear();
            UC_Adquisiciones uc = new UC_Adquisiciones();
            uc.Dock = DockStyle.Fill;
            panelContenido.Controls.Add(uc);
        }

        private void btnVerTodosClientes_Click(object sender, EventArgs e)
        {
            var todos = new List<Cliente>();

            todos.AddRange(Datos.clientesBello);
            todos.AddRange(Datos.clientesItagui);
            todos.AddRange(Datos.clientesEnvigado);

            panelContenido.Controls.Clear();
            panelContenido.Controls.Add(dataGridViewClientes);

            dataGridViewClientes.DataSource = new BindingList<Cliente>(todos);
        }

        private void btnAdquisiciones_Click_1(object sender, EventArgs e)
        {
            panelContenido.Controls.Clear();
            UC_Adquisiciones uc = new UC_Adquisiciones();
            uc.Dock = DockStyle.Fill;
            panelContenido.Controls.Add(uc);

        }

        private void button2_Click_1(object sender, EventArgs e)
        {

            panelContenido.Controls.Clear();
            UC_Consultas uc = new UC_Consultas();
            uc.Dock = DockStyle.Fill;
            panelContenido.Controls.Add(uc);
        }
    }
}