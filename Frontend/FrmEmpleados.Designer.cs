namespace PuntoDeVentaProyFinal
{
    partial class FrmEmpleados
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

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.gbEmpleados = new System.Windows.Forms.GroupBox();
            this.btnEditarE = new System.Windows.Forms.Button();
            this.btnEliminarE = new System.Windows.Forms.Button();
            this.btnLimpiarE = new System.Windows.Forms.Button();
            this.btnAgregarE = new System.Windows.Forms.Button();
            this.txtNombreE = new System.Windows.Forms.TextBox();
            this.txtPuestoE = new System.Windows.Forms.TextBox();
            this.txtSueldoE = new System.Windows.Forms.TextBox();
            this.txtIDE = new System.Windows.Forms.TextBox();
            this.lbPuestoE = new System.Windows.Forms.Label();
            this.lbSueldoE = new System.Windows.Forms.Label();
            this.lbNombreE = new System.Windows.Forms.Label();
            this.lbIDEmpleado = new System.Windows.Forms.Label();
            this.dgvEmpleados = new System.Windows.Forms.DataGridView();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Puesto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Sueldo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.btnRegresar = new System.Windows.Forms.Button();
            this.gbEmpleados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmpleados)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Tai Le", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(313, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(213, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Gestion De Empleados ";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // gbEmpleados
            // 
            this.gbEmpleados.Controls.Add(this.btnEditarE);
            this.gbEmpleados.Controls.Add(this.btnEliminarE);
            this.gbEmpleados.Controls.Add(this.btnLimpiarE);
            this.gbEmpleados.Controls.Add(this.btnAgregarE);
            this.gbEmpleados.Controls.Add(this.txtNombreE);
            this.gbEmpleados.Controls.Add(this.txtPuestoE);
            this.gbEmpleados.Controls.Add(this.txtSueldoE);
            this.gbEmpleados.Controls.Add(this.txtIDE);
            this.gbEmpleados.Controls.Add(this.lbPuestoE);
            this.gbEmpleados.Controls.Add(this.lbSueldoE);
            this.gbEmpleados.Controls.Add(this.lbNombreE);
            this.gbEmpleados.Controls.Add(this.lbIDEmpleado);
            this.gbEmpleados.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbEmpleados.Location = new System.Drawing.Point(31, 65);
            this.gbEmpleados.Name = "gbEmpleados";
            this.gbEmpleados.Size = new System.Drawing.Size(432, 459);
            this.gbEmpleados.TabIndex = 1;
            this.gbEmpleados.TabStop = false;
            this.gbEmpleados.Text = "Datos Del Empleado";
            this.gbEmpleados.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // btnEditarE
            // 
            this.btnEditarE.Location = new System.Drawing.Point(154, 354);
            this.btnEditarE.Name = "btnEditarE";
            this.btnEditarE.Size = new System.Drawing.Size(92, 29);
            this.btnEditarE.TabIndex = 11;
            this.btnEditarE.Text = "Editar";
            this.btnEditarE.UseVisualStyleBackColor = true;
            this.btnEditarE.Click += new System.EventHandler(this.btnEditarE_Click);
            // 
            // btnEliminarE
            // 
            this.btnEliminarE.Location = new System.Drawing.Point(269, 354);
            this.btnEliminarE.Name = "btnEliminarE";
            this.btnEliminarE.Size = new System.Drawing.Size(92, 29);
            this.btnEliminarE.TabIndex = 10;
            this.btnEliminarE.Text = "Eliminar";
            this.btnEliminarE.UseVisualStyleBackColor = true;
            this.btnEliminarE.Click += new System.EventHandler(this.btnEliminarE_Click);
            // 
            // btnLimpiarE
            // 
            this.btnLimpiarE.Location = new System.Drawing.Point(154, 273);
            this.btnLimpiarE.Name = "btnLimpiarE";
            this.btnLimpiarE.Size = new System.Drawing.Size(92, 29);
            this.btnLimpiarE.TabIndex = 9;
            this.btnLimpiarE.Text = "Limpiar";
            this.btnLimpiarE.UseVisualStyleBackColor = true;
            this.btnLimpiarE.Click += new System.EventHandler(this.btnLimpiarE_Click);
            // 
            // btnAgregarE
            // 
            this.btnAgregarE.Location = new System.Drawing.Point(28, 354);
            this.btnAgregarE.Name = "btnAgregarE";
            this.btnAgregarE.Size = new System.Drawing.Size(92, 29);
            this.btnAgregarE.TabIndex = 8;
            this.btnAgregarE.Text = "Agregar";
            this.btnAgregarE.UseVisualStyleBackColor = true;
            this.btnAgregarE.Click += new System.EventHandler(this.btnAgregarE_Click);
            // 
            // txtNombreE
            // 
            this.txtNombreE.Location = new System.Drawing.Point(128, 112);
            this.txtNombreE.Name = "txtNombreE";
            this.txtNombreE.Size = new System.Drawing.Size(161, 28);
            this.txtNombreE.TabIndex = 7;
            this.txtNombreE.TextChanged += new System.EventHandler(this.txtNombreE_TextChanged);
            // 
            // txtPuestoE
            // 
            this.txtPuestoE.Location = new System.Drawing.Point(128, 161);
            this.txtPuestoE.Name = "txtPuestoE";
            this.txtPuestoE.Size = new System.Drawing.Size(161, 28);
            this.txtPuestoE.TabIndex = 6;
            this.txtPuestoE.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // txtSueldoE
            // 
            this.txtSueldoE.Location = new System.Drawing.Point(128, 215);
            this.txtSueldoE.Name = "txtSueldoE";
            this.txtSueldoE.Size = new System.Drawing.Size(161, 28);
            this.txtSueldoE.TabIndex = 5;
            // 
            // txtIDE
            // 
            this.txtIDE.Location = new System.Drawing.Point(128, 58);
            this.txtIDE.Name = "txtIDE";
            this.txtIDE.Size = new System.Drawing.Size(161, 28);
            this.txtIDE.TabIndex = 4;
            this.txtIDE.TextChanged += new System.EventHandler(this.txtIDE_TextChanged);
            // 
            // lbPuestoE
            // 
            this.lbPuestoE.AutoSize = true;
            this.lbPuestoE.Location = new System.Drawing.Point(27, 168);
            this.lbPuestoE.Name = "lbPuestoE";
            this.lbPuestoE.Size = new System.Drawing.Size(66, 21);
            this.lbPuestoE.TabIndex = 3;
            this.lbPuestoE.Text = "Puesto:";
            // 
            // lbSueldoE
            // 
            this.lbSueldoE.AutoSize = true;
            this.lbSueldoE.Location = new System.Drawing.Point(26, 222);
            this.lbSueldoE.Name = "lbSueldoE";
            this.lbSueldoE.Size = new System.Drawing.Size(67, 21);
            this.lbSueldoE.TabIndex = 2;
            this.lbSueldoE.Text = "Sueldo:";
            this.lbSueldoE.Click += new System.EventHandler(this.label4_Click);
            // 
            // lbNombreE
            // 
            this.lbNombreE.AutoSize = true;
            this.lbNombreE.Location = new System.Drawing.Point(26, 115);
            this.lbNombreE.Name = "lbNombreE";
            this.lbNombreE.Size = new System.Drawing.Size(77, 21);
            this.lbNombreE.TabIndex = 1;
            this.lbNombreE.Text = "Nombre:";
            // 
            // lbIDEmpleado
            // 
            this.lbIDEmpleado.AutoSize = true;
            this.lbIDEmpleado.Location = new System.Drawing.Point(26, 58);
            this.lbIDEmpleado.Name = "lbIDEmpleado";
            this.lbIDEmpleado.Size = new System.Drawing.Size(31, 21);
            this.lbIDEmpleado.TabIndex = 0;
            this.lbIDEmpleado.Text = "ID:";
            // 
            // dgvEmpleados
            // 
            this.dgvEmpleados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEmpleados.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.Nombre,
            this.Puesto,
            this.Sueldo});
            this.dgvEmpleados.Location = new System.Drawing.Point(510, 226);
            this.dgvEmpleados.Name = "dgvEmpleados";
            this.dgvEmpleados.Size = new System.Drawing.Size(438, 126);
            this.dgvEmpleados.TabIndex = 2;
            this.dgvEmpleados.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEmpleados_CellClick);
            this.dgvEmpleados.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEmpleados_CellContentClick);
            // 
            // ID
            // 
            this.ID.HeaderText = "ID";
            this.ID.Name = "ID";
            // 
            // Nombre
            // 
            this.Nombre.HeaderText = "Nombre";
            this.Nombre.Name = "Nombre";
            // 
            // Puesto
            // 
            this.Puesto.HeaderText = "Puesto";
            this.Puesto.Name = "Puesto";
            // 
            // Sueldo
            // 
            this.Sueldo.HeaderText = "Sueldo";
            this.Sueldo.Name = "Sueldo";
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Location = new System.Drawing.Point(824, 37);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(46, 13);
            this.lblUsuario.TabIndex = 3;
            this.lblUsuario.Text = "Usuario:";
            // 
            // btnRegresar
            // 
            this.btnRegresar.Location = new System.Drawing.Point(909, 453);
            this.btnRegresar.Name = "btnRegresar";
            this.btnRegresar.Size = new System.Drawing.Size(75, 23);
            this.btnRegresar.TabIndex = 4;
            this.btnRegresar.Text = "Regresar";
            this.btnRegresar.UseVisualStyleBackColor = true;
            this.btnRegresar.Click += new System.EventHandler(this.btnRegresar_Click);
            // 
            // FrmEmpleados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MintCream;
            this.ClientSize = new System.Drawing.Size(981, 573);
            this.Controls.Add(this.btnRegresar);
            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.dgvEmpleados);
            this.Controls.Add(this.gbEmpleados);
            this.Controls.Add(this.label1);
            this.Name = "FrmEmpleados";
            this.Text = "Empleados";
            this.Load += new System.EventHandler(this.FrmEmpleados_Load);
            this.gbEmpleados.ResumeLayout(false);
            this.gbEmpleados.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmpleados)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gbEmpleados;
        private System.Windows.Forms.Label lbPuestoE;
        private System.Windows.Forms.Label lbSueldoE;
        private System.Windows.Forms.Label lbNombreE;
        private System.Windows.Forms.Label lbIDEmpleado;
        private System.Windows.Forms.TextBox txtNombreE;
        private System.Windows.Forms.TextBox txtPuestoE;
        private System.Windows.Forms.TextBox txtSueldoE;
        private System.Windows.Forms.TextBox txtIDE;
        private System.Windows.Forms.Button btnEditarE;
        private System.Windows.Forms.Button btnEliminarE;
        private System.Windows.Forms.Button btnLimpiarE;
        private System.Windows.Forms.Button btnAgregarE;
        private System.Windows.Forms.DataGridView dgvEmpleados;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn Puesto;
        private System.Windows.Forms.DataGridViewTextBoxColumn Sueldo;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Button btnRegresar;
    }
}

