using Academicos.DTOs;

namespace Academicos.Services
{
    public interface IAuthService
    {
        string GerarToken(UsuarioDTO usuario);
    }
}