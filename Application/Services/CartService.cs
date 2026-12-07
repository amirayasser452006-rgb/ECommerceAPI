using Application.DTOs.Cart;
using Application.DTOs.CartItem;
using Application.ServiceInterfaces;
using Domain.Interfaces;

namespace Application.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;

    public CartService(ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;
    }

    public Task<CartDto> CreateAsync(CreateUpdateCartDto dto)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<IEnumerable<CartDto>> GetAllAsync()
    {
        var carts = await _cartRepository.GetAllAsync();
        return carts.Select(c => new CartDto
        {
            Id = c.Id,
            UserId = c.UserId
        });
    }

    public async Task<CartDto?> GetByIdAsync(int id)
    {
        var cart = await _cartRepository.GetByIdAsync(id);
        if (cart == null) return null;

        return new CartDto
        {
            Id = cart.Id,
            UserId = cart.UserId
        };
    }

    public Task<bool> UpdateAsync(int id, CreateUpdateCartDto dto)
    {
        throw new NotImplementedException();
    }

    Task<CartDto> ICartService.CreateAsync(CreateUpdateCartDto dto)
    {
        throw new NotImplementedException();
    }

    Task<IEnumerable<CartDto>> ICartService.GetAllAsync()
    {
        throw new NotImplementedException();
    }

    Task<CartDto?> ICartService.GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }
}