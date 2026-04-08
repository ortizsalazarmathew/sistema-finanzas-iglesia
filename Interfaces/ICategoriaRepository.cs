using ControlIngresosEgresos.Api.Models;

namespace ControlIngresosEgresos.Api.Interfaces
{
    public interface ICategoriaRepository
    {
        Task<List<Categoria>> GetAllAsync();
        Task<Categoria> AddAsync(Categoria categoria);
    }
}