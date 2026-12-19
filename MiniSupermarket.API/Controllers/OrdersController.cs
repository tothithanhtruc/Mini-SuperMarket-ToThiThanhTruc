using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize(Roles = "Admin,Cashier")]
public sealed class OrdersController : ControllerBase
{
    private const string WalkInPhone = "0000000000";
    private readonly SupermarketDbContext _db;

    public OrdersController(SupermarketDbContext db) => _db = db;

    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout([FromBody] CheckoutRequest request)
    {
        if (request.Items == null || request.Items.Count == 0)
            return BadRequest(new { message = "Giỏ hàng đang trống!" });

        if (request.Items.Any(i => i.Quantity <= 0))
            return BadRequest(new { message = "Số lượng sản phẩm phải lớn hơn 0!" });

        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            Customer? customer;
            var phone = request.CustomerPhone?.Trim() ?? string.Empty;
            if (!string.IsNullOrEmpty(phone))
            {
                customer = await _db.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == phone);
                if (customer == null)
                    return NotFound(new { message = "Không tìm thấy khách hàng thành viên với số điện thoại này!" });
            }
            else
            {
                customer = await _db.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == WalkInPhone);
                if (customer == null)
                {
                    customer = new Customer
                    {
                        CustomerName = "Khách vãng lai",
                        PhoneNumber = WalkInPhone,
                        Address = "Tại quầy",
                        RewardPoints = 0,
                        MembershipRank = "Chuẩn"
                    };
                    _db.Customers.Add(customer);
                    await _db.SaveChangesAsync();
                }
            }

            var groupedItems = request.Items
                .GroupBy(i => i.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
                .ToList();

            var productIds = groupedItems.Select(x => x.ProductId).ToList();
            var products = await _db.Products
                .Where(p => productIds.Contains(p.ProductId))
                .ToDictionaryAsync(p => p.ProductId);

            var details = new List<OrderDetail>();
            decimal finalAmount = 0m;
            int totalItems = 0;

            foreach (var item in groupedItems)
            {
                if (!products.TryGetValue(item.ProductId, out var product))
                    return NotFound(new { message = $"Không tìm thấy sản phẩm ID = {item.ProductId}!" });

                if (product.StockQuantity < item.Quantity)
                    return BadRequest(new { message = $"Sản phẩm '{product.ProductName}' chỉ còn {product.StockQuantity} trong kho!" });

                product.StockQuantity -= item.Quantity;
                decimal lineTotal = product.Price * item.Quantity;
                finalAmount += lineTotal;
                totalItems += item.Quantity;

                details.Add(new OrderDetail
                {
                    ProductId = product.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price,
                    LineTotal = lineTotal
                });
            }

            int earnedPoints = (int)(finalAmount / 10000m);
            var cashier = !string.IsNullOrWhiteSpace(User.Identity?.Name)
                ? User.Identity!.Name!
                : (string.IsNullOrWhiteSpace(request.CashierUsername) ? "unknown" : request.CashierUsername.Trim());

            var order = new Order
            {
                OrderCode = $"AL{DateTime.Now:yyyyMMddHHmmssfff}",
                CreatedDate = DateTime.Now,
                CustomerId = customer.CustomerId,
                CashierUsername = cashier,
                TotalItems = totalItems,
                FinalAmount = finalAmount,
                RewardPoints = earnedPoints,
                OrderDetails = details
            };

            _db.Orders.Add(order);

            if (customer.PhoneNumber != WalkInPhone && earnedPoints > 0)
            {
                customer.RewardPoints += earnedPoints;
                customer.MembershipRank = customer.RewardPoints switch
                {
                    >= 500 => "Bạch Kim",
                    >= 300 => "Vàng",
                    >= 100 => "Bạc",
                    _ => "Chuẩn"
                };
            }

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            return Ok(new
            {
                order.OrderId,
                order.OrderCode,
                order.TotalItems,
                order.FinalAmount,
                order.RewardPoints,
                customer.CustomerName,
                customer.MembershipRank
            });
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public sealed record CheckoutRequest(string? CashierUsername, string? CustomerPhone, List<CheckoutItem> Items);
    public sealed record CheckoutItem(int ProductId, int Quantity, decimal UnitPrice);
}
