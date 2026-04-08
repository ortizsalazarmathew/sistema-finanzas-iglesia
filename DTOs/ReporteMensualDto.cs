namespace ControlIngresosEgresos.Api.DTOs
{
    public class ReporteMensualDto
    {
        public int Mes { get; set; }
        public int Anio { get; set; }
        public decimal TotalIngresos { get; set; }
        public decimal TotalEgresos { get; set; }
        public decimal Balance { get; set; }
    }
}