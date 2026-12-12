using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Migrations
{
    [DbContext(typeof(SupermarketDbContext))]
    [Migration("20261212084800_InitialCreateDatabase")]
    public partial class InitialCreateDatabase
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
