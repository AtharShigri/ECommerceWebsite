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
    public class ProductService : IProductService
    {
        private readonly NorthBlissDBContext _context;

        public ProductService(NorthBlissDBContext context)
        {
            _context = context;
        }

        public async Task<List<ProductDTO>> GetAllProductsAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Select(p => new ProductDTO
                {
                    Id = p.ProductId,
                    Name = p.Name,
                    SellingPrice = p.Price,
                    ImageUrl = p.ImageUrl,
                    Description = p.Description,
                    CategoryName = p.Category.Name
                })
                .ToListAsync();
        }

        public async Task<ProductDTO> GetProductByIdAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null) return null;

            return new ProductDTO
            {
                Id = product.ProductId,
                Name = product.Name,
                SellingPrice = product.Price,
                ImageUrl = product.ImageUrl,
                Description = product.Description,
                CategoryName = product.Category?.Name
            };
        }

        public async Task<List<ProductDTO>> GetProductsByCategoryIdAsync(int categoryId)
        {
            return await _context.Products
                .Where(p => p.CategoryId == categoryId)
                .Include(p => p.Category)
                .Select(p => new ProductDTO
                {
                    Id = p.ProductId,
                    Name = p.Name,
                    SellingPrice = p.Price,
                    ImageUrl = p.ImageUrl,
                    Description = p.Description,
                    CategoryName = p.Category.Name
                })
                .ToListAsync();
        }

        public async Task<ProductDTO> CreateProductAsync(ProductDTO productDto)
        {
            var product = new Product
            {
                Name = productDto.Name,
                Price = productDto.SellingPrice,
                ImageUrl = productDto.ImageUrl,
                Description = productDto.Description,
                CategoryId = _context.Categories
                                .FirstOrDefault(c => c.Name == productDto.CategoryName)?.CategoryId ?? 0
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            productDto.Id = product.ProductId;
            return productDto;
        }

        public async Task<bool> UpdateProductAsync(int productId, ProductDTO productDto)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null) return false;

            product.Name = productDto.Name;
            product.Price = productDto.SellingPrice;
            product.ImageUrl = productDto.ImageUrl;
            product.Description = productDto.Description;
            product.CategoryId = _context.Categories
                                .FirstOrDefault(c => c.Name == productDto.CategoryName)?.CategoryId ?? product.CategoryId;

            _context.Products.Update(product);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Product>> SearchProductsAsync(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return new List<Product>();

            keyword = keyword.ToLower();

            return await _context.Products
                .Where(p => p.Name.ToLower().Contains(keyword) ||
                            p.Description.ToLower().Contains(keyword))
                .ToListAsync();
        }
        public async Task<bool> DeleteProductAsync(int productId)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null) return false;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
