using iTextSharp.text;
using iTextSharp.text.pdf;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TorneosFutbolApp;



namespace TorneosFutbolApp
{
    public partial class Equipos : Form
    {
        public Equipos()
        {
            InitializeComponent();
        }



        private void btnGuardarInscripcion_Click(object sender, EventArgs e)
        {

            string nombreEquipo = txtNombreEquipo.Text.Trim();
            string ciudad = txtCiudad.Text.Trim();
            string email = txtEmail.Text.Trim();
            string connStr = "User Id=system;Password=Oracle123#;Data Source=localhost:1521/XE;";
            int idEquipo;

            try
            {
                using var conn = new OracleConnection(connStr);
                conn.Open();

                // Obtener ID de equipo desde secuencia
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT seq_equipo.NEXTVAL FROM dual";
                    idEquipo = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // Insertar equipo en Oracle
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"INSERT INTO equipos (id_equipo, nombre_equipo, ciudad, email_contacto, fecha_inscripcion)
                                VALUES (:id, :nombre, :ciudad, :email, SYSDATE)";
                    cmd.Parameters.Add(new OracleParameter("id", idEquipo));
                    cmd.Parameters.Add(new OracleParameter("nombre", nombreEquipo));
                    cmd.Parameters.Add(new OracleParameter("ciudad", ciudad));
                    cmd.Parameters.Add(new OracleParameter("email", email));
                    cmd.ExecuteNonQuery();
                }

                lblEstado.Text = $"✔ Equipo guardado con ID: EQ-{idEquipo:D3}";

                // Generar PDF
                string rutaPdf = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), $"{nombreEquipo}_Inscripcion.pdf");
                using var fs = new FileStream(rutaPdf, FileMode.Create);
                var doc = new iTextSharp.text.Document();
                PdfWriter.GetInstance(doc, fs);
                doc.Open();

                doc.Add(new Paragraph($"Torneo: Copa Académica 2025"));
                doc.Add(new Paragraph($"Fecha de inscripción: {DateTime.Now:dd/MM/yyyy}"));
                doc.Add(new Paragraph($" "));
                doc.Add(new Paragraph($"Equipo inscrito:"));
                doc.Add(new Paragraph($"Nombre: {nombreEquipo}"));
                doc.Add(new Paragraph($"Ciudad: {ciudad}"));
                doc.Add(new Paragraph($" "));
                doc.Add(new Paragraph($"✔ El equipo ha sido inscrito exitosamente en el sistema"));
                doc.Add(new Paragraph($"✔ Se ha generado el calendario de partidos"));
                doc.Add(new Paragraph($"✔ Se ha asignado ID de equipo: EQ-{idEquipo:D3}"));
                doc.Add(new Paragraph($" "));
                doc.Add(new Paragraph($"Firma digital del sistema"));

                doc.Close();

                lblEstado.Text += "\n🧾 PDF generado correctamente.";

                // Actualizar combo en formulario Jugadores si está abierto
                foreach (Form frm in Application.OpenForms)
                {
                    if (frm is Jugadores jugadores)
                    {
                        jugadores.AgregarEquipoAlCombo(idEquipo, nombreEquipo);
                        break;
                    }
                }




            }


            catch (Exception ex)
            {
                lblEstado.Text = $"❌ Error: {ex.Message}";
            }
            

        }

        private void btnGenerarPdf_Click(object sender, EventArgs e)
        {
            string nombreEquipo = txtNombreEquipo.Text.Trim();
            string ciudad = txtCiudad.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombreEquipo) || string.IsNullOrWhiteSpace(ciudad) || string.IsNullOrWhiteSpace(email))
            {
                lblEstado.Text = "❌ Completa todos los campos antes de generar el PDF.";
                return;
            }

            try
            {
                string rutaPdf = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), $"{nombreEquipo}_Inscripcion.pdf");

                // Tamaño 4x6 pulgadas
                var pageSize = new iTextSharp.text.Rectangle(288f, 432f); // 72 puntos por pulgada
                var doc = new iTextSharp.text.Document(pageSize, 20f, 20f, 20f, 20f);

                using var fs = new FileStream(rutaPdf, FileMode.Create);
                PdfWriter.GetInstance(doc, fs);
                doc.Open();

                // Fuentes
                var fontTitulo = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14);
                var fontNormal = FontFactory.GetFont(FontFactory.HELVETICA, 11);
                var fontResaltado = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.Green);

                // Encabezado
                doc.Add(new Paragraph("Copa Académica 2025", fontTitulo) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph($"Fecha de inscripción: {DateTime.Now:dd/MM/yyyy}", fontNormal) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph(" "));

                // Datos del equipo
                doc.Add(new Paragraph("🏆 Equipo inscrito", fontResaltado));
                doc.Add(new Paragraph($"Nombre: {nombreEquipo}", fontNormal));
                doc.Add(new Paragraph($"Ciudad: {ciudad}", fontNormal));
                doc.Add(new Paragraph(" "));

                // Confirmación
                doc.Add(new Paragraph("✅ El equipo ha sido inscrito exitosamente en el sistema.", fontNormal));

                doc.Close();
                lblEstado.Text = "🧾 PDF generado correctamente.";
            }
            catch (Exception ex)
            {
                lblEstado.Text = $"❌ Error al generar PDF: {ex.Message}";
            }
        }



        private void btnEnviarCorreo_Click(object sender, EventArgs e)
        {
            string nombreEquipo = txtNombreEquipo.Text.Trim();
            string emailDestino = txtEmail.Text.Trim();
            string rutaPdf = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), $"{nombreEquipo}_Inscripcion.pdf");

            if (!File.Exists(rutaPdf))
            {
                lblEstado.Text = "❌ El PDF no existe. Primero genera el PDF.";
                return;
            }

            try
            {
                MailMessage mensaje = new MailMessage();
                mensaje.From = new MailAddress("ic0467031@gmail.com"); // ← Tu correo Gmail
                mensaje.To.Add(emailDestino);
                mensaje.Subject = "Comprobante de inscripción - Torneo";
                mensaje.Body = $"Hola {nombreEquipo},\n\nAdjunto encontrarás el comprobante de inscripción al torneo Copa Académica 2025.\n\nSaludos,\nSistema de Torneos";
                mensaje.Attachments.Add(new Attachment(rutaPdf));

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential("ic0467031@gmail.com", "phvsvpnckoltxyrp"); // ← Reemplaza con la contraseña de aplicación
                smtp.EnableSsl = true;

                smtp.Send(mensaje);
                lblEstado.Text = "📨 Correo enviado correctamente.";
                MessageBox.Show("Correo enviado exitosamente al equipo.", "Confirmación", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblEstado.Text = $"❌ Error al enviar correo: {ex.Message}";
                MessageBox.Show("Hubo un error al enviar el correo.\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminarEquipo_Click(object sender, EventArgs e)
        {
            string nombreEquipo = txtNombreEquipo.Text.Trim();
            string connStr = "User Id=system;Password=Oracle123#;Data Source=localhost:1521/XE;";

            if (string.IsNullOrWhiteSpace(nombreEquipo))
            {
                lblEstado.Text = "❌ Ingresa el nombre del equipo a eliminar.";
                return;
            }

            try
            {
                using var conn = new OracleConnection(connStr);
                conn.Open();

                using var cmd = conn.CreateCommand();
                cmd.CommandText = "DELETE FROM equipos WHERE LOWER(nombre_equipo) = LOWER(:nombre)";
                cmd.Parameters.Add(new OracleParameter("nombre", nombreEquipo));
                int filasAfectadas = cmd.ExecuteNonQuery();

                if (filasAfectadas > 0)
                {
                    lblEstado.Text = $"🗑️ Equipo '{nombreEquipo}' eliminado correctamente.";
                }
                else
                {
                    lblEstado.Text = $"⚠️ No se encontró el equipo '{nombreEquipo}' en la base de datos.";
                }
            }
            catch (Exception ex)
            {
                lblEstado.Text = $"❌ Error al eliminar equipo: {ex.Message}";
            }
        }

        private void btnConsultarEquipo_Click(object sender, EventArgs e)
        {
            string nombreEquipo = txtNombreEquipo.Text.Trim();
            string connStr = "User Id=system;Password=Oracle123#;Data Source=localhost:1521/XE;";

            if (string.IsNullOrWhiteSpace(nombreEquipo))
            {
                lblEstado.Text = "❌ Ingresa el nombre del equipo a consultar.";
                return;
            }

            try
            {
                using var conn = new OracleConnection(connStr);
                conn.Open();

                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"SELECT ciudad, email_contacto, id_equipo 
                            FROM equipos 
                            WHERE LOWER(nombre_equipo) = LOWER(:nombre)";
                cmd.Parameters.Add(new OracleParameter("nombre", nombreEquipo));

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtCiudad.Text = reader.GetString(0);
                    txtEmail.Text = reader.GetString(1);
                    int idEquipo = reader.GetInt32(2);
                    lblEstado.Text = $"🔍 Equipo encontrado. ID: EQ-{idEquipo:D3}";
                }
                else
                {
                    lblEstado.Text = $"⚠️ No se encontró el equipo '{nombreEquipo}'.";
                }
            }
            catch (Exception ex)
            {
                lblEstado.Text = $"❌ Error al consultar equipo: {ex.Message}";
            }
        }

       

    }
}