using Microsoft.EntityFrameworkCore.Migrations;

namespace MiniSupermarket.API.Migrations;

public partial class InitialBadminton
{
    private static void InsertSamples(MigrationBuilder migrationBuilder)
    {
        var sampleDate = new DateOnly(2026, 12, 20);
        var recordedAt = new DateTimeOffset(2026, 12, 20, 7, 0, 0, TimeSpan.FromHours(7));

        migrationBuilder.InsertData(
            table: "Courts",
            columns: ["Id", "Name", "HourlyRate", "IsActive"],
            values: new object[,]
            {
                { 1, "Sân 01", 90000m, true },
                { 2, "Sân 02", 100000m, true },
                { 3, "Sân 03", 110000m, true },
                { 4, "Sân 04", 80000m, true },
                { 5, "Sân 05", 90000m, true },
                { 6, "Sân 06", 100000m, true },
                { 7, "Sân 07", 110000m, true },
                { 8, "Sân 08", 80000m, true },
                { 9, "Sân 09", 90000m, true },
                { 10, "Sân 10", 100000m, true },
                { 11, "Sân 11", 110000m, true },
                { 12, "Sân 12", 80000m, true },
                { 13, "Sân 13", 90000m, true },
                { 14, "Sân 14", 100000m, true },
                { 15, "Sân 15", 110000m, true },
                { 16, "Sân 16", 80000m, true },
                { 17, "Sân 17", 90000m, true },
                { 18, "Sân 18", 100000m, true },
                { 19, "Sân 19", 110000m, true },
                { 20, "Sân 20", 80000m, true },
            });

        migrationBuilder.InsertData(
            table: "Customers",
            columns: ["Id", "Name", "Phone"],
            values: new object[,]
            {
                { 1, "Khách mẫu 01", "0900000001" },
                { 2, "Khách mẫu 02", "0900000002" },
                { 3, "Khách mẫu 03", "0900000003" },
                { 4, "Khách mẫu 04", "0900000004" },
                { 5, "Khách mẫu 05", "0900000005" },
                { 6, "Khách mẫu 06", "0900000006" },
                { 7, "Khách mẫu 07", "0900000007" },
                { 8, "Khách mẫu 08", "0900000008" },
                { 9, "Khách mẫu 09", "0900000009" },
                { 10, "Khách mẫu 10", "0900000010" },
                { 11, "Khách mẫu 11", "0900000011" },
                { 12, "Khách mẫu 12", "0900000012" },
                { 13, "Khách mẫu 13", "0900000013" },
                { 14, "Khách mẫu 14", "0900000014" },
                { 15, "Khách mẫu 15", "0900000015" },
                { 16, "Khách mẫu 16", "0900000016" },
                { 17, "Khách mẫu 17", "0900000017" },
                { 18, "Khách mẫu 18", "0900000018" },
                { 19, "Khách mẫu 19", "0900000019" },
                { 20, "Khách mẫu 20", "0900000020" },
            });

        migrationBuilder.InsertData(
            table: "Services",
            columns: ["Id", "Name", "Price", "IsActive"],
            values: new object[,]
            {
                { 1, "Nước suối 500 ml", 10000m, true },
                { 2, "Nước điện giải", 20000m, true },
                { 3, "Thuê vợt tiêu chuẩn", 30000m, true },
                { 4, "Thuê vợt nâng cao", 45000m, true },
                { 5, "Ống cầu tập", 120000m, true },
                { 6, "Ống cầu thi đấu", 220000m, true },
                { 7, "Quấn cán vợt", 25000m, true },
                { 8, "Thuê khăn", 10000m, true },
                { 9, "Thuê giày", 25000m, true },
                { 10, "Giữ đồ", 15000m, true },
                { 11, "Cầu lẻ tập luyện", 12000m, true },
                { 12, "Cầu lẻ thi đấu", 20000m, true },
                { 13, "Nước cam", 25000m, true },
                { 14, "Trà chanh", 18000m, true },
                { 15, "Nước dừa", 23000m, true },
                { 16, "Khăn lạnh", 8000m, true },
                { 17, "Băng cổ tay", 30000m, true },
                { 18, "Băng đầu gối", 45000m, true },
                { 19, "Thuê máy bắn cầu", 90000m, true },
                { 20, "Thuê lưới tập", 35000m, true },
            });

        migrationBuilder.InsertData(
            table: "Bookings",
            columns: ["Id", "CourtId", "CustomerId", "PlayDate", "StartHour", "CourtRate", "IsCancelled", "Notes", "Revision"],
            values: new object[,]
            {
                { 1, 1, 1, sampleDate, 9, 90000m, false, "Lịch mẫu", 0 },
                { 2, 2, 2, sampleDate, 10, 100000m, false, "Lịch mẫu", 0 },
                { 3, 3, 3, sampleDate, 11, 110000m, false, "Lịch mẫu", 0 },
                { 4, 4, 4, sampleDate, 12, 80000m, false, "Lịch mẫu", 0 },
                { 5, 5, 5, sampleDate, 13, 90000m, false, "Lịch mẫu", 0 },
                { 6, 6, 6, sampleDate, 14, 100000m, false, "Lịch mẫu", 0 },
                { 7, 7, 7, sampleDate, 15, 110000m, false, "Lịch mẫu", 0 },
                { 8, 8, 8, sampleDate, 16, 80000m, false, "Lịch mẫu", 0 },
                { 9, 9, 9, sampleDate, 17, 90000m, false, "Lịch mẫu", 0 },
                { 10, 10, 10, sampleDate, 8, 100000m, false, "Lịch mẫu", 0 },
                { 11, 11, 11, sampleDate, 9, 110000m, false, "Lịch mẫu", 0 },
                { 12, 12, 12, sampleDate, 10, 80000m, false, "Lịch mẫu", 0 },
                { 13, 13, 13, sampleDate, 11, 90000m, false, "Lịch mẫu", 0 },
                { 14, 14, 14, sampleDate, 12, 100000m, false, "Lịch mẫu", 0 },
                { 15, 15, 15, sampleDate, 13, 110000m, false, "Lịch mẫu", 0 },
                { 16, 16, 16, sampleDate, 14, 80000m, false, "Lịch mẫu", 0 },
                { 17, 17, 17, sampleDate, 15, 90000m, false, "Lịch mẫu", 0 },
                { 18, 18, 18, sampleDate, 16, 100000m, false, "Lịch mẫu", 0 },
                { 19, 19, 19, sampleDate, 17, 110000m, false, "Lịch mẫu", 0 },
                { 20, 20, 20, sampleDate, 8, 80000m, false, "Lịch mẫu", 0 },
            });

        migrationBuilder.InsertData(
            table: "Payments",
            columns: ["Id", "BookingId", "Amount", "Method", "IsRefund", "RecordedAt"],
            values: new object[,]
            {
                { 1, 1, 45000m, "Cash", false, recordedAt },
                { 2, 2, 50000m, "Transfer", false, recordedAt },
                { 3, 3, 55000m, "Cash", false, recordedAt },
                { 4, 4, 40000m, "Transfer", false, recordedAt },
                { 5, 5, 45000m, "Cash", false, recordedAt },
                { 6, 6, 50000m, "Transfer", false, recordedAt },
                { 7, 7, 55000m, "Cash", false, recordedAt },
                { 8, 8, 40000m, "Transfer", false, recordedAt },
                { 9, 9, 45000m, "Cash", false, recordedAt },
                { 10, 10, 50000m, "Transfer", false, recordedAt },
                { 11, 11, 55000m, "Cash", false, recordedAt },
                { 12, 12, 40000m, "Transfer", false, recordedAt },
                { 13, 13, 45000m, "Cash", false, recordedAt },
                { 14, 14, 50000m, "Transfer", false, recordedAt },
                { 15, 15, 55000m, "Cash", false, recordedAt },
                { 16, 16, 40000m, "Transfer", false, recordedAt },
                { 17, 17, 45000m, "Cash", false, recordedAt },
                { 18, 18, 50000m, "Transfer", false, recordedAt },
                { 19, 19, 55000m, "Cash", false, recordedAt },
                { 20, 20, 40000m, "Transfer", false, recordedAt },
            });

        migrationBuilder.InsertData(
            table: "BookingServices",
            columns: ["Id", "BookingId", "ServiceId", "Quantity", "UnitPrice"],
            values: new object[,]
            {
                { 1, 1, 1, 1, 10000m },
                { 2, 2, 2, 1, 20000m },
                { 3, 3, 3, 1, 30000m },
                { 4, 4, 4, 1, 45000m },
                { 5, 5, 5, 1, 120000m },
                { 6, 6, 6, 1, 220000m },
                { 7, 7, 7, 1, 25000m },
                { 8, 8, 8, 1, 10000m },
                { 9, 9, 9, 1, 25000m },
                { 10, 10, 10, 1, 15000m },
                { 11, 11, 11, 1, 12000m },
                { 12, 12, 12, 1, 20000m },
                { 13, 13, 13, 1, 25000m },
                { 14, 14, 14, 1, 18000m },
                { 15, 15, 15, 1, 23000m },
                { 16, 16, 16, 1, 8000m },
                { 17, 17, 17, 1, 30000m },
                { 18, 18, 18, 1, 45000m },
                { 19, 19, 19, 1, 90000m },
                { 20, 20, 20, 1, 35000m },
            });
    }
}
