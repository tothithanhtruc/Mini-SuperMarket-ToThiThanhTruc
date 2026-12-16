using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class InitAnLacVeganDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RewardPoints = table.Column<int>(type: "int", nullable: false),
                    MembershipRank = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    CashierUsername = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TotalItems = table.Column<int>(type: "int", nullable: false),
                    FinalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RewardPoints = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LineTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Thực phẩm chay đông lạnh", "Chả lụa chay, giò thủ chay, bò lát chay, há cảo chay" },
                    { 2, "Thực phẩm chay khô", "Sườn non chay, tàu hũ ky khô, nấm đông cô, mộc nhĩ" },
                    { 3, "Gia vị & Nước chấm chay", "Nước mắm chay nấm hương, hạt nêm nấm, dầu hào chay" },
                    { 4, "Mì, Phở & Cháo chay ăn liền", "Mì chay rau nấm, phở chay, hủ tiếu chay, cháo nấm" },
                    { 5, "Sữa hạt & Đồ uống thực vật", "Sữa đậu nành, sữa óc chó, sữa hạnh nhân, trà thảo mộc" },
                    { 6, "Rau củ quả hữu cơ", "Rau cải hữu cơ Đà Lạt, bí đỏ, cà rốt, rau thơm sạch" },
                    { 7, "Nấm tươi các loại", "Nấm đùi gà, nấm kim châm, nấm bào ngư, nấm rơm tươi" },
                    { 8, "Đậu hũ & Chế phẩm đậu nành", "Đậu hũ non, đậu hũ chiên sả, chao môn, tương hột" },
                    { 9, "Gạo lứt & Ngũ cốc thực dưỡng", "Gạo lứt huyết rồng, yến mạch nguyên cám, hạt chia, hạt điều" },
                    { 10, "Bánh kẹo & Đồ ăn vặt chay", "Bánh pía chay, rong biển cháy tỏi, mít sấy giòn, kẹo mè xửng" },
                    { 11, "Đồ hộp & Pate chay", "Pate nấm chay, cá thu chay sốt cà, thịt kho tiêu chay đóng hộp" },
                    { 12, "Trà đạo & Thảo dược", "Trà sen Tây Hồ, trà hoa cúc, trà gạo lứt đậu đen" },
                    { 13, "Dầu thực vật ép lạnh", "Dầu mè nguyên chất, dầu ô liu, dầu phộng ép thủ công" },
                    { 14, "Hóa phẩm sinh học thuần chay", "Nước rửa chén bồ hòn, nước giặt hữu cơ, xà phòng thảo dược" },
                    { 15, "Vật tư đóng gói thân thiện", "Túi phân hủy sinh học, hộp bã mía, giấy in bill nhiệt K80" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 1, "123 Lê Lợi, Quận 1, TPHCM", "Trần Văn Hoàng", "Bạc", "0903123456", 120 },
                    { 2, "45 Điện Biên Phủ, Quận Bình Thạnh, TPHCM", "Nguyễn Thị Kim Loan", "Vàng", "0918234567", 350 },
                    { 3, "88 Nam Kỳ Khởi Nghĩa, Quận 3, TPHCM", "Lê Minh Trí", "Chuẩn", "0977345678", 45 },
                    { 4, "102 Quang Trung, Quận Gò Vấp, TPHCM", "Phạm Hồng Nhung", "Bạch Kim", "0988456789", 520 },
                    { 5, "15 Phan Xích Long, Quận Phú Nhuận, TPHCM", "Võ Thành Nam", "Chuẩn", "0909567890", 80 },
                    { 6, "234 Hoàng Văn Thụ, Quận Tân Bình, TPHCM", "Đỗ Thị Mỹ Duyên", "Bạc", "0933678901", 210 },
                    { 7, "312 Ba Tháng Hai, Quận 10, TPHCM", "Hoàng Quốc Bảo", "Chuẩn", "0944789012", 15 },
                    { 8, "56 Nguyễn Thị Thập, Quận 7, TPHCM", "Bùi Lan Hương", "Vàng", "0966890123", 410 },
                    { 9, "79 Kinh Dương Vương, Quận Bình Tân, TPHCM", "Đặng Tuấn Kiệt", "Chuẩn", "0922901234", 95 },
                    { 10, "18 Hoàng Diệu, Quận 4, TPHCM", "Ngô Thanh Vân", "Bạch Kim", "0971012345", 650 },
                    { 11, "405 Lê Văn Khương, Quận 12, TPHCM", "Trương Đình Trọng", "Chuẩn", "0982123456", 30 },
                    { 12, "123 Long Thuận, TP. Thủ Đức, TPHCM", "Lý Mỹ Lệ", "Bạc", "0904234567", 180 },
                    { 13, "67 Lũy Bán Bích, Quận Tân Phú, TPHCM", "Vũ Đức Thịnh", "Bạc", "0915345678", 290 },
                    { 14, "142 Phạm Thế Hiển, Quận 8, TPHCM", "Phan Bích Thủy", "Vàng", "0936456789", 480 },
                    { 15, "89 An Dương Vương, Quận 5, TPHCM", "Dương Gia Huy", "Chuẩn", "0977567890", 0 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Thích Minh An (Quản trị)", true, "anlac@123", "Admin", "admin" },
                    { 2, "Nguyễn Thanh Tịnh", true, "anlac@123", "Admin", "manager01" },
                    { 3, "Lê Thị Liên Hoa", true, "cashier@123", "Cashier", "cashier01" },
                    { 4, "Trần Minh Tâm", true, "cashier@123", "Cashier", "cashier02" },
                    { 5, "Phạm Ngọc Bích", true, "cashier@123", "Cashier", "cashier03" },
                    { 6, "Hoàng Diệu Hạnh", true, "cashier@123", "Cashier", "cashier04" },
                    { 7, "Vũ Quang Minh", true, "cashier@123", "Cashier", "cashier05" },
                    { 8, "Đỗ Thiện Nhân", true, "cashier@123", "Cashier", "cashier06" },
                    { 9, "Ngô Bảo Châu", true, "cashier@123", "Cashier", "cashier07" },
                    { 10, "Đặng Hữu Phước", true, "wh@123", "Warehouse", "warehouse01" },
                    { 11, "Trương Văn Đức", true, "wh@123", "Warehouse", "warehouse02" },
                    { 12, "Lý Từ Bi", true, "wh@123", "Warehouse", "warehouse03" },
                    { 13, "Mai Hoan Hỷ", true, "cashier@123", "Cashier", "cashier08" },
                    { 14, "Dương An Nhiên", true, "cashier@123", "Cashier", "cashier09" },
                    { 15, "Hồ Nhân Viên Cũ", false, "lock@123", "Cashier", "staff_lock" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[,]
                {
                    { 1, "cashier01", new DateTime(2026, 10, 1, 8, 30, 0, 0, DateTimeKind.Unspecified), 1, 104000m, "AL20261001-001", 10, 3 },
                    { 2, "cashier01", new DateTime(2026, 10, 1, 9, 15, 0, 0, DateTimeKind.Unspecified), 2, 123000m, "AL20261001-002", 12, 2 },
                    { 3, "cashier02", new DateTime(2026, 10, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), 3, 50000m, "AL20261001-003", 5, 10 },
                    { 4, "cashier02", new DateTime(2026, 10, 2, 8, 45, 0, 0, DateTimeKind.Unspecified), 4, 136000m, "AL20261002-001", 13, 2 },
                    { 5, "cashier03", new DateTime(2026, 10, 2, 11, 20, 0, 0, DateTimeKind.Unspecified), 5, 66000m, "AL20261002-002", 6, 2 },
                    { 6, "cashier03", new DateTime(2026, 10, 3, 14, 10, 0, 0, DateTimeKind.Unspecified), 6, 64000m, "AL20261003-001", 6, 2 },
                    { 7, "cashier04", new DateTime(2026, 10, 3, 16, 40, 0, 0, DateTimeKind.Unspecified), 7, 41000m, "AL20261003-002", 4, 2 },
                    { 8, "cashier04", new DateTime(2026, 10, 4, 9, 5, 0, 0, DateTimeKind.Unspecified), 8, 130000m, "AL20261004-001", 13, 2 },
                    { 9, "cashier05", new DateTime(2026, 10, 4, 13, 30, 0, 0, DateTimeKind.Unspecified), 9, 67000m, "AL20261004-002", 6, 2 },
                    { 10, "cashier05", new DateTime(2026, 10, 5, 10, 50, 0, 0, DateTimeKind.Unspecified), 10, 115000m, "AL20261005-001", 11, 3 },
                    { 11, "cashier06", new DateTime(2026, 10, 5, 17, 15, 0, 0, DateTimeKind.Unspecified), 11, 36000m, "AL20261005-002", 3, 4 },
                    { 12, "cashier06", new DateTime(2026, 10, 6, 8, 20, 0, 0, DateTimeKind.Unspecified), 12, 96000m, "AL20261006-001", 9, 2 },
                    { 13, "cashier07", new DateTime(2026, 10, 6, 15, 0, 0, 0, DateTimeKind.Unspecified), 13, 80000m, "AL20261006-002", 8, 2 },
                    { 14, "cashier07", new DateTime(2026, 10, 7, 12, 10, 0, 0, DateTimeKind.Unspecified), 14, 104000m, "AL20261007-001", 10, 2 },
                    { 15, "cashier01", new DateTime(2026, 10, 7, 18, 45, 0, 0, DateTimeKind.Unspecified), 15, 52000m, "AL20261007-002", 5, 2 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "893601234001", 1, 48000m, "Chả Lụa Chay Âu Lạc Cây 500g", 85 },
                    { 2, "893601234002", 1, 35000m, "Há Cảo Chay Nhân Rau Củ Gói 300g", 60 },
                    { 3, "893601234003", 2, 28000m, "Sườn Non Chay Khô Gói 200g", 120 },
                    { 4, "893601234004", 2, 32000m, "Tàu Hũ Ky Lá Khô Thanh Dũng 150g", 90 },
                    { 5, "893601234005", 2, 55000m, "Nấm Đông Cô Khô Loại 1 Gói 100g", 45 },
                    { 6, "893601234006", 3, 22000m, "Nước Mắm Chay Nấm Hương Maggi 300ml", 150 },
                    { 7, "893601234007", 3, 38000m, "Hạt Nêm Nấm Hương Knorr Chay 400g", 110 },
                    { 8, "893601234008", 3, 29000m, "Dầu Hào Chay Lee Kum Kee Chai 255g", 75 },
                    { 9, "893601234009", 4, 5000m, "Mì Chay Rau Nấm Vina Acecook Gói 75g", 400 },
                    { 10, "893601234010", 4, 9000m, "Phở Chay Nấm Bào Ngư Gói 65g", 180 },
                    { 11, "893601234011", 5, 68000m, "Sữa Hạt Óc Chó Hạnh Nhân 137 Degrees 1L", 50 },
                    { 12, "893601234012", 5, 27000m, "Sữa Đậu Nành Fami Nguyên Chất Lốc 6 Hộp", 140 },
                    { 13, "893601234013", 7, 26000m, "Nấm Đùi Gà Tươi Hữu Cơ Khay 300g", 35 },
                    { 14, "893601234014", 7, 14000m, "Nấm Kim Châm Hàn Quốc Gói 150g", 80 },
                    { 15, "893601234015", 8, 34000m, "Chao Môn Bông Mai Hũ Thủy Tinh 380g", 65 },
                    { 16, "893601234016", 9, 65000m, "Gạo Lứt Huyết Rồng Hữu Cơ Túi 2kg", 70 },
                    { 17, "893601234017", 10, 42000m, "Rong Biển Cháy Tỏi Mè Rang Hũ 150g", 55 },
                    { 18, "893601234018", 11, 25000m, "Pate Nấm Chay Hộp Thiếc 170g", 95 },
                    { 19, "893601234019", 12, 45000m, "Trà Gạo Lứt Đậu Đen Rang Mộc Hộp 300g", 18 },
                    { 20, "893601234020", 14, 52000m, "Nước Rửa Chén Bồ Hòn Hữu Cơ Chai 750ml", 15 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 48000m, 1, 1, 1, 48000m },
                    { 2, 56000m, 1, 3, 2, 28000m },
                    { 3, 55000m, 2, 5, 1, 55000m },
                    { 4, 68000m, 2, 11, 1, 68000m },
                    { 5, 50000m, 3, 9, 10, 5000m },
                    { 6, 136000m, 4, 11, 2, 68000m },
                    { 7, 38000m, 5, 7, 1, 38000m },
                    { 8, 28000m, 5, 3, 1, 28000m },
                    { 9, 64000m, 6, 4, 2, 32000m },
                    { 10, 27000m, 7, 12, 1, 27000m },
                    { 11, 14000m, 7, 14, 1, 14000m },
                    { 12, 130000m, 8, 16, 2, 65000m },
                    { 13, 42000m, 9, 17, 1, 42000m },
                    { 14, 25000m, 9, 18, 1, 25000m },
                    { 15, 45000m, 10, 19, 1, 45000m },
                    { 16, 70000m, 10, 2, 2, 35000m },
                    { 17, 104000m, 14, 20, 2, 52000m },
                    { 18, 52000m, 15, 20, 1, 52000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_CategoryName",
                table: "Categories",
                column: "CategoryName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_PhoneNumber",
                table: "Customers",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderCode",
                table: "Orders",
                column: "OrderCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_Barcode",
                table: "Products",
                column: "Barcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
