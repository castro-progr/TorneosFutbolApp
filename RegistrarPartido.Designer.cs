namespace TorneosFutbolApp
{
    partial class RegistrarPartido
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegistrarPartido));
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            txtHora = new TextBox();
            nudGolesLocal = new NumericUpDown();
            btnGuardarPartido = new Button();
            lblHora = new Label();
            lblLocal = new Label();
            lblVisitante = new Label();
            lblGolesEquipoLocal = new Label();
            lblGolesEquipoVisitante = new Label();
            nudGolesVisitante = new NumericUpDown();
            lblEstado = new Label();
            btnGenerarEncuentro = new Button();
            txtEquipolocal = new TextBox();
            txtEquipovisitante = new TextBox();
            ((System.ComponentModel.ISupportInitialize)nudGolesLocal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudGolesVisitante).BeginInit();
            SuspendLayout();
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.BackColor = Color.Transparent;
            lblFecha.FlatStyle = FlatStyle.Flat;
            lblFecha.ForeColor = Color.White;
            lblFecha.Location = new Point(25, 28);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(101, 15);
            lblFecha.TabIndex = 0;
            lblFecha.Text = "Fecha del partido:";
            // 
            // dtpFecha
            // 
            dtpFecha.CalendarForeColor = Color.FromArgb(27, 38, 59);
            dtpFecha.CalendarTitleBackColor = SystemColors.ButtonFace;
            dtpFecha.Location = new Point(151, 22);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(200, 23);
            dtpFecha.TabIndex = 1;
            // 
            // txtHora
            // 
            txtHora.BackColor = SystemColors.ButtonFace;
            txtHora.BorderStyle = BorderStyle.FixedSingle;
            txtHora.ForeColor = Color.FromArgb(27, 38, 59);
            txtHora.Location = new Point(151, 59);
            txtHora.Name = "txtHora";
            txtHora.Size = new Size(200, 23);
            txtHora.TabIndex = 2;
            // 
            // nudGolesLocal
            // 
            nudGolesLocal.BackColor = SystemColors.ButtonFace;
            nudGolesLocal.BorderStyle = BorderStyle.FixedSingle;
            nudGolesLocal.ForeColor = Color.FromArgb(27, 38, 59);
            nudGolesLocal.Location = new Point(161, 180);
            nudGolesLocal.Name = "nudGolesLocal";
            nudGolesLocal.Size = new Size(120, 23);
            nudGolesLocal.TabIndex = 4;
            // 
            // btnGuardarPartido
            // 
            btnGuardarPartido.BackColor = Color.Gold;
            btnGuardarPartido.FlatStyle = FlatStyle.Flat;
            btnGuardarPartido.ForeColor = Color.FromArgb(27, 38, 59);
            btnGuardarPartido.Location = new Point(439, 193);
            btnGuardarPartido.Name = "btnGuardarPartido";
            btnGuardarPartido.Size = new Size(128, 60);
            btnGuardarPartido.TabIndex = 5;
            btnGuardarPartido.Text = "Guardar Partido";
            btnGuardarPartido.UseVisualStyleBackColor = false;
            btnGuardarPartido.Click += btnGuardarPartido_Click;
            // 
            // lblHora
            // 
            lblHora.AutoSize = true;
            lblHora.BackColor = Color.Transparent;
            lblHora.FlatStyle = FlatStyle.Flat;
            lblHora.ForeColor = Color.White;
            lblHora.Location = new Point(50, 62);
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(36, 15);
            lblHora.TabIndex = 6;
            lblHora.Text = "Hora:";
            // 
            // lblLocal
            // 
            lblLocal.AutoSize = true;
            lblLocal.BackColor = Color.Transparent;
            lblLocal.FlatStyle = FlatStyle.Flat;
            lblLocal.ForeColor = Color.White;
            lblLocal.Location = new Point(35, 101);
            lblLocal.Name = "lblLocal";
            lblLocal.Size = new Size(75, 15);
            lblLocal.TabIndex = 7;
            lblLocal.Text = "Equipo local:";
            // 
            // lblVisitante
            // 
            lblVisitante.AutoSize = true;
            lblVisitante.BackColor = Color.Transparent;
            lblVisitante.FlatStyle = FlatStyle.Flat;
            lblVisitante.ForeColor = Color.White;
            lblVisitante.Location = new Point(35, 145);
            lblVisitante.Name = "lblVisitante";
            lblVisitante.Size = new Size(94, 15);
            lblVisitante.TabIndex = 8;
            lblVisitante.Text = "Equipo visitante:";
            // 
            // lblGolesEquipoLocal
            // 
            lblGolesEquipoLocal.AutoSize = true;
            lblGolesEquipoLocal.BackColor = Color.Transparent;
            lblGolesEquipoLocal.FlatStyle = FlatStyle.Flat;
            lblGolesEquipoLocal.ForeColor = Color.White;
            lblGolesEquipoLocal.Location = new Point(35, 182);
            lblGolesEquipoLocal.Name = "lblGolesEquipoLocal";
            lblGolesEquipoLocal.Size = new Size(107, 15);
            lblGolesEquipoLocal.TabIndex = 10;
            lblGolesEquipoLocal.Text = "Goles Equipo local:";
            // 
            // lblGolesEquipoVisitante
            // 
            lblGolesEquipoVisitante.AutoSize = true;
            lblGolesEquipoVisitante.BackColor = Color.Transparent;
            lblGolesEquipoVisitante.FlatStyle = FlatStyle.Flat;
            lblGolesEquipoVisitante.ForeColor = Color.White;
            lblGolesEquipoVisitante.Location = new Point(23, 217);
            lblGolesEquipoVisitante.Name = "lblGolesEquipoVisitante";
            lblGolesEquipoVisitante.Size = new Size(127, 15);
            lblGolesEquipoVisitante.TabIndex = 11;
            lblGolesEquipoVisitante.Text = "Goles Equipo Visitante:";
            // 
            // nudGolesVisitante
            // 
            nudGolesVisitante.BackColor = SystemColors.ButtonFace;
            nudGolesVisitante.BorderStyle = BorderStyle.FixedSingle;
            nudGolesVisitante.ForeColor = Color.FromArgb(27, 38, 59);
            nudGolesVisitante.Location = new Point(161, 215);
            nudGolesVisitante.Name = "nudGolesVisitante";
            nudGolesVisitante.Size = new Size(120, 23);
            nudGolesVisitante.TabIndex = 12;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.BackColor = Color.Transparent;
            lblEstado.FlatStyle = FlatStyle.Flat;
            lblEstado.ForeColor = Color.White;
            lblEstado.Location = new Point(398, 133);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(42, 15);
            lblEstado.TabIndex = 13;
            lblEstado.Text = "Estado";
            // 
            // btnGenerarEncuentro
            // 
            btnGenerarEncuentro.BackColor = Color.SeaGreen;
            btnGenerarEncuentro.FlatStyle = FlatStyle.Flat;
            btnGenerarEncuentro.ForeColor = Color.White;
            btnGenerarEncuentro.Location = new Point(439, 22);
            btnGenerarEncuentro.Name = "btnGenerarEncuentro";
            btnGenerarEncuentro.Size = new Size(128, 60);
            btnGenerarEncuentro.TabIndex = 14;
            btnGenerarEncuentro.Text = "Generar Encuentro";
            btnGenerarEncuentro.UseVisualStyleBackColor = false;
            btnGenerarEncuentro.Click += btnGenerarEncuentro_Click;
            // 
            // txtEquipolocal
            // 
            txtEquipolocal.BackColor = SystemColors.ButtonFace;
            txtEquipolocal.BorderStyle = BorderStyle.FixedSingle;
            txtEquipolocal.ForeColor = Color.FromArgb(27, 38, 59);
            txtEquipolocal.Location = new Point(151, 98);
            txtEquipolocal.Name = "txtEquipolocal";
            txtEquipolocal.Size = new Size(200, 23);
            txtEquipolocal.TabIndex = 15;
            // 
            // txtEquipovisitante
            // 
            txtEquipovisitante.BackColor = SystemColors.ButtonFace;
            txtEquipovisitante.BorderStyle = BorderStyle.FixedSingle;
            txtEquipovisitante.ForeColor = Color.FromArgb(27, 38, 59);
            txtEquipovisitante.Location = new Point(151, 142);
            txtEquipovisitante.Name = "txtEquipovisitante";
            txtEquipovisitante.Size = new Size(200, 23);
            txtEquipovisitante.TabIndex = 16;
            // 
            // RegistrarPartido
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(672, 265);
            Controls.Add(txtEquipovisitante);
            Controls.Add(txtEquipolocal);
            Controls.Add(btnGenerarEncuentro);
            Controls.Add(lblEstado);
            Controls.Add(nudGolesVisitante);
            Controls.Add(lblGolesEquipoVisitante);
            Controls.Add(lblGolesEquipoLocal);
            Controls.Add(lblVisitante);
            Controls.Add(lblLocal);
            Controls.Add(lblHora);
            Controls.Add(btnGuardarPartido);
            Controls.Add(nudGolesLocal);
            Controls.Add(txtHora);
            Controls.Add(dtpFecha);
            Controls.Add(lblFecha);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "RegistrarPartido";
            Text = "RegistrarPartido";
            ((System.ComponentModel.ISupportInitialize)nudGolesLocal).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudGolesVisitante).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private TextBox txtHora;
        private NumericUpDown nudGolesLocal;
        private Button btnGuardarPartido;
        private Label lblHora;
        private Label lblLocal;
        private Label lblVisitante;
        private Label lblGolesEquipoLocal;
        private Label lblGolesEquipoVisitante;
        private NumericUpDown nudGolesVisitante;
        private Label lblEstado;
        private Button btnGenerarEncuentro;
        private TextBox txtEquipolocal;
        private TextBox txtEquipovisitante;
    }
}