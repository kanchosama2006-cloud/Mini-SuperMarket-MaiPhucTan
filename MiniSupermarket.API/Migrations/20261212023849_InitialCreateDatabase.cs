using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateDatabase : Migration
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
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Rau ăn lá hữu cơ", "Cải xanh, xà lách, rau muống hữu cơ" },
                    { 2, "Rau ăn củ hữu cơ", "Cà rốt, củ cải, khoai tây hữu cơ" },
                    { 3, "Rau ăn quả hữu cơ", "Cà chua, dưa leo, bí và bầu hữu cơ" },
                    { 4, "Trái cây hữu cơ", "Trái cây tươi từ nông trại hữu cơ" },
                    { 5, "Nấm sạch", "Nấm tươi được nuôi trồng an toàn" },
                    { 6, "Gạo hữu cơ", "Gạo trắng, gạo lứt hữu cơ" },
                    { 7, "Ngũ cốc và các loại đậu", "Yến mạch, đậu xanh, đậu đỏ" },
                    { 8, "Hạt dinh dưỡng", "Hạt điều, hạnh nhân, óc chó" },
                    { 9, "Thịt sạch", "Thịt heo và thịt bò có nguồn gốc rõ ràng" },
                    { 10, "Gia cầm và trứng", "Gà, vịt và trứng từ trang trại" },
                    { 11, "Thủy hải sản", "Cá, tôm và hải sản tươi" },
                    { 12, "Sữa và sản phẩm từ sữa", "Sữa tươi, sữa chua, phô mai" },
                    { 13, "Gia vị hữu cơ", "Muối, tiêu và gia vị tự nhiên" },
                    { 14, "Dầu ăn và mật ong", "Dầu thực vật và mật ong nguyên chất" },
                    { 15, "Đồ uống hữu cơ", "Trà, nước ép và thức uống hữu cơ" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
