using System;
using Lab05_Tiet1_AdoNet.Exercises;
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

string connString = @"Server=.\SQLEXPRESS;Database=ToThiThanhTruc-MiniSupermarketDb;Trusted_Connection=True;TrustServerCertificate=True;";
while (true)
{
    Console.WriteLine("\n--- THỰC HÀNH ADO.NET - TIẾT 1 ---");
    Console.WriteLine("1. Bài 1: Đếm sản phẩm (ExecuteScalar)");
    Console.WriteLine("2. Bài 2: Cập nhật tồn kho (ExecuteNonQuery + SqlParameter)");
    Console.WriteLine("3. Bài 3: Đọc danh sách (SqlDataReader)");
    Console.WriteLine("0. Thoát");
    Console.Write("Chọn bài: ");

    string? choice = Console.ReadLine()?.Trim();
    switch (choice)
    {
        case "1": Bai1_DemSanPham_Scalar.Run(connString); break;
        case "2": Bai2_CapNhatTonKho_NonQuery.Run(connString); break;
        case "3": Bai3_DocDanhSach_DataReader.Run(connString); break;
        case "0": return;
        default: Console.WriteLine("Lựa chọn không hợp lệ."); break;
    }
}
