
namespace TorneosFutbolApp
{
    partial class Equipos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Equipos));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtNombreEquipo = new TextBox();
            txtCiudad = new TextBox();
            txtEmail = new TextBox();
            label5 = new Label();
            lblEstado = new Label();
            btnGuardarInscripcion = new Button();
            btnGenerarPdf = new Button();
            btnEnviarCorreo = new Button();
            btnEliminarEquipo = new Button();
            btnConsultarEquipo = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.ForeColor = Color.Snow;
            label1.Location = new Point(21, 19);
            label1.Name = "label1";
            label1.Size = new Size(113, 15);
            label1.TabIndex = 0;
            label1.Text = "Nombre del equipo:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.FlatStyle = FlatStyle.Flat;
            label2.ForeColor = Color.White;
            label2.Location = new Point(41, 63);
            label2.Name = "label2";
            label2.Size = new Size(48, 15);
            label2.TabIndex = 1;
            label2.Text = "Ciudad:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.FlatStyle = FlatStyle.Flat;
            label3.ForeColor = Color.White;
            label3.Location = new Point(41, 96);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 2;
            label3.Text = "Email:";
            // 
            // txtNombreEquipo
            // 
            txtNombreEquipo.BackColor = SystemColors.ButtonFace;
            txtNombreEquipo.BorderStyle = BorderStyle.FixedSingle;
            txtNombreEquipo.ForeColor = Color.FromArgb(27, 38, 59);
            txtNombreEquipo.Location = new Point(140, 19);
            txtNombreEquipo.Name = "txtNombreEquipo";
            txtNombreEquipo.Size = new Size(149, 23);
            txtNombreEquipo.TabIndex = 4;
            // 
            // txtCiudad
            // 
            txtCiudad.BackColor = SystemColors.ButtonFace;
            txtCiudad.BorderStyle = BorderStyle.FixedSingle;
            txtCiudad.ForeColor = Color.FromArgb(27, 38, 59);
            txtCiudad.Location = new Point(119, 55);
            txtCiudad.Name = "txtCiudad";
            txtCiudad.Size = new Size(149, 23);
            txtCiudad.TabIndex = 5;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = SystemColors.ButtonFace;
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.ForeColor = Color.FromArgb(27, 38, 59);
            txtEmail.Location = new Point(119, 93);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(149, 23);
            txtEmail.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.FlatStyle = FlatStyle.Flat;
            label5.ForeColor = Color.White;
            label5.Location = new Point(21, 167);
            label5.Name = "label5";
            label5.Size = new Size(88, 15);
            label5.TabIndex = 8;
            label5.Text = "Correo enviado";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.BackColor = Color.Transparent;
            lblEstado.FlatStyle = FlatStyle.Flat;
            lblEstado.ForeColor = Color.White;
            lblEstado.Location = new Point(160, 167);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(42, 15);
            lblEstado.TabIndex = 9;
            lblEstado.Text = "Estado";
            // 
            // btnGuardarInscripcion
            // 
            btnGuardarInscripcion.BackColor = Color.FromArgb(27, 38, 59);
            btnGuardarInscripcion.FlatStyle = FlatStyle.Flat;
            btnGuardarInscripcion.ForeColor = Color.White;
            btnGuardarInscripcion.Location = new Point(375, 12);
            btnGuardarInscripcion.Name = "btnGuardarInscripcion";
            btnGuardarInscripcion.Size = new Size(139, 37);
            btnGuardarInscripcion.TabIndex = 10;
            btnGuardarInscripcion.Text = "Guardar Inscripcion";
            btnGuardarInscripcion.UseVisualStyleBackColor = false;
            btnGuardarInscripcion.Click += btnGuardarInscripcion_Click;
            // 
            // btnGenerarPdf
            // 
            btnGenerarPdf.BackColor = Color.FromArgb(27, 38, 59);
            btnGenerarPdf.FlatStyle = FlatStyle.Flat;
            btnGenerarPdf.ForeColor = Color.White;
            btnGenerarPdf.Location = new Point(375, 60);
            btnGenerarPdf.Name = "btnGenerarPdf";
            btnGenerarPdf.Size = new Size(139, 37);
            btnGenerarPdf.TabIndex = 11;
            btnGenerarPdf.Text = "Generar Pdf";
            btnGenerarPdf.UseVisualStyleBackColor = false;
            btnGenerarPdf.Click += btnGenerarPdf_Click;
            // 
            // btnEnviarCorreo
            // 
            btnEnviarCorreo.BackColor = Color.FromArgb(27, 38, 59);
            btnEnviarCorreo.FlatStyle = FlatStyle.Flat;
            btnEnviarCorreo.ForeColor = Color.White;
            btnEnviarCorreo.Location = new Point(375, 108);
            btnEnviarCorreo.Name = "btnEnviarCorreo";
            btnEnviarCorreo.Size = new Size(139, 39);
            btnEnviarCorreo.TabIndex = 12;
            btnEnviarCorreo.Text = "Enviar Correo";
            btnEnviarCorreo.UseVisualStyleBackColor = false;
            btnEnviarCorreo.Click += btnEnviarCorreo_Click;
            // 
            // btnEliminarEquipo
            // 
            btnEliminarEquipo.BackColor = Color.FromArgb(27, 38, 59);
            btnEliminarEquipo.FlatStyle = FlatStyle.Flat;
            btnEliminarEquipo.ForeColor = Color.White;
            btnEliminarEquipo.Location = new Point(375, 156);
            btnEliminarEquipo.Name = "btnEliminarEquipo";
            btnEliminarEquipo.Size = new Size(139, 37);
            btnEliminarEquipo.TabIndex = 13;
            btnEliminarEquipo.Text = "Eliminar Equipo";
            btnEliminarEquipo.UseVisualStyleBackColor = false;
            btnEliminarEquipo.Click += btnEliminarEquipo_Click;
            // 
            // btnConsultarEquipo
            // 
            btnConsultarEquipo.BackColor = Color.FromArgb(27, 38, 59);
            btnConsultarEquipo.FlatStyle = FlatStyle.Flat;
            btnConsultarEquipo.ForeColor = Color.White;
            btnConsultarEquipo.Location = new Point(375, 201);
            btnConsultarEquipo.Name = "btnConsultarEquipo";
            btnConsultarEquipo.Size = new Size(139, 37);
            btnConsultarEquipo.TabIndex = 14;
            btnConsultarEquipo.Text = "Consultar Equipo";
            btnConsultarEquipo.UseVisualStyleBackColor = false;
            btnConsultarEquipo.Click += btnConsultarEquipo_Click;
            // 
            // Equipos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(546, 243);
            Controls.Add(btnConsultarEquipo);
            Controls.Add(btnEliminarEquipo);
            Controls.Add(btnEnviarCorreo);
            Controls.Add(btnGenerarPdf);
            Controls.Add(btnGuardarInscripcion);
            Controls.Add(lblEstado);
            Controls.Add(label5);
            Controls.Add(txtEmail);
            Controls.Add(txtCiudad);
            Controls.Add(txtNombreEquipo);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Equipos";
            Text = "Form1";
            Load += Equipos_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private void Equipos_Load(object sender, EventArgs e)
        {
            
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtNombreEquipo;
        private TextBox txtCiudad;
        private TextBox txtEmail;
        private Label label5;
        private Label lblEstado;
        private Button btnGuardarInscripcion;
        private Button btnGenerarPdf;
        private Button btnEnviarCorreo;
        private Button btnEliminarEquipo;
        private Button btnConsultarEquipo;
    }
}