using ControlIngresosEgresos.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ControlIngresosEgresos.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriaController : ControllerBase
    {
        private readonly ICategoriaService _service;

        public CategoriaController(ICategoriaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var data = await _service.ListarAsync();
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(string nombre, int userId)
        {
            var result = await _service.CrearAsync(nombre, userId);
            return Ok(result);
        }
    }
}