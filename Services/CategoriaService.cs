using ControlIngresosEgresos.Api.Interfaces;
using ControlIngresosEgresos.Api.Models;

namespace ControlIngresosEgresos.Api.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _repository;

        public CategoriaService(ICategoriaRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Categoria>> ListarAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Categoria> CrearAsync(string nombre, int userId)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new Exception("Nombre requerido");

            var categoria = new Categoria
            {
                Nombre = nombre,
                Estado = "Activo",
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId,
                IsDeleted = false
            };

            return await _repository.AddAsync(categoria);
        }
    }
}