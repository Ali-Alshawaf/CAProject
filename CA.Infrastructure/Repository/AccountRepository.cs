using Microsoft.EntityFrameworkCore;
using CA.Domain.Entities;
using CA.Infrastructure.Data;
using CA.Domain.IRepository;

namespace CA.Infrastructure.Repository
{
    public class AccountRepository : IAccountRepository
    {
        private readonly DBcontext _context;
        public AccountRepository(DBcontext context) {
           _context = context;
        }
       

        public User Login(User login)
        {
            var user = _context.Users.Include(u => u.role)
                .FirstOrDefault(u => u.Email == login.Email && u.Password == login.Password);
            return user ;
        }

        public User SaveUser(User user)
        {
            _context.Add(user);
            _context.SaveChanges();
            return user;
        }

      

        public User UserRegister(User user)
        {
           var u = _context.Users.Include(r => r.role).Where(u => u.Email == user.Email).FirstOrDefault();
            return u;
        }
    }
}
