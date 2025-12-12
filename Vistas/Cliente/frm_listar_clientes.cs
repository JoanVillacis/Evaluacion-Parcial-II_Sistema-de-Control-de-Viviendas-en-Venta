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

namespace Inmobilaria_Eva2.Vistas.Cliente
{
    public partial class frm_listar_clientes : Form
    {
        private readonly Cliente_Controller _cliente_Controller = new Cliente_Controller();
        public frm_listar_clientes()
        {
            InitializeComponent();
        }

        private void frm_listar_clientes_Load(object sender, EventArgs e)
        {
            cargar_lista();
        }

        private void btn_agregar_Click(object sender, EventArgs e)
        {
            var frm_agregar_cliente = new frm_agregar_cliente();
            var res = frm_agregar_cliente.ShowDialog();
            if (res == DialogResult.OK)
            {
                cargar_lista();
            }
        }

        private void btn_editar_Click(object sender, EventArgs e)
        {
            if (dgv_Clientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un cliente para editar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id_cliente = (int)dgv_Clientes.SelectedRows[0].Cells["Id"].Value;
            var frm_editar_cliente = new frm_editar_cliente(id_cliente);
            var res = frm_editar_cliente.ShowDialog();
            if (res == DialogResult.OK)
            {
                cargar_lista();
            }
        }

        private void btn_eliminar_Click(object sender, EventArgs e)
        {
            if (dgv_Clientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un cliente para eliminar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("¿Está seguro que desea eliminar el cliente seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            int id_cliente = (int)dgv_Clientes.SelectedRows[0].Cells["Id"].Value;
            var resultado = _cliente_Controller.eliminar(id_cliente);
            if (resultado != "ok")
            {
                MessageBox.Show(resultado, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Cliente eliminado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            cargar_lista();
        }

        private void btn_salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void cargar_lista()
        {
            var lista = _cliente_Controller.todos()
                .Select(c => new
                {
                    c.Id,
                    Nombre_Completo = c.Nombre + " " + c.Apellido,
                    c.Numero_Identidad,
                    c.Telefono_Movil,
                    c.Correo_Personal,
                    Estado = c.Esta_Activo ? "Activo" : "Inactivo"
                })
                .ToList();

            dgv_Clientes.AutoGenerateColumns = true;
            dgv_Clientes.DataSource = lista;

            if (dgv_Clientes.Columns["Nombre_Completo"] != null)
                dgv_Clientes.Columns["Nombre_Completo"].HeaderText = "Nombre completo";
            if (dgv_Clientes.Columns["Numero_Identidad"] != null)
                dgv_Clientes.Columns["Numero_Identidad"].HeaderText = "Identificación";
            if (dgv_Clientes.Columns["Telefono_Movil"] != null)
                dgv_Clientes.Columns["Telefono_Movil"].HeaderText = "Teléfono";
            if (dgv_Clientes.Columns["Correo_Personal"] != null)
                dgv_Clientes.Columns["Correo_Personal"].HeaderText = "Correo";
            if (dgv_Clientes.Columns["Estado"] != null)
                dgv_Clientes.Columns["Estado"].HeaderText = "Estado";

            if (dgv_Clientes.Columns["Id"] != null)
                dgv_Clientes.Columns["Id"].Visible = false;
        }
    }
}
