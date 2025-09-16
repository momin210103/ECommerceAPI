using eCommerce.SharedLibrary.Logs;
using eCommerce.SharedLibrary.Response;
using Microsoft.EntityFrameworkCore;
using OrderApi.Application.Interfaces;
using OrderApi.Domain.Entities;
using OrderApi.Infrastructure.Data;
using System;
using System.Linq.Expressions;

namespace OrderApi.Infrastructure.Repositories
{
    public class OrderRepository(OrderDbContext context): IOrder
    {

        public async Task<ServiceResponse> CreateAsync(Order entity)
        {
            try
            {
                var order = context.Orders.Add(entity).Entity;
                await context.SaveChangesAsync();
                return order.Id > 0 ? new ServiceResponse(true, "Order placed successfully") : new ServiceResponse(false, "Error occured while placing order");

            }
            catch (Exception ex)
            {
                // Log Original Excepption
                LogException.LogExceptions(ex);
                //Display scary-free message to cllient
                return new ServiceResponse(false, "Error occured while placing order");
            }
        }

        public async Task<ServiceResponse> DeleteAsync(Order entity)
        {
            try
            {
                var order = await FindByIdAsync(entity.Id);
                if (order is null)
                    return new ServiceResponse(false, "Order not found");

                context.Orders.Remove(entity);
                await context.SaveChangesAsync();
                return new ServiceResponse(true, "Order successfully deleted");

            }
            catch (Exception ex)
            {
                // Log Original Excepption
                LogException.LogExceptions(ex);
                //Display scary-free message to cllient
                return new ServiceResponse(false, "Error occured while deleting order");
            }
        }

        public async Task<Order> FindByIdAsync(int id)
        {
            try
            {
                var order = await context.Orders!.FindAsync(id);
                return order is not null ? order : null!;

            }
            catch (Exception ex)
            {
                // Log Original Excepption
                LogException.LogExceptions(ex);
                //Display scary-free message to cllient
                 throw new Exception("Error occured while retriving order");
            }
            
        }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            try
            {
                var orders = await context.Orders.AsNoTracking().ToListAsync();
                return orders is not null ? orders : null!;

            }
            catch (Exception ex)
            {
                // Log Original Excepption
                LogException.LogExceptions(ex);
                //Display scary-free message to cllient
                throw new Exception("Error occured while retriving orders");
            }
        }

        public async Task<Order> GetByAsync(Expression<Func<Order, bool>> predicate)
        {
            try
            {
                var order = await context.Orders.Where(predicate).FirstOrDefaultAsync()!;
                return order is not null ? order : null!;

            }
            catch (Exception ex)
            {
                // Log Original Excepption
                LogException.LogExceptions(ex);
                //Display scary-free message to cllient
                throw new Exception("Error occured while retriving order");
            }
        }

        public async Task<IEnumerable<Order>> GetOrdersAsync(Expression<Func<Order, bool>> predicate)
        {
            try
            {
                var orders = await context.Orders.Where(predicate).ToListAsync();
                return orders is not null ? orders : null!;

            }
            catch (Exception ex)
            {
                // Log Original Excepption
                LogException.LogExceptions(ex);
                //Display scary-free message to cllient
                throw new Exception("Error occured while retriving order");
            }
        }

        public async Task<ServiceResponse> UpdateAsync(Order entity)
        {
            try
            {
                var order = await  FindByIdAsync(entity.Id);
                if (order is null)
                    return new ServiceResponse(false, $"Order not found");
                context.Entry(order).State = EntityState.Detached;
                context.Orders.Update(entity);
                await context.SaveChangesAsync();
                return new ServiceResponse(true, "Order Updated successfully");

            }
            catch (Exception ex)
            {
                // Log Original Excepption
                LogException.LogExceptions(ex);
                //Display scary-free message to cllient
                throw new Exception("Error occured while updating order");
            }
        }
    }
}
