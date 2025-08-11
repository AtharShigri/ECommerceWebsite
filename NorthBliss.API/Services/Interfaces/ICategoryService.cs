using System.Collections.Generic;
using System.Threading.Tasks;
using NorthBliss.API.DTOs;

namespace NorthBliss.API.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<List<CategoryDTO>> GetAllCategoriesAsync();
        Task<CategoryDTO> GetCategoryByIdAsync(int categoryId);

        Task<CategoryDTO> CreateCategoryAsync(CategoryDTO categoryDto);

        Task<bool> UpdateCategoryAsync(int categoryId, CategoryDTO categoryDto);

        Task<bool> DeleteCategoryAsync(int categoryId);
    }
}
