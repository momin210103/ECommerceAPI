using AutoMapper;
using AutoMapperDemo.Data;
using AutoMapperDemo.DTOs;
using AutoMapperDemo.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace AutoMapperDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController: ControllerBase
    {
        private readonly ProductDbContext _context;
        private readonly IMapper _mapper;

        public ProductsController(ProductDbContext context,IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        // Get: api/Products/GetProducts

        [HttpGet("GetProducts")]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> GetProducts()
        {
            // With out Auto Mapper
            //var products = await _context.Products.AsNoTracking().Select(
            //    product => new ProductDTO
            //    {
            //        Id = product.Id,
            //        SKU = product.SKU,
            //        ProductName = product.Name,
            //        ShortDescription = product.Description,
            //        Price = product.Price,
            //        IsAvailable = product.IsAvailable,
            //        Category = product.Category,
            //        Brand = product.Brand,
            //        CreatedDate = product.CreatedDate

            //    }
            //    ).ToListAsync();

            // Using AutoMapper
            var products = await _context.Products.AsNoTracking().ToListAsync();
            var productDTO = _mapper.Map<List<ProductDTO>>(products);
            return Ok(productDTO);

        }
        [HttpGet("GetProductById/{id}")]
        public async Task<ActionResult<ProductDTO>> GetProductById(int id)
        {
            var product = await _context.Products.AsNoTracking().FirstOrDefaultAsync(prd => prd.Id == id);
            if (product == null) return NotFound();

            var productDTO = _mapper.Map<ProductDTO>(product);
            return Ok(productDTO);
        }

        //POST: api/Products/AddProduct
        [HttpPost("AddProduct")]
        public async Task<ActionResult<ProductDTO>> AddProduct(ProductCreateDTO dto)
        {
            var product = _mapper.Map<Product>(dto);

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            product.SKU = GenerateSKU(product);
            await _context.SaveChangesAsync();

            var productDTO = _mapper.Map<ProductDTO>(product);
            return Ok(productDTO);
            // Manually map productcreateDTO
            //var product = new Product
            //{
            //    Name = dto.Name,
            //    Description = dto.Description,
            //    Price = dto.Price,
            //    Category = dto.Category,
            //    Brand = dto.Brand,
            //    SupplierCost = dto.SupplierCost,
            //    SupplierInfo = dto.SupplierInfo,
            //    StockQuantity = dto.StockQuantity,
            //    IsAvailable = dto.StockQuantity > 0,
            //    CreatedDate = DateTime.UtcNow

            //};
            //_context.Products.Add(product);
            //await _context.SaveChangesAsync();
            //product.SKU = GenerateSKU(product);
            //await _context.SaveChangesAsync();
            //var productDTO = new ProductDTO
            //{
            //    Id = product.Id,
            //    SKU = product.SKU,
            //    ProductName = product.Name, // Mapping Name to ProductName
            //    ShortDescription = product.Description, // Mapping Description to ShortDescription
            //    Price = product.Price,
            //    IsAvailable = product.IsAvailable,
            //    Category = product.Category,
            //    Brand = product.Brand,
            //    CreatedDate = product.CreatedDate
            //};
            //return Ok(productDTO);

        
        }
        private string GenerateSKU(Product product)
        {
            string category = string.IsNullOrEmpty(product.Category) ? "GEN" : product.Category;
            string brand = string.IsNullOrEmpty(product.Brand) ? "BRD" : product.Brand;
            string name = string.IsNullOrEmpty(product.Name) ? "PRD" : product.Name;
            string catPrefix = category.Length >= 3
                ? category.Substring(0, 3).ToUpper()
                : category.ToUpper().PadRight(3, 'X');
            string brandPrefix = brand.Length >= 3
                ? brand.Substring(0, 3).ToUpper()
                : brand.ToUpper().PadRight(3, 'X');
            string prodPrefix = name.Length >= 3
                ? name.Substring(0, 3).ToUpper()
                : name.ToUpper().PadRight(3, 'X');
            int year = product.CreatedDate.Year;
            int id = product.Id;

            // Assemble SKU with hyphen separators
            return $"{catPrefix}-{brandPrefix}-{prodPrefix}-{year}-{id}";
        }

    }
}
