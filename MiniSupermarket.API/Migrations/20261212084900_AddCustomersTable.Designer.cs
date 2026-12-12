using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Migrations
{
    [DbContext(typeof(SupermarketDbContext))]
    [Migration("20261212084900_AddCustomersTable")]
    public partial class AddCustomersTable
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("ProductVersion", "8.0.34")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("MiniSupermarket.API.Models.Category", entity =>
            {
                entity.Property<int>("CategoryId").ValueGeneratedOnAdd().HasColumnType("int");
                entity.Property<int>("CategoryId").UseIdentityColumn();
                entity.Property<string>("CategoryName").IsRequired().HasMaxLength(100)
                    .HasColumnType("nvarchar(100)").UseCollation("Latin1_General_100_CI_AS");
                entity.Property<string>("Description").HasMaxLength(255).HasColumnType("nvarchar(255)");
                entity.HasKey("CategoryId");
                entity.ToTable("Categories");
                entity.HasData(
                    new { CategoryId = 1, CategoryName = "Bánh kẹo & Đồ ăn vặt", Description = "Snack, bánh quy, kẹo dẻo" },
                    new { CategoryId = 2, CategoryName = "Nước giải khát & Trà", Description = "Nước ngọt, nước khoáng, trà" },
                    new { CategoryId = 3, CategoryName = "Sữa & Sản phẩm từ sữa", Description = "Sữa tươi, sữa chua, phô mai" },
                    new { CategoryId = 4, CategoryName = "Mì gói & Thực phẩm ăn liền", Description = "Mì ăn liền, phở khô, cháo gói" },
                    new { CategoryId = 5, CategoryName = "Gia vị & Dầu ăn", Description = "Nước mắm, hạt nêm, dầu thực vật" });
            });

            modelBuilder.Entity("MiniSupermarket.API.Models.Customer", entity =>
            {
                entity.Property<int>("CustomerId").ValueGeneratedOnAdd().HasColumnType("int");
                entity.Property<int>("CustomerId").UseIdentityColumn();
                entity.Property<string>("Address").HasMaxLength(200).HasColumnType("nvarchar(200)");
                entity.Property<string>("CustomerName").IsRequired().HasMaxLength(100)
                    .HasColumnType("nvarchar(100)").UseCollation("Latin1_General_100_CI_AS");
                entity.Property<string>("MembershipRank").IsRequired().ValueGeneratedOnAdd().HasMaxLength(50)
                    .HasColumnType("nvarchar(50)").HasDefaultValue("Chuẩn");
                entity.Property<string>("PhoneNumber").IsRequired().HasColumnType("varchar(15)");
                entity.Property<int>("RewardPoints").ValueGeneratedOnAdd().HasColumnType("int").HasDefaultValue(0);
                entity.HasKey("CustomerId");
                entity.HasIndex("PhoneNumber").IsUnique();
                entity.ToTable("Customers");
                entity.HasData(
                    new { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "Quận 1, TP. HCM", RewardPoints = 150, MembershipRank = "Vàng" },
                    new { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "Quận 3, TP. HCM", RewardPoints = 50, MembershipRank = "Bạc" },
                    new { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Quận Gò Vấp, TP. HCM", RewardPoints = 10, MembershipRank = "Chuẩn" });
            });

            modelBuilder.Entity("MiniSupermarket.API.Models.Product", entity =>
            {
                entity.Property<int>("ProductId").ValueGeneratedOnAdd().HasColumnType("int");
                entity.Property<int>("ProductId").UseIdentityColumn();
                entity.Property<string>("Barcode").IsRequired().HasMaxLength(50).HasColumnType("nvarchar(50)");
                entity.Property<int>("CategoryId").HasColumnType("int");
                entity.Property<decimal>("Price").HasColumnType("decimal(18,2)");
                entity.Property<string>("ProductName").IsRequired().HasMaxLength(150).HasColumnType("nvarchar(150)");
                entity.Property<int>("StockQuantity").HasColumnType("int");
                entity.HasKey("ProductId");
                entity.HasIndex("CategoryId");
                entity.ToTable("Products");
            });

            modelBuilder.Entity("MiniSupermarket.API.Models.Product", entity =>
            {
                entity.HasOne("MiniSupermarket.API.Models.Category", "Category")
                    .WithMany("Products")
                    .HasForeignKey("CategoryId")
                    .OnDelete(DeleteBehavior.NoAction)
                    .IsRequired();

                entity.Navigation("Category");
            });

            modelBuilder.Entity("MiniSupermarket.API.Models.Category", entity => entity.Navigation("Products"));
        }
    }
}
