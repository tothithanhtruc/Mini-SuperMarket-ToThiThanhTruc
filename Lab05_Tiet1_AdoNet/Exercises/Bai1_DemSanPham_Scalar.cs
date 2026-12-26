using System;
using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises
{
    public static class Bai1_DemSanPham_Scalar
    {
        public static void Run(string connString)
        {
            Console.WriteLine("=== BÀI 1: ĐẾM TỔNG SỐ MẶT HÀNG (ExecuteScalar) ===");

            // Khối using đảm bảo kết nối tự đóng (Close/Dispose) kể cả khi có lỗi
            using (SqlConnection connection = new SqlConnection(connString))
            {
                try
                {
                    string query = "SELECT COUNT(*) FROM Products";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open(); // Bắt buộc mở kết nối trước khi thực thi
                        Console.WriteLine("-> Đã kết nối SQL Server.");

                        // ExecuteScalar chỉ lấy ô đầu tiên (dòng 1, cột 1) -> trả về object
                        object? result = command.ExecuteScalar();
                        int totalCount = (result == null || result == DBNull.Value)
                            ? 0
                            : Convert.ToInt32(result);

                        Console.WriteLine($"-> Tổng số mặt hàng trong kho: {totalCount} sản phẩm.");
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"[LỖI SQL]: Kiểm tra tên Server/DB/bảng Products. Chi tiết: {ex.Message}");
                }
            }
        }
    }
}
