using ControlIngresosEgresos.Api.Data;
using ControlIngresosEgresos.Api.DTOs;
using ControlIngresosEgresos.Api.Interfaces;
using ControlIngresosEgresos.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ControlIngresosEgresos.Api.Services
{
    public class MovimientoService : IMovimientoService
    {
        private readonly AppDbContext _context;

        public MovimientoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<MovimientoResponseDto> CrearAsync(Movimiento movimiento)
        {
            if (movimiento.Monto <= 0)
                throw new Exception("El monto debe ser mayor a cero");

            if (!await _context.Categorias.AnyAsync(x => x.IdCategoria == movimiento.IdCategoria))
                throw new Exception("La categoría no existe");

            if (!await _context.TipoMovimientos.AnyAsync(x => x.IdTipoMovimiento == movimiento.IdTipoMovimiento))
                throw new Exception("El tipo de movimiento no existe");

            movimiento.CreatedAt = DateTime.UtcNow;

            _context.Movimientos.Add(movimiento);
            await _context.SaveChangesAsync();

            return MapearMovimiento(movimiento);
        }

        public async Task<MovimientoResponseDto> EditarAsync(int idMovimiento, MovimientoRequestDto request, int userId)
        {
            var movimiento = await _context.Movimientos
                .FirstOrDefaultAsync(x => x.IdMovimiento == idMovimiento && !x.IsDeleted);

            if (movimiento == null)
                throw new Exception("El movimiento no existe");

            if (request.Monto <= 0)
                throw new Exception("El monto debe ser mayor a cero");

            if (!await _context.Categorias.AnyAsync(x => x.IdCategoria == request.IdCategoria))
                throw new Exception("La categoría no existe");

            if (!await _context.TipoMovimientos.AnyAsync(x => x.IdTipoMovimiento == request.IdTipoMovimiento))
                throw new Exception("El tipo de movimiento no existe");

            movimiento.FechaMovimiento = request.FechaMovimiento;
            movimiento.Monto = request.Monto;
            movimiento.Descripcion = request.Descripcion;
            movimiento.Estado = request.Estado;
            movimiento.IdCategoria = request.IdCategoria;
            movimiento.IdTipoMovimiento = request.IdTipoMovimiento;
            movimiento.UpdatedAt = DateTime.UtcNow;
            movimiento.UpdatedBy = userId;

            await _context.SaveChangesAsync();

            return MapearMovimiento(movimiento);
        }

        public async Task<bool> EliminarAsync(int idMovimiento, int userId)
        {
            var movimiento = await _context.Movimientos
                .FirstOrDefaultAsync(x => x.IdMovimiento == idMovimiento && !x.IsDeleted);

            if (movimiento == null)
                throw new Exception("El movimiento no existe");

            movimiento.IsDeleted = true;
            movimiento.DeletedAt = DateTime.UtcNow;
            movimiento.DeletedBy = userId;
            movimiento.UpdatedAt = DateTime.UtcNow;
            movimiento.UpdatedBy = userId;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<MovimientoResponseDto>> ObtenerAsync(int userId)
        {
            return await _context.Movimientos
                .Where(x => !x.IsDeleted && x.IdUsuario == userId)
                .OrderByDescending(x => x.FechaMovimiento)
                .Select(x => new MovimientoResponseDto
                {
                    IdMovimiento = x.IdMovimiento,
                    FechaMovimiento = x.FechaMovimiento,
                    Monto = x.Monto,
                    Descripcion = x.Descripcion,
                    Estado = x.Estado,
                    IdCategoria = x.IdCategoria,
                    IdUsuarioRegistrador = x.IdUsuarioRegistrador,
                    IdUsuario = x.IdUsuario,
                    IdTipoMovimiento = x.IdTipoMovimiento,
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<ResumenDto> ObtenerResumenAsync(int userId)
        {
            var ingresos = await _context.Movimientos
                .Where(x => !x.IsDeleted && x.IdUsuario == userId && x.IdTipoMovimiento == 1)
                .SumAsync(x => (decimal?)x.Monto) ?? 0;

            var egresos = await _context.Movimientos
                .Where(x => !x.IsDeleted && x.IdUsuario == userId && x.IdTipoMovimiento == 2)
                .SumAsync(x => (decimal?)x.Monto) ?? 0;

            return new ResumenDto
            {
                TotalIngresos = ingresos,
                TotalEgresos = egresos,
                Balance = ingresos - egresos
            };
        }

        public async Task<ReporteMensualDto> ObtenerReporteMensualAsync(int mes, int anio, int userId)
        {
            var ingresos = await _context.Movimientos
                .Where(x => !x.IsDeleted &&
                            x.IdUsuario == userId &&
                            x.IdTipoMovimiento == 1 &&
                            x.FechaMovimiento.Month == mes &&
                            x.FechaMovimiento.Year == anio)
                .SumAsync(x => (decimal?)x.Monto) ?? 0;

            var egresos = await _context.Movimientos
                .Where(x => !x.IsDeleted &&
                            x.IdUsuario == userId &&
                            x.IdTipoMovimiento == 2 &&
                            x.FechaMovimiento.Month == mes &&
                            x.FechaMovimiento.Year == anio)
                .SumAsync(x => (decimal?)x.Monto) ?? 0;

            return new ReporteMensualDto
            {
                Mes = mes,
                Anio = anio,
                TotalIngresos = ingresos,
                TotalEgresos = egresos,
                Balance = ingresos - egresos
            };
        }

        public async Task<List<DashboardDto>> ObtenerDashboardAsync(int anio, int userId)
        {
            return await _context.Movimientos
                .Where(x => !x.IsDeleted && x.IdUsuario == userId && x.FechaMovimiento.Year == anio)
                .GroupBy(x => x.FechaMovimiento.Month)
                .Select(g => new DashboardDto
                {
                    Mes = g.Key,
                    Ingresos = g.Where(x => x.IdTipoMovimiento == 1).Sum(x => x.Monto),
                    Egresos = g.Where(x => x.IdTipoMovimiento == 2).Sum(x => x.Monto)
                })
                .OrderBy(x => x.Mes)
                .ToListAsync();
        }

        public async Task<List<MovimientoResponseDto>> ObtenerAsyncAdmin()
        {
            return await _context.Movimientos
                .Where(x => !x.IsDeleted)
                .OrderByDescending(x => x.FechaMovimiento)
                .Select(x => new MovimientoResponseDto
                {
                    IdMovimiento = x.IdMovimiento,
                    FechaMovimiento = x.FechaMovimiento,
                    Monto = x.Monto,
                    Descripcion = x.Descripcion,
                    Estado = x.Estado,
                    IdCategoria = x.IdCategoria,
                    IdUsuarioRegistrador = x.IdUsuarioRegistrador,
                    IdUsuario = x.IdUsuario,
                    IdTipoMovimiento = x.IdTipoMovimiento,
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync();
        }

        private static MovimientoResponseDto MapearMovimiento(Movimiento movimiento)
        {
            return new MovimientoResponseDto
            {
                IdMovimiento = movimiento.IdMovimiento,
                FechaMovimiento = movimiento.FechaMovimiento,
                Monto = movimiento.Monto,
                Descripcion = movimiento.Descripcion,
                Estado = movimiento.Estado,
                IdCategoria = movimiento.IdCategoria,
                IdUsuarioRegistrador = movimiento.IdUsuarioRegistrador,
                IdUsuario = movimiento.IdUsuario,
                IdTipoMovimiento = movimiento.IdTipoMovimiento,
                CreatedAt = movimiento.CreatedAt
            };
        }
    }
}