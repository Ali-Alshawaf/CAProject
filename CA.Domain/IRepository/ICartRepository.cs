using CA.Domain.Entities;

namespace CA.Domain.IRepository
{
    public interface ICartRepository
    {
        List<Cart> DisplayCart(Guid userId);
        List<Cart> AllCarts();
        Cart AddBookToCart(Cart cart);
    }
}
