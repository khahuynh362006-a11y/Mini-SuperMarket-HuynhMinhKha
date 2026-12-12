using Microsoft.EntityFrameworkCore.Migrations;

namespace MiniSupermarket.API.Migrations
{
    public partial class AddCustomersTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, collation: "Latin1_General_100_CI_AS"),
                    PhoneNumber = table.Column<string>(type: "varchar(15)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RewardPoints = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    MembershipRank = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Chuẩn")
                },
                constraints: table => table.PrimaryKey("PK_Customers", row => row.CustomerId));

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "CustomerName", "PhoneNumber", "Address", "RewardPoints", "MembershipRank" },
                values: new object[,]
                {
                    { 1, "Nguyễn Văn A", "0901122334", "Quận 1, TP. HCM", 150, "Vàng" },
                    { 2, "Trần Thị B", "0918877665", "Quận 3, TP. HCM", 50, "Bạc" },
                    { 3, "Lê Văn C", "0983344556", "Quận Gò Vấp, TP. HCM", 10, "Chuẩn" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Customers_PhoneNumber",
                table: "Customers",
                column: "PhoneNumber",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Customers");
        }
    }
}
