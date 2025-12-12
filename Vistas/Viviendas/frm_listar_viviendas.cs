using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Inmobilaria_Eva2.Controles;

namespace Inmobilaria_Eva2.Vistas.Viviendas
{
    public partial class frm_listar_viviendas : Form
    {
        private readonly Vivienda_Controller _vivienda_Controller = new Vivienda_Controller();
        public frm_listar_viviendas()
        {
            InitializeComponent();
        }

        private void btn_agregar_Click(object sender, EventArgs e)
        {
            var frm_agregar = new frm_agregar_vivienda();
            var res = frm_agregar.ShowDialog();
            if (res == DialogResult.OK)
            {
                cargar_lista();
            }
        }

        private void frm_listar_viviendas_Load(object sender, EventArgs e)
        {
            cargar_lista();
        }

        public void cargar_lista()
        {
            var lista = _vivienda_Controller.todos()
                .Select(v => new
                {
                    v.Id,
                    v.Direccion_Inmueble,
                    v.Ciudad,
                    Precio = v.Precio_Venta,
                    Metros = v.Metros_Cuadrados,
                    Banios = v.Banios,
                    Estado = v.Esta_Activo ? "Activo" : "Inactivo"
                })
                .ToList();

            dgv_Viviendas.AutoGenerateColumns = true;
            dgv_Viviendas.DataSource = lista;

            if (dgv_Viviendas.Columns["Direccion_Inmueble"] != null)
                dgv_Viviendas.Columns["Direccion_Inmueble"].HeaderText = "Dirección";
            if (dgv_Viviendas.Columns["Ciudad"] != null)
                dgv_Viviendas.Columns["Ciudad"].HeaderText = "Ciudad";
            if (dgv_Viviendas.Columns["Precio"] != null)
                dgv_Viviendas.Columns["Precio"].HeaderText = "Precio";
            if (dgv_Viviendas.Columns["Metros"] != null)
                dgv_Viviendas.Columns["Metros"].HeaderText = "Metros";
            if (dgv_Viviendas.Columns["Banios"] != null)
                dgv_Viviendas.Columns["Banios"].HeaderText = "Baños";
            if (dgv_Viviendas.Columns["Estado"] != null)
                dgv_Viviendas.Columns["Estado"].HeaderText = "Estado";

            if (dgv_Viviendas.Columns["Id"] != null)
                dgv_Viviendas.Columns["Id"].Visible = false;
        }

        private void btn_editar_Click(object sender, EventArgs e)
        {
            if (dgv_Viviendas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una vivienda para editar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id_vivienda = (int)dgv_Viviendas.SelectedRows[0].Cells["Id"].Value;
            var frm_editar = new frm_editar_vivienda(id_vivienda);
            var res = frm_editar.ShowDialog();
            if (res == DialogResult.OK)
            {
                cargar_lista();
            }
        }

        private void btn_eliminar_Click(object sender, EventArgs e)
        {
            if (dgv_Viviendas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una vivienda para eliminar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("¿Está seguro que desea eliminar la vivienda seleccionada?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            int id_vivienda = (int)dgv_Viviendas.SelectedRows[0].Cells["Id"].Value;
            var resultado = _vivienda_Controller.eliminar(id_vivienda);
            if (resultado != "ok")
            {
                MessageBox.Show(resultado, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Vivienda eliminada correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            cargar_lista();
        }

        private void btn_salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
