using ControlIngresosEgresos.Api.DTOs;
using ControlIngresosEgresos.Api.Interfaces;
using ControlIngresosEgresos.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ControlIngresosEgresos.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MovimientoController : ControllerBase
    {
        private readonly IMovimientoService _service;

        public MovimientoController(IMovimientoService service)
        {
            _service = service;
        }

        private bool TryGetUserId(out int userId)
        {
            userId = 0;

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(userIdClaim))
                return false;

            return int.TryParse(userIdClaim, out userId);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Tesorero,Administrador")]
        public async Task<IActionResult> Crear([FromBody] MovimientoRequestDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!TryGetUserId(out int userId))
                return Unauthorized(new { mensaje = "Token inválido" });

            try
            {
                var movimiento = new Movimiento
                {
                    FechaMovimiento = request.FechaMovimiento,
                    Monto = request.Monto,
                    Descripcion = request.Descripcion,
                    Estado = request.Estado,
                    IdCategoria = request.IdCategoria,
                    IdUsuarioRegistrador = userId,
                    IdUsuario = request.IdUsuario,
                    IdTipoMovimiento = request.IdTipoMovimiento,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId
                };

                var result = await _service.CrearAsync(movimiento);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Tesorero,Administrador")]
        public async Task<IActionResult> Editar(int id, [FromBody] MovimientoRequestDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!TryGetUserId(out int userId))
                return Unauthorized(new { mensaje = "Token inválido" });

            try
            {
                var result = await _service.EditarAsync(id, request, userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Tesorero,Administrador")]
        public async Task<IActionResult> Eliminar(int id)
        {
            if (!TryGetUserId(out int userId))
                return Unauthorized(new { mensaje = "Token inválido" });

            try
            {
                await _service.EliminarAsync(id, userId);
                return Ok(new { mensaje = "Movimiento eliminado correctamente" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            if (!TryGetUserId(out int userId))
                return Unauthorized(new { mensaje = "Token inválido" });

            var data = await _service.ObtenerAsync(userId);
            return Ok(data);
        }

        [HttpGet("admin")]
        [Authorize(Roles = "Admin,Administrador")]
        public async Task<IActionResult> GetAdmin()
        {
            var data = await _service.ObtenerAsyncAdmin();
            return Ok(data);
        }

        [HttpGet("resumen")]
        public async Task<IActionResult> ObtenerResumen()
        {
            if (!TryGetUserId(out int userId))
                return Unauthorized(new { mensaje = "Token inválido" });

            var resumen = await _service.ObtenerResumenAsync(userId);
            return Ok(resumen);
        }

        [HttpGet("reporte-mensual")]
        public async Task<IActionResult> ReporteMensual([FromQuery] int mes, [FromQuery] int anio)
        {
            if (!TryGetUserId(out int userId))
                return Unauthorized(new { mensaje = "Token inválido" });

            var data = await _service.ObtenerReporteMensualAsync(mes, anio, userId);
            return Ok(data);
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> Dashboard([FromQuery] int anio)
        {
            if (!TryGetUserId(out int userId))
                return Unauthorized(new { mensaje = "Token inválido" });

            var data = await _service.ObtenerDashboardAsync(anio, userId);
            return Ok(data);
        }

        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok(new { mensaje = "Acceso autorizado" });
        }
    }
}