using CA.Domain.Entities;

namespace CA.Domain.IRepository
{
    public interface IRoleRepository
    {
        IEnumerable<Role> GetAllRoles();
        Role GetRoleById(int id);
        Role AddRole(Role role);
        Role DeleteRole(Role role);
    }
}
