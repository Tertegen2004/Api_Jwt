using Api_withpart.DTO;
using Api_withpart.Models;

namespace Api_withpart.Services
{
    public interface IAuthService
    {
        Task<AuthModel> Register(Register_dto userfromreq);

        Task<AuthModel> Login(Login_dto userfromreq);
    }
}
