namespace WindowsFormsApp1
{
    partial class UC_Adquisiciones
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvAdquisiciones = new System.Windows.Forms.DataGridView();
            this.comboSede = new System.Windows.Forms.ComboBox();
            this.comboClientes = new System.Windows.Forms.ComboBox();
            this.comboServicios = new System.Windows.Forms.ComboBox();
            this.comboEstado = new System.Windows.Forms.ComboBox();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnCambiarEstado = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdquisiciones)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvAdquisiciones
            // 
            this.dgvAdquisiciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAdquisiciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAdquisiciones.Location = new System.Drawing.Point(0, 0);
            this.dgvAdquisiciones.Name = "dgvAdquisiciones";
            this.dgvAdquisiciones.Size = new System.Drawing.Size(150, 150);
            this.dgvAdquisiciones.TabIndex = 0;
            // 
            // comboSede
            // 
            this.comboSede.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.comboSede.FormattingEnabled = true;
            this.comboSede.Location = new System.Drawing.Point(0, 129);
            this.comboSede.Name = "comboSede";
            this.comboSede.Size = new System.Drawing.Size(150, 21);
            this.comboSede.TabIndex = 1;
            this.comboSede.SelectedIndexChanged += new System.EventHandler(this.comboSede_SelectedIndexChanged);
            // 
            // comboClientes
            // 
            this.comboClientes.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.comboClientes.FormattingEnabled = true;
            this.comboClientes.Location = new System.Drawing.Point(0, 108);
            this.comboClientes.Name = "comboClientes";
            this.comboClientes.Size = new System.Drawing.Size(150, 21);
            this.comboClientes.TabIndex = 2;
            // 
            // comboServicios
            // 
            this.comboServicios.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.comboServicios.FormattingEnabled = true;
            this.comboServicios.Location = new System.Drawing.Point(0, 87);
            this.comboServicios.Name = "comboServicios";
            this.comboServicios.Size = new System.Drawing.Size(150, 21);
            this.comboServicios.TabIndex = 3;
            this.comboServicios.SelectedIndexChanged += new System.EventHandler(this.comboServicios_SelectedIndexChanged);
            // 
            // comboEstado
            // 
            this.comboEstado.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.comboEstado.FormattingEnabled = true;
            this.comboEstado.Location = new System.Drawing.Point(0, 66);
            this.comboEstado.Name = "comboEstado";
            this.comboEstado.Size = new System.Drawing.Size(150, 21);
            this.comboEstado.TabIndex = 4;
            this.comboEstado.SelectedIndexChanged += new System.EventHandler(this.comboEstado_SelectedIndexChanged);
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.BackColor = System.Drawing.Color.Lime;
            this.btnRegistrar.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnRegistrar.Location = new System.Drawing.Point(88, 0);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(62, 66);
            this.btnRegistrar.TabIndex = 5;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.UseVisualStyleBackColor = false;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.Red;
            this.btnEliminar.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnEliminar.Location = new System.Drawing.Point(26, 0);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(62, 66);
            this.btnEliminar.TabIndex = 6;
            this.btnEliminar.Text = "Borrar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnCambiarEstado
            // 
            this.btnCambiarEstado.BackColor = System.Drawing.Color.Yellow;
            this.btnCambiarEstado.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnCambiarEstado.Location = new System.Drawing.Point(-36, 0);
            this.btnCambiarEstado.Name = "btnCambiarEstado";
            this.btnCambiarEstado.Size = new System.Drawing.Size(62, 66);
            this.btnCambiarEstado.TabIndex = 7;
            this.btnCambiarEstado.Text = "Editar";
            this.btnCambiarEstado.UseVisualStyleBackColor = false;
            this.btnCambiarEstado.Click += new System.EventHandler(this.btnCambiarEstado_Click);
            // 
            // UC_Adquisiciones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnCambiarEstado);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.comboEstado);
            this.Controls.Add(this.comboServicios);
            this.Controls.Add(this.comboClientes);
            this.Controls.Add(this.comboSede);
            this.Controls.Add(this.dgvAdquisiciones);
            this.Name = "UC_Adquisiciones";
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdquisiciones)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvAdquisiciones;
        private System.Windows.Forms.ComboBox comboSede;
        private System.Windows.Forms.ComboBox comboClientes;
        private System.Windows.Forms.ComboBox comboServicios;
        private System.Windows.Forms.ComboBox comboEstado;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnCambiarEstado;
    }
}
