using Application.DTOs.Cart;
using Application.DTOs.CartItem;
using Application.ServiceInterfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;

    public CartService(ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;
    }

    public async Task<CartDto> CreateAsync(CreateUpdateCartDto dto)
    {
        var cart = new Cart
        {
            UserId = dto.UserId,
            CreatedAt = DateTime.Now
        };

        var created = await _cartRepository.AddAsync(cart);

        return new CartDto
        {
            Id = created.Id,
            UserId = created.UserId
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var cart = await _cartRepository.GetByIdAsync(id);
        if (cart == null) return false;

        await _cartRepository.DeleteAsync(id);
        return true;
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

    public async Task<bool> UpdateAsync(int id, CreateUpdateCartDto dto)
    {
        var cart = await _cartRepository.GetByIdAsync(id);
        if (cart == null) return false;

        cart.UserId = dto.UserId;

        await _cartRepository.UpdateAsync(cart);
        return true;
    }
}

