using AutoMapper;
using CA.Application.DTOs;
using CA.Domain.Entities;
using CA.Application.IServices;
using CA.Domain.IRepository;

namespace CA.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UserService(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public IEnumerable<UserDTO> GetAllUsers()
        {
            var users = _userRepository.GetAllUsers();
            return _mapper.Map<List<UserDTO>>(users);
        }

        public UserDTO GetUserById(Guid id)
        {
            var user = _userRepository.GetUserById(id);
            return _mapper.Map<UserDTO>(user);
        }

        public UserDTO AddUser(UserDTO user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));
            var add = new User
            {
                Id = Guid.NewGuid(),
                Name = user.Name,
                Email = user.Email,
                Password = user.Password,
                NumberPhone = user.NumberPhone,
                roleId = 1,
                CreateTime = DateTime.Now,
                IsDeleted = false
            };
            _userRepository.AddUser(add);
            return _mapper.Map<UserDTO>(user);
        }

        public UserDTO DeleteUser(Guid id)
        {
            var user = _userRepository.GetUserById(id);
            if (user == null) throw new ArgumentNullException(nameof(user));

            user.IsDeleted = true;
            _userRepository.UpdateUser(user);
            return _mapper.Map<UserDTO>(user);
        }

        public UserDTO EditUser(Guid id, UserDTO userDTO)
        {
            var user = _userRepository.GetUserById(id);
            if (user == null) throw new ArgumentNullException(nameof(user));


            user.Name = userDTO.Name;
            user.Email = userDTO.Email;
            user.Password = userDTO.Password;
            user.NumberPhone = userDTO.NumberPhone;
            user.IsDeleted = false;

            _userRepository.UpdateUser(user);
            return _mapper.Map<UserDTO>(user);
        }


    }

}
