using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Contracts;

namespace Inmobilaria_Eva2.Modelos
{
    [Table("Clientes")]
    [Index(nameof(Numero_Identidad), IsUnique = true)]
    public class Cliente_Model : Entidad_Base_Model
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
        [Column("Numero_Identidad")]
        public string Numero_Identidad { get; set; }

        [MaxLength(20)]
        [Column("Telefono_Movil")]
        public string Telefono_Movil { get; set; }

        [MaxLength(100)]
        [Column("Correo_Personal")]
        public string Correo_Personal { get; set; }

        // Relación1 a muchos: Un cliente puede tener múltiples contratos de compra
        public virtual ICollection<Contrato_Model> Historial_Compras { get; set; }
    }
}
