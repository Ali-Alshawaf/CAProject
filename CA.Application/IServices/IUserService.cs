using CA.Application.DTOs;

namespace CA.Application.IServices
{
    public interface IUserService
    {
        IEnumerable<UserDTO> GetAllUsers();
        UserDTO GetUserById(Guid id);
        UserDTO AddUser(UserDTO userDTO);
        UserDTO EditUser(Guid id, UserDTO userDTO);
        UserDTO DeleteUser(Guid id);
    }
}
