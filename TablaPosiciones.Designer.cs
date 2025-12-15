namespace TorneosFutbolApp
{
    partial class TablaPosiciones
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TablaPosiciones));
            btnActualizarTabla = new Button();
            dgvTablaPosiciones = new DataGridView();
            lblEstado = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvTablaPosiciones).BeginInit();
            SuspendLayout();
            // 
            // btnActualizarTabla
            // 
            btnActualizarTabla.BackColor = Color.Gold;
            btnActualizarTabla.FlatStyle = FlatStyle.Flat;
            btnActualizarTabla.ForeColor = Color.Black;
            btnActualizarTabla.Location = new Point(150, 5);
            btnActualizarTabla.Name = "btnActualizarTabla";
            btnActualizarTabla.Size = new Size(113, 23);
            btnActualizarTabla.TabIndex = 0;
            btnActualizarTabla.Text = "ActualizarTabla";
            btnActualizarTabla.UseVisualStyleBackColor = false;
            btnActualizarTabla.Click += btnActualizarTabla_Click;
            // 
            // dgvTablaPosiciones
            // 
            dgvTablaPosiciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTablaPosiciones.Location = new Point(12, 38);
            dgvTablaPosiciones.Name = "dgvTablaPosiciones";
            dgvTablaPosiciones.Size = new Size(803, 231);
            dgvTablaPosiciones.TabIndex = 1;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.BackColor = Color.Gold;
            lblEstado.FlatStyle = FlatStyle.Flat;
            lblEstado.Location = new Point(326, 13);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(42, 15);
            lblEstado.TabIndex = 2;
            lblEstado.Text = "Estado";
            // 
            // TablaPosiciones
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(827, 281);
            Controls.Add(lblEstado);
            Controls.Add(dgvTablaPosiciones);
            Controls.Add(btnActualizarTabla);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "TablaPosiciones";
            Text = "TablaPosiciones";
            ((System.ComponentModel.ISupportInitialize)dgvTablaPosiciones).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnActualizarTabla;
        private DataGridView dgvTablaPosiciones;
        private Label lblEstado;
    }
}