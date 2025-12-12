using Inmobilaria_Eva2.Controles;
using Inmobilaria_Eva2.Modelos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Inmobilaria_Eva2.Vistas.Contratos
{
    public partial class frm_editar_contrato : Form
    {
        private readonly Contrato_Controller _contrato_Controller = new Contrato_Controller();
        private readonly Cliente_Controller _cliente_Controller = new Cliente_Controller();
        private readonly Vivienda_Controller _vivienda_Controller = new Vivienda_Controller();
        private int _id;

        private System.Collections.Generic.List<Cliente_Model> _listaClientes = new System.Collections.Generic.List<Cliente_Model>();
        private System.Collections.Generic.List<Vivienda_Model> _listaViviendas = new System.Collections.Generic.List<Vivienda_Model>();

        public frm_editar_contrato()
        {
            InitializeComponent();
            // Asegurar que el botón Guardar invoque al handler
            btn_Guardar.Click -= btn_Guardar_Click;
            btn_Guardar.Click += btn_Guardar_Click;
        }

        public frm_editar_contrato(int id) : this()
        {
            _id = id;
            Cargar_Contrato();
        }

        private void Cargar_Contrato()
        {
            try
            {
                var contrato = _contrato_Controller.uno(_id);
                if (contrato == null)
                {
                    MessageBox.Show("Contrato no encontrado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                // Cargar agentes
                using var db = new Inmobilaria_Eva2.Config.sqlServer_dbcontext();
                var agentes = db.Agentes.AsNoTracking().Where(a => a.Esta_Activo).Select(a => new { a.Id, NombreCompleto = a.Nombre + " " + a.Apellido }).ToList();
                cmb_Agente.DisplayMember = "NombreCompleto";
                cmb_Agente.ValueMember = "Id";
                cmb_Agente.DataSource = agentes;
                cmb_Agente.SelectedValue = contrato.Id_Agente;

                // Cargar listas
                _listaClientes = _cliente_Controller.todos();
                var clientesDisplay = _listaClientes.Select(c => new { c.Id, Display = $"{c.Nombre} {c.Apellido} | {c.Numero_Identidad} | {c.Correo_Personal}" }).ToList();
                lst_lista_clientes.DataSource = clientesDisplay;
                lst_lista_clientes.DisplayMember = "Display";
                lst_lista_clientes.ValueMember = "Id";
                lst_lista_clientes.SelectedValue = contrato.Id_Cliente;
                var clienteSel = _listaClientes.FirstOrDefault(c => c.Id == contrato.Id_Cliente);
                txt_Clliente.Text = clienteSel != null ? clienteSel.Nombre + " " + clienteSel.Apellido : string.Empty;

                _listaViviendas = _vivienda_Controller.todos();
                var viviendasDisplay = _listaViviendas.Select(v => new { v.Id, Display = $"{v.Direccion_Inmueble} | {v.Precio_Venta:C} | {v.Metros_Cuadrados} m2 | {v.Descripcion_Detallada}" }).ToList();
                lst_lista_viviendas.DataSource = viviendasDisplay;
                lst_lista_viviendas.DisplayMember = "Display";
                lst_lista_viviendas.ValueMember = "Id";
                lst_lista_viviendas.SelectedValue = contrato.Id_Vivienda;
                var viviendaSel = _listaViviendas.FirstOrDefault(v => v.Id == contrato.Id_Vivienda);
                txt_Vivienda.Text = viviendaSel != null ? viviendaSel.Descripcion_Detallada : string.Empty;

                txt_Fecha_Venta.Text = contrato.Fecha_Firma.ToString("yyyy-MM-dd");
                txt_Monto_Final.Text = contrato.Monto_Acordado.ToString();
                txt_Observaciones.Text = contrato.Observaciones_Venta;

                // Suscribir eventos para que al cambiar selección se actualicen los textos
                lst_lista_clientes.SelectedIndexChanged -= lst_lista_clientes_SelectedIndexChanged;
                lst_lista_clientes.SelectedIndexChanged += lst_lista_clientes_SelectedIndexChanged;

                lst_lista_viviendas.SelectedIndexChanged -= lst_lista_viviendas_SelectedIndexChanged;
                lst_lista_viviendas.SelectedIndexChanged += lst_lista_viviendas_SelectedIndexChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar contrato: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lst_lista_clientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lst_lista_clientes.SelectedValue == null) return;
            if (!int.TryParse(lst_lista_clientes.SelectedValue.ToString(), out var id)) return;
            var cliente = _listaClientes.FirstOrDefault(c => c.Id == id);
            if (cliente != null)
            {
                txt_Clliente.Text = cliente.Nombre + " " + cliente.Apellido;
            }
            else
            {
                txt_Clliente.Text = string.Empty;
            }
        }

        private void lst_lista_viviendas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lst_lista_viviendas.SelectedValue == null) return;
            if (!int.TryParse(lst_lista_viviendas.SelectedValue.ToString(), out var id)) return;
            var vivienda = _listaViviendas.FirstOrDefault(v => v.Id == id);
            if (vivienda != null)
            {
                txt_Vivienda.Text = vivienda.Descripcion_Detallada;
            }
            else
            {
                txt_Vivienda.Text = string.Empty;
            }
        }

        private void dgv_Agentes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frm_editar_contrato_Load(object sender, EventArgs e)
        {

        }

        private void btn_Salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_Cancelar_Click(object sender, EventArgs e)
        {
            limpiar_cajas();
        }
        public void limpiar_cajas()
        {
            txt_Clliente.Text = string.Empty;
            txt_Vivienda.Text = string.Empty;
            txt_Fecha_Venta.Text = string.Empty;
            txt_Monto_Final.Text = string.Empty;
            txt_Observaciones.Text = string.Empty;
            if (lst_lista_clientes.Items.Count > 0) lst_lista_clientes.SelectedIndex = -1;
            if (lst_lista_viviendas.Items.Count > 0) lst_lista_viviendas.SelectedIndex = -1;
            // Limpiar la selección del agente 
            if (cmb_Agente != null && cmb_Agente.Items.Count > 0)
            {
                cmb_Agente.SelectedIndex = -1;
            }
        }

        private void btn_Guardar_Click(object sender, EventArgs e)
        {
            // Validaciones mínimas
            if (cmb_Agente.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un agente", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (lst_lista_clientes.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un cliente de la lista", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (lst_lista_viviendas.SelectedValue == null)
            {
                MessageBox.Show("Seleccione una vivienda de la lista", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!DateTime.TryParse(txt_Fecha_Venta.Text.Trim(), out var fechaFirma))
            {
                MessageBox.Show("Ingrese una fecha válida (ej.2025-12-31)", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_Fecha_Venta.Focus();
                return;
            }

            if (!decimal.TryParse(txt_Monto_Final.Text.Trim(), out var monto))
            {
                MessageBox.Show("Ingrese un monto válido", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_Monto_Final.Focus();
                return;
            }

            int agenteId = int.Parse(cmb_Agente.SelectedValue.ToString());
            int clienteId = int.Parse(lst_lista_clientes.SelectedValue.ToString());
            int viviendaId = int.Parse(lst_lista_viviendas.SelectedValue.ToString());

            var contrato = new Contrato_Model
            {
                Id = _id,
                Fecha_Firma = fechaFirma,
                Monto_Acordado = monto,
                Observaciones_Venta = txt_Observaciones.Text.Trim(),
                Id_Agente = agenteId,
                Id_Cliente = clienteId,
                Id_Vivienda = viviendaId,
                Esta_Activo = true
            };

            var resultado = _contrato_Controller.actualizar(contrato);
            if (resultado != "ok")
            {
                MessageBox.Show(resultado, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Contrato actualizado con éxito", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
