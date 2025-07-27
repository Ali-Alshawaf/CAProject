namespace CA.Application.DTOs
{
    public class UserDTO
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public int NumberPhone { get; set; }
        public RoleDTO Role { get; set; }
    }
}
