using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ControlIngresosEgresos.Api.Models
{
    [Table("Comprobante")]
    public class Comprobante
    {
        [Key]
        public int IdComprobante { get; set; }

        public int IdMovimiento { get; set; }

        [ForeignKey("IdMovimiento")]
        public Movimiento Movimiento { get; set; } = null!;

        public string RutaArchivo { get; set; } = null!;
        public string TipoArchivo { get; set; } = null!;
        public long Tamano { get; set; }

        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }

        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
        public int? DeletedBy { get; set; }
    }
}