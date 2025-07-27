using CA.Application.DTOs;

namespace CA.Application.IServices
{
    public interface IAccountService
    {
        CreateUserDTO CreateAccount(CreateUserDTO userDTO);
        //LoginDTO Login(LoginDTO login);
    }
}
