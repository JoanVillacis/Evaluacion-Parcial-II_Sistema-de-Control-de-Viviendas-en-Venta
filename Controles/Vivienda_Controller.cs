using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Inmobilaria_Eva2.Config;
using Inmobilaria_Eva2.Modelos;
using Microsoft.EntityFrameworkCore;

namespace Inmobilaria_Eva2.Controles
{
    public class Vivienda_Controller
    {
        private readonly sqlServer_dbcontext _Vivienda_Dbcontext = new sqlServer_dbcontext();

        public List<Vivienda_Model> todos()
        {
            try
            {
                return _Vivienda_Dbcontext.Viviendas
                    .AsNoTracking()
                    .Where(v => v.Esta_Activo)
                    .Include(v => v.Estado_Actual)
                    .ToList();
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show(msg, "Error al obtener viviendas", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new List<Vivienda_Model>();
            }
        }

        public Vivienda_Model uno(int id)
        {
            try
            {
                return _Vivienda_Dbcontext.Viviendas
                    .AsNoTracking()
                    .Include(v => v.Estado_Actual)
                    .FirstOrDefault(v => v.Id == id);
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show(msg, "Error al obtener vivienda", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public string insertar(Vivienda_Model vivienda)
        {
            if (vivienda == null)
            {
                return "Debe completar las cajas de texto para guardar la vivienda";
            }

            try
            {
                _Vivienda_Dbcontext.Viviendas.Add(vivienda);
                _Vivienda_Dbcontext.SaveChanges();
                return "ok";
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException?.Message ?? ex.Message;
                return msg;
            }
        }

        public string actualizar(Vivienda_Model vivienda)
        {
            if (vivienda == null)
            {
                return "Debe completar las cajas de texto para actualizar la vivienda";
            }

            try
            {
                var existente = _Vivienda_Dbcontext.Viviendas.FirstOrDefault(v => v.Id == vivienda.Id);
                if (existente == null)
                {
                    return "Vivienda no encontrada";
                }

                existente.Direccion_Inmueble = vivienda.Direccion_Inmueble;
                existente.Precio_Venta = vivienda.Precio_Venta;
                existente.Metros_Cuadrados = vivienda.Metros_Cuadrados;
                existente.Descripcion_Detallada = vivienda.Descripcion_Detallada;
                existente.Id_Estado = vivienda.Id_Estado;
                // Asignar campos nuevos añadidos a modelo
                existente.Ciudad = vivienda.Ciudad;
                existente.Banios = vivienda.Banios;
                existente.Habitaciones = vivienda.Habitaciones;
                existente.Esta_Activo = vivienda.Esta_Activo;

                _Vivienda_Dbcontext.Viviendas.Update(existente);
                _Vivienda_Dbcontext.SaveChanges();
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
                var vivienda = _Vivienda_Dbcontext.Viviendas.FirstOrDefault(v => v.Id == id);
                if (vivienda == null)
                {
                    return "Vivienda no encontrada";
                }

                bool tiene_contrato = _Vivienda_Dbcontext.Contratos.Any(c => c.Id_Vivienda == id && c.Esta_Activo);
                if (tiene_contrato)
                {
                    return "No se puede eliminar la vivienda porque tiene contratos activos asociados.";
                }

                vivienda.Esta_Activo = false;
                _Vivienda_Dbcontext.Viviendas.Update(vivienda);
                _Vivienda_Dbcontext.SaveChanges();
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
            if (id <= 0) return "Error al eliminar, la vivienda no existe";
            var vivienda = _Vivienda_Dbcontext.Viviendas.FirstOrDefault(v => v.Id == id);
            if (vivienda != null)
            {
                vivienda.Esta_Activo = false;
                _Vivienda_Dbcontext.SaveChanges();
                return "ok";
            }
            else
            {
                return "Ocurrió un error al guardar";
            }
        }
    }
}
