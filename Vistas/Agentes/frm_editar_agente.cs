using Inmobilaria_Eva2.Config;
using Inmobilaria_Eva2.Controles;
using Inmobilaria_Eva2.Modelos;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace Inmobilaria_Eva2.Vistas.Agentes
{
    public partial class frm_editar_agente : Form
    {
        int _id;
        private readonly Agente_Controller _agente_Controller = new Agente_Controller();
        private readonly Login_Controller _login_Controller = new Login_Controller();

        public frm_editar_agente(int id)
        {
            InitializeComponent();
            _id = id;
            Cargar_Agente();
        }

        private void btn_Salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public bool validaciones()
        {
            if (txt_Nombres.Text.Trim() == "" ||
                txt_Telefono.Text.Trim() == "" || txt_Apellidos.Text.Trim() == "")
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public void limpiar_cajas()
        {
            txt_Apellidos.Text = "";
            txt_Nombres.Text = "";
            txt_Correo.Text = "";
            txt_Cedula.Text = "";
            txt_Telefono.Text = "";
            txt_Contrasenia.Text = "";
            chk_Estado.Checked = false;

        }

        private void txt_Contrasenia_Leave(object sender, EventArgs e)
        {
            bool ok = Regex.IsMatch(txt_Correo.Text,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                RegexOptions.IgnoreCase);
            if (!ok)
            {
                txt_Correo.Text = "";
                txt_Correo.Focus();
                MessageBox.Show("El correo no tiene un formato valido");
                return;
            }
        }

        private void Cargar_Agente()
        {
            try
            {
                var agente = _agente_Controller.uno(_id);
                if (agente == null)
                {
                    MessageBox.Show("Agente no encontrado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                txt_Nombres.Text = agente.Nombre;
                txt_Apellidos.Text = agente.Apellido;
                txt_Cedula.Text = agente.Codigo_Empleado;
                txt_Telefono.Text = agente.Telefono_Contacto;
                chk_Estado.Checked = agente.Esta_Activo;

                // Cargar credenciales si existen
                using (var db = new sqlServer_dbcontext())
                {
                    var login = db.Logins.AsNoTracking().FirstOrDefault(l => l.Id_Agente == _id);
                    if (login != null)
                    {
                        txt_Correo.Text = login.Correo_Acceso;
                        txt_Contrasenia.Text = login.Clave; // si guarda en claro
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar agente: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Guardar_Click(object sender, EventArgs e)
        {
            if (!validaciones())
            {
                MessageBox.Show("Complete los campos para guardar el agente");
                return;
            }

            var agente = new Agente_Model
            {
                Id = _id,
                Nombre = txt_Nombres.Text.Trim(),
                Apellido = txt_Apellidos.Text.Trim(),
                Codigo_Empleado = txt_Cedula.Text.Trim(),
                Telefono_Contacto = txt_Telefono.Text.Trim(),
                Esta_Activo = chk_Estado.Checked,
                Datos_Acceso = new Login_Model
                {
                    Correo_Acceso = txt_Correo.Text.Trim(),
                    Clave = txt_Contrasenia.Text.Trim(),
                    Rol_Permisos = "Agente",
                    Id_Agente = _id
                }
            };

            var editar_agente = _agente_Controller.actualizar(agente);
            if (editar_agente != "ok")
            {
                MessageBox.Show(editar_agente);
            }
            else
            {
                MessageBox.Show("Agente editado con éxito");
                this.Close();
            }
        }

        private void btn_Cancelar_Click(object sender, EventArgs e)
        {
            limpiar_cajas();
        }
    }
}
