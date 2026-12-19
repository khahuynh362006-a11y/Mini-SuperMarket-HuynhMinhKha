using Microsoft.EntityFrameworkCore.Migrations;

namespace MiniSupermarket.API.Migrations;

public partial class InitialBadminton : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Courts",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                HourlyRate = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Courts", row => row.Id);
            });

        migrationBuilder.CreateTable(
            name: "Customers",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Phone = table.Column<string>(type: "varchar(10)", maxLength: 10, unicode: false, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Customers", row => row.Id);
            });

        migrationBuilder.CreateTable(
            name: "Services",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Services", row => row.Id);
            });

        migrationBuilder.CreateTable(
            name: "Bookings",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CourtId = table.Column<int>(type: "int", nullable: false),
                CustomerId = table.Column<int>(type: "int", nullable: false),
                PlayDate = table.Column<DateOnly>(type: "date", nullable: false),
                StartHour = table.Column<int>(type: "int", nullable: false),
                CourtRate = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                IsCancelled = table.Column<bool>(type: "bit", nullable: false),
                Notes = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                Revision = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Bookings", row => row.Id);
                table.CheckConstraint("CK_Bookings_StartHour", "[StartHour] BETWEEN 0 AND 23");
                table.ForeignKey(
                    name: "FK_Bookings_Courts_CourtId",
                    column: row => row.CourtId,
                    principalTable: "Courts",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Bookings_Customers_CustomerId",
                    column: row => row.CustomerId,
                    principalTable: "Customers",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "Payments",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                BookingId = table.Column<int>(type: "int", nullable: false),
                Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                Method = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                IsRefund = table.Column<bool>(type: "bit", nullable: false),
                RecordedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Payments", row => row.Id);
                table.CheckConstraint("CK_Payments_Amount", "[Amount] > 0");
                table.ForeignKey(
                    name: "FK_Payments_Bookings_BookingId",
                    column: row => row.BookingId,
                    principalTable: "Bookings",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "BookingServices",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                BookingId = table.Column<int>(type: "int", nullable: false),
                ServiceId = table.Column<int>(type: "int", nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false),
                UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BookingServices", row => row.Id);
                table.CheckConstraint("CK_BookingServices_Quantity", "[Quantity] BETWEEN 1 AND 1000");
                table.ForeignKey(
                    name: "FK_BookingServices_Bookings_BookingId",
                    column: row => row.BookingId,
                    principalTable: "Bookings",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_BookingServices_Services_ServiceId",
                    column: row => row.ServiceId,
                    principalTable: "Services",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateIndex(
            name: "IX_Courts_Name",
            table: "Courts",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Customers_Phone",
            table: "Customers",
            column: "Phone",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Services_Name",
            table: "Services",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Bookings_CourtId_PlayDate_StartHour",
            table: "Bookings",
            columns: ["CourtId", "PlayDate", "StartHour"],
            unique: true,
            filter: "[IsCancelled] = 0");

        migrationBuilder.CreateIndex(
            name: "IX_Bookings_CustomerId",
            table: "Bookings",
            column: "CustomerId");

        migrationBuilder.CreateIndex(
            name: "IX_Bookings_PlayDate",
            table: "Bookings",
            column: "PlayDate");

        migrationBuilder.CreateIndex(
            name: "IX_Payments_BookingId",
            table: "Payments",
            column: "BookingId");

        migrationBuilder.CreateIndex(
            name: "IX_BookingServices_BookingId_ServiceId",
            table: "BookingServices",
            columns: ["BookingId", "ServiceId"],
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_BookingServices_ServiceId",
            table: "BookingServices",
            column: "ServiceId");

        InsertSamples(migrationBuilder);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "BookingServices");
        migrationBuilder.DropTable(name: "Payments");
        migrationBuilder.DropTable(name: "Bookings");
        migrationBuilder.DropTable(name: "Services");
        migrationBuilder.DropTable(name: "Customers");
        migrationBuilder.DropTable(name: "Courts");
    }
}
