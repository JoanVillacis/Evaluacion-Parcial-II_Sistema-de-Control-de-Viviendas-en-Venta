using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Inmobilaria_Eva2.Config;
using Inmobilaria_Eva2.Modelos;
using Microsoft.EntityFrameworkCore;

namespace Inmobilaria_Eva2.Controles
{
    public class Agente_Controller
    {
        private readonly sqlServer_dbcontext _Agente_Dbcontext = new sqlServer_dbcontext();
        private readonly Login_Controller _login_Controller = new Login_Controller();
        public List<Agente_Model> todos()
        {
            try
            {
                return _Agente_Dbcontext.Agentes
                    .AsNoTracking()
                    .Where(a => a.Esta_Activo)
                    .ToList();
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show(msg, "Error al obtener agentes", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new List<Agente_Model>();
            }
        }
        public Agente_Model uno(int id)
        {
            try
            {
                return _Agente_Dbcontext.Agentes
                    .AsNoTracking()
                    .Where(a => a.Esta_Activo)
                    .FirstOrDefault(a => a.Id == id);
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show(msg, "Error al obtener agente", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
        public string insertar(Agente_Model agente)
        {
            if (agente == null)
            {
                return "Debe completar las cajas de texto para guardar al agente";
            }
            else
            {
                try
                {
                    _Agente_Dbcontext.Agentes.Add(agente);
                    _Agente_Dbcontext.SaveChanges();
                    return "ok";
                }
                catch (Exception ex)
                {
                    var msg = ex.InnerException?.Message ?? ex.Message;
                    return msg;
                }
            }
        }
        public string actualizar(Agente_Model agente)
        {
            if (agente == null)
            {
                return "Debe completar las cajas de texto para actualizar al agente";
            }
            else
            {
                try
                {
                    var existente_agente = _Agente_Dbcontext.Agentes.FirstOrDefault(a => a.Id == agente.Id);
                    if (existente_agente == null)
                    {
                        return "Agente no encontrado";
                    }

                    // Actualizar campos del agente existente
                    existente_agente.Nombre = agente.Nombre;
                    existente_agente.Apellido = agente.Apellido;
                    existente_agente.Codigo_Empleado = agente.Codigo_Empleado;
                    existente_agente.Telefono_Contacto = agente.Telefono_Contacto;
                    existente_agente.Esta_Activo = agente.Esta_Activo;

                    // Si el formulario pasó Datos_Acceso, solo actualizar el login si ya existe. No crear nuevos logins aquí
                    if (agente.Datos_Acceso != null)
                    {
                        var login_asociado = _Agente_Dbcontext.Logins.FirstOrDefault(l => l.Id_Agente == agente.Id);
                        if (login_asociado != null)
                        {
                            // Construir modelo para pasar al controlador de Login
                            var loginActualiza = new Login_Model
                            {
                                Id = login_asociado.Id,
                                Id_Agente = login_asociado.Id_Agente,
                                Correo_Acceso = agente.Datos_Acceso.Correo_Acceso,
                                Clave = agente.Datos_Acceso.Clave,
                                Rol_Permisos = string.IsNullOrWhiteSpace(agente.Datos_Acceso.Rol_Permisos) ? login_asociado.Rol_Permisos : agente.Datos_Acceso.Rol_Permisos
                            };

                            var res = _login_Controller.editar(loginActualiza);
                            if (res != "ok")
                            {
                                // No interrumpir la actualización del agente; informar el problema
                                MessageBox.Show($"Agente actualizado, pero error al actualizar login: {res}", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                        //Si no existe login asociado, no hacer nada.
                    }

                    _Agente_Dbcontext.Agentes.Update(existente_agente);
                    _Agente_Dbcontext.SaveChanges();
                    return "ok";
                }
                catch (Exception ex)
                {
                    var msg = ex.InnerException?.Message ?? ex.Message;
                    return msg;
                }
            }
        }
        public string eliminar(int id)
        {
            try
            {
                var agente = _Agente_Dbcontext.Agentes.FirstOrDefault(a => a.Id == id);
                if (agente == null)
                {
                    return "Agente no encontrado";
                }

                bool tiene_Contratos_Activos = _Agente_Dbcontext.Contratos.Any(c => c.Id_Agente == id && c.Esta_Activo);
                if (tiene_Contratos_Activos)
                {
                    return "No se puede eliminar el agente porque tiene contratos activos asociados. Cierre o reasigne los contratos primero.";
                }

                // Marcar como inactivo en lugar de eliminar físicamente
                agente.Esta_Activo = false;
                _Agente_Dbcontext.Agentes.Update(agente);
                _Agente_Dbcontext.SaveChanges();

                return "ok";
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException?.Message ?? ex.Message;
                return msg;
            }
        }
        public bool Email_Existe(string email)
        {
            try
            {
                // El email de acceso está en la tabla Logins. Verificamos allí para evitar usar correos de agente como credenciales.
                return _Agente_Dbcontext.Logins.Any(l => l.Correo_Acceso == email);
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
