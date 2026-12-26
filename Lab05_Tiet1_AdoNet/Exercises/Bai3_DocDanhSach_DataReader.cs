using System;
using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises
{
    public static class Bai3_DocDanhSach_DataReader
    {
        public static void Run(string connString)
        {
            Console.WriteLine("=== BÀI 3: DUYỆT DANH SÁCH SẢN PHẨM (SqlDataReader) ===");

            using (SqlConnection connection = new SqlConnection(connString))
            {
                try
                {
                    string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                     FROM Products
                                     ORDER BY ProductId ASC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();

                        // SqlDataReader cần connection mở trong suốt quá trình đọc
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            Console.WriteLine(new string('-', 90));
                            Console.WriteLine($"{"MÃ SP",-6} | {"MÃ VẠCH",-14} | {"TÊN SẢN PHẨM",-35} | {"ĐƠN GIÁ",12} | {"TỒN",6}");
                            Console.WriteLine(new string('-', 90));

                            int count = 0;
                            while (reader.Read()) // Tiến từng dòng từ đầu đến cuối
                            {
                                count++;
                                int id = reader.GetInt32(reader.GetOrdinal("ProductId"));
                                string barcode = reader["Barcode"] == DBNull.Value ? "" : reader["Barcode"].ToString()!;
                                string name = reader["ProductName"] == DBNull.Value ? "" : reader["ProductName"].ToString()!;
                                decimal price = reader["Price"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Price"]);
                                int stock = reader["StockQuantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["StockQuantity"]);

                                Console.WriteLine($"{id,-6} | {barcode,-14} | {name,-35} | {price,12:N0} | {stock,6}");
                            }

                            Console.WriteLine(new string('-', 90));
                            Console.WriteLine($"-> Đã đọc thành công {count} mặt hàng.");
                        }
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"[LỖI SQL]: {ex.Message}");
                }
            }
        }
    }
}
