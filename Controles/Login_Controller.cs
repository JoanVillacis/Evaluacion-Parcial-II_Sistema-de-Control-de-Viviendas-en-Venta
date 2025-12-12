using Inmobilaria_Eva2.Config;
using Inmobilaria_Eva2.Modelos;
using System.Linq;

namespace Inmobilaria_Eva2.Controles
{
    public class Login_Controller
    {
        private readonly sqlServer_dbcontext _Login_DBContext = new sqlServer_dbcontext();

        // Autentica por correo y clave
        public Login_Model Authenticate(string correo, string clave)
        {
            if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(clave)) return null;

            // Buscar login activo que coincida con correo y clave
            var login = _Login_DBContext.Logins.FirstOrDefault(l => l.Correo_Acceso == correo && l.Clave == clave);
            return login;
        }

        public string insertar(Login_Model login)
        {
            if (login == null)
            {
                return "Debe completar las cajas de texto para guardar";
            }
            else
            {
                try
                {
                    _Login_DBContext.Logins.Add(login);
                    _Login_DBContext.SaveChanges();
                    return "ok";
                }
                catch (System.Exception ex)
                {
                    var msg = ex.InnerException?.Message ?? ex.Message;
                    return msg;
                }
            }
        }

        public string editar(Login_Model login)
        {
            if (login == null)
            {
                return "Debe completar las cajas de texto para actualizar el login";
            }

            try
            {
                // Buscar login existente por Id si viene, si no por Id_Agente
                Login_Model existente = null;
                if (login.Id > 0)
                {
                    existente = _Login_DBContext.Logins.FirstOrDefault(l => l.Id == login.Id);
                }
                else if (login.Id_Agente.HasValue)
                {
                    existente = _Login_DBContext.Logins.FirstOrDefault(l => l.Id_Agente == login.Id_Agente);
                }

                if (existente == null)
                {
                    return "Login no encontrado";
                }

                existente.Correo_Acceso = login.Correo_Acceso;
                existente.Clave = login.Clave;
                if (!string.IsNullOrWhiteSpace(login.Rol_Permisos))
                {
                    existente.Rol_Permisos = login.Rol_Permisos;
                }

                _Login_DBContext.SaveChanges();
                return "ok";
            }
            catch (System.Exception ex)
            {
                var msg = ex.InnerException?.Message ?? ex.Message;
                return msg;
            }
        }
    }
}
