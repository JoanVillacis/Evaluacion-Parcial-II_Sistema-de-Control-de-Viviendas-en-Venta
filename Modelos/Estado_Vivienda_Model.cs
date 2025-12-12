
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inmobilaria_Eva2.Modelos
{
    [Table("Estados_Vivienda")]
    public class Estado_Vivienda_Model
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("Descripcion_Estado")]
        public string Descripcion_Estado { get; set; }

        public virtual ICollection<Vivienda_Model> Lista_Viviendas { get; set; }
    }
}
