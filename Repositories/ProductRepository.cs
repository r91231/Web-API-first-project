using System;
using System.Collections.Generic;
using System.Text;
using Entities;
using Microsoft.EntityFrameworkCore;
namespace Repositories
{
    public class ProductRepository : IProductRepository
    {
        StoreDBContext _context;

        public ProductRepository(StoreDBContext context)
        {
            _context = context;
        }
        //The assignment asks for a product search with LINQ: filter by description, minimum and maximum price and category ids, page with Skip and Take, and return the total count with CountAsync
        public async Task<IEnumerable<ProductsDb>> GetProducts(string? name, string? desc, int?[] categoriesId, int? minPrice, int? maxPrice, int position, int skip)
        {
            var query = _context.ProductsDbs.Include(product => product.Category).Where(product =>
            (name ==null || product.ProductName.Contains(name))
            && (desc == null || product.Description.Contains(desc))
            && (categoriesId.Length==0 ||  categoriesId.Contains(product.CategoryId))
            && (minPrice == null || product.Price>=minPrice)
            && (maxPrice == null || product.Price<=maxPrice))
            .OrderBy(product => product.Price);

            IEnumerable<ProductsDb> products = await query.ToListAsync();
            return products;
        }
        public async Task<ProductsDb> GetProduct(int id)
        {
            ProductsDb product = await _context.ProductsDbs.Include(product=>product.Category).FirstOrDefaultAsync(p=>p.Id==id);
            return product;
        }
    }
}
