using CA.Application.DTOs;

namespace CA.Application.IServices
{
    public interface IRoleService
    {
        IEnumerable<RoleDTO> GetallRoles();
        RoleDTO GetRole(int id);
        RoleDTO AddRole(RoleDTO role);
        RoleDTO DeleteRole(int id);
        //RoleDTO UpdateRole(RoleDTO role);
    }
}
