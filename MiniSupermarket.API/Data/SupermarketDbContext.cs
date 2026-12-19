using System;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // A. Ràng buộc chỉ mục duy nhất (Unique Index)
            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
            modelBuilder.Entity<Category>().HasIndex(c => c.CategoryName).IsUnique();
            modelBuilder.Entity<Product>().HasIndex(p => p.Barcode).IsUnique();
            modelBuilder.Entity<Customer>().HasIndex(c => c.PhoneNumber).IsUnique();
            modelBuilder.Entity<Order>().HasIndex(o => o.OrderCode).IsUnique();

            // B. DATA SEEDING TOÀN DIỆN CHO SIÊU THỊ MINI THỰC PHẨM CHAY AN LẠC

            // 1. Bảng Users (15 nhân viên tại An Lạc)
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin", PasswordHash = "anlac@123", FullName = "Thích Minh An (Quản trị)", Role = "Admin", IsActive = true },
                new User { UserId = 2, Username = "manager01", PasswordHash = "anlac@123", FullName = "Nguyễn Thanh Tịnh", Role = "Admin", IsActive = true },
                new User { UserId = 3, Username = "cashier01", PasswordHash = "cashier@123", FullName = "Lê Thị Liên Hoa", Role = "Cashier", IsActive = true },
                new User { UserId = 4, Username = "cashier02", PasswordHash = "cashier@123", FullName = "Trần Minh Tâm", Role = "Cashier", IsActive = true },
                new User { UserId = 5, Username = "cashier03", PasswordHash = "cashier@123", FullName = "Phạm Ngọc Bích", Role = "Cashier", IsActive = true },
                new User { UserId = 6, Username = "cashier04", PasswordHash = "cashier@123", FullName = "Hoàng Diệu Hạnh", Role = "Cashier", IsActive = true },
                new User { UserId = 7, Username = "cashier05", PasswordHash = "cashier@123", FullName = "Vũ Quang Minh", Role = "Cashier", IsActive = true },
                new User { UserId = 8, Username = "cashier06", PasswordHash = "cashier@123", FullName = "Đỗ Thiện Nhân", Role = "Cashier", IsActive = true },
                new User { UserId = 9, Username = "cashier07", PasswordHash = "cashier@123", FullName = "Ngô Bảo Châu", Role = "Cashier", IsActive = true },
                new User { UserId = 10, Username = "warehouse01", PasswordHash = "wh@123", FullName = "Đặng Hữu Phước", Role = "Warehouse", IsActive = true },
                new User { UserId = 11, Username = "warehouse02", PasswordHash = "wh@123", FullName = "Trương Văn Đức", Role = "Warehouse", IsActive = true },
                new User { UserId = 12, Username = "warehouse03", PasswordHash = "wh@123", FullName = "Lý Từ Bi", Role = "Warehouse", IsActive = true },
                new User { UserId = 13, Username = "cashier08", PasswordHash = "cashier@123", FullName = "Mai Hoan Hỷ", Role = "Cashier", IsActive = true },
                new User { UserId = 14, Username = "cashier09", PasswordHash = "cashier@123", FullName = "Dương An Nhiên", Role = "Cashier", IsActive = true },
                new User { UserId = 15, Username = "staff_lock", PasswordHash = "lock@123", FullName = "Hồ Nhân Viên Cũ", Role = "Cashier", IsActive = false }
            );

            // 2. Bảng Categories (15 Nhóm hàng Thực phẩm Chay & Thực dưỡng)
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Thực phẩm chay đông lạnh", Description = "Chả lụa chay, giò thủ chay, bò lát chay, há cảo chay" },
                new Category { CategoryId = 2, CategoryName = "Thực phẩm chay khô", Description = "Sườn non chay, tàu hũ ky khô, nấm đông cô, mộc nhĩ" },
                new Category { CategoryId = 3, CategoryName = "Gia vị & Nước chấm chay", Description = "Nước mắm chay nấm hương, hạt nêm nấm, dầu hào chay" },
                new Category { CategoryId = 4, CategoryName = "Mì, Phở & Cháo chay ăn liền", Description = "Mì chay rau nấm, phở chay, hủ tiếu chay, cháo nấm" },
                new Category { CategoryId = 5, CategoryName = "Sữa hạt & Đồ uống thực vật", Description = "Sữa đậu nành, sữa óc chó, sữa hạnh nhân, trà thảo mộc" },
                new Category { CategoryId = 6, CategoryName = "Rau củ quả hữu cơ", Description = "Rau cải hữu cơ Đà Lạt, bí đỏ, cà rốt, rau thơm sạch" },
                new Category { CategoryId = 7, CategoryName = "Nấm tươi các loại", Description = "Nấm đùi gà, nấm kim châm, nấm bào ngư, nấm rơm tươi" },
                new Category { CategoryId = 8, CategoryName = "Đậu hũ & Chế phẩm đậu nành", Description = "Đậu hũ non, đậu hũ chiên sả, chao môn, tương hột" },
                new Category { CategoryId = 9, CategoryName = "Gạo lứt & Ngũ cốc thực dưỡng", Description = "Gạo lứt huyết rồng, yến mạch nguyên cám, hạt chia, hạt điều" },
                new Category { CategoryId = 10, CategoryName = "Bánh kẹo & Đồ ăn vặt chay", Description = "Bánh pía chay, rong biển cháy tỏi, mít sấy giòn, kẹo mè xửng" },
                new Category { CategoryId = 11, CategoryName = "Đồ hộp & Pate chay", Description = "Pate nấm chay, cá thu chay sốt cà, thịt kho tiêu chay đóng hộp" },
                new Category { CategoryId = 12, CategoryName = "Trà đạo & Thảo dược", Description = "Trà sen Tây Hồ, trà hoa cúc, trà gạo lứt đậu đen" },
                new Category { CategoryId = 13, CategoryName = "Dầu thực vật ép lạnh", Description = "Dầu mè nguyên chất, dầu ô liu, dầu phộng ép thủ công" },
                new Category { CategoryId = 14, CategoryName = "Hóa phẩm sinh học thuần chay", Description = "Nước rửa chén bồ hòn, nước giặt hữu cơ, xà phòng thảo dược" },
                new Category { CategoryId = 15, CategoryName = "Vật tư đóng gói thân thiện", Description = "Túi phân hủy sinh học, hộp bã mía, giấy in bill nhiệt K80" }
            );

            // 3. Bảng Products (20 Mặt hàng Thực phẩm Chay đặc trưng tại Siêu thị An Lạc)
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "893601234001", ProductName = "Chả Lụa Chay Âu Lạc Cây 500g", Price = 48000m, StockQuantity = 85, CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "893601234002", ProductName = "Há Cảo Chay Nhân Rau Củ Gói 300g", Price = 35000m, StockQuantity = 60, CategoryId = 1 },
                new Product { ProductId = 3, Barcode = "893601234003", ProductName = "Sườn Non Chay Khô Gói 200g", Price = 28000m, StockQuantity = 120, CategoryId = 2 },
                new Product { ProductId = 4, Barcode = "893601234004", ProductName = "Tàu Hũ Ky Lá Khô Thanh Dũng 150g", Price = 32000m, StockQuantity = 90, CategoryId = 2 },
                new Product { ProductId = 5, Barcode = "893601234005", ProductName = "Nấm Đông Cô Khô Loại 1 Gói 100g", Price = 55000m, StockQuantity = 45, CategoryId = 2 },
                new Product { ProductId = 6, Barcode = "893601234006", ProductName = "Nước Mắm Chay Nấm Hương Maggi 300ml", Price = 22000m, StockQuantity = 150, CategoryId = 3 },
                new Product { ProductId = 7, Barcode = "893601234007", ProductName = "Hạt Nêm Nấm Hương Knorr Chay 400g", Price = 38000m, StockQuantity = 110, CategoryId = 3 },
                new Product { ProductId = 8, Barcode = "893601234008", ProductName = "Dầu Hào Chay Lee Kum Kee Chai 255g", Price = 29000m, StockQuantity = 75, CategoryId = 3 },
                new Product { ProductId = 9, Barcode = "893601234009", ProductName = "Mì Chay Rau Nấm Vina Acecook Gói 75g", Price = 5000m, StockQuantity = 400, CategoryId = 4 },
                new Product { ProductId = 10, Barcode = "893601234010", ProductName = "Phở Chay Nấm Bào Ngư Gói 65g", Price = 9000m, StockQuantity = 180, CategoryId = 4 },
                new Product { ProductId = 11, Barcode = "893601234011", ProductName = "Sữa Hạt Óc Chó Hạnh Nhân 137 Degrees 1L", Price = 68000m, StockQuantity = 50, CategoryId = 5 },
                new Product { ProductId = 12, Barcode = "893601234012", ProductName = "Sữa Đậu Nành Fami Nguyên Chất Lốc 6 Hộp", Price = 27000m, StockQuantity = 140, CategoryId = 5 },
                new Product { ProductId = 13, Barcode = "893601234013", ProductName = "Nấm Đùi Gà Tươi Hữu Cơ Khay 300g", Price = 26000m, StockQuantity = 35, CategoryId = 7 },
                new Product { ProductId = 14, Barcode = "893601234014", ProductName = "Nấm Kim Châm Hàn Quốc Gói 150g", Price = 14000m, StockQuantity = 80, CategoryId = 7 },
                new Product { ProductId = 15, Barcode = "893601234015", ProductName = "Chao Môn Bông Mai Hũ Thủy Tinh 380g", Price = 34000m, StockQuantity = 65, CategoryId = 8 },
                new Product { ProductId = 16, Barcode = "893601234016", ProductName = "Gạo Lứt Huyết Rồng Hữu Cơ Túi 2kg", Price = 65000m, StockQuantity = 70, CategoryId = 9 },
                new Product { ProductId = 17, Barcode = "893601234017", ProductName = "Rong Biển Cháy Tỏi Mè Rang Hũ 150g", Price = 42000m, StockQuantity = 55, CategoryId = 10 },
                new Product { ProductId = 18, Barcode = "893601234018", ProductName = "Pate Nấm Chay Hộp Thiếc 170g", Price = 25000m, StockQuantity = 95, CategoryId = 11 },
                new Product { ProductId = 19, Barcode = "893601234019", ProductName = "Trà Gạo Lứt Đậu Đen Rang Mộc Hộp 300g", Price = 45000m, StockQuantity = 18, CategoryId = 12 }, // Sắp hết hàng (<=20)
                new Product { ProductId = 20, Barcode = "893601234020", ProductName = "Nước Rửa Chén Bồ Hòn Hữu Cơ Chai 750ml", Price = 52000m, StockQuantity = 15, CategoryId = 14 }  // Sắp hết hàng (<=20)
            );

            // 4. Bảng Customers (15 Khách hàng thành viên An Lạc)
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Trần Văn Hoàng", PhoneNumber = "0903123456", Address = "123 Lê Lợi, Phường Bến Thành, TP. Hồ Chí Minh", RewardPoints = 120, MembershipRank = "Bạc" },
                new Customer { CustomerId = 2, CustomerName = "Nguyễn Thị Kim Loan", PhoneNumber = "0918234567", Address = "45 Điện Biên Phủ, Phường Gia Định, TP. Hồ Chí Minh", RewardPoints = 350, MembershipRank = "Vàng" },
                new Customer { CustomerId = 3, CustomerName = "Lê Minh Trí", PhoneNumber = "0977345678", Address = "88 Nam Kỳ Khởi Nghĩa, Phường Sài Gòn, TP. Hồ Chí Minh", RewardPoints = 45, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "102 Quang Trung, Phường Gò Vấp, TP. Hồ Chí Minh", RewardPoints = 520, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "15 Phan Xích Long, Phường Cầu Kiệu, TP. Hồ Chí Minh", RewardPoints = 80, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 6, CustomerName = "Đỗ Thị Mỹ Duyên", PhoneNumber = "0933678901", Address = "234 Hoàng Văn Thụ, Phường Tân Sơn Nhất, TP. Hồ Chí Minh", RewardPoints = 210, MembershipRank = "Bạc" },
                new Customer { CustomerId = 7, CustomerName = "Hoàng Quốc Bảo", PhoneNumber = "0944789012", Address = "312 Ba Tháng Hai, Phường Hòa Hưng, TP. Hồ Chí Minh", RewardPoints = 15, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 8, CustomerName = "Bùi Lan Hương", PhoneNumber = "0966890123", Address = "56 Nguyễn Thị Thập, Phường Tân Hưng, TP. Hồ Chí Minh", RewardPoints = 410, MembershipRank = "Vàng" },
                new Customer { CustomerId = 9, CustomerName = "Đặng Tuấn Kiệt", PhoneNumber = "0922901234", Address = "79 Kinh Dương Vương, Phường Phú Lâm, TP. Hồ Chí Minh", RewardPoints = 95, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 10, CustomerName = "Ngô Thanh Vân", PhoneNumber = "0971012345", Address = "18 Hoàng Diệu, Phường Xóm Chiếu, TP. Hồ Chí Minh", RewardPoints = 650, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 11, CustomerName = "Trương Đình Trọng", PhoneNumber = "0982123456", Address = "405 Lê Văn Khương, Phường Thới An, TP. Hồ Chí Minh", RewardPoints = 30, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 12, CustomerName = "Lý Mỹ Lệ", PhoneNumber = "0904234567", Address = "123 Long Thuận, Phường Long Phước, TP. Hồ Chí Minh", RewardPoints = 180, MembershipRank = "Bạc" },
                new Customer { CustomerId = 13, CustomerName = "Vũ Đức Thịnh", PhoneNumber = "0915345678", Address = "67 Lũy Bán Bích, Phường Tân Phú, TP. Hồ Chí Minh", RewardPoints = 290, MembershipRank = "Bạc" },
                new Customer { CustomerId = 14, CustomerName = "Phan Bích Thủy", PhoneNumber = "0936456789", Address = "142 Phạm Thế Hiển, Phường Chánh Hưng, TP. Hồ Chí Minh", RewardPoints = 480, MembershipRank = "Vàng" },
                new Customer { CustomerId = 15, CustomerName = "Dương Gia Huy", PhoneNumber = "0977567890", Address = "89 An Dương Vương, Phường An Đông, TP. Hồ Chí Minh", RewardPoints = 0, MembershipRank = "Chuẩn" }
            );


            // 5. Bảng Orders (15 Hóa đơn bán lẻ tại Siêu thị Chay An Lạc)
            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderCode = "AL20261001-001", CreatedDate = new DateTime(2026, 10, 1, 8, 30, 0), CustomerId = 1, CashierUsername = "cashier01", TotalItems = 3, FinalAmount = 104000m, RewardPoints = 10 },
                new Order { OrderId = 2, OrderCode = "AL20261001-002", CreatedDate = new DateTime(2026, 10, 1, 9, 15, 0), CustomerId = 2, CashierUsername = "cashier01", TotalItems = 2, FinalAmount = 123000m, RewardPoints = 12 },
                new Order { OrderId = 3, OrderCode = "AL20261001-003", CreatedDate = new DateTime(2026, 10, 1, 10, 0, 0), CustomerId = 3, CashierUsername = "cashier02", TotalItems = 10, FinalAmount = 50000m, RewardPoints = 5 },
                new Order { OrderId = 4, OrderCode = "AL20261002-001", CreatedDate = new DateTime(2026, 10, 2, 8, 45, 0), CustomerId = 4, CashierUsername = "cashier02", TotalItems = 2, FinalAmount = 136000m, RewardPoints = 13 },
                new Order { OrderId = 5, OrderCode = "AL20261002-002", CreatedDate = new DateTime(2026, 10, 2, 11, 20, 0), CustomerId = 5, CashierUsername = "cashier03", TotalItems = 2, FinalAmount = 66000m, RewardPoints = 6 },
                new Order { OrderId = 6, OrderCode = "AL20261003-001", CreatedDate = new DateTime(2026, 10, 3, 14, 10, 0), CustomerId = 6, CashierUsername = "cashier03", TotalItems = 2, FinalAmount = 64000m, RewardPoints = 6 },
                new Order { OrderId = 7, OrderCode = "AL20261003-002", CreatedDate = new DateTime(2026, 10, 3, 16, 40, 0), CustomerId = 7, CashierUsername = "cashier04", TotalItems = 2, FinalAmount = 41000m, RewardPoints = 4 },
                new Order { OrderId = 8, OrderCode = "AL20261004-001", CreatedDate = new DateTime(2026, 10, 4, 9, 05, 0), CustomerId = 8, CashierUsername = "cashier04", TotalItems = 2, FinalAmount = 130000m, RewardPoints = 13 },
                new Order { OrderId = 9, OrderCode = "AL20261004-002", CreatedDate = new DateTime(2026, 10, 4, 13, 30, 0), CustomerId = 9, CashierUsername = "cashier05", TotalItems = 2, FinalAmount = 67000m, RewardPoints = 6 },
                new Order { OrderId = 10, OrderCode = "AL20261005-001", CreatedDate = new DateTime(2026, 10, 5, 10, 50, 0), CustomerId = 10, CashierUsername = "cashier05", TotalItems = 3, FinalAmount = 115000m, RewardPoints = 11 },
                new Order { OrderId = 11, OrderCode = "AL20261005-002", CreatedDate = new DateTime(2026, 10, 5, 17, 15, 0), CustomerId = 11, CashierUsername = "cashier06", TotalItems = 4, FinalAmount = 36000m, RewardPoints = 3 },
                new Order { OrderId = 12, OrderCode = "AL20261006-001", CreatedDate = new DateTime(2026, 10, 6, 8, 20, 0), CustomerId = 12, CashierUsername = "cashier06", TotalItems = 2, FinalAmount = 96000m, RewardPoints = 9 },
                new Order { OrderId = 13, OrderCode = "AL20261006-002", CreatedDate = new DateTime(2026, 10, 6, 15, 00, 0), CustomerId = 13, CashierUsername = "cashier07", TotalItems = 2, FinalAmount = 80000m, RewardPoints = 8 },
                new Order { OrderId = 14, OrderCode = "AL20261007-001", CreatedDate = new DateTime(2026, 10, 7, 12, 10, 0), CustomerId = 14, CashierUsername = "cashier07", TotalItems = 2, FinalAmount = 104000m, RewardPoints = 10 },
                new Order { OrderId = 15, OrderCode = "AL20261007-002", CreatedDate = new DateTime(2026, 10, 7, 18, 45, 0), CustomerId = 15, CashierUsername = "cashier01", TotalItems = 2, FinalAmount = 52000m, RewardPoints = 5 }
            );

            // 6. Bảng OrderDetails (18 Dòng chi tiết khớp chính xác đơn giá & thành tiền)
            modelBuilder.Entity<OrderDetail>().HasData(
                // Đơn 1: 1 Chả lụa chay (48k) + 2 Sườn non chay (28k) = 104k
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 48000m, LineTotal = 48000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 1, ProductId = 3, Quantity = 2, UnitPrice = 28000m, LineTotal = 56000m },
                // Đơn 2: 1 Nấm đông cô khô (55k) + 1 Sữa óc chó 1L (68k) = 123k
                new OrderDetail { OrderDetailId = 3, OrderId = 2, ProductId = 5, Quantity = 1, UnitPrice = 55000m, LineTotal = 55000m },
                new OrderDetail { OrderDetailId = 4, OrderId = 2, ProductId = 11, Quantity = 1, UnitPrice = 68000m, LineTotal = 68000m },
                // Đơn 3: 10 Mì chay rau nấm (5k) = 50k
                new OrderDetail { OrderDetailId = 5, OrderId = 3, ProductId = 9, Quantity = 10, UnitPrice = 5000m, LineTotal = 50000m },
                // Đơn 4: 2 Sữa óc chó hạnh nhân 1L (68k) = 136k
                new OrderDetail { OrderDetailId = 6, OrderId = 4, ProductId = 11, Quantity = 2, UnitPrice = 68000m, LineTotal = 136000m },
                // Đơn 5: 1 Hạt nêm nấm (38k) + 1 Sườn non chay (28k) = 66k
                new OrderDetail { OrderDetailId = 7, OrderId = 5, ProductId = 7, Quantity = 1, UnitPrice = 38000m, LineTotal = 38000m },
                new OrderDetail { OrderDetailId = 8, OrderId = 5, ProductId = 3, Quantity = 1, UnitPrice = 28000m, LineTotal = 28000m },
                // Đơn 6: 2 Tàu hũ ky lá khô (32k) = 64k
                new OrderDetail { OrderDetailId = 9, OrderId = 6, ProductId = 4, Quantity = 2, UnitPrice = 32000m, LineTotal = 64000m },
                // Đơn 7: 1 Sữa đậu nành Fami (27k) + 1 Nấm kim châm (14k) = 41k
                new OrderDetail { OrderDetailId = 10, OrderId = 7, ProductId = 12, Quantity = 1, UnitPrice = 27000m, LineTotal = 27000m },
                new OrderDetail { OrderDetailId = 11, OrderId = 7, ProductId = 14, Quantity = 1, UnitPrice = 14000m, LineTotal = 14000m },
                // Đơn 8: 2 Gạo lứt huyết rồng 2kg (65k) = 130k
                new OrderDetail { OrderDetailId = 12, OrderId = 8, ProductId = 16, Quantity = 2, UnitPrice = 65000m, LineTotal = 130000m },
                // Đơn 9: 1 Rong biển cháy tỏi (42k) + 1 Pate nấm chay (25k) = 67k
                new OrderDetail { OrderDetailId = 13, OrderId = 9, ProductId = 17, Quantity = 1, UnitPrice = 42000m, LineTotal = 42000m },
                new OrderDetail { OrderDetailId = 14, OrderId = 9, ProductId = 18, Quantity = 1, UnitPrice = 25000m, LineTotal = 25000m },
                // Đơn 10: 1 Trà gạo lứt (45k) + 2 Há cảo chay (35k) = 115k
                new OrderDetail { OrderDetailId = 15, OrderId = 10, ProductId = 19, Quantity = 1, UnitPrice = 45000m, LineTotal = 45000m },
                new OrderDetail { OrderDetailId = 16, OrderId = 10, ProductId = 2, Quantity = 2, UnitPrice = 35000m, LineTotal = 70000m },
                // Đơn 14: 2 Nước rửa chén bồ hòn (52k) = 104k
                new OrderDetail { OrderDetailId = 17, OrderId = 14, ProductId = 20, Quantity = 2, UnitPrice = 52000m, LineTotal = 104000m },
                // Đơn 15: 1 Nước rửa chén bồ hòn (52k) = 52k
                new OrderDetail { OrderDetailId = 18, OrderId = 15, ProductId = 20, Quantity = 1, UnitPrice = 52000m, LineTotal = 52000m }
            );
        }
    }
}