using ControlIngresosEgresos.Api.DTOs;
using ControlIngresosEgresos.Api.Models;

namespace ControlIngresosEgresos.Api.Interfaces
{
    public interface IMovimientoService
    {
        Task<MovimientoResponseDto> CrearAsync(Movimiento movimiento);
        Task<MovimientoResponseDto> EditarAsync(int idMovimiento, MovimientoRequestDto request, int userId);
        Task<bool> EliminarAsync(int idMovimiento, int userId);

        Task<List<MovimientoResponseDto>> ObtenerAsync(int userId);
        Task<ResumenDto> ObtenerResumenAsync(int userId);
        Task<ReporteMensualDto> ObtenerReporteMensualAsync(int mes, int anio, int userId);
        Task<List<DashboardDto>> ObtenerDashboardAsync(int anio, int userId);
        Task<List<MovimientoResponseDto>> ObtenerAsyncAdmin();
    }
}