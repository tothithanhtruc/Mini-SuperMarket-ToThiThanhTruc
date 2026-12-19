using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ProductsController(SupermarketDbContext context)
        {
            _context = context;
        }

        // Lấy danh sách sản phẩm kèm thông tin nhóm hàng
        [HttpGet]
        [HttpGet("with-category")]
        public async Task<IActionResult> GetProductsWithCategory([FromQuery] string? keyword = null, [FromQuery] int? categoryId = null)
        {
            var query = _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var term = keyword.Trim();
                query = query.Where(p => p.ProductName.Contains(term) || p.Barcode.Contains(term));
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            var products = await query
                .OrderBy(p => p.ProductId)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.Price,
                    p.StockQuantity,
                    p.CategoryId,
                    IsLowStock = p.StockQuantity <= 20,
                    CategoryName = p.Category != null ? p.Category.CategoryName : "Chưa phân loại"
                })
                .ToListAsync();

            return Ok(products);
        }

        // Lấy chi tiết sản phẩm theo ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.ProductId == id)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.Price,
                    p.StockQuantity,
                    p.CategoryId,
                    IsLowStock = p.StockQuantity <= 20,
                    CategoryName = p.Category != null ? p.Category.CategoryName : "Chưa phân loại"
                })
                .FirstOrDefaultAsync();

            if (product == null)
                return NotFound(new { message = "Không tìm thấy sản phẩm!" });

            return Ok(product);
        }

        // Tra cứu sản phẩm theo mã vạch cho quầy POS
        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            var code = barcode.Trim();
            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.Barcode == code)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.Price,
                    p.StockQuantity,
                    p.CategoryId,
                    IsLowStock = p.StockQuantity <= 20,
                    CategoryName = p.Category != null ? p.Category.CategoryName : "Chưa phân loại"
                })
                .FirstOrDefaultAsync();

            if (product == null)
                return NotFound(new { message = "Không tìm thấy sản phẩm có mã vạch này!" });

            return Ok(product);
        }

        // Thêm mới sản phẩm (Admin / Warehouse)
        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create([FromBody] ProductWriteRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Barcode) || string.IsNullOrWhiteSpace(request.ProductName))
                return BadRequest(new { message = "Mã vạch và tên sản phẩm không được để trống!" });

            if (request.Price < 0 || request.StockQuantity < 0)
                return BadRequest(new { message = "Đơn giá và tồn kho không được âm!" });

            var barcode = request.Barcode.Trim();
            if (await _context.Products.AnyAsync(p => p.Barcode == barcode))
                return Conflict(new { message = "Mã vạch đã tồn tại!" });

            if (!await _context.Categories.AnyAsync(c => c.CategoryId == request.CategoryId))
                return BadRequest(new { message = "Danh mục không tồn tại!" });

            var product = new Product
            {
                Barcode = barcode,
                ProductName = request.ProductName.Trim(),
                Price = request.Price,
                StockQuantity = request.StockQuantity,
                CategoryId = request.CategoryId
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = product.ProductId }, new
            {
                product.ProductId,
                product.Barcode,
                product.ProductName,
                product.Price,
                product.StockQuantity,
                product.CategoryId,
                IsLowStock = product.StockQuantity <= 20
            });
        }

        // Cập nhật sản phẩm (Admin / Warehouse)
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductWriteRequest request)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound(new { message = "Không tìm thấy sản phẩm cần cập nhật!" });

            if (string.IsNullOrWhiteSpace(request.Barcode) || string.IsNullOrWhiteSpace(request.ProductName))
                return BadRequest(new { message = "Mã vạch và tên sản phẩm không được để trống!" });

            if (request.Price < 0 || request.StockQuantity < 0)
                return BadRequest(new { message = "Đơn giá và tồn kho không được âm!" });

            var barcode = request.Barcode.Trim();
            if (await _context.Products.AnyAsync(p => p.Barcode == barcode && p.ProductId != id))
                return Conflict(new { message = "Mã vạch đã thuộc sản phẩm khác!" });

            if (!await _context.Categories.AnyAsync(c => c.CategoryId == request.CategoryId))
                return BadRequest(new { message = "Danh mục không tồn tại!" });

            product.Barcode = barcode;
            product.ProductName = request.ProductName.Trim();
            product.Price = request.Price;
            product.StockQuantity = request.StockQuantity;
            product.CategoryId = request.CategoryId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // Xóa sản phẩm (Admin / Warehouse)
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound(new { message = "Không tìm thấy sản phẩm cần xóa!" });

            bool hasOrders = await _context.OrderDetails.AnyAsync(d => d.ProductId == id);
            if (hasOrders)
                return Conflict(new { message = "Không thể xóa sản phẩm đã phát sinh hóa đơn!" });

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        public sealed record ProductWriteRequest(string Barcode, string ProductName, decimal Price, int StockQuantity, int CategoryId);
    }
}