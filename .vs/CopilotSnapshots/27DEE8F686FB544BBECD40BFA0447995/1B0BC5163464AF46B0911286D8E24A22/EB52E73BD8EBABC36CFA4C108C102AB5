using Inmobilaria_Eva2.Controles;

namespace Inmobilaria_Eva2.Vistas.Agentes
{
    public partial class frm_listar_Agentes : Form
    {
        private readonly Agente_Controller _agente_Controller = new Agente_Controller();
        public frm_listar_Agentes()
        {
            InitializeComponent();
        }

        private void btn_salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_agregar_Click(object sender, EventArgs e)
        {
            var frm_agregar_Agente = new frm_agregar_agente();
            frm_agregar_Agente.ShowDialog();
            cargar_lista();
        }

        private void frm_listar_Agentes_Load(object sender, EventArgs e)
        {
            cargar_lista();
        }
        public void cargar_lista()
        {
            // Obtener lista de agentes y proyectar para incluir Nombre_Completo
            var lista = _agente_Controller.todos()
                .Select(a => new
                {
                    a.Id,
                    Nombre_Completo = a.Nombre_Completo,
                    a.Codigo_Empleado,
                    a.Telefono_Contacto,
                    Estado = a.Esta_Activo ? "Activo" : "Inactivo"
                })
                .ToList();

            dgv_Agentes.AutoGenerateColumns = true;
            dgv_Agentes.DataSource = lista;

            // Ajustar encabezados
            if (dgv_Agentes.Columns["Nombre_Completo"] != null)
                dgv_Agentes.Columns["Nombre_Completo"].HeaderText = "Nombre completo";
            if (dgv_Agentes.Columns["Codigo_Empleado"] != null)
                dgv_Agentes.Columns["Codigo_Empleado"].HeaderText = "Código";
            if (dgv_Agentes.Columns["Telefono_Contacto"] != null)
                dgv_Agentes.Columns["Telefono_Contacto"].HeaderText = "Teléfono";
            if (dgv_Agentes.Columns["Estado"] != null)
                dgv_Agentes.Columns["Estado"].HeaderText = "Estado";

            //Ocultar columna Id
            if (dgv_Agentes.Columns["Id"] != null)
                dgv_Agentes.Columns["Id"].Visible = false;
        }

        private void btn_editar_Click(object sender, EventArgs e)
        {
            if (dgv_Agentes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un agente para editar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                int id_Agente = (int)dgv_Agentes.SelectedRows[0].Cells["Id"].Value;
                var frm_editar_Agente = new frm_editar_agente(id_Agente);
                frm_editar_Agente.ShowDialog();
                cargar_lista();
            }
        }

        private void btn_eliminar_Click(object sender, EventArgs e)
        {
            if (dgv_Agentes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un agente para eliminar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("¿Está seguro que desea eliminar el agente seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
            {
                return;
            }

            int id_Agente = (int)dgv_Agentes.SelectedRows[0].Cells["Id"].Value;
            var resultado = _agente_Controller.eliminar(id_Agente);
            if (resultado != "ok")
            {
                MessageBox.Show(resultado, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Agente eliminado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            cargar_lista();
        }
    }
}
