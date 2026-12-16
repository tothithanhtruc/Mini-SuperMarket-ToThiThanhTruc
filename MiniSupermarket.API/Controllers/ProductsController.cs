using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ProductsController(SupermarketDbContext context)
        {
            _context = context;
        }

        // Bài tập 1 Phụ lục: Lấy danh sách sản phẩm kèm tên nhóm hàng (Eager Loading)
        [HttpGet("with-category")]
        public async Task<IActionResult> GetProductsWithCategory()
        {
            var products = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.Price,
                    p.StockQuantity,
                    IsLowStock = p.StockQuantity <= 20,
                    CategoryName = p.Category != null ? p.Category.CategoryName : "Chưa phân loại"
                })
                .ToListAsync();

            return Ok(products);
        }
    }
}