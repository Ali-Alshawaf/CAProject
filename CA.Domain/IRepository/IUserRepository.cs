using CA.Domain.Entities;


namespace CA.Domain.IRepository
{
    public interface IUserRepository
    {
        IEnumerable<User> GetAllUsers();
        User GetUserById(Guid id);
        User AddUser(User user);
        User UpdateUser(User user);
    }
}
