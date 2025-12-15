using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace TorneosFutbolApp
{
    public partial class TablaPosiciones : Form
    {

        public TablaPosiciones()
        {
            InitializeComponent();
        }

        private readonly string connStr = "User Id=system;Password=Oracle123#;Data Source=localhost:1521/XE;";

        private void CargarTablaPosiciones()
        {
            try
            {
                using (var conn = new OracleConnection(connStr))
                {
                    conn.Open();

                    // Ejecutar procedimiento
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "BEGIN generar_tabla_posiciones; END;";
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                    }

                    // Consultar tabla
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"
                    SELECT 
                        nombre_equipo AS ""Equipo"",
                        partidos_jugados AS ""PJ"",
                        partidos_ganados AS ""PG"",
                        partidos_empatados AS ""PE"",
                        partidos_perdidos AS ""PP"",
                        goles_favor AS ""GF"",
                        goles_contra AS ""GC"",
                        diferencia_goles AS ""DG"",
                        puntos AS ""PTS""
                    FROM tabla_posiciones
                    ORDER BY puntos DESC, diferencia_goles DESC, goles_favor DESC";

                        using var da = new OracleDataAdapter(cmd);
                        var dt = new DataTable();
                        da.Fill(dt);
                        dgvTablaPosiciones.DataSource = dt;
                    }

                    lblEstado.Text = "✅ Tabla actualizada correctamente.";
                }
            }
            catch (Exception ex)
            {
                lblEstado.Text = $"❌ Error: {ex.Message}";
            }
        }


        private void btnActualizarTabla_Click(object sender, EventArgs e)
        {
            CargarTablaPosiciones();
        }

        private void TablaPosiciones_Load(object sender, EventArgs e)
        {
            CargarTablaPosiciones();
        }
               
    }
}