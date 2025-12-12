using Inmobilaria_Eva2.Config;
using Inmobilaria_Eva2.Controles;
using Inmobilaria_Eva2.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Inmobilaria_Eva2.Vistas.Agentes
{
    public partial class frm_agregar_agente : Form
    {
        private readonly Agente_Controller _agente_Controller = new Agente_Controller();
        private readonly Login_Controller _login_Controller = new Login_Controller();
        public frm_agregar_agente()
        {
            InitializeComponent();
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
                Nombre = txt_Nombres.Text.Trim(),
                Apellido = txt_Apellidos.Text.Trim(),
                Codigo_Empleado = txt_Cedula.Text.Trim(),
                Telefono_Contacto = txt_Telefono.Text.Trim(),
                Esta_Activo = chk_Estado.Checked
            };

            var nuevo_agente = _agente_Controller.insertar(agente);
            if (nuevo_agente != "ok")
            {
                MessageBox.Show(nuevo_agente);
            }
            else
            {
                // Crea el login del agente
                try
                {
                    var login = new Login_Model
                    {
                        Correo_Acceso = txt_Correo.Text.Trim(),
                        Clave = txt_Contrasenia.Text.Trim(),
                        Rol_Permisos = "Agente",
                        Id_Agente = agente.Id
                    };

                    var resultado_login = _login_Controller.insertar(login);
                    if (resultado_login != "ok")
                    {
                        MessageBox.Show($"Agente guardado. Error al crear las credendiales correo o contraseña: {resultado_login}");
                    }
                    else
                    {
                        MessageBox.Show("Agente y login guardados con éxito");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Agente guardado. Error al crear login: {ex.Message}");
                }

                limpiar_cajas();
                this.Close();
            }
        }

        public bool validaciones()
        {
            if (string.IsNullOrWhiteSpace(txt_Nombres.Text) ||
                string.IsNullOrWhiteSpace(txt_Apellidos.Text) ||
                string.IsNullOrWhiteSpace(txt_Cedula.Text) ||
                string.IsNullOrWhiteSpace(txt_Telefono.Text) ||
                !chk_Estado.Checked)
            {
                return false;
            }
            return true;
        }

        public void limpiar_cajas()
        {
            txt_Nombres.Text = "";
            txt_Apellidos.Text = "";
            txt_Telefono.Text = "";
            txt_Correo.Text = "";
            txt_Cedula.Text = "";
            chk_Estado.Checked = false;
        }

        private void txt_Correo_Leave(object sender, EventArgs e)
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

            // Verificar si el correo ya existe en la tabla de Logins
            try
            {
                var existe = _agente_Controller.Email_Existe(txt_Correo.Text.Trim());
                if (existe)
                {
                    MessageBox.Show("El correo ya existe en el sistema");
                    txt_Correo.Text = "";
                    txt_Correo.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al verificar el correo: {ex.Message}");
            }
        }

        private void btn_Cancelar_Click(object sender, EventArgs e)
        {
            limpiar_cajas();
        }
    }
}
