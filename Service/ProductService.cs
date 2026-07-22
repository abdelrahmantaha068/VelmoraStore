using Velmora.Data.Context;
using Velmora.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Velmora.Service
{
    public interface IProductService
    {
        Task<List<ProductCardViewModel>> GetAllProductsAsync();

        Task<ProductDetailsViewModel?> GetByIdAsync(int id);

        //Task CreateAsync(ProductCreateViewModel model);

        //Task UpdateAsync(ProductEditViewModel model);

        //Task DeleteAsync(int id);
    }
    public class ProductService : IProductService
    {
        private readonly VelomraContext _context;

        public ProductService(VelomraContext context)
        {
            _context = context;
        }

        public async Task<List<ProductCardViewModel>> GetAllProductsAsync()
        {
            return await _context.Products.Select(p => new ProductCardViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Brand = p.Brand,
                Price = p.Price,
                ImageUrl = p.ImageUrl,
                InStock = p.InStock
            }).ToListAsync();

        }

        public async Task<ProductDetailsViewModel> GetByIdAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return null;
            }
            else
            {
                return new ProductDetailsViewModel
                {
                    Id = product.Id,
                    Name = product.Name,
                    Brand = product.Brand,
                    Price = product.Price,
                    Description = product.Description,
                    ImageUrl = product.ImageUrl,
                    InStock = product.InStock

                };
            }


        }

    }
}
