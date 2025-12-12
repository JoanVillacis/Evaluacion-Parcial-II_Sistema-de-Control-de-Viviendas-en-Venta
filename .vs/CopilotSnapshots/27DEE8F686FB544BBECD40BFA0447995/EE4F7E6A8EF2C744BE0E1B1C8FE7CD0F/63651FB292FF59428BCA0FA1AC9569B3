using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Inmobilaria_Eva2.Config;
using Inmobilaria_Eva2.Modelos;
using Microsoft.EntityFrameworkCore;

namespace Inmobilaria_Eva2.Controles
{
    public class Cliente_Controller
    {
        private readonly sqlServer_dbcontext _Cliente_Dbcontext = new sqlServer_dbcontext();

        public List<Cliente_Model> todos()
        {
            try
            {
                return _Cliente_Dbcontext.Clientes
                    .AsNoTracking()
                    .Where(c => c.Esta_Activo)
                    .ToList();
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show(msg, "Error al obtener clientes", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new List<Cliente_Model>();
            }
        }

        public Cliente_Model uno(int id)
        {
            try
            {
                return _Cliente_Dbcontext.Clientes
                    .AsNoTracking()
                    .FirstOrDefault(c => c.Id == id);
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show(msg, "Error al obtener cliente", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public string insertar(Cliente_Model cliente)
        {
            if (cliente == null)
            {
                return "Debe completar las cajas de texto para guardar al cliente";
            }
            try
            {
                _Cliente_Dbcontext.Clientes.Add(cliente);
                _Cliente_Dbcontext.SaveChanges();
                return "ok";
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException?.Message ?? ex.Message;
                return msg;
            }
        }

        public string editar(Cliente_Model clienteModel)
        {
            if (clienteModel == null)
            {
                return "Debe completar las cajas de texto para guardar el cliente";
            }

            try
            {
                var cliente_existente = _Cliente_Dbcontext.Clientes.FirstOrDefault(c => c.Id == clienteModel.Id);
                if (cliente_existente == null)
                {
                    return "Cliente no encontrado";
                }

                cliente_existente.Nombre = clienteModel.Nombre;
                cliente_existente.Apellido = clienteModel.Apellido;
                cliente_existente.Numero_Identidad = clienteModel.Numero_Identidad;
                cliente_existente.Telefono_Movil = clienteModel.Telefono_Movil;
                cliente_existente.Correo_Personal = clienteModel.Correo_Personal;
                cliente_existente.Esta_Activo = clienteModel.Esta_Activo;

                _Cliente_Dbcontext.SaveChanges();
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
                var cliente = _Cliente_Dbcontext.Clientes.FirstOrDefault(c => c.Id == id);
                if (cliente == null)
                {
                    return "Cliente no encontrado";
                }

                bool tiene_Contratos = _Cliente_Dbcontext.Contratos.Any(c => c.Id_Cliente == id && c.Esta_Activo);
                if (tiene_Contratos)
                {
                    return "No se puede eliminar el cliente porque tiene contratos activos asociados.";
                }

                cliente.Esta_Activo = false;
                _Cliente_Dbcontext.Clientes.Update(cliente);
                _Cliente_Dbcontext.SaveChanges();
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
            if (id <= 0) return "Error al eliminar, el cliente no existe";
            var cliente = _Cliente_Dbcontext.Clientes.FirstOrDefault(c => c.Id == id);
            if (cliente != null)
            {
                cliente.Esta_Activo = false;
                _Cliente_Dbcontext.SaveChanges();
                return "ok";
            }
            else
            {
                return "Ocurrio un error al guardar";
            }
        }

        public bool Email_Existe(string email)
        {
            try
            {
                return _Cliente_Dbcontext.Clientes.Any(c => c.Correo_Personal == email);
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show(msg, "Error al verificar correo electrónico", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
