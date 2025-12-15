namespace TorneosFutbolApp
{
    partial class Jugadores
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Jugadores));
            label1 = new Label();
            txtNombreJugador = new TextBox();
            cmbPosicion = new ComboBox();
            nudEdad = new NumericUpDown();
            btnAgregarJugador = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnEliminarJugador = new Button();
            lblEstadoJugador = new Label();
            btnConsultarJugador = new Button();
            cmbEquipos = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)nudEdad).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.FlatStyle = FlatStyle.Flat;
            label1.ForeColor = Color.White;
            label1.Location = new Point(114, 34);
            label1.Name = "label1";
            label1.Size = new Size(118, 15);
            label1.TabIndex = 0;
            label1.Text = "Nombre del Jugador:";
            // 
            // txtNombreJugador
            // 
            txtNombreJugador.BackColor = SystemColors.ButtonFace;
            txtNombreJugador.ForeColor = Color.FromArgb(27, 38, 59);
            txtNombreJugador.Location = new Point(292, 26);
            txtNombreJugador.Name = "txtNombreJugador";
            txtNombreJugador.Size = new Size(146, 23);
            txtNombreJugador.TabIndex = 1;
            // 
            // cmbPosicion
            // 
            cmbPosicion.BackColor = SystemColors.ButtonFace;
            cmbPosicion.ForeColor = Color.FromArgb(27, 38, 59);
            cmbPosicion.FormattingEnabled = true;
            cmbPosicion.Items.AddRange(new object[] { "Delantero", "Defensa", "Mediocampista", "Arquero" });
            cmbPosicion.Location = new Point(292, 63);
            cmbPosicion.Name = "cmbPosicion";
            cmbPosicion.Size = new Size(121, 23);
            cmbPosicion.TabIndex = 2;
            // 
            // nudEdad
            // 
            nudEdad.BackColor = SystemColors.ButtonFace;
            nudEdad.ForeColor = Color.FromArgb(27, 38, 59);
            nudEdad.Location = new Point(293, 98);
            nudEdad.Name = "nudEdad";
            nudEdad.Size = new Size(120, 23);
            nudEdad.TabIndex = 3;
            // 
            // btnAgregarJugador
            // 
            btnAgregarJugador.BackColor = Color.FromArgb(38, 115, 74);
            btnAgregarJugador.FlatStyle = FlatStyle.Flat;
            btnAgregarJugador.ForeColor = Color.White;
            btnAgregarJugador.Location = new Point(520, 34);
            btnAgregarJugador.Name = "btnAgregarJugador";
            btnAgregarJugador.Size = new Size(130, 42);
            btnAgregarJugador.TabIndex = 4;
            btnAgregarJugador.Text = "Agregar Jugador";
            btnAgregarJugador.UseVisualStyleBackColor = false;
            btnAgregarJugador.Click += btnAgregarJugador_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.FlatStyle = FlatStyle.Flat;
            label2.ForeColor = Color.White;
            label2.Location = new Point(137, 66);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 6;
            label2.Text = "Posición:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.FlatStyle = FlatStyle.Flat;
            label3.ForeColor = Color.White;
            label3.Location = new Point(137, 98);
            label3.Name = "label3";
            label3.Size = new Size(36, 15);
            label3.TabIndex = 7;
            label3.Text = "Edad:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.FlatStyle = FlatStyle.Flat;
            label4.ForeColor = Color.White;
            label4.Location = new Point(137, 133);
            label4.Name = "label4";
            label4.Size = new Size(47, 15);
            label4.TabIndex = 8;
            label4.Text = "Equipo:";
            // 
            // btnEliminarJugador
            // 
            btnEliminarJugador.BackColor = Color.SeaGreen;
            btnEliminarJugador.FlatStyle = FlatStyle.Flat;
            btnEliminarJugador.ForeColor = Color.White;
            btnEliminarJugador.Location = new Point(520, 130);
            btnEliminarJugador.Name = "btnEliminarJugador";
            btnEliminarJugador.Size = new Size(130, 42);
            btnEliminarJugador.TabIndex = 10;
            btnEliminarJugador.Text = "Eliminar Jugador";
            btnEliminarJugador.UseVisualStyleBackColor = false;
            btnEliminarJugador.Click += btnEliminarJugador_Click;
            // 
            // lblEstadoJugador
            // 
            lblEstadoJugador.AutoSize = true;
            lblEstadoJugador.BackColor = Color.Transparent;
            lblEstadoJugador.FlatStyle = FlatStyle.Flat;
            lblEstadoJugador.ForeColor = Color.White;
            lblEstadoJugador.Location = new Point(54, 223);
            lblEstadoJugador.Name = "lblEstadoJugador";
            lblEstadoJugador.Size = new Size(42, 15);
            lblEstadoJugador.TabIndex = 11;
            lblEstadoJugador.Text = "Estado";
            // 
            // btnConsultarJugador
            // 
            btnConsultarJugador.BackColor = Color.SeaGreen;
            btnConsultarJugador.FlatStyle = FlatStyle.Flat;
            btnConsultarJugador.ForeColor = Color.White;
            btnConsultarJugador.Location = new Point(520, 223);
            btnConsultarJugador.Name = "btnConsultarJugador";
            btnConsultarJugador.Size = new Size(130, 42);
            btnConsultarJugador.TabIndex = 12;
            btnConsultarJugador.Text = "Consultar Jugador";
            btnConsultarJugador.UseVisualStyleBackColor = false;
            btnConsultarJugador.Click += btnConsultarJugador_Click;
            // 
            // cmbEquipos
            // 
            cmbEquipos.BackColor = SystemColors.ButtonFace;
            cmbEquipos.ForeColor = Color.FromArgb(27, 38, 59);
            cmbEquipos.FormattingEnabled = true;
            cmbEquipos.Location = new Point(293, 141);
            cmbEquipos.Name = "cmbEquipos";
            cmbEquipos.Size = new Size(121, 23);
            cmbEquipos.TabIndex = 13;
            cmbEquipos.SelectedIndexChanged += cmbEquipos_SelectedIndexChanged;
            // 
            // Jugadores
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(656, 304);
            Controls.Add(cmbEquipos);
            Controls.Add(btnConsultarJugador);
            Controls.Add(lblEstadoJugador);
            Controls.Add(btnEliminarJugador);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnAgregarJugador);
            Controls.Add(nudEdad);
            Controls.Add(cmbPosicion);
            Controls.Add(txtNombreJugador);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Jugadores";
            Text = "Jugadores";
            ((System.ComponentModel.ISupportInitialize)nudEdad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNombreJugador;
        private ComboBox cmbPosicion;
        private NumericUpDown nudEdad;
        private Button btnAgregarJugador;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnEliminarJugador;
        private Label lblEstadoJugador;
        private Button btnConsultarJugador;
        private ComboBox cmbEquipos;
    }
}