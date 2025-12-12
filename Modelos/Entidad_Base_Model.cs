
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inmobilaria_Eva2.Modelos
{
    public abstract class Entidad_Base_Model
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Column("Fecha_Registro")]
        public DateTime Fecha_Registro { get; set; } = DateTime.Now;

        [Column("Esta_Activo")]
        public bool Esta_Activo { get; set; } = true; // Para borrado lógico
    }
}
