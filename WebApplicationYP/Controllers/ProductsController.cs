using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OurDecor.Data;
using OurDecor.Models;


    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductsController (ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetProducts()
        {
            var products = await _context.Products
                .Include(p => p.ProductType)
                .Include(p => p.ProductMaterials)
                    .ThenInclude(pm => pm.Material)
                .ToListAsync();

            var result = products.Select(p => new
            {
                p.Id,
                p.Name,
                p.Article,
                ProductType = p.ProductType?.Name ?? "Неизвестно",
                p.MinPartnerPrice,
                p.RollWidth,
                TotalCost = p.ProductMaterials.Sum(pm => pm.QuantityRequired * pm.Material.UnitPrice)
            });

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductType>> GetProductType(int id)
        {
            var productType = await _context.ProductTypes.FindAsync(id);

            if (productType == null)
            {
                return NotFound(new { message = $"Тип продукта с ID {id} не найден" });
            }

            return productType;
        }

        [HttpGet("types")]
        public async Task<ActionResult<IEnumerable<ProductType>>> GetProductTypes()
        {
            return await _context.ProductTypes.ToListAsync();
        }

        // GET: api/products/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetProduct(int id)
        {
            var product = await _context.Products
                .Include(p => p.ProductType)
                .Include(p => p.ProductMaterials)
                    .ThenInclude(pm => pm.Material)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound(new { message = $"Продукт с ID {id} не найден" });
            }

            var result = new
            {
                product.Id,
                product.Name,
                product.Article,
                ProductType = product.ProductType?.Name ?? "Неизвестно",
                product.ProductTypeId,
                product.MinPartnerPrice,
                product.RollWidth,
                TotalCost = product.ProductMaterials.Sum(pm => pm.QuantityRequired * pm.Material.UnitPrice)
            };

            return Ok(result);
        }

        // POST: api/products
        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct(Product product)
        {
            

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }

        // PUT: api/products/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, Product product)
        {
            var existingProduct = await _context.Products.FindAsync(id);
            if (existingProduct == null)
            {
                return NotFound();
            }

            existingProduct.Name = product.Name;
            existingProduct.Article = product.Article;
            existingProduct.ProductTypeId = product.ProductTypeId;
            existingProduct.MinPartnerPrice = product.MinPartnerPrice;
            existingProduct.RollWidth = product.RollWidth;

            await _context.SaveChangesAsync();
           
            return Ok(new { message = "Продукт успешно обновлен" });
        }

        // DELETE: api/products/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return Ok();
        }

    }

