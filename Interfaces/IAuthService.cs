using ControlIngresosEgresos.Api.Models;
using ControlIngresosEgresos.Api.DTOs;

namespace ControlIngresosEgresos.Api.Interfaces
{
    public interface IAuthService
    {
        Task<Usuario> RegisterAsync(string nombre, string email, string password);

        // 🔐 ahora devuelve DTO con token
        Task<LoginResponseDto?> LoginAsync(string email, string password);
    }
}