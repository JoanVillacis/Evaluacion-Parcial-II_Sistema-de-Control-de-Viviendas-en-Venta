using Inmobilaria_Eva2.Controles;
using Inmobilaria_Eva2.Modelos;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Inmobilaria_Eva2.Vistas.Contratos
{
    public partial class frm_listar_contratos : Form
    {
        private readonly Contrato_Controller _contrato_Controller = new Contrato_Controller();
        public frm_listar_contratos()
        {
            InitializeComponent();
        }

        private void frm_listar_contratos_Load(object sender, EventArgs e)
        {
            cargar_lista();
        }

        public void cargar_lista()
        {
            var lista = _contrato_Controller.todos()
                .Select(c => new
                {
                    c.Id,
                    Fecha = c.Fecha_Firma.ToString("yyyy-MM-dd"),
                    Agente = c.Agente_Vendedor != null ? c.Agente_Vendedor.Nombre + " " + c.Agente_Vendedor.Apellido : string.Empty,
                    Cliente = c.Cliente_Comprador != null ? c.Cliente_Comprador.Nombre + " " + c.Cliente_Comprador.Apellido : string.Empty,
                    Vivienda = c.Inmueble_Vendido != null ? c.Inmueble_Vendido.Direccion_Inmueble : string.Empty,
                    Monto = c.Monto_Acordado,
                    Observaciones = c.Observaciones_Venta,
                    Estado = c.Esta_Activo ? "Activo" : "Inactivo"
                })
                .ToList();

            dgv_Contratos.AutoGenerateColumns = true;
            dgv_Contratos.DataSource = lista;

            if (dgv_Contratos.Columns["Fecha"] != null)
                dgv_Contratos.Columns["Fecha"].HeaderText = "Fecha de firma";
            if (dgv_Contratos.Columns["Agente"] != null)
                dgv_Contratos.Columns["Agente"].HeaderText = "Agente";
            if (dgv_Contratos.Columns["Cliente"] != null)
                dgv_Contratos.Columns["Cliente"].HeaderText = "Cliente";
            if (dgv_Contratos.Columns["Vivienda"] != null)
                dgv_Contratos.Columns["Vivienda"].HeaderText = "Vivienda";
            if (dgv_Contratos.Columns["Monto"] != null)
                dgv_Contratos.Columns["Monto"].HeaderText = "Monto";
            if (dgv_Contratos.Columns["Observaciones"] != null)
                dgv_Contratos.Columns["Observaciones"].HeaderText = "Observaciones";
            if (dgv_Contratos.Columns["Estado"] != null)
                dgv_Contratos.Columns["Estado"].HeaderText = "Estado";

            if (dgv_Contratos.Columns["Id"] != null)
                dgv_Contratos.Columns["Id"].Visible = false;
        }

        private void btn_agregar_Click(object sender, EventArgs e)
        {
            var frm_agregar_contrato = new frm_agregar_contrato();
            var res = frm_agregar_contrato.ShowDialog();
            if (res == DialogResult.OK)
            {
                cargar_lista();
            }
        }

        private void btn_editar_Click(object sender, EventArgs e)
        {
            if (dgv_Contratos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un contrato para editar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id_contrato = (int)dgv_Contratos.SelectedRows[0].Cells["Id"].Value;
            var frm_editar = new frm_editar_contrato(id_contrato);
            var res = frm_editar.ShowDialog();
            if (res == DialogResult.OK)
            {
                cargar_lista();
            }
        }

        private void btn_eliminar_Click(object sender, EventArgs e)
        {
            if (dgv_Contratos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un contrato para eliminar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("¿Está seguro que desea eliminar el contrato seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            int id_contrato = (int)dgv_Contratos.SelectedRows[0].Cells["Id"].Value;
            var resultado = _contrato_Controller.eliminar(id_contrato);
            if (resultado != "ok")
            {
                MessageBox.Show(resultado, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Contrato eliminado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            cargar_lista();
        }

        private void btn_salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
