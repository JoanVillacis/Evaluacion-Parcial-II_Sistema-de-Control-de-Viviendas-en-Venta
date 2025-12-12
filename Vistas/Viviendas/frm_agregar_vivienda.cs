using Inmobilaria_Eva2.Controles;
using Inmobilaria_Eva2.Config;
using Inmobilaria_Eva2.Modelos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Inmobilaria_Eva2.Vistas.Viviendas
{
    public partial class frm_agregar_vivienda : Form
    {
        private readonly Vivienda_Controller _vivienda_Controller = new Vivienda_Controller();

        public frm_agregar_vivienda()
        {
            InitializeComponent();
        }

        private void btn_Guardar_Click(object sender, EventArgs e)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(txt_Dirrecion.Text) ||
                string.IsNullOrWhiteSpace(txt_Ciudad.Text) ||
                string.IsNullOrWhiteSpace(txt_Precio.Text) ||
                string.IsNullOrWhiteSpace(txt_Metros.Text))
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

            int habitaciones = 0;
            int.TryParse(txt_Habitaciones.Text.Trim(), out habitaciones);
            int banios = 0;
            int.TryParse(txt_Banio.Text.Trim(), out banios);

            int id_estado = 0;
            if (cmb_Tipo.SelectedValue != null && int.TryParse(cmb_Tipo.SelectedValue.ToString(), out var val))
            {
                id_estado = val;
            }

            var vivienda = new Vivienda_Model
            {
                Direccion_Inmueble = txt_Dirrecion.Text.Trim(),
                Precio_Venta = precio,
                Metros_Cuadrados = metros,
                Descripcion_Detallada = txt_Descripcion.Text.Trim(),
                Id_Estado = id_estado,
                Ciudad = txt_Ciudad.Text.Trim(),
                Banios = banios,
                Habitaciones = habitaciones,
                Esta_Activo = chk_Estado.Checked

                // Habitaciones no esta mapeado en el modelo actual
            };

            var resultado = _vivienda_Controller.insertar(vivienda);
            if (resultado != "ok")
            {
                MessageBox.Show(resultado, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Vivienda guardada con éxito", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void frm_agregar_vivienda_Load(object sender, EventArgs e)
        {
            // Cargar tipos/estados en el combo
            try
            {
                using var db = new sqlServer_dbcontext();
                var tipos = db.Estados_Vivienda
                    .AsNoTracking()
                    .Select(s => new { s.Id, s.Descripcion_Estado })
                    .ToList();
                cmb_Tipo.DisplayMember = "Descripcion_Estado";
                cmb_Tipo.ValueMember = "Id";
                cmb_Tipo.DataSource = tipos;
                if (tipos.Any()) cmb_Tipo.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar tipos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
