using System.Collections.Generic;
using System.Threading.Tasks;
using NorthBliss.API.DTOs;
using NorthBliss.API.Models;

namespace NorthBliss.API.Services.Interfaces
{
    public interface IProductService
    {
        Task<List<ProductDTO>> GetAllProductsAsync();
        Task<ProductDTO> GetProductByIdAsync(int id);
        Task<List<ProductDTO>> GetProductsByCategoryIdAsync(int categoryId);
        Task<ProductDTO> CreateProductAsync(ProductDTO productDto);
        Task<bool> UpdateProductAsync(int productId, ProductDTO productDto);
        Task<bool> DeleteProductAsync(int productId);
        Task<List<Product>> SearchProductsAsync(string keyword);

    }
}
