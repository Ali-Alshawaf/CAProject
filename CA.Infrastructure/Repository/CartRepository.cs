using Microsoft.EntityFrameworkCore;
using CA.Domain.Entities;
using CA.Infrastructure.Data;
using CA.Domain.IRepository;

namespace CA.Infrastructure.Repository
{
    public class CartRepository : ICartRepository
    {
        private readonly DBcontext _context;
        public CartRepository(DBcontext context) { 
        _context = context;
        }

        public Cart AddBookToCart(Cart cart)
        {
            _context.Carts.Add(cart);
            _context.SaveChanges();
            return cart;
        }

        public List<Cart> AllCarts()
        {
            var carts = _context.Carts.Include(u => u.User).Include(b => b.Book).ToList();
            return carts;
        }

        public List<Cart> DisplayCart(Guid userId)
        {
            var userCart = _context.Carts.Include(u => u.User).Include(b => b.Book).Where(b => b.userId == userId).ToList();
            return userCart;
        }
    }
}
