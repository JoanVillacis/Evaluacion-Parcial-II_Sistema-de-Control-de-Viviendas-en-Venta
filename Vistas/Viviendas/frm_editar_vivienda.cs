using Inmobilaria_Eva2.Controles;
using Inmobilaria_Eva2.Modelos;
using Inmobilaria_Eva2.Config;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Inmobilaria_Eva2.Vistas.Viviendas
{
    public partial class frm_editar_vivienda : Form
    {
        private readonly Vivienda_Controller _vivienda_Controller = new Vivienda_Controller();
        private int _id;
        public frm_editar_vivienda()
        {
            InitializeComponent();
        }

        public frm_editar_vivienda(int id) : this()
        {
            _id = id;
            Cargar_Vivienda();
        }

        private void Cargar_Vivienda()
        {
            try
            {
                var vivienda = _vivienda_Controller.uno(_id);
                if (vivienda == null)
                {
                    MessageBox.Show("Vivienda no encontrada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                txt_Dirrecion.Text = vivienda.Direccion_Inmueble;
                txt_Ciudad.Text = vivienda.Ciudad; // ahora mapeado
                txt_Precio.Text = vivienda.Precio_Venta.ToString();
                txt_Metros.Text = vivienda.Metros_Cuadrados.ToString();
                txt_Descripcion.Text = vivienda.Descripcion_Detallada;
                txt_Banio.Text = vivienda.Banios.ToString();
                txt_Habitaciones.Text = vivienda.Habitaciones.ToString();
                chk_Estado.Checked = vivienda.Esta_Activo;

                // Cargar estados
                using var db = new sqlServer_dbcontext();
                var tipos = db.Estados_Vivienda.AsNoTracking().Select(s => new { s.Id, s.Descripcion_Estado }).ToList();
                cmb_Tipo.DisplayMember = "Descripcion_Estado";
                cmb_Tipo.ValueMember = "Id";
                cmb_Tipo.DataSource = tipos;
                cmb_Tipo.SelectedValue = vivienda.Id_Estado;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar vivienda: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Guardar_Click(object sender, EventArgs e)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(txt_Dirrecion.Text) || string.IsNullOrWhiteSpace(txt_Precio.Text) || string.IsNullOrWhiteSpace(txt_Metros.Text))
            {
                MessageBox.Show("Complete los campos obligatorios para guardar la vivienda", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txt_Precio.Text.Trim(), out var precio))
            {
                MessageBox.Show("El precio ingresado no es válido", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_Precio.Focus();
                return;
            }
            if (!decimal.TryParse(txt_Metros.Text.Trim(), out var metros))
            {
                MessageBox.Show("Los metros ingresados no son válidos", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_Metros.Focus();
                return;
            }
            int banios = 0;
            int.TryParse(txt_Banio.Text.Trim(), out banios);
            int id_estado = 0;
            if (cmb_Tipo.SelectedValue != null && int.TryParse(cmb_Tipo.SelectedValue.ToString(), out var val)) id_estado = val;

            var vivienda = new Vivienda_Model
            {
                Id = _id,
                Direccion_Inmueble = txt_Dirrecion.Text.Trim(),
                Precio_Venta = precio,
                Metros_Cuadrados = metros,
                Descripcion_Detallada = txt_Descripcion.Text.Trim(),
                Id_Estado = id_estado,
                Ciudad = txt_Ciudad.Text.Trim(),
                Banios = banios,
                Habitaciones = int.TryParse(txt_Habitaciones.Text.Trim(), out var h) ? h :0,
                Esta_Activo = chk_Estado.Checked
            };

            var resultado = _vivienda_Controller.actualizar(vivienda);
            if (resultado != "ok")
            {
                MessageBox.Show(resultado, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Vivienda actualizada con éxito", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        public void limpiar_cajas()
        {
            txt_Dirrecion.Text = string.Empty;
            txt_Ciudad.Text = string.Empty;
            txt_Precio.Text = string.Empty;
            txt_Metros.Text = string.Empty;
            txt_Habitaciones.Text = string.Empty;
            txt_Banio.Text = string.Empty;
            txt_Descripcion.Text = string.Empty;
            chk_Estado.Checked = false;
            if (cmb_Tipo.Items.Count > 0) cmb_Tipo.SelectedIndex = 0;
        }
    }
}
