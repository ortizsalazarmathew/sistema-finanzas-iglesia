using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ControlIngresosEgresos.Api.Models
{
    [Table("TipoMovimiento")]
    public class TipoMovimiento
    {
        [Key]
        public int IdTipoMovimiento { get; set; }

        public string Nombre { get; set; } = null!;

        public bool Estado { get; set; } = true;

        public DateTime CreatedAt { get; set; }

        // 🔥 CORREGIDO (antes era int)
        public int? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }

        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
        public int? DeletedBy { get; set; }

        public ICollection<Movimiento> Movimientos { get; set; } = new List<Movimiento>();
    }
}