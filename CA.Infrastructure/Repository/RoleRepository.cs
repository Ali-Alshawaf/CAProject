using Microsoft.EntityFrameworkCore;
using CA.Domain.Entities;
using CA.Infrastructure.Data;
using CA.Domain.IRepository;

namespace CA.Infrastructure.Repository
{
    public class RoleRepository : IRoleRepository
    {
        private readonly DBcontext _context;
        public RoleRepository(DBcontext context) {
            _context = context;
        }
        public IEnumerable<Role> GetAllRoles()
        {
            var get = _context.Roles.ToList();
            return get;

        }
        public Role GetRoleById(int id)
        {
            var get = _context.Roles.FirstOrDefault(r => r.Id == id);   
            return get;
        }
        public Role AddRole(Role role)
        {
            _context.Roles.Add(role);
            _context.SaveChanges();
            return role;
        }
        public Role DeleteRole(Role role)
        {
            _context.Remove(role);
            _context.SaveChanges();
            return role;

        }
    }
}
