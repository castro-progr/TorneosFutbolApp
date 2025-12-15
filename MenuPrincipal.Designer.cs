namespace TorneosFutbolApp
{
    partial class MenuPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MenuPrincipal));
            btnEquipos = new Button();
            btnJugadores = new Button();
            btnPartidos = new Button();
            btnTabla = new Button();
            btnEstadisticas = new Button();
            lblBienvenida = new Label();
            SuspendLayout();
            // 
            // btnEquipos
            // 
            btnEquipos.BackColor = Color.FromArgb(26, 26, 46);
            btnEquipos.FlatStyle = FlatStyle.Flat;
            btnEquipos.ForeColor = Color.Gold;
            btnEquipos.Location = new Point(1, 29);
            btnEquipos.Name = "btnEquipos";
            btnEquipos.Size = new Size(154, 71);
            btnEquipos.TabIndex = 0;
            btnEquipos.Text = "Gestión de equipos";
            btnEquipos.UseVisualStyleBackColor = false;
            btnEquipos.Click += btnEquipos_Click;
            // 
            // btnJugadores
            // 
            btnJugadores.BackColor = Color.FromArgb(26, 26, 46);
            btnJugadores.FlatStyle = FlatStyle.Flat;
            btnJugadores.ForeColor = Color.Gold;
            btnJugadores.Location = new Point(387, 29);
            btnJugadores.Name = "btnJugadores";
            btnJugadores.Size = new Size(154, 71);
            btnJugadores.TabIndex = 1;
            btnJugadores.Text = "Gestión de jugadores";
            btnJugadores.UseVisualStyleBackColor = false;
            btnJugadores.Click += btnJugadores_Click;
            // 
            // btnPartidos
            // 
            btnPartidos.BackColor = Color.FromArgb(26, 26, 46);
            btnPartidos.FlatStyle = FlatStyle.Flat;
            btnPartidos.ForeColor = Color.Gold;
            btnPartidos.Location = new Point(12, 249);
            btnPartidos.Name = "btnPartidos";
            btnPartidos.Size = new Size(154, 71);
            btnPartidos.TabIndex = 2;
            btnPartidos.Text = "Registro de partidos";
            btnPartidos.UseVisualStyleBackColor = false;
            btnPartidos.Click += btnPartidos_Click;
            // 
            // btnTabla
            // 
            btnTabla.BackColor = Color.FromArgb(26, 26, 46);
            btnTabla.FlatStyle = FlatStyle.Flat;
            btnTabla.ForeColor = Color.Gold;
            btnTabla.Location = new Point(194, 343);
            btnTabla.Name = "btnTabla";
            btnTabla.Size = new Size(154, 71);
            btnTabla.TabIndex = 4;
            btnTabla.Text = "Ver tabla de posiciones";
            btnTabla.UseVisualStyleBackColor = false;
            btnTabla.Click += btnTabla_Click;
            // 
            // btnEstadisticas
            // 
            btnEstadisticas.BackColor = Color.FromArgb(26, 26, 46);
            btnEstadisticas.FlatStyle = FlatStyle.Flat;
            btnEstadisticas.ForeColor = Color.Gold;
            btnEstadisticas.Location = new Point(387, 249);
            btnEstadisticas.Name = "btnEstadisticas";
            btnEstadisticas.Size = new Size(154, 71);
            btnEstadisticas.TabIndex = 5;
            btnEstadisticas.Text = "Ver estadísticas";
            btnEstadisticas.UseVisualStyleBackColor = false;
            btnEstadisticas.Click += btnEstadisticas_Click;
            // 
            // lblBienvenida
            // 
            lblBienvenida.AutoSize = true;
            lblBienvenida.BackColor = Color.Transparent;
            lblBienvenida.ForeColor = Color.FromArgb(224, 224, 224);
            lblBienvenida.Location = new Point(214, 19);
            lblBienvenida.Name = "lblBienvenida";
            lblBienvenida.Size = new Size(121, 15);
            lblBienvenida.TabIndex = 6;
            lblBienvenida.Text = "Bienvenido al sistema";
            // 
            // MenuPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(543, 415);
            Controls.Add(lblBienvenida);
            Controls.Add(btnEstadisticas);
            Controls.Add(btnTabla);
            Controls.Add(btnPartidos);
            Controls.Add(btnJugadores);
            Controls.Add(btnEquipos);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "MenuPrincipal";
            Text = "MenuPrincipal";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnEquipos;
        private Button btnJugadores;
        private Button btnPartidos;
      
        private Button btnTabla;
        private Button btnEstadisticas;
        private Label lblBienvenida;
    }
}