using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.Logging;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Contracts;

namespace Inmobilaria_Eva2.Modelos
{
    [Table("Agentes")]
    [Index(nameof(Codigo_Empleado), IsUnique = true)]
    public class Agente_Model : Entidad_Base_Model
    {
        [Required]
        [MaxLength(50)]
        [Column("Nombre")]
        public string Nombre { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("Apellido")]
        public string Apellido { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("Codigo_Empleado")]
        public string Codigo_Empleado { get; set; }

        [MaxLength(20)]
        [Column("Telefono_Contacto")]
        public string Telefono_Contacto { get; set; }

        [NotMapped]
        public string Nombre_Completo
        {
            get { return $"{Nombre} {Apellido}"; }
        }

        public virtual Login_Model Datos_Acceso { get; set; }

        // Relación 1 a muchos: Un agente puede tener múltiples contratos de venta
        public virtual ICollection<Contrato_Model> Lista_Contratos { get; set; }
    }
}
