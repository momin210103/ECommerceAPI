
using FakeItEasy;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductApi.Application.DTOs;
using ProductApi.Application.Interfaces;
using ProductApi.Domain.Entities;
using ProductApi.Presentation.Controllers;
namespace UnitTest.ProductAPI.Controllers
{
    public class ProductControllerTest
    {
        private readonly IProduct productInterface;
        private readonly ProductController productController;
        public ProductControllerTest()
        {
            // Set Up Dependency
            productInterface = A.Fake<IProduct>();

            // Set up System Under Test -SUT
            productController = new ProductController(productInterface);
        }
        // Get All Products;
        [Fact]
        public async Task GetProduct_WhenProductExists_ReturnOKResponseWithProducts()
        {
            // Arrange
            var products = new List<Product>()
            {
                new(){ Id=1,Name = "Product 1",Quantity = 10, Price = 100 },
                new(){ Id=2,Name = "Product 2",Quantity = 20, Price = 200 },

            };
            // set up fake response for GetAllAsync method
            A.CallTo(() => productInterface.GetAllAsync()).Returns(products);
            // Act
            var result = await productController.GetProducts();

            // Assert
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult.StatusCode.Should().Be(StatusCodes.Status200OK);

            var returnedProducts = okResult.Value as IEnumerable<ProductDTO>;
            returnedProducts.Should().NotBeNull();
            returnedProducts.Should().HaveCount(2);
            returnedProducts!.First().Id.Should().Be(1);
            returnedProducts!.Last().Id.Should().Be(2);

        }
        [Fact]
        public async Task GetProducts_WhenNoProductsExist_ReturnNotFoundResponse()
        {
            // Arrange 
            var products = new List<Product>();

            // Set up fake response for Get all async()
            A.CallTo(() => productInterface.GetAllAsync()).Returns(products);

            //Act 
            var result = await productController.GetProducts();

            // Assert
            var notFoundResult = result.Result as NotFoundObjectResult;
            notFoundResult.Should().NotBeNull();
            notFoundResult.StatusCode.Should().Be(StatusCodes.Status404NotFound);

            var message = notFoundResult.Value as string;
            message.Should().Be("No proudcts detects in database");

        }

    }
}
