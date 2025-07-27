using AutoMapper;
using CA.Application.DTOs;
using CA.Domain.Entities;
using CA.Application.IServices;
using CA.Domain.IRepository;


namespace CA.Application.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly IMapper _mapper;

        public CartService(ICartRepository cartRepository, IMapper mapper)
        {
            _cartRepository = cartRepository;
            _mapper = mapper;
        }


        public List<CartDTO> DisplayCart(Guid userId)
        {
            var cart = _cartRepository.DisplayCart(userId);
            return _mapper.Map<List<CartDTO>>(cart);
        }

        public List<CartDTO> AllCarts()
        {
            var cart = _cartRepository.AllCarts();
            return _mapper.Map<List<CartDTO>>(cart);
        }

        public CartDTO AddBookToCart(CartDTO cartDTO, Guid userId)
        {
            if (cartDTO == null) 
                throw new ArgumentNullException(nameof(cartDTO));

            var add = new Cart
            {
                Id = Guid.NewGuid(),
                Quantity = cartDTO.Quantity,
                userId = userId,
                bookId = cartDTO.BookId
            };

            _cartRepository.AddBookToCart(add);
            return _mapper.Map<CartDTO>(add);

        }
    }
}
