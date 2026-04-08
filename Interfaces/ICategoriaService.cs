using ControlIngresosEgresos.Api.Models;

namespace ControlIngresosEgresos.Api.Interfaces
{
    public interface ICategoriaService
    {
        Task<List<Categoria>> ListarAsync();
        Task<Categoria> CrearAsync(string nombre, int userId);
    }
}