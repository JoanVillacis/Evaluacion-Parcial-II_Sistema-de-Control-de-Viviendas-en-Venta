using Inmobilaria_Eva2.Vistas.Agentes;
using Inmobilaria_Eva2.Vistas.Cliente;
using Inmobilaria_Eva2.Vistas.Contratos;
using Inmobilaria_Eva2.Vistas.Viviendas;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inmobilaria_Eva2.Vistas.Principal
{
    public partial class frm_dashboard : Form
    {
        public frm_dashboard()
        {
            InitializeComponent();
        }

        private void listarAgentesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm_listar_Agentes = new frm_listar_Agentes();
            frm_listar_Agentes.ShowDialog();
        }

        private void agregarAgenteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm_agregar_Agente = new frm_agregar_agente();
            frm_agregar_Agente.ShowDialog();
        }

        private void editarAgenteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm_listar_Agentes = new frm_listar_Agentes();
            frm_listar_Agentes.ShowDialog();
        }

        private void eliminarAgenteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm_listar_Agentes = new frm_listar_Agentes();
            frm_listar_Agentes.ShowDialog();
        }

        private void listarClientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm_listar_clientes = new frm_listar_clientes();
            frm_listar_clientes.ShowDialog();
        }

        private void agregarClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm_agregar_cliente = new frm_agregar_cliente();
            frm_agregar_cliente.ShowDialog();
        }

        private void editarClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm_listar_clientes = new frm_listar_clientes();
            frm_listar_clientes.ShowDialog();
        }

        private void eliminarClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm_listar_clientes = new frm_listar_clientes();
            frm_listar_clientes.ShowDialog();
        }

        private void listarViviendasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm_listar_viviendas = new frm_listar_viviendas();
            frm_listar_viviendas.ShowDialog();
        }

        private void listarContratosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm_listar_contratos = new frm_listar_contratos();
            frm_listar_contratos.ShowDialog();
        }

        private void agregarContratoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm_agregar_contrato = new frm_agregar_contrato();
            frm_agregar_contrato.ShowDialog();
        }

        private void editarContratoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm_listar_contratos = new frm_listar_contratos();
            frm_listar_contratos.ShowDialog();
        }

        private void eliminarContratoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm_listar_contratos = new frm_listar_contratos();
            frm_listar_contratos.ShowDialog();
        }
    }
}
