namespace TorneosFutbolApp
{
    partial class Estadisticas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Estadisticas));
            cmbEquipos = new ComboBox();
            btnVerPartidos = new Button();
            dgvEstadisticas = new DataGridView();
            btnVerJugadores = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEstadisticas).BeginInit();
            SuspendLayout();
            // 
            // cmbEquipos
            // 
            cmbEquipos.BackColor = SystemColors.ButtonFace;
            cmbEquipos.ForeColor = Color.FromArgb(27, 38, 59);
            cmbEquipos.FormattingEnabled = true;
            cmbEquipos.Location = new Point(563, 23);
            cmbEquipos.Name = "cmbEquipos";
            cmbEquipos.Size = new Size(125, 23);
            cmbEquipos.TabIndex = 0;
            cmbEquipos.Text = "Seleccionar equipo";
            cmbEquipos.SelectedIndexChanged += cmbEquipos_SelectedIndexChanged;
            // 
            // btnVerPartidos
            // 
            btnVerPartidos.BackColor = Color.SeaGreen;
            btnVerPartidos.FlatStyle = FlatStyle.Flat;
            btnVerPartidos.ForeColor = Color.White;
            btnVerPartidos.Location = new Point(576, 71);
            btnVerPartidos.Name = "btnVerPartidos";
            btnVerPartidos.Size = new Size(112, 45);
            btnVerPartidos.TabIndex = 1;
            btnVerPartidos.Text = "Ver Partidos";
            btnVerPartidos.UseVisualStyleBackColor = false;
            btnVerPartidos.Click += btnVerPartidos_Click;
            // 
            // dgvEstadisticas
            // 
            dgvEstadisticas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEstadisticas.GridColor = Color.FromArgb(28, 28, 28);
            dgvEstadisticas.Location = new Point(12, 12);
            dgvEstadisticas.Name = "dgvEstadisticas";
            dgvEstadisticas.Size = new Size(523, 252);
            dgvEstadisticas.TabIndex = 2;
            // 
            // btnVerJugadores
            // 
            btnVerJugadores.BackColor = Color.SeaGreen;
            btnVerJugadores.FlatStyle = FlatStyle.Flat;
            btnVerJugadores.ForeColor = Color.White;
            btnVerJugadores.Location = new Point(576, 133);
            btnVerJugadores.Name = "btnVerJugadores";
            btnVerJugadores.Size = new Size(112, 45);
            btnVerJugadores.TabIndex = 3;
            btnVerJugadores.Text = "Ver Jugadores";
            btnVerJugadores.UseVisualStyleBackColor = false;
            btnVerJugadores.Click += btnVerJugadores_Click;
            // 
            // Estadisticas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(694, 276);
            Controls.Add(btnVerJugadores);
            Controls.Add(dgvEstadisticas);
            Controls.Add(btnVerPartidos);
            Controls.Add(cmbEquipos);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Estadisticas";
            Text = "Estadisticas";
            ((System.ComponentModel.ISupportInitialize)dgvEstadisticas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cmbEquipos;
        private Button btnVerPartidos;
        private DataGridView dgvEstadisticas;
        private Button btnVerJugadores;
    }
}