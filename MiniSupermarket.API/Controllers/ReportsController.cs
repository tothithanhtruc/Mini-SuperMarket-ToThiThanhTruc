/*
- Ho ten sinh vien: To Thi Thanh Truc
- Ma sinh vien: 2124110273
- Ngay tao: 15/09/2026
- Mo ta: Controller ADO.NET thuc thi Stored Procedure xuat bao cao ca ban
 */
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using System.Data;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize(Roles = "Admin")]
public sealed class ReportsController : ControllerBase
{
    private readonly SupermarketDbContext _db;
    private readonly IConfiguration _configuration;

    // Dependency Injection layDbContext (bai cu) va IConfiguration (doc chuoi ket noi tu appsettings.json)
    public ReportsController(SupermarketDbContext db, IConfiguration configuration)
    {
        _db = db;
        _configuration = configuration;
    }

    // Endpoint cu: giu nguyen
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

    // =========================================================================
    // GET: api/reports/revenue-by-cashier
    // Chuc nang: Goi Stored Procedure sp_GetRevenueByCashier qua SqlDataReader
    // =========================================================================
    [AllowAnonymous]
    [HttpGet("revenue-by-cashier")]
    public IActionResult GetRevenueByCashier()
    {
        var reportList = new List<CashierRevenueDto>();
        string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

        // 1. Khoi tao SqlConnection trong khoi using dam bao tu dong dong ket noi
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            // 2. Gan CommandText la CHINH XAC ten Stored Procedure tren SQL Server
            using (SqlCommand command = new SqlCommand("sp_GetRevenueByCashier", connection))
            {
                // 3. DIEM KHOA HOC QUAN TRONG: Thiet lap CommandType la StoredProcedure
                // Neu thieu dong nay, SQL Server se hieu nham day la chuoi SQL thuong va bao loi cu phap!
                command.CommandType = CommandType.StoredProcedure;

                try
                {
                    // 4. Mo ket noi vat ly toi SQL Server
                    connection.Open();

                    // 5. Thuc thi bang ExecuteReader(): Nhan ve luong du lieu forward-only
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        // 6. Vong lap doc tung dong ket qua cua Stored Procedure
                        while (reader.Read())
                        {
                            // Anh xa tung cot du lieu tu reader vao doi tuong DTO
                            var item = new CashierRevenueDto
                            {
                                CashierUsername = reader["CashierUsername"].ToString() ?? string.Empty,
                                TotalOrders = Convert.ToInt32(reader["TotalOrders"]),
                                TotalRevenue = Convert.ToDecimal(reader["TotalRevenue"]),
                                TotalPointsAwarded = reader["TotalPointsAwarded"] != DBNull.Value
                                    ? Convert.ToInt32(reader["TotalPointsAwarded"])
                                    : 0
                            };

                            reportList.Add(item);
                        }
                    } // reader tu dong Close() tai day
                }
                catch (SqlException ex)
                {
                    // Bat loi neu quen tao Stored Procedure tren CSDL hoac sai chuoi ket noi
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Lỗi thực thi Stored Procedure trên SQL Server: " + ex.Message
                    });
                }
            }
        } // connection tu dong Close() va Dispose() tai day

        // 7. Tra ve ma 200 OK kem danh sach bao cao da tong hop
        return Ok(new
        {
            success = true,
            generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            totalCashiers = reportList.Count,
            grandTotalRevenue = reportList.Sum(x => x.TotalRevenue),
            data = reportList
        });
    }
    // =========================================================================
    // BÀI TẬP 3.1: BÁO CÁO DOANH THU THEO KHOẢNG NGÀY (SP CÓ THAM SỐ)
    // GET: api/reports/revenue-by-date-range?fromDate=2026-01-01&toDate=2026-12-31
    // =========================================================================
    [AllowAnonymous]
    [HttpGet("revenue-by-date-range")]
    public IActionResult GetRevenueByDateRange([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
    {
        if (fromDate > toDate)
        {
            return BadRequest(new { message = "Ngày bắt đầu (fromDate) không được lớn hơn ngày kết thúc (toDate)!" });
        }

        var reportList = new List<object>();
        string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand("sp_GetRevenueByDateRange", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@FromDate", fromDate);
                command.Parameters.AddWithValue("@ToDate", toDate);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            reportList.Add(new
                            {
                                cashierUsername = reader["CashierUsername"].ToString() ?? string.Empty,
                                totalOrders = Convert.ToInt32(reader["TotalOrders"]),
                                totalRevenue = reader["TotalRevenue"] != DBNull.Value
                                    ? Convert.ToDecimal(reader["TotalRevenue"])
                                    : 0m
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    return StatusCode(500, new { message = "Lỗi thực thi Stored Procedure: " + ex.Message });
                }
            }
        }

        return Ok(new
        {
            success = true,
            fromDate = fromDate.ToString("yyyy-MM-dd HH:mm:ss"),
            toDate = toDate.ToString("yyyy-MM-dd HH:mm:ss"),
            totalCashiers = reportList.Count,
            data = reportList
        });
    }
    // =========================================================================
    // BÀI TẬP 3.2: TOP 5 SẢN PHẨM BÁN CHẠY NHẤT
    // GET: api/reports/top-5-selling-products
    // =========================================================================
    [AllowAnonymous]
    [HttpGet("top-5-selling-products")]
    public IActionResult GetTop5SellingProducts()
    {
        var topProducts = new List<object>();
        string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand("sp_GetTop5SellingProducts", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            topProducts.Add(new
                            {
                                productId = Convert.ToInt32(reader["ProductId"]),
                                barcode = reader["Barcode"] == DBNull.Value ? string.Empty : reader["Barcode"].ToString()!,
                                productName = reader["ProductName"] == DBNull.Value ? string.Empty : reader["ProductName"].ToString()!,
                                totalQuantitySold = reader["TotalQuantitySold"] != DBNull.Value
                                    ? Convert.ToInt32(reader["TotalQuantitySold"])
                                    : 0,
                                totalRevenue = reader["TotalRevenue"] != DBNull.Value
                                    ? Convert.ToDecimal(reader["TotalRevenue"])
                                    : 0m
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    return StatusCode(500, new { message = "Lỗi thực thi Stored Procedure: " + ex.Message });
                }
            }
        }

        return Ok(new
        {
            success = true,
            totalReturned = topProducts.Count,
            data = topProducts
        });
    }
}