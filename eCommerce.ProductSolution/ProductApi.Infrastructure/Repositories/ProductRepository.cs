
using eCommerce.SharedLibrary.Logs;
using eCommerce.SharedLibrary.Response;
using Microsoft.EntityFrameworkCore;
using ProductApi.Application.Interfaces;
using ProductApi.Domain.Entities;
using ProductApi.Infrastructure.Data;
using System.Collections;
using System.Linq.Expressions;

namespace ProductApi.Infrastructure.Repositories
{
    public class ProductRepository(ProductDbContext context ): IProduct
    {
        public async Task<ServiceResponse> CreateAsync(Product entity)
        {
            try
            {
                // Check if the product already exists
                var getProduct = await GetByAsync(_ => _.Name!.Equals(entity.Name));
                if (getProduct is not null && !string.IsNullOrEmpty(getProduct.Name))
                    return new ServiceResponse(false, $"{entity.Name} already added");
                var currentEntity = context.Products.Add(entity).Entity;
                await context.SaveChangesAsync();
                if (currentEntity is not null && currentEntity.Id > 0)
                    return new ServiceResponse(true, $"{entity.Name} added to database successfully");
                else
                    return new ServiceResponse(false,$"Error occured while adding {entity.Name}");
            }
            catch (Exception ex)
            {
                // Log the orginal exce
                LogException.LogExceptions(ex);
                // display scary-free to the client
                return new ServiceResponse(false, "Error occurred adding new product");

            }
        }

        public async Task<ServiceResponse> DeleteAsync(Product entity)
        {
            try
            {
                var product = await FindByIdAsync(entity.Id);
                if (product is null)
                    return new ServiceResponse(false, $"{entity.Name} not found");
                context.Products.Remove(product);
                await context.SaveChangesAsync();
                return new ServiceResponse(true,$"{entity.Name} is deleted succesfully");

                
            }
            catch (Exception ex)
            {
                // Log the orginal exce
                LogException.LogExceptions(ex);
                // display scary-free to the client
                return new ServiceResponse(false, "Error occurred deleting new product");

            }

        }
        public async Task<Product> FindByIdAsync(int id)
        {
            try
            {
                var product = await context.Products.FindAsync(id);
                return product is not null ? product : null!;
            }
            catch (Exception ex)
            {
                // Log the orginal exce
                LogException.LogExceptions(ex);
                // display scary-free to the client
                throw new Exception( "Error occurred retriving new product");

            }

        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            try
            {
                var products = await context.Products.AsNoTracking().ToListAsync();
                return products is not null ? products : null!;
            }
            catch (Exception ex)
            {
                // Log the orginal exce
                LogException.LogExceptions(ex);
                // display scary-free to the client
                throw new Exception("Error occurred retriving new product");

            }
        }

        public async Task<Product> GetByAsync(Expression<Func<Product, bool>> predicate)
        {
            try
            {
                var product = await context.Products.Where(predicate).FirstOrDefaultAsync();
                return product is not null ? product : null!;
            }
            catch (Exception ex)
            {
                // Log the orginal exce
                LogException.LogExceptions(ex);
                // display scary-free to the client
                throw new Exception("Error occurred retriving new product");

            }
        }

        public async Task<ServiceResponse> UpdateAsync(Product entity)
        {
            try
            {
                var product = await FindByIdAsync(entity.Id);
                if (product is null)
                    return new ServiceResponse(false,$"{entity.Name} is not found");
                context.Entry(product).State = EntityState.Detached;
                context.Products.Update(entity);
                await context.SaveChangesAsync();
                return new ServiceResponse(true, $"{entity.Name} is updated succeessfully");
            }
            catch (Exception ex)
            {
                // Log the orginal exce
                LogException.LogExceptions(ex);
                // display scary-free to the client
                return new ServiceResponse(false,"Error occurred updating existing product");

            }
        }
    }
}
