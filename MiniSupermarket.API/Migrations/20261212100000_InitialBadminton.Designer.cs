using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Migrations;

[DbContext(typeof(BadmintonDbContext))]
[Migration("20261212100000_InitialBadminton")]
public partial class InitialBadminton
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "8.0.34")
            .HasAnnotation("Relational:MaxIdentifierLength", 128);
        SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

        modelBuilder.Entity("MiniSupermarket.API.Models.Court", entity =>
        {
            entity.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            entity.Property<int>("Id").UseIdentityColumn();
            entity.Property<string>("Name").IsRequired().HasMaxLength(80).HasColumnType("nvarchar(80)");
            entity.Property<decimal>("HourlyRate").HasPrecision(18, 2).HasColumnType("decimal(18,2)");
            entity.Property<bool>("IsActive").HasColumnType("bit");
            entity.HasKey("Id");
            entity.HasIndex("Name").IsUnique();
            entity.ToTable("Courts");
        });

        modelBuilder.Entity("MiniSupermarket.API.Models.Customer", entity =>
        {
            entity.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            entity.Property<int>("Id").UseIdentityColumn();
            entity.Property<string>("Name").IsRequired().HasMaxLength(100).HasColumnType("nvarchar(100)");
            entity.Property<string>("Phone").IsRequired().HasMaxLength(10).IsUnicode(false).HasColumnType("varchar(10)");
            entity.HasKey("Id");
            entity.HasIndex("Phone").IsUnique();
            entity.ToTable("Customers");
        });

        modelBuilder.Entity("MiniSupermarket.API.Models.CourtService", entity =>
        {
            entity.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            entity.Property<int>("Id").UseIdentityColumn();
            entity.Property<string>("Name").IsRequired().HasMaxLength(100).HasColumnType("nvarchar(100)");
            entity.Property<decimal>("Price").HasPrecision(18, 2).HasColumnType("decimal(18,2)");
            entity.Property<bool>("IsActive").HasColumnType("bit");
            entity.HasKey("Id");
            entity.HasIndex("Name").IsUnique();
            entity.ToTable("Services");
        });

        modelBuilder.Entity("MiniSupermarket.API.Models.Booking", entity =>
        {
            entity.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            entity.Property<int>("Id").UseIdentityColumn();
            entity.Property<int>("CourtId").HasColumnType("int");
            entity.Property<int>("CustomerId").HasColumnType("int");
            entity.Property<DateOnly>("PlayDate").HasColumnType("date");
            entity.Property<int>("StartHour").HasColumnType("int");
            entity.Property<decimal>("CourtRate").HasPrecision(18, 2).HasColumnType("decimal(18,2)");
            entity.Property<bool>("IsCancelled").HasColumnType("bit");
            entity.Property<string>("Notes").HasMaxLength(255).HasColumnType("nvarchar(255)");
            entity.Property<int>("Revision").IsConcurrencyToken().HasColumnType("int");
            entity.HasKey("Id");
            entity.HasIndex("CourtId", "PlayDate", "StartHour").IsUnique().HasFilter("[IsCancelled] = 0");
            entity.HasIndex("CustomerId");
            entity.HasIndex("PlayDate");
            entity.ToTable("Bookings", table =>
                table.HasCheckConstraint("CK_Bookings_StartHour", "[StartHour] BETWEEN 0 AND 23"));
        });

        modelBuilder.Entity("MiniSupermarket.API.Models.Payment", entity =>
        {
            entity.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            entity.Property<int>("Id").UseIdentityColumn();
            entity.Property<int>("BookingId").HasColumnType("int");
            entity.Property<decimal>("Amount").HasPrecision(18, 2).HasColumnType("decimal(18,2)");
            entity.Property<string>("Method").IsRequired().HasMaxLength(12).HasColumnType("nvarchar(12)");
            entity.Property<bool>("IsRefund").HasColumnType("bit");
            entity.Property<DateTimeOffset>("RecordedAt").HasColumnType("datetimeoffset");
            entity.HasKey("Id");
            entity.HasIndex("BookingId");
            entity.ToTable("Payments", table =>
                table.HasCheckConstraint("CK_Payments_Amount", "[Amount] > 0"));
        });

        modelBuilder.Entity("MiniSupermarket.API.Models.BookingService", entity =>
        {
            entity.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            entity.Property<int>("Id").UseIdentityColumn();
            entity.Property<int>("BookingId").HasColumnType("int");
            entity.Property<int>("ServiceId").HasColumnType("int");
            entity.Property<int>("Quantity").HasColumnType("int");
            entity.Property<decimal>("UnitPrice").HasPrecision(18, 2).HasColumnType("decimal(18,2)");
            entity.HasKey("Id");
            entity.HasIndex("BookingId", "ServiceId").IsUnique();
            entity.HasIndex("ServiceId");
            entity.ToTable("BookingServices", table =>
                table.HasCheckConstraint("CK_BookingServices_Quantity", "[Quantity] BETWEEN 1 AND 1000"));
        });

        modelBuilder.Entity("MiniSupermarket.API.Models.Booking", entity =>
        {
            entity.HasOne("MiniSupermarket.API.Models.Court", "Court")
                .WithMany()
                .HasForeignKey("CourtId")
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired();

            entity.HasOne("MiniSupermarket.API.Models.Customer", "Customer")
                .WithMany()
                .HasForeignKey("CustomerId")
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired();
            entity.Navigation("Court");
            entity.Navigation("Customer");
        });

        modelBuilder.Entity("MiniSupermarket.API.Models.Payment", entity =>
        {
            entity.HasOne("MiniSupermarket.API.Models.Booking", null)
                .WithMany("Payments")
                .HasForeignKey("BookingId")
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired();
        });

        modelBuilder.Entity("MiniSupermarket.API.Models.BookingService", entity =>
        {
            entity.HasOne("MiniSupermarket.API.Models.Booking", null)
                .WithMany("Services")
                .HasForeignKey("BookingId")
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired();

            entity.HasOne("MiniSupermarket.API.Models.CourtService", "Service")
                .WithMany()
                .HasForeignKey("ServiceId")
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired();
            entity.Navigation("Service");
        });

        modelBuilder.Entity("MiniSupermarket.API.Models.Booking", entity =>
        {
            entity.Navigation("Payments");
            entity.Navigation("Services");
        });
    }
}
