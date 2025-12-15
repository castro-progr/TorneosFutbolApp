using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TorneosFutbolApp.Models;

namespace TorneosFutbolApp
{
    public partial class Estadisticas : Form
    {
        public Estadisticas()
        {
            InitializeComponent();
            this.Load += Estadisticas_Load;

        }

        private readonly string connStr = "User Id=system;Password=Oracle123#;Data Source=localhost:1521/XE;";

        private void Estadisticas_Load(object sender, EventArgs e)
        {
            using var conn = new OracleConnection(connStr);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT id_equipo, nombre_equipo FROM equipos ORDER BY nombre_equipo";

            using var reader = cmd.ExecuteReader();
            var dt = new DataTable();
            dt.Load(reader);

            cmbEquipos.DisplayMember = "nombre_equipo";
            cmbEquipos.ValueMember = "id_equipo";
            cmbEquipos.DataSource = dt;

            ConfigurarGrid();
        }


        private void ConfigurarGrid()
        {
            dgvEstadisticas.ReadOnly = true;
            dgvEstadisticas.AllowUserToAddRows = false;
            dgvEstadisticas.AllowUserToDeleteRows = false;
            dgvEstadisticas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEstadisticas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvEstadisticas.RowHeadersVisible = false;
        }



        private void cmbEquipos_SelectedIndexChanged(object sender, EventArgs e)
        {
          
        }



        private void btnVerPartidos_Click(object sender, EventArgs e)
        {
            if (cmbEquipos.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un equipo");
                return;
            }

            int idEquipo = Convert.ToInt32(cmbEquipos.SelectedValue);

            using var conn = new OracleConnection(connStr);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.BindByName = true; // Asegura el binding por nombre en Oracle
            cmd.CommandText = @"
            SELECT 
                e_local.nombre_equipo   AS ""Local"",
                e_visitante.nombre_equipo AS ""Visitante"",
                TO_CHAR(p.fecha, 'DD/MM/YYYY') AS ""Fecha"",
                p.hora                   AS ""Hora"",
                (p.goles_local || ' - ' || p.goles_visitante) AS ""Resultado""
            FROM partidos p
            JOIN equipos e_local     ON p.id_local     = e_local.id_equipo
            JOIN equipos e_visitante ON p.id_visitante = e_visitante.id_equipo
            WHERE p.id_local = :id OR p.id_visitante = :id
            ORDER BY p.fecha DESC";

            cmd.Parameters.Add(new OracleParameter("id", idEquipo));

            using var da = new OracleDataAdapter(cmd);
            var dt = new DataTable();
            da.Fill(dt);

            dgvEstadisticas.DataSource = dt;
        }



        private void btnVerJugadores_Click(object sender, EventArgs e)
        {
            if (cmbEquipos.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un equipo");
                return;
            }

            int idEquipo = Convert.ToInt32(cmbEquipos.SelectedValue);

            using var conn = new OracleConnection(connStr);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
            SELECT 
                nombre_jugador AS ""Jugador"",
                edad AS ""Edad"",
                posicion AS ""Posición""
            FROM vista_jugadores_equipo
            WHERE id_equipo = :id
            ORDER BY nombre_jugador";

            cmd.Parameters.Add(new OracleParameter("id", idEquipo));

            using var da = new OracleDataAdapter(cmd);
            var dt = new DataTable();
            da.Fill(dt);
            dgvEstadisticas.DataSource = dt;
        }


    }
}
