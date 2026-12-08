using System;
using System.Collections.Generic;
using System.Text;

using Application.DTOs.Category;

namespace Application.ServiceInterfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetAllAsync();
        Task<CategoryDto?> GetByIdAsync(int id);
        Task<CategoryDto> CreateAsync(CreateUpdateCategoryDto dto);
        Task<bool> UpdateAsync(int id, CreateUpdateCategoryDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
