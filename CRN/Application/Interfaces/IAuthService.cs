using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IAuthService
    {
        Task<string> RegisterAsync(RegisterDto dto);

        Task<TokenDto> LoginAsync(LoginDto dto);
        Task<TokenDto> RefreshTokenAsync(string refreshToken);
    }
}
