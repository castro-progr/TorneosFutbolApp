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
    public partial class RegistrarPartido : Form
    {
        public RegistrarPartido()
        {
            InitializeComponent();
        }

        private List<Equipo> ObtenerEquiposRegistrados()
        {
            var equipos = new List<Equipo>();
            string connStr = "User Id=system;Password=Oracle123#;Data Source=localhost:1521/XE;";

            try
            {
                using var conn = new OracleConnection(connStr);
                conn.Open();

                string query = "SELECT id_equipo, nombre_equipo FROM equipos";
                using var cmd = new OracleCommand(query, conn);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    equipos.Add(new Equipo
                    {
                        Id = reader.GetInt32(0),
                        Nombre = reader.GetString(1)
                    });
                }
            }
            catch (Exception ex)
            {
                lblEstado.Text = $"❌ Error al obtener equipos: {ex.Message}";
            }

            return equipos;
        }


        private void btnGenerarEncuentro_Click(object sender, EventArgs e)
        {
            var equipos = new List<string>();
            string connStr = "User Id=system;Password=Oracle123#;Data Source=localhost:1521/XE;";

            try
            {
                using var conn = new OracleConnection(connStr);
                conn.Open();

                string query = "SELECT nombre_equipo FROM equipos";
                using var cmd = new OracleCommand(query, conn);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    equipos.Add(reader.GetString(0));
                }

                if (equipos.Count < 2)
                {
                    lblEstado.Text = "⚠️ Se necesitan al menos 2 equipos registrados.";
                    return;
                }

                var rnd = new Random();
                int i1 = rnd.Next(equipos.Count);
                int i2;
                do
                {
                    i2 = rnd.Next(equipos.Count);
                } while (i2 == i1);

                string equipoA = equipos[i1];
                string equipoB = equipos[i2];

                // Mostrar en el Label
                lblEstado.Text = $"⚽ Encuentro generado: {equipoA} vs {equipoB}";

                // Colocar en los TextBox
                txtEquipolocal.Text = equipoA;
                txtEquipovisitante.Text = equipoB;
            }
            catch (Exception ex)
            {
                lblEstado.Text = $"❌ Error al generar encuentro: {ex.Message}";
            }
        }

        private void btnGuardarPartido_Click(object sender, EventArgs e)
        {
            string nombreLocal = txtEquipolocal.Text.Trim();
            string nombreVisitante = txtEquipovisitante.Text.Trim();
            DateTime fecha = dtpFecha.Value.Date;
            string hora = txtHora.Text.Trim();
            int golesLocal = (int)nudGolesLocal.Value;
            int golesVisitante = (int)nudGolesVisitante.Value;

            if (nombreLocal == nombreVisitante)
            {
                MessageBox.Show("⚠️ Los equipos no pueden ser iguales.");
                return;
            }

            string connStr = "User Id=system;Password=Oracle123#;Data Source=localhost:1521/XE;";
            int idPartido, idLocal, idVisitante;

            try
            {
                using var conn = new OracleConnection(connStr);
                conn.Open();

                // Obtener ID del equipo local
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT id_equipo FROM equipos WHERE nombre_equipo = :nombre";
                    cmd.Parameters.Add(new OracleParameter("nombre", nombreLocal));
                    var result = cmd.ExecuteScalar();
                    if (result == null)
                    {
                        MessageBox.Show("❌ Equipo local no encontrado.");
                        return;
                    }
                    idLocal = Convert.ToInt32(result);
                }

                // Obtener ID del equipo visitante
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT id_equipo FROM equipos WHERE nombre_equipo = :nombre";
                    cmd.Parameters.Add(new OracleParameter("nombre", nombreVisitante));
                    var result = cmd.ExecuteScalar();
                    if (result == null)
                    {
                        MessageBox.Show("❌ Equipo visitante no encontrado.");
                        return;
                    }
                    idVisitante = Convert.ToInt32(result);
                }

                // Obtener ID del partido desde secuencia
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT seq_partido.NEXTVAL FROM dual";
                    idPartido = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // Insertar partido
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"INSERT INTO partidos (
                id_partido, id_local, id_visitante, fecha, hora,
                goles_local, goles_visitante
            ) VALUES (
                :id, :local, :visitante, :fecha, :hora, :golesLocal, :golesVisitante
            )";

                    cmd.Parameters.Add(new OracleParameter("id", idPartido));
                    cmd.Parameters.Add(new OracleParameter("local", idLocal));
                    cmd.Parameters.Add(new OracleParameter("visitante", idVisitante));
                    cmd.Parameters.Add(new OracleParameter("fecha", fecha));
                    cmd.Parameters.Add(new OracleParameter("hora", hora));
                    cmd.Parameters.Add(new OracleParameter("golesLocal", golesLocal));
                    cmd.Parameters.Add(new OracleParameter("golesVisitante", golesVisitante));

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show($"✅ Partido guardado: {nombreLocal} vs {nombreVisitante} el {fecha:dd/MM/yyyy} a las {hora}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error al guardar partido: {ex.Message}");
            }
        }

    }

}




