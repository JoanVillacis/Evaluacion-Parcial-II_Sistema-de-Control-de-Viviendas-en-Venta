using Inmobilaria_Eva2.Controles;
using Inmobilaria_Eva2.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inmobilaria_Eva2.Vistas.Cliente
{
    public partial class frm_agregar_cliente : Form
    {
        private readonly Cliente_Controller _cliente_Controller = new Cliente_Controller();
        public frm_agregar_cliente()
        {
            InitializeComponent();
        }

        private void btn_Guardar_Click(object sender, EventArgs e)
        {
            if (!validaciones())
            {
                MessageBox.Show("Complete los campos obligatorios para guardar el cliente", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var cliente = new Cliente_Model
            {
                Nombre = txt_Nombres.Text.Trim(),
                Apellido = txt_Apellidos.Text.Trim(),
                Numero_Identidad = txt_Cedula.Text.Trim(),
                Telefono_Movil = txt_Telefono.Text.Trim(),
                Correo_Personal = txt_Correo.Text.Trim(),
                Esta_Activo = chk_Estado.Checked
            };

            var resultado = _cliente_Controller.insertar(cliente);
            if (resultado != "ok")
            {
                MessageBox.Show(resultado, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Cliente guardado con éxito", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                limpiar_cajas();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btn_Cancelar_Click(object sender, EventArgs e)
        {
            limpiar_cajas();
        }

        private void btn_Salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txt_Correo_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_Correo.Text)) return;

            bool ok = System.Text.RegularExpressions.Regex.IsMatch(txt_Correo.Text,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (!ok)
            {
                txt_Correo.Text = "";
                txt_Correo.Focus();
                MessageBox.Show("El correo no tiene un formato válido", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Verificar si el correo ya existe
            try
            {
                var existe = _cliente_Controller.Email_Existe(txt_Correo.Text.Trim());
                if (existe)
                {
                    MessageBox.Show("El correo ya existe en la base de datos", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txt_Correo.Text = "";
                    txt_Correo.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al verificar el correo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            txt_Nombres.Text = string.Empty;
            txt_Apellidos.Text = string.Empty;
            txt_Cedula.Text = string.Empty;
            txt_Telefono.Text = string.Empty;
            txt_Correo.Text = string.Empty;
            chk_Estado.Checked = false;
        }
    }
}
