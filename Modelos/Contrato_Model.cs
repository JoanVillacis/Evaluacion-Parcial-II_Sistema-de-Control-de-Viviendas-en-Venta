
using System.ComponentModel.DataAnnotations.Schema;

namespace Inmobilaria_Eva2.Modelos
{
    [Table("Contratos")]
    public class Contrato_Model : Entidad_Base_Model
    {
        [Column("Fecha_Firma")]
        public DateTime Fecha_Firma { get; set; }

        [Column("Monto_Acordado", TypeName = "decimal(18,2)")]
        public decimal Monto_Acordado { get; set; }

        [Column("Observaciones_Venta")]
        public string Observaciones_Venta { get; set; }

        [Column("Id_Agente")]
        public int Id_Agente { get; set; }
        [ForeignKey("Id_Agente")]
        public virtual Agente_Model Agente_Vendedor { get; set; }

        // FK Cliente
        [Column("Id_Cliente")]
        public int Id_Cliente { get; set; }
        [ForeignKey("Id_Cliente")]
        public virtual Cliente_Model Cliente_Comprador { get; set; }

        // FK Vivienda
        [Column("Id_Vivienda")]
        public int Id_Vivienda { get; set; }
        [ForeignKey("Id_Vivienda")]
        public virtual Vivienda_Model Inmueble_Vendido { get; set; } 
    }
}
