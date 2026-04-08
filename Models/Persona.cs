using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ControlIngresosEgresos.Api.Models
{
    [Table("Persona")]
    public class Persona
    {
        [Key]
        public int IdPersona { get; set; }

        public string Nombre { get; set; } = null!;
        public string? Documento { get; set; }
        public string? Telefono { get; set; }
        public string? Email { get; set; }

        public string Estado { get; set; } = "Activo";

        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }

        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
        public int? DeletedBy { get; set; }

        [JsonIgnore] // 👈 SOLUCIÓN
        public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
    }
}