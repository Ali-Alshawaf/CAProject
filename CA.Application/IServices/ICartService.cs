using CA.Application.DTOs;

namespace CA.Application.IServices
{
    public interface ICartService
    {
        List<CartDTO> DisplayCart(Guid userId);
        List<CartDTO> AllCarts();
        CartDTO AddBookToCart(CartDTO cartDTO, Guid userId);




    }
}
