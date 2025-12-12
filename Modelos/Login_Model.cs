using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inmobilaria_Eva2.Modelos
{
    [Table("Logins")]
    [Index(nameof(Correo_Acceso), IsUnique = true)]
    public class Login_Model
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [EmailAddress]
        [Column("Correo_Acceso")]
        public string Correo_Acceso { get; set; }

        [Required]
        [MaxLength(500)]
        [Column("Clave_Encriptada")]
        public string Clave { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("Rol_Permisos")]
        public string Rol_Permisos { get; set; }

        [Column("Id_Agente")]
        public int? Id_Agente { get; set; }

        // FK Agente
        [ForeignKey("Id_Agente")]
        public virtual Agente_Model Agente_Propietario { get; set; } 
    }
}
