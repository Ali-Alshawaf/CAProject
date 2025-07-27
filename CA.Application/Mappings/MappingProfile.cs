using AutoMapper;
using CA.Domain.Entities;
using CA.Application.DTOs;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Role, RoleDTO>(); 
        CreateMap<User, UserDTO>();
        CreateMap<User, CreateUserDTO>();
        CreateMap<User, LoginDTO>();
        CreateMap<Book, BookDTO>();
        CreateMap<Cart, CartDTO>();
    }
}
