using TaskApi.DTOs;

namespace TaskApi.Services
{
    public interface IUserService
    {
        ServiceResponse Register(RegisterDto dto);
        ServiceResponse Login(LoginDto dto);
    }
}
