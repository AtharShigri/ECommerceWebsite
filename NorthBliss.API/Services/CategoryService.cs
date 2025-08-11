using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NorthBliss.API.Data;
using NorthBliss.API.DTOs;
using NorthBliss.API.Models;
using NorthBliss.API.Services.Interfaces;

namespace NorthBliss.API.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly NorthBlissDBContext _context;

        public CategoryService(NorthBlissDBContext context)
        {
            _context = context;
        }

        public async Task<List<CategoryDTO>> GetAllCategoriesAsync()
        {
            return await _context.Categories
                .Select(c => new CategoryDTO
                {
                    Id = c.CategoryId,
                    Name = c.Name
                })
                .ToListAsync();
        }

        public async Task<CategoryDTO> GetCategoryByIdAsync(int categoryId)
        {
            var category = await _context.Categories.FindAsync(categoryId);
            if (category == null) return null;

            return new CategoryDTO
            {
                Id = category.CategoryId,
                Name = category.Name
            };
        }

        public async Task<CategoryDTO> CreateCategoryAsync(CategoryDTO categoryDto)
        {
            var newCategory = new Category
            {
                Name = categoryDto.Name
            };

            _context.Categories.Add(newCategory);
            await _context.SaveChangesAsync();

            categoryDto.Id = newCategory.CategoryId;
            return categoryDto;
        }

        public async Task<bool> UpdateCategoryAsync(int categoryId, CategoryDTO categoryDto)
        {
            var category = await _context.Categories.FindAsync(categoryId);
            if (category == null) return false;

            category.Name = categoryDto.Name;
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteCategoryAsync(int categoryId)
        {
            var category = await _context.Categories.FindAsync(categoryId);
            if (category == null) return false;

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
