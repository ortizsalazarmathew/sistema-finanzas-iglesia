using ControlIngresosEgresos.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ControlIngresosEgresos.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsuarioController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsuarioController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Authorize(Roles = "Administrador,Tesorero,Admin")]
        public async Task<IActionResult> Listar()
        {
            var usuarios = await _context.Usuarios
                .Where(x => !x.IsDeleted && x.Estado == "Activo")
                .Select(x => new
                {
                    x.IdUsuario,
                    x.Nombre,
                    x.Email,
                    x.Rol
                })
                .OrderBy(x => x.Nombre)
                .ToListAsync();

            return Ok(usuarios);
        }

        [HttpGet("miembros")]
        [Authorize(Roles = "Administrador,Tesorero,Admin")]
        public async Task<IActionResult> ListarMiembros()
        {
            var miembros = await _context.Usuarios
                .Where(x => !x.IsDeleted && x.Estado == "Activo" && x.Rol == "Miembro")
                .Select(x => new
                {
                    x.IdUsuario,
                    x.Nombre,
                    x.Email,
                    x.Rol
                })
                .OrderBy(x => x.Nombre)
                .ToListAsync();

            return Ok(miembros);
        }
    }
}