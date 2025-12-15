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
using TorneosFutbolApp;
using TorneosFutbolApp.Models;

namespace TorneosFutbolApp
{
    public partial class Jugadores : Form
    {
        public Jugadores()
        {
            InitializeComponent();
            this.Load += Jugadores_Load;
        }
        private void Jugadores_Load(object sender, EventArgs e)
        {
            // Cargar equipos en el ComboBox al iniciar el formulario
            string connStr = "User Id=system;Password=Oracle123#;Data Source=localhost:1521/XE;";
            using var conn = new OracleConnection(connStr);
            conn.Open();

            string query = "SELECT id_equipo, nombre_equipo FROM equipos ORDER BY nombre_equipo";
            using var cmd = new OracleCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            cmbEquipos.Items.Clear();
            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                string nombre = reader.GetString(1);
                cmbEquipos.Items.Add(new Equipo { Id = id, Nombre = nombre });
            }

        }

        public void AgregarEquipoAlCombo(int idEquipo, string nombreEquipo)
        {
            var nuevoEquipo = new Equipo { Id = idEquipo, Nombre = nombreEquipo };

            // Verificar si ya existe
            bool existe = cmbEquipos.Items.Cast<Equipo>().Any(eq => eq.Id == idEquipo);
            if (!existe)
            {
                cmbEquipos.Items.Add(nuevoEquipo);
            }

            // Seleccionarlo automáticamente
            cmbEquipos.SelectedItem = nuevoEquipo;
        }




        private void btnAgregarJugador_Click(object sender, EventArgs e)
        {
            string nombre = txtNombreJugador.Text.Trim();
            string posicion = cmbPosicion.Text;
            int edad = (int)nudEdad.Value;

            // Validar selección de equipo
            var equipoSeleccionado = cmbEquipos.SelectedItem as Equipo;
            if (equipoSeleccionado == null)
            {
                lblEstadoJugador.Text = "⚠️ Selecciona un equipo antes de agregar el jugador.";
                return;
            }

            int id_equipo = equipoSeleccionado.Id;
            string connStr = "User Id=system;Password=Oracle123#;Data Source=localhost:1521/XE;";
            int id_jugador;

            try
            {
                using var conn = new OracleConnection(connStr);
                conn.Open();

                // 🆔 Obtener ID de jugador desde secuencia
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT seq_jugador.NEXTVAL FROM dual";
                    id_jugador = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // ✅ Insertar jugador
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"INSERT INTO jugadores (id_jugador, nombre_jugador, posicion, edad, id_equipo)
                                VALUES (:id, :nombre, :posicion, :edad, :id_equipo)";
                    cmd.Parameters.Add(new OracleParameter("id", id_jugador));
                    cmd.Parameters.Add(new OracleParameter("nombre", nombre));
                    cmd.Parameters.Add(new OracleParameter("posicion", posicion));
                    cmd.Parameters.Add(new OracleParameter("edad", edad));
                    cmd.Parameters.Add(new OracleParameter("id_equipo", id_equipo));
                    cmd.ExecuteNonQuery();
                }

                lblEstadoJugador.Text = $"✔ Jugador '{nombre}' agregado al equipo '{equipoSeleccionado.Nombre}'.";
            }
            catch (Exception ex)
            {
                lblEstadoJugador.Text = $"❌ Error al agregar jugador: {ex.Message}";
            }
        }



        private void btnEliminarJugador_Click(object sender, EventArgs e)
        {
            string nombreJugador = txtNombreJugador.Text.Trim();

            // Validar nombre
            if (string.IsNullOrEmpty(nombreJugador))
            {
                lblEstadoJugador.Text = "⚠️ Ingresa el nombre del jugador a eliminar.";
                return;
            }

            // Validar equipo seleccionado
            var equipoSeleccionado = cmbEquipos.SelectedItem as Equipo;
            if (equipoSeleccionado == null)
            {
                lblEstadoJugador.Text = "⚠️ Selecciona el equipo del jugador.";
                return;
            }

            int id_equipo = equipoSeleccionado.Id;
            string connStr = "User Id=system;Password=Oracle123#;Data Source=localhost:1521/XE;";

            try
            {
                using var conn = new OracleConnection(connStr);
                conn.Open();

                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"DELETE FROM jugadores 
                            WHERE nombre_jugador = :nombre AND id_equipo = :id_equipo";
                cmd.Parameters.Add(new OracleParameter("nombre", nombreJugador));
                cmd.Parameters.Add(new OracleParameter("id_equipo", id_equipo));

                int filas = cmd.ExecuteNonQuery();

                if (filas > 0)
                {
                    lblEstadoJugador.Text = $"🗑 Jugador '{nombreJugador}' eliminado del equipo '{equipoSeleccionado.Nombre}'.";
                }
                else
                {
                    lblEstadoJugador.Text = $"⚠️ Jugador '{nombreJugador}' no encontrado en el equipo '{equipoSeleccionado.Nombre}'.";
                }
            }
            catch (Exception ex)
            {
                lblEstadoJugador.Text = $"❌ Error al eliminar jugador: {ex.Message}";
            }
        }

        private void btnConsultarJugador_Click(object sender, EventArgs e)
        {
            string nombreJugador = txtNombreJugador.Text.Trim();

            if (string.IsNullOrEmpty(nombreJugador))
            {
                lblEstadoJugador.Text = "⚠️ Ingresa el nombre del jugador a consultar.";
                return;
            }

            string connStr = "User Id=system;Password=Oracle123#;Data Source=localhost:1521/XE;";

            try
            {
                using var conn = new OracleConnection(connStr);
                conn.Open();

                string query = @"SELECT j.posicion, j.edad, e.id_equipo, e.nombre_equipo
                         FROM jugadores j
                         JOIN equipos e ON j.id_equipo = e.id_equipo
                         WHERE j.nombre_jugador = :nombre";

                using var cmd = new OracleCommand(query, conn);
                cmd.Parameters.Add(new OracleParameter("nombre", nombreJugador));

                using var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string posicion = reader.GetString(0);
                    int edad = reader.GetInt32(1);
                    int id_equipo = reader.GetInt32(2);
                    string nombre_equipo = reader.GetString(3);

                    // Mostrar datos en los controles
                    cmbPosicion.Text = posicion;
                    nudEdad.Value = edad;

                    // Buscar el equipo en el ComboBox
                    var equipoEncontrado = cmbEquipos.Items.Cast<Equipo>()
                                            .FirstOrDefault(eq => eq.Id == id_equipo);

                    if (equipoEncontrado != null)
                    {
                        cmbEquipos.SelectedItem = equipoEncontrado;
                    }
                    else
                    {
                        // Si no está en el ComboBox, lo agregamos
                        var nuevoEquipo = new Equipo { Id = id_equipo, Nombre = nombre_equipo };
                        cmbEquipos.Items.Add(nuevoEquipo);
                        cmbEquipos.SelectedItem = nuevoEquipo;
                    }

                    lblEstadoJugador.Text = $"✅ Jugador encontrado: {nombreJugador} ({posicion}, {edad} años, equipo: {nombre_equipo})";
                }
                else
                {
                    lblEstadoJugador.Text = $"⚠️ Jugador '{nombreJugador}' no encontrado.";
                }
            }
            catch (Exception ex)
            {
                lblEstadoJugador.Text = $"❌ Error al consultar jugador: {ex.Message}";
            }
        }

        private void cmbEquipos_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Aquí puedes poner lo que quieras que ocurra cuando cambie el equipo seleccionado
            var equipoSeleccionado = cmbEquipos.SelectedItem as Equipo;
            if (equipoSeleccionado != null)
            {
                lblEstadoJugador.Text = $"📌 Equipo seleccionado: {equipoSeleccionado.Nombre} (ID: {equipoSeleccionado.Id})";
            }
        }

    }
}
