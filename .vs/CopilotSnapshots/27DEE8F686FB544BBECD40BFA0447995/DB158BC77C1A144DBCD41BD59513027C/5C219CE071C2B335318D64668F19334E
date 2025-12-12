using Inmobilaria_Eva2.Controles;
using Inmobilaria_Eva2.Modelos;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Inmobilaria_Eva2.Vistas.Cliente
{
    public partial class frm_editar_cliente : Form
    {
        private readonly Cliente_Controller _cliente_Controller = new Cliente_Controller();
        private int _id;

        public frm_editar_cliente()
        {
            InitializeComponent();
        }

        // Nuevo constructor que recibe el id del cliente a editar
        public frm_editar_cliente(int id) : this()
        {
            _id = id;
            Cargar_Cliente();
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
                Id = _id,
                Nombre = txt_Nombres.Text.Trim(),
                Apellido = txt_Apellidos.Text.Trim(),
                Numero_Identidad = txt_Cedula.Text.Trim(),
                Telefono_Movil = txt_Telefono.Text.Trim(),
                Correo_Personal = txt_Correo.Text.Trim(),
                Esta_Activo = chk_Estado.Checked
            };

            var resultado = _cliente_Controller.editar(cliente);
            if (resultado != "ok")
            {
                MessageBox.Show(resultado, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Cliente actualizado con éxito", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
        }

        public bool validaciones()
        {
            if (string.IsNullOrWhiteSpace(txt_Nombres.Text) ||
                string.IsNullOrWhiteSpace(txt_Apellidos.Text) ||
                string.IsNullOrWhiteSpace(txt_Cedula.Text) ||
                string.IsNullOrWhiteSpace(txt_Telefono.Text))
            {
                return false;
            }
            return true;
        }

        public void limpiar_cajas()
        {
            txt_Apellidos.Text = string.Empty;
            txt_Nombres.Text = string.Empty;
            txt_Correo.Text = string.Empty;
            txt_Cedula.Text = string.Empty;
            txt_Telefono.Text = string.Empty;
            chk_Estado.Checked = false;
        }

        private void Cargar_Cliente()
        {
            try
            {
                var cliente = _cliente_Controller.uno(_id);
                if (cliente == null)
                {
                    MessageBox.Show("Cliente no encontrado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                txt_Nombres.Text = cliente.Nombre;
                txt_Apellidos.Text = cliente.Apellido;
                txt_Cedula.Text = cliente.Numero_Identidad;
                txt_Telefono.Text = cliente.Telefono_Movil;
                txt_Correo.Text = cliente.Correo_Personal;
                chk_Estado.Checked = cliente.Esta_Activo;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar cliente: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
