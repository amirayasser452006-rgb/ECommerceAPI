using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Cart;

namespace Application.ServiceInterfaces
{
    public interface ICartItemService
    {
        Task<IEnumerable<CartItemDto>> GetAllAsync();
        Task<CartItemDto?> GetByIdAsync(int id);
        Task<CartItemDto> CreateAsync(CreatCartItem dto);
        Task<bool> UpdateAsync(int id, CreatCartItem dto);
        Task<bool> DeleteAsync(int id);
    }
}