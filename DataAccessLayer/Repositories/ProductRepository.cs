using DataAccessLayer.Context;
using DataAccessLayer.Entities;
using DataAccessLayer.RepositoryContracts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories;
public class ProductRepository : IProductRepository
{
    private readonly AppplicationDbContext _context;
    public ProductRepository(AppplicationDbContext context)
    {
        _context = context;
    }
    public async Task<Product?> AddProduct(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<bool> DeleteProduct(Guid productID)
    {
        Product? product = await _context.Products.FirstOrDefaultAsync(item => item.ProductID == productID);
        if (product == null)
        {
            return false;
        }
        _context.Products.Remove(product);
        int rowEffected=await _context.SaveChangesAsync();
        return rowEffected>0;
    }

    public async Task<Product?> GetProductByCondition(Expression<Func<Product, bool>> conditionExpression)
    {
        return await _context.Products.FirstOrDefaultAsync(conditionExpression);
    }

    public async Task<IEnumerable<Product>> GetProducts()
    {
        return await _context.Products.ToListAsync();
    }

    public async Task<IEnumerable<Product?>> GetProductsByCondition(Expression<Func<Product, bool>> conditionExpression)
    {
        return await _context.Products.Where(conditionExpression).ToListAsync();
    }

    public async Task<Product?> UpdateProduct(Product product)
    {
        Product? productExisted = await _context.Products.FirstOrDefaultAsync(item => item.ProductID == product.ProductID);
        if (productExisted == null)
        {
            return null;
        }
        productExisted.ProductName = product.ProductName;
        productExisted.UnitPrice = product.UnitPrice;
        productExisted.QuantityInStock = product.QuantityInStock;
        productExisted.Category = product.Category;
        await _context.SaveChangesAsync();
        return productExisted;
    }
}
