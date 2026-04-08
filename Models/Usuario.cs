using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ControlIngresosEgresos.Api.Models
{
    [Table("Usuario")]
    public class Usuario
    {
        [Key]
        public int IdUsuario { get; set; }

        public string Nombre { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string Rol { get; set; } = null!;
        public string Estado { get; set; } = "Activo";

        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }

        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
        public int? DeletedBy { get; set; }

        // 👇 CLAVE FORÁNEA
        public int IdPersona { get; set; }

        // 👇 AQUÍ ESTÁ LA SOLUCIÓN
        [ForeignKey("IdPersona")]
        public Persona Persona { get; set; } = null!;

        public ICollection<Movimiento> MovimientosRegistrados { get; set; } = new List<Movimiento>();
        public ICollection<Movimiento> MovimientosAsociados { get; set; } = new List<Movimiento>();
    }
}