using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize(Roles = "Admin")]
public sealed class ReportsController : ControllerBase
{
    private readonly SupermarketDbContext _db;
    public ReportsController(SupermarketDbContext db) => _db = db;

    [HttpGet("quick")]
    public async Task<IActionResult> Quick([FromQuery] DateOnly date)
    {
        var start = date.ToDateTime(TimeOnly.MinValue);
        var end = start.AddDays(1);
        var orders = _db.Orders.AsNoTracking().Where(o => o.CreatedDate >= start && o.CreatedDate < end);
        var totalOrders = await orders.CountAsync();
        var revenue = await orders.SumAsync(o => (decimal?)o.FinalAmount) ?? 0m;
        var bestSeller = await _db.OrderDetails.AsNoTracking()
            .Where(d => d.Order != null && d.Order.CreatedDate >= start && d.Order.CreatedDate < end)
            .GroupBy(d => d.Product!.ProductName)
            .Select(g => new { Name = g.Key, Quantity = g.Sum(x => x.Quantity) })
            .OrderByDescending(x => x.Quantity).Select(x => x.Name).FirstOrDefaultAsync();
        return Ok(new { totalOrders, totalRevenue = revenue, bestSeller });
    }
}
