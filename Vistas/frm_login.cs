using System.Text.RegularExpressions;
using Inmobilaria_Eva2.Vistas.Principal;
using Inmobilaria_Eva2.Controles;
using Inmobilaria_Eva2.Modelos;

namespace Inmobilaria_Eva2
{
    public partial class frm_login : Form
    {
        private readonly Login_Controller _login_Controller = new Login_Controller();
        int _contador = 3;

        public frm_login()
        {
            InitializeComponent();
        }

        private void btn_Login_Click(object sender, EventArgs e)
        {
            var usuario = _login_Controller.Authenticate(txt_Correo.Text.Trim(), txt_Pwd.Text.Trim());
            if (usuario != null)
            {
                Globales.usuario_Logueado = usuario;
                MessageBox.Show("Inicio de sesión exitoso");

                var dash = new frm_dashboard();
                dash.Show();
                this.Hide();
            }
            else
            {
                _contador--;
                if (_contador == 0)
                {
                    MessageBox.Show("Usted ha sobrepasado el número de intentos");
                    this.Close();
                }
                else
                {
                    MessageBox.Show($"Credenciales incorrectas, le quedan {_contador} intentos");
                }
            }
        }

        private void btn_Cancelar_Click(object sender, EventArgs e)
        {
            // Limpiar campos
            txt_Correo.Text = string.Empty;
            txt_Pwd.Text = string.Empty;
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
                MessageBox.Show("El correo no tiene un formato válido");
            }
        }
    }
}
