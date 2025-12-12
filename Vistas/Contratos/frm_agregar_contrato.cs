using Inmobilaria_Eva2.Controles;
using Inmobilaria_Eva2.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace Inmobilaria_Eva2.Vistas.Contratos
{
    public partial class frm_agregar_contrato : Form
    {
        private readonly Contrato_Controller _contrato_Controller = new Contrato_Controller();
        private readonly Cliente_Controller _cliente_Controller = new Cliente_Controller();
        private readonly Vivienda_Controller _vivienda_Controller = new Vivienda_Controller();

        private List<Cliente_Model> _listaClientes = new List<Cliente_Model>();
        private List<Vivienda_Model> _listaViviendas = new List<Vivienda_Model>();

        public frm_agregar_contrato()
        {
            InitializeComponent();
        }

        private void frm_agregar_contrato_Load(object sender, EventArgs e)
        {
            Cargar_Agentes();
            Cargar_Listas();
        }

        private void Cargar_Agentes()
        {
            try
            {
                using var db = new Inmobilaria_Eva2.Config.sqlServer_dbcontext();
                var agentes = db.Agentes.AsNoTracking().Where(a => a.Esta_Activo).Select(a => new { a.Id, NombreCompleto = a.Nombre + " " + a.Apellido }).ToList();
                cmb_Agente.DisplayMember = "NombreCompleto";
                cmb_Agente.ValueMember = "Id";
                cmb_Agente.DataSource = agentes;
                if (agentes.Any()) cmb_Agente.SelectedIndex =0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar agentes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Cargar_Listas()
        {
            // Cargar clientes
            _listaClientes = _cliente_Controller.todos();
            var clientesDisplay = _listaClientes.Select(c => new
            {
                c.Id,
                Display = $"{c.Nombre} {c.Apellido} | {c.Numero_Identidad} | {c.Correo_Personal}"
            }).ToList();
            // Insertar encabezado
            clientesDisplay.Insert(0, new { Id = -1, Display = "Nombre completo | Cédula | Correo" });
            lst_lista_clientes.DataSource = clientesDisplay;
            lst_lista_clientes.DisplayMember = "Display";
            lst_lista_clientes.ValueMember = "Id";

            // Cargar viviendas
            _listaViviendas = _vivienda_Controller.todos();
            var viviendasDisplay = _listaViviendas.Select(v => new
            {
                v.Id,
                Display = $"{v.Direccion_Inmueble} | {v.Precio_Venta:C} | {v.Metros_Cuadrados} m2 | {v.Descripcion_Detallada}"
            }).ToList();
            // Insertar encabezado
            viviendasDisplay.Insert(0, new { Id = -1, Display = "Dirección | Precio | Metros | Descripción" });
            lst_lista_viviendas.DataSource = viviendasDisplay;
            lst_lista_viviendas.DisplayMember = "Display";
            lst_lista_viviendas.ValueMember = "Id";

            // Eventos de selección
            lst_lista_clientes.SelectedIndexChanged -= lst_lista_clientes_SelectedIndexChanged;
            lst_lista_clientes.SelectedIndexChanged += lst_lista_clientes_SelectedIndexChanged;
            lst_lista_viviendas.SelectedIndexChanged -= lst_lista_viviendas_SelectedIndexChanged;
            lst_lista_viviendas.SelectedIndexChanged += lst_lista_viviendas_SelectedIndexChanged;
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
        }

        private void lst_lista_viviendas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lst_lista_viviendas.SelectedValue == null) return;
            if (!int.TryParse(lst_lista_viviendas.SelectedValue.ToString(), out var id)) return;
            var vivienda = _listaViviendas.FirstOrDefault(v => v.Id == id);
            if (vivienda != null)
            {
                // Mostrar descripción en el textbox de vivienda
                txt_Vivienda.Text = vivienda.Descripcion_Detallada;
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
                Fecha_Firma = fechaFirma,
                Monto_Acordado = monto,
                Observaciones_Venta = txt_Observaciones.Text.Trim(),
                Id_Agente = agenteId,
                Id_Cliente = clienteId,
                Id_Vivienda = viviendaId,
                Esta_Activo = true
            };

            var resultado = _contrato_Controller.insertar(contrato);
            if (resultado != "ok")
            {
                MessageBox.Show(resultado, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Contrato guardado con éxito", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        public void limpiar_cajas()
        {
            txt_Clliente.Text = string.Empty;
            txt_Vivienda.Text = string.Empty;
            txt_Fecha_Venta.Text = string.Empty;
            txt_Monto_Final.Text = string.Empty;
            txt_Observaciones.Text = string.Empty;
            if (lst_lista_clientes.Items.Count >0) lst_lista_clientes.SelectedIndex = -1;
            if (lst_lista_viviendas.Items.Count >0) lst_lista_viviendas.SelectedIndex = -1;
            // Limpiar la selección del agente 
            if (cmb_Agente != null && cmb_Agente.Items.Count > 0)
            {
                cmb_Agente.SelectedIndex = -1;
            }
        }
    }
}
