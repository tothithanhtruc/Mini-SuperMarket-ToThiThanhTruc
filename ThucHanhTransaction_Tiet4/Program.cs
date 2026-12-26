/*
 * Ho ten sinh vien: To Thi Thanh Truc
 * Ma sinh vien: 2124110273
 * Ngay tao: 26/12/2026
 * Mo ta: Chuong trinh kiem chung co che Rollback cua SqlTransaction (Tiet 4 - Chuan ACID)
 */
using System;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;

namespace ThucHanhTransaction_Tiet4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            string connString = @"Server=.\SQLEXPRESS;Database=ToThiThanhTruc-MiniSupermarketDb;Trusted_Connection=True;TrustServerCertificate=True;";

            Console.WriteLine("=== THỬ NGHIỆM ĐIỀU KHIỂN SQLTRANSACTION (TIẾT 4) ===");

            int targetProductId = 1;
            int stockBefore = GetStockQuantity(connString, targetProductId);
            Console.WriteLine($"-> Tồn kho SP {targetProductId} TRƯỚC giao dịch: {stockBefore}");

            using (SqlConnection connection = new SqlConnection(connString))
            {
                connection.Open();

                // 1. Khởi tạo Transaction
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    Console.WriteLine("-> Bắt đầu phiên giao dịch...");

                    // 2. Thao tác 1: Trừ 5 đơn vị tồn kho của Sản phẩm ID = 1 (Hợp lệ)
                    string sqlStep1 = "UPDATE Products SET StockQuantity = StockQuantity - @Qty WHERE ProductId = @Id";
                    using (SqlCommand cmd1 = new SqlCommand(sqlStep1, connection, transaction))
                    {
                        cmd1.Parameters.Add("@Qty", SqlDbType.Int).Value = 5;
                        cmd1.Parameters.Add("@Id", SqlDbType.Int).Value = targetProductId;

                        int r1 = cmd1.ExecuteNonQuery();
                        Console.WriteLine($"-> Bước 1: Đã trừ 5 đơn vị tồn kho SP {targetProductId} (Số dòng tác động: {r1}).");
                    }

                    // 3. Thao tác 2: Cố tình gây lỗi giả lập để kiểm chứng Rollback
                    Console.WriteLine("-> Bước 2: Chuẩn bị thực thi thao tác lỗi giả lập...");

                    bool isInventoryShortage = true; // Giả lập mặt hàng thứ 2 bị hết kho
                    if (isInventoryShortage)
                    {
                        throw new InvalidOperationException("Mặt hàng thứ hai đã hết tồn kho thực tế!");
                    }

                    // 4. Nếu không có lỗi thì mới Commit
                    transaction.Commit();
                    Console.WriteLine("-> GIAO DỊCH COMMIT THÀNH CÔNG!");
                }
                catch (Exception ex)
                {
                    // 5. Khi bắt được lỗi -> Lập tức Rollback
                    Console.WriteLine($"\n[PHÁT SINH LỖI]: {ex.Message}");
                    try
                    {
                        transaction.Rollback();
                        Console.WriteLine("-> [HỆ THỐNG]: Đã kích hoạt transaction.Rollback()!");
                        Console.WriteLine($"-> Toàn bộ thay đổi của Bước 1 đã được hoàn trả, tồn kho SP {targetProductId} không bị trừ!");
                    }
                    catch (Exception rollbackEx)
                    {
                        Console.WriteLine($"[LỖI NGHIÊM TRỌNG KHI ROLLBACK]: {rollbackEx.Message}");
                    }
                }
            }

            int stockAfter = GetStockQuantity(connString, targetProductId);
            Console.WriteLine($"\n-> Đối soát tồn kho SP {targetProductId} SAU giao dịch: {stockAfter} (Trước: {stockBefore} => {(stockBefore == stockAfter ? "KHỚP - ĐÃ ROLLBACK SẠCH" : "SAI LỆCH")})");

            if (!Console.IsInputRedirected)
            {
                Console.WriteLine("\n-> Nhấn phím bất kỳ để kết thúc Tiết 4...");
                Console.ReadKey();
            }
        }

        private static int GetStockQuantity(string connString, int productId)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                string sql = "SELECT StockQuantity FROM Products WHERE ProductId = @Id";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = productId;
                    conn.Open();
                    object? result = cmd.ExecuteScalar();
                    return (result == null || result == DBNull.Value) ? -1 : Convert.ToInt32(result);
                }
            }
        }
    }
}
