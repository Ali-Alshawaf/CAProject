namespace CA.Application.IServices
{
    public interface IJWTHelper
    {
        string GenerateToken(string Id, string role, string email);
    }
}
