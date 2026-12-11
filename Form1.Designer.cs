namespace UniversidadApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvEstudiante = new DataGridView();
            btnCargar = new Button();
            lblApellido = new Label();
            lblNombre = new Label();
            lblCorreo = new Label();
            txtApellido = new TextBox();
            txtNombre = new TextBox();
            txtCorreo = new TextBox();
            btnAgregar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEstudiante).BeginInit();
            SuspendLayout();
            // 
            // dgvEstudiante
            // 
            dgvEstudiante.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEstudiante.Location = new Point(332, 22);
            dgvEstudiante.Name = "dgvEstudiante";
            dgvEstudiante.Size = new Size(444, 331);
            dgvEstudiante.TabIndex = 0;
            // 
            // btnCargar
            // 
            btnCargar.Location = new Point(67, 12);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(139, 23);
            btnCargar.TabIndex = 1;
            btnCargar.Text = "Cargar Estudiante";
            btnCargar.UseVisualStyleBackColor = true;
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(10, 92);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(51, 15);
            lblApellido.TabIndex = 2;
            lblApellido.Text = "Apellido";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(10, 126);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(54, 15);
            lblNombre.TabIndex = 3;
            lblNombre.Text = "Nombre ";
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(10, 162);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(43, 15);
            lblCorreo.TabIndex = 4;
            lblCorreo.Text = "Correo";
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(67, 84);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(185, 23);
            txtApellido.TabIndex = 5;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(67, 118);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(185, 23);
            txtNombre.TabIndex = 6;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(67, 162);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(185, 23);
            txtCorreo.TabIndex = 7;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(85, 207);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 23);
            btnAgregar.TabIndex = 8;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 404);
            Controls.Add(btnAgregar);
            Controls.Add(txtCorreo);
            Controls.Add(txtNombre);
            Controls.Add(txtApellido);
            Controls.Add(lblCorreo);
            Controls.Add(lblNombre);
            Controls.Add(lblApellido);
            Controls.Add(btnCargar);
            Controls.Add(dgvEstudiante);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEstudiante).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvEstudiante;
        private Button btnCargar;
        private Label lblApellido;
        private Label lblNombre;
        private Label lblCorreo;
        private TextBox txtApellido;
        private TextBox txtNombre;
        private TextBox txtCorreo;
        private Button btnAgregar;
    }
}
