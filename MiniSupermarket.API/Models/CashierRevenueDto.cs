/*
 * Ho ten sinh vien: To Thi Thanh Truc
 * Ma sinh vien: 2124110273
 * Mo ta: DTO hung du lieu ket qua thong ke tu Stored Procedure
 */
namespace MiniSupermarket.API.Models
{
    public class CashierRevenueDto
    {
        // Ten dang nhap cua thu ngan chiu trach nhiem ca ban
        public string CashierUsername { get; set; } = string.Empty;

        // Tong so luong don hang thu ngan da xu ly thanh cong
        public int TotalOrders { get; set; }

        // Tong so tien thu ve cho sieu thi (VND)
        public decimal TotalRevenue { get; set; }

        // Tong diem thuong da tich luy cho khach hang
        public int TotalPointsAwarded { get; set; }
    }
}
