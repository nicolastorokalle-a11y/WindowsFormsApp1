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
    public partial class UC_Consultas : UserControl
    {
        private void Mostrar(List<Adquisicion> lista)
        {
            dgvConsultas.AutoGenerateColumns = false;
            dgvConsultas.Columns.Clear();

            dgvConsultas.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Cliente",
                DataPropertyName = "NombreCliente"
            });

            dgvConsultas.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Servicio",
                DataPropertyName = "NombreServicio"
            });

            dgvConsultas.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Estado",
                DataPropertyName = "Estado"
            });

            dgvConsultas.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Sede",
                DataPropertyName = "Sede"
            });

            dgvConsultas.DataSource = null;
            dgvConsultas.DataSource = lista;
        }
        public UC_Consultas()
        {
            InitializeComponent();
            comboFiltro.Items.Add("Todos");
            comboFiltro.Items.Add("Bello");
            comboFiltro.Items.Add("Itagüí");
            comboFiltro.Items.Add("Envigado");
            comboFiltro.Items.Add("Finalizados");
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            List<Adquisicion> resultado = new List<Adquisicion>();

            if (comboFiltro.Text == "Todos")
            {
                resultado.AddRange(Datos.adquisicionesBello);
                resultado.AddRange(Datos.adquisicionesItagui);
                resultado.AddRange(Datos.adquisicionesEnvigado);
            }

            else if (comboFiltro.Text == "Bello")
                resultado.AddRange(Datos.adquisicionesBello);

            else if (comboFiltro.Text == "Itagüí")
                resultado.AddRange(Datos.adquisicionesItagui);

            else if (comboFiltro.Text == "Envigado")
                resultado.AddRange(Datos.adquisicionesEnvigado);

            else if (comboFiltro.Text == "Finalizados")
            {
                var todas = new List<Adquisicion>();
                todas.AddRange(Datos.adquisicionesBello);
                todas.AddRange(Datos.adquisicionesItagui);
                todas.AddRange(Datos.adquisicionesEnvigado);

                foreach (var a in todas)
                {
                    if (a.Estado == "Finalizado")
                        resultado.Add(a);
                }
            }

            Mostrar(resultado);
        }
    }
}
