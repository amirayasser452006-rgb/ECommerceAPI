using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs.Cart;
using Application.ServiceInterfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services
{
    public class CartItemService : ICartItemService
    {
        private readonly ICartItemRepository _cartItemRepository;
        private readonly ICartRepository _cartRepository;
        private readonly IUserRepository _userRepository;

        public CartItemService(
            ICartItemRepository cartItemRepository,
            ICartRepository cartRepository,
            IUserRepository userRepository)
        {
            _cartItemRepository = cartItemRepository;
            _cartRepository = cartRepository;
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<CartItemDto>> GetAllAsync()
        {
            var items = await _cartItemRepository.GetAllAsync();

            return items.Select(ci => new CartItemDto
            {
                Id = ci.Id,
                ProductName = ci.Product?.Name ?? string.Empty,
                Quantity = ci.Quantity,
                UnitPrice = ci.Product?.Price ?? 0m
            });
        }

        public async Task<CartItemDto?> GetByIdAsync(int id)
        {
            var item = await _cartItemRepository.GetByIdAsync(id);
            if (item == null) return null;

            return new CartItemDto
            {
                Id = item.Id,
                ProductName = item.Product?.Name ?? string.Empty,
                Quantity = item.Quantity,
                UnitPrice = item.Product?.Price ?? 0m
            };
        }

        public async Task<CartItemDto> CreateAsync(CreatCartItem dto)
        {
            var carts = await _cartRepository.GetAllAsync();
            var cart = carts.FirstOrDefault();

            if (cart == null)
            {
                var users = await _userRepository.GetAllAsync();
                var user = users.FirstOrDefault();

                if (user == null)
                {
                    user = new User
                    {
                        Name = "Test User",
                        Email = "test@example.com",
                        Password = "123",
                        FullName = "Test User"
                    };
                    await _userRepository.AddAsync(user);
                    await _cartItemRepository.SaveChangesAsync();
                }

                cart = new Cart
                {
                    UserId = user.Id,
                    CreatedAt = DateTime.UtcNow
                };

                await _cartRepository.AddAsync(cart);
                await _cartItemRepository.SaveChangesAsync();
            }

            var item = new CartItem
            {
                CartId = cart.Id,
                ProductId = int.Parse(dto.ProductId),
                Quantity = dto.Quantity
            };

            await _cartItemRepository.AddAsync(item);
            await _cartItemRepository.SaveChangesAsync();

            return new CartItemDto
            {
                Id = item.Id,
                ProductName = item.Product?.Name ?? string.Empty,
                Quantity = item.Quantity,
                UnitPrice = item.Product?.Price ?? 0m
            };
        }

        public async Task<bool> UpdateAsync(int id, CreatCartItem dto)
        {
            var item = await _cartItemRepository.GetByIdAsync(id);
            if (item == null) return false;

            item.ProductId = int.Parse(dto.ProductId);
            item.Quantity = dto.Quantity;

            _cartItemRepository.Update(item);
            await _cartItemRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _cartItemRepository.GetByIdAsync(id);
            if (item == null) return false;

            _cartItemRepository.Delete(item);
            await _cartItemRepository.SaveChangesAsync();

            return true;
        }
    }
}