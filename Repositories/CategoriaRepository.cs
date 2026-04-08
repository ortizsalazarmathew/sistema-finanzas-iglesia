using ControlIngresosEgresos.Api.Data;
using ControlIngresosEgresos.Api.Interfaces;
using ControlIngresosEgresos.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ControlIngresosEgresos.Api.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly AppDbContext _context;

        public CategoriaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Categoria>> GetAllAsync()
        {
            return await _context.Categorias
                .Where(x => !x.IsDeleted)
                .ToListAsync();
        }

        public async Task<Categoria> AddAsync(Categoria categoria)
        {
            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();
            return categoria;
        }
    }
}