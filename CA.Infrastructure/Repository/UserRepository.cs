using Microsoft.EntityFrameworkCore;
using CA.Domain.Entities;
using CA.Infrastructure.Data;
using CA.Domain.IRepository;

namespace CA.Infrastructure.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly DBcontext _context;

        public UserRepository(DBcontext context) {
            _context = context;
        }
        public IEnumerable<User> GetAllUsers()
        {
            var users = _context.Users
                .Where(u => u.IsDeleted != true)
                .Include(u => u.role)
                .ToList();
            return users;
        }
        public User GetUserById(Guid id)
        {
            var user = _context.Users
                .Include(u => u.role)
                .FirstOrDefault(u => u.Id == id && u.IsDeleted == true);
            return user;

        }
        public User AddUser(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
            return user;

        }
        public User UpdateUser(User user)
        {
            _context.Users.Update(user);
            _context.SaveChanges();
            return user;

        }
    }
}
