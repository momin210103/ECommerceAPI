
using OrderApi.Application.DTOs;
using OrderApi.Application.DTOs.Conversions;
using OrderApi.Application.Interfaces;
using Polly;
using Polly.Registry;
using System.Net.Http.Json;

namespace OrderApi.Application.Services
{
    public class OrderService (IOrder orderInterface,HttpClient httpClient,ResiliencePipelineProvider<string> resiliencePipeline): IOrderService
    {
        //Get Product
        public async Task<ProductDTO> GetProduct(int productId)
        {
            // Call Product using HttpClient api
            // Redirect this call to the Api Gateway
            var getProduct = await httpClient.GetAsync($"api/products/{productId}");
            if (!getProduct.IsSuccessStatusCode)
                return null!;
            var product = await getProduct.Content.ReadFromJsonAsync<ProductDTO>();
            return product!;
        }

        //Get user
        public async Task<AppUserDTO> GetUser(int userId)
        {
            // Call Product using HttpClient api
            // Redirect this call to the Api Gateway
            var getUser = await httpClient.GetAsync($"api/authentication/{userId}");
            if (!getUser.IsSuccessStatusCode)
                return null!;
            var user = await getUser.Content.ReadFromJsonAsync<AppUserDTO>();
            return user!;
        }
        public async Task<IEnumerable<OrderDTO>> GetOrderByClientId(int clientId)
        {
            // Get all Client's orders

            var orders = await orderInterface.GetOrdersAsync(o => o.ClientId == clientId);
            if (!orders.Any()) return null!;
            // Convert from entity to DTO

            var (_, _orders) = OrderConversion.FromEntity(null, orders);
            return _orders!;


        }

        public async Task<OrderDetailsDTO> GetOrderDetails(int orderId)
        {
            var order = await orderInterface.FindByIdAsync(orderId);
            if (order is null || order.Id <= 0)
                return null!;
            var retryPipeline = resiliencePipeline.GetPipeline("my-retry-pipeline");
            // Prepare product
            var productDTO = await retryPipeline.ExecuteAsync(async token => await GetProduct(order.ProductId));

            // Prepare client
            var appUserDTO = await retryPipeline.ExecuteAsync(async token => await GetUser(order.ClientId));

            return new OrderDetailsDTO(
                order.Id,
                productDTO.Id,
                appUserDTO.Id,
                appUserDTO.Name,
                appUserDTO.Email,
                appUserDTO.Address,
                appUserDTO.TelephoneNumber,
                productDTO.Name,
                order.PurchaseQuantity,
                productDTO.Price,
                productDTO.Quantity * order.PurchaseQuantity,
                order.OrderedDate


                );
        }
    }
}
