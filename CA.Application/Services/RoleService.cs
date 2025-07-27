using AutoMapper;
using CA.Application.DTOs;
using CA.Domain.Entities;
using CA.Application.IServices;
using CA.Domain.IRepository;

namespace CA.Application.Services
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IMapper _mapper;

        public RoleService(IMapper mapper, IRoleRepository roleRepository) {
            _mapper = mapper;
            _roleRepository = roleRepository;
        }

        public IEnumerable<RoleDTO> GetallRoles()
        {
            var role = _roleRepository.GetAllRoles();
            return _mapper.Map<List<RoleDTO>>(role);
        }

        public RoleDTO GetRole(int id)
        {
            var role = _roleRepository.GetRoleById(id);
            return _mapper.Map<RoleDTO>(role); 
        }

        public RoleDTO AddRole(RoleDTO role)
        {
            if (role == null)
            {
                throw new ArgumentNullException(nameof(role));
            }
            var add = new Role
            {
                Name = role.Name
            };
            _roleRepository.AddRole(add);
            return _mapper.Map<RoleDTO>(role);
        }

        public RoleDTO DeleteRole(int id)
        {
            var delete = _roleRepository.GetRoleById(id);
            if (delete == null) throw new ArgumentNullException(nameof(delete));
            
            _roleRepository.DeleteRole(delete);
            return _mapper.Map<RoleDTO>(delete);
        }
    }
}
