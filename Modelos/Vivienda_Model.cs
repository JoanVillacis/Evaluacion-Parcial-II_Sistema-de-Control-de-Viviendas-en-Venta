using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Contracts;

namespace Inmobilaria_Eva2.Modelos
{
    [Table("Viviendas")]
    public class Vivienda_Model : Entidad_Base_Model
    {
        [Required]
        [MaxLength(200)]
        [Column("Direccion_Inmueble")]
        public string Direccion_Inmueble { get; set; }

        [Column("Precio_Venta", TypeName = "decimal(18,2)")]
        public decimal Precio_Venta { get; set; }

        [Column("Metros_Cuadrados", TypeName = "decimal(10,2)")]
        public decimal Metros_Cuadrados { get; set; }

        [Column("Descripcion_Detallada")]
        public string Descripcion_Detallada { get; set; }

        [Column("Id_Estado")]
        public int Id_Estado { get; set; }

        // Ciudad del inmueble
        [MaxLength(100)]
        [Column("Ciudad")]
        public string Ciudad { get; set; }

        // Nuevo: número de baños
        [Column("Banios")]
        public int Banios { get; set; } =0;

        // Nuevo: número de habitaciones
        [Column("Habitaciones")]
        public int Habitaciones { get; set; } =0;

        // FK Estado_Vivienda
        [ForeignKey("Id_Estado")]
        public virtual Estado_Vivienda_Model Estado_Actual { get; set; }

        // FK Contrato (si la vivienda ha sido vendida)
        public virtual Contrato_Model Contrato_Asociado { get; set; } // Tipo corregido
    }
}
