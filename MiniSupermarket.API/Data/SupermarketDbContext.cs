using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data;

public class SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Customer>().HasIndex(c => c.PhoneNumber).IsUnique();
        modelBuilder.Entity<Customer>().Property(c => c.RewardPoints).HasDefaultValue(0);
        modelBuilder.Entity<Customer>().Property(c => c.MembershipRank).HasDefaultValue("Chuẩn");
        modelBuilder.Entity<Customer>().HasData(
            new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", MembershipRank = "Vàng", RewardPoints = 150 },
            new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", MembershipRank = "Bạc", RewardPoints = 50 },
            new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", MembershipRank = "Chuẩn", RewardPoints = 10 }
        );
        modelBuilder.Entity<Product>().HasOne(p => p.Category).WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Category>().HasData(
            new Category { CategoryId = 1, CategoryName = "Rau ăn lá hữu cơ", Description = "Cải xanh, xà lách, rau muống hữu cơ" },
            new Category { CategoryId = 2, CategoryName = "Rau ăn củ hữu cơ", Description = "Cà rốt, củ cải, khoai tây hữu cơ" },
            new Category { CategoryId = 3, CategoryName = "Rau ăn quả hữu cơ", Description = "Cà chua, dưa leo, bí và bầu hữu cơ" },
            new Category { CategoryId = 4, CategoryName = "Trái cây hữu cơ", Description = "Trái cây tươi từ nông trại hữu cơ" },
            new Category { CategoryId = 5, CategoryName = "Nấm sạch", Description = "Nấm tươi được nuôi trồng an toàn" },
            new Category { CategoryId = 6, CategoryName = "Gạo hữu cơ", Description = "Gạo trắng, gạo lứt hữu cơ" },
            new Category { CategoryId = 7, CategoryName = "Ngũ cốc và các loại đậu", Description = "Yến mạch, đậu xanh, đậu đỏ" },
            new Category { CategoryId = 8, CategoryName = "Hạt dinh dưỡng", Description = "Hạt điều, hạnh nhân, óc chó" },
            new Category { CategoryId = 9, CategoryName = "Thịt sạch", Description = "Thịt heo và thịt bò có nguồn gốc rõ ràng" },
            new Category { CategoryId = 10, CategoryName = "Gia cầm và trứng", Description = "Gà, vịt và trứng từ trang trại" },
            new Category { CategoryId = 11, CategoryName = "Thủy hải sản", Description = "Cá, tôm và hải sản tươi" },
            new Category { CategoryId = 12, CategoryName = "Sữa và sản phẩm từ sữa", Description = "Sữa tươi, sữa chua, phô mai" },
            new Category { CategoryId = 13, CategoryName = "Gia vị hữu cơ", Description = "Muối, tiêu và gia vị tự nhiên" },
            new Category { CategoryId = 14, CategoryName = "Dầu ăn và mật ong", Description = "Dầu thực vật và mật ong nguyên chất" },
            new Category { CategoryId = 15, CategoryName = "Đồ uống hữu cơ", Description = "Trà, nước ép và thức uống hữu cơ" }
        );
    }
}