namespace ControlIngresosEgresos.Api.DTOs
{
    public class MovimientoRequestDto
    {
        public DateTime FechaMovimiento { get; set; }
        public decimal Monto { get; set; }
        public string Descripcion { get; set; } = null!;
        public string Estado { get; set; } = "Pendiente";
        public int IdCategoria { get; set; }
        public int IdTipoMovimiento { get; set; }
        public int IdUsuario { get; set; }
    }
}