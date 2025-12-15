using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TorneosFutbolApp
{
    public partial class MenuPrincipal : Form
    {
        public MenuPrincipal()
        {
            InitializeComponent();
        }

        private void btnEquipos_Click(object sender, EventArgs e)
        {
            using var frm = new Equipos();
            frm.ShowDialog(this);
        }

        private void btnJugadores_Click(object sender, EventArgs e)
        {
            using var frm = new Jugadores();
            frm.ShowDialog(this);
        }

        private void btnPartidos_Click(object sender, EventArgs e)
        {
            using var frm = new RegistrarPartido();
            frm.ShowDialog(this);
        }



        private void btnTabla_Click(object sender, EventArgs e)
        {
            using var frm = new TablaPosiciones();
            frm.ShowDialog(this);
        }

        private void btnEstadisticas_Click(object sender, EventArgs e)
        {
            using var frm = new Estadisticas();
            frm.ShowDialog(this);
        }

       
    }
}
