using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ControlIngresosEgresos.Api.Models
{
    [Table("Movimiento")]
    public class Movimiento
    {
        [Key]
        public int IdMovimiento { get; set; }

        public DateTime FechaMovimiento { get; set; }
        public decimal Monto { get; set; }
        public string? Descripcion { get; set; }
        public string Estado { get; set; } = "Pendiente";

        // 🔗 Categoria
        public int IdCategoria { get; set; }
        [ForeignKey("IdCategoria")]
        public Categoria? Categoria { get; set; }  // ✅ CORREGIDO

        // 🔗 Usuario Registrador
        public int IdUsuarioRegistrador { get; set; }
        [ForeignKey("IdUsuarioRegistrador")]
        public Usuario? UsuarioRegistrador { get; set; }  // ✅ CORREGIDO

        // 🔗 Usuario asociado
        public int IdUsuario { get; set; }
        [ForeignKey("IdUsuario")]
        public Usuario? Usuario { get; set; }  // ✅ CORREGIDO

        // 🔗 TipoMovimiento
        public int IdTipoMovimiento { get; set; }
        [ForeignKey("IdTipoMovimiento")]
        public TipoMovimiento? TipoMovimiento { get; set; }  // ✅ CORREGIDO

        // 🧾 Auditoría
        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }

        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
        public int? DeletedBy { get; set; }
    }
}