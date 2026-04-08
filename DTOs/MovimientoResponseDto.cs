namespace ControlIngresosEgresos.Api.DTOs
{
    public class MovimientoResponseDto
    {
        public int IdMovimiento { get; set; }
        public DateTime FechaMovimiento { get; set; }
        public decimal Monto { get; set; }
        public string? Descripcion { get; set; }
        public string Estado { get; set; } = null!;

        public int IdCategoria { get; set; }
        public int IdUsuarioRegistrador { get; set; }
        public int IdUsuario { get; set; }
        public int IdTipoMovimiento { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}