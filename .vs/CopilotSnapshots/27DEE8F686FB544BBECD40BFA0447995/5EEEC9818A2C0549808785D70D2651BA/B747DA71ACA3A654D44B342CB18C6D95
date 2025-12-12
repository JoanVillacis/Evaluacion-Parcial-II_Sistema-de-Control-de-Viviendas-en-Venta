using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Inmobilaria_Eva2.Config;
using Inmobilaria_Eva2.Modelos;
using Microsoft.EntityFrameworkCore;

namespace Inmobilaria_Eva2.Controles
{
    public class Contrato_Controller
    {
        private readonly sqlServer_dbcontext _Contrato_Dbcontext = new sqlServer_dbcontext();

        public List<Contrato_Model> todos()
        {
            try
            {
                return _Contrato_Dbcontext.Contratos
                    .AsNoTracking()
                    .Where(c => c.Esta_Activo)
                    .Include(c => c.Agente_Vendedor)
                    .Include(c => c.Cliente_Comprador)
                    .Include(c => c.Inmueble_Vendido)
                    .ToList();
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show(msg, "Error al obtener contratos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new List<Contrato_Model>();
            }
        }

        public Contrato_Model uno(int id)
        {
            try
            {
                return _Contrato_Dbcontext.Contratos
                    .AsNoTracking()
                    .Include(c => c.Agente_Vendedor)
                    .Include(c => c.Cliente_Comprador)
                    .Include(c => c.Inmueble_Vendido)
                    .FirstOrDefault(c => c.Id == id);
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show(msg, "Error al obtener contrato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public string insertar(Contrato_Model contrato)
        {
            if (contrato == null)
            {
                return "Debe completar las cajas de texto para guardar el contrato";
            }

            try
            {
                _Contrato_Dbcontext.Contratos.Add(contrato);
                _Contrato_Dbcontext.SaveChanges();
                return "ok";
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException?.Message ?? ex.Message;
                return msg;
            }
        }

        public string actualizar(Contrato_Model contrato)
        {
            if (contrato == null)
            {
                return "Debe completar las cajas de texto para actualizar el contrato";
            }

            try
            {
                var existente = _Contrato_Dbcontext.Contratos.FirstOrDefault(c => c.Id == contrato.Id);
                if (existente == null)
                {
                    return "Contrato no encontrado";
                }

                existente.Fecha_Firma = contrato.Fecha_Firma;
                existente.Monto_Acordado = contrato.Monto_Acordado;
                existente.Observaciones_Venta = contrato.Observaciones_Venta;
                existente.Id_Agente = contrato.Id_Agente;
                existente.Id_Cliente = contrato.Id_Cliente;
                existente.Id_Vivienda = contrato.Id_Vivienda;
                existente.Esta_Activo = contrato.Esta_Activo;

                _Contrato_Dbcontext.Contratos.Update(existente);
                _Contrato_Dbcontext.SaveChanges();
                return "ok";
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException?.Message ?? ex.Message;
                return msg;
            }
        }

        public string eliminar(int id)
        {
            try
            {
                var contrato = _Contrato_Dbcontext.Contratos.FirstOrDefault(c => c.Id == id);
                if (contrato == null)
                {
                    return "Contrato no encontrado";
                }

                // Marcar como inactivo en lugar de eliminar físicamente
                contrato.Esta_Activo = false;
                _Contrato_Dbcontext.Contratos.Update(contrato);
                _Contrato_Dbcontext.SaveChanges();
                return "ok";
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException?.Message ?? ex.Message;
                return msg;
            }
        }

        public string eliminacion_suave(int id)
        {
            if (id <= 0) return "Error al eliminar, el contrato no existe";
            var contrato = _Contrato_Dbcontext.Contratos.FirstOrDefault(c => c.Id == id);
            if (contrato != null)
            {
                contrato.Esta_Activo = false;
                _Contrato_Dbcontext.SaveChanges();
                return "ok";
            }
            else
            {
                return "Ocurrió un error al guardar";
            }
        }
    }
}
