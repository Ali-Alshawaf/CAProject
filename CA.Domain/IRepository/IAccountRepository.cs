using CA.Domain.Entities;

namespace CA.Domain.IRepository
{
    public interface IAccountRepository
    {


        User UserRegister(User user);

        User SaveUser(User user);
        User Login(User user);

    }
}
