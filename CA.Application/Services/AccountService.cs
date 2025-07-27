using AutoMapper;
using CA.Application.DTOs;
using CA.Domain.Entities;
using CA.Application.IServices;
using CA.Domain.IRepository;




namespace CA.Application.Services
{
    public class AccountService : IAccountService
    {
        private readonly IMapper _mapper;
        private readonly IAccountRepository _accountRepository;


        public AccountService(IAccountRepository accountRepository, IMapper mapper) {
            _accountRepository = accountRepository;
            _mapper = mapper;

        }

        public CreateUserDTO CreateAccount(CreateUserDTO account)
        {
            var exitUser = _accountRepository.UserRegister;
            if (exitUser != null)
                throw new InvalidOperationException("A user with this email already exists.");

            if (account == null)
                throw new InvalidOperationException("The input is null.");
            
                var user = new User
            {
                Id = Guid.NewGuid(),
                Name = account.Name,
                Email = account.Email,
                Password = account.Password,
                NumberPhone = account.NumberPhone,
                CreateTime = DateTime.Now,
                IsDeleted = false,
                roleId = 2
            };
            _accountRepository.SaveUser(user);
            return _mapper.Map<CreateUserDTO>(user);
        }

//        public LoginDTO Login(LoginDTO loginDto)
//{
//    // Convert LoginDTO to User (or better yet, a Credentials value object)
//    var userToLogin = _mapper.Map<User>(loginDto);

//    // Call the repository using a domain object
//    var loggedInUser = _accountRepository.Login(userToLogin);

//    // Convert domain entity back to DTO to return
//    return _mapper.Map<LoginDTO>(loggedInUser);
//}

    }
}
