namespace ControlIngresosEgresos.Api.DTOs
{
    public class ResumenDto
    {
        public decimal TotalIngresos { get; set; }
        public decimal TotalEgresos { get; set; }
        public decimal Balance { get; set; }
    }
}