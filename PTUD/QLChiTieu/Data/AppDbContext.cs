using Microsoft.EntityFrameworkCore;
using QLChiTieu.Models;

namespace QLChiTieu.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Title).IsRequired().HasMaxLength(150);
            entity.Property(t => t.Amount).HasConversion<double>().IsRequired();
            entity.Property(t => t.Type).HasConversion<string>().IsRequired().HasMaxLength(20);
            entity.Property(t => t.Category).HasMaxLength(100);
            entity.Property(t => t.TransactionDate).IsRequired();
            entity.Property(t => t.Note).HasMaxLength(500);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Type).HasConversion<string>().IsRequired().HasMaxLength(20);
            entity.Property(c => c.Description).HasMaxLength(250);
            entity.Property(c => c.IsDefault).HasDefaultValue(false);
            entity.Property(c => c.IsActive).HasDefaultValue(true);

            entity.HasIndex(c => new { c.Name, c.Type }).IsUnique();

            entity.HasData(GetDefaultCategories());
        });
    }

    public static List<Category> GetDefaultCategories() => new()
    {
        // Income (Thu)
        new Category { Id = 1, Name = "Lương", Type = TransactionType.Income, Description = "Thu nhập từ lương hàng tháng", IsDefault = true, IsActive = true },
        new Category { Id = 2, Name = "Thưởng", Type = TransactionType.Income, Description = "Tiền thưởng, phụ cấp", IsDefault = true, IsActive = true },
        new Category { Id = 3, Name = "Kinh doanh", Type = TransactionType.Income, Description = "Doanh thu / lợi nhuận kinh doanh", IsDefault = true, IsActive = true },
        new Category { Id = 4, Name = "Đầu tư", Type = TransactionType.Income, Description = "Lãi tiết kiệm, cổ phiếu, đầu tư", IsDefault = true, IsActive = true },
        new Category { Id = 5, Name = "Khác", Type = TransactionType.Income, Description = "Các khoản thu nhập khác", IsDefault = true, IsActive = true },

        // Expense (Chi)
        new Category { Id = 6, Name = "Ăn uống", Type = TransactionType.Expense, Description = "Ăn uống, cà phê, thực phẩm", IsDefault = true, IsActive = true },
        new Category { Id = 7, Name = "Đi lại", Type = TransactionType.Expense, Description = "Xăng xe, gửi xe, grab, phương tiện công cộng", IsDefault = true, IsActive = true },
        new Category { Id = 8, Name = "Học tập", Type = TransactionType.Expense, Description = "Học phí, sách vở, khóa học", IsDefault = true, IsActive = true },
        new Category { Id = 9, Name = "Mua sắm", Type = TransactionType.Expense, Description = "Quần áo, đồ dùng cá nhân", IsDefault = true, IsActive = true },
        new Category { Id = 10, Name = "Giải trí", Type = TransactionType.Expense, Description = "Xem phim, du lịch, sở thích", IsDefault = true, IsActive = true },
        new Category { Id = 11, Name = "Hóa đơn", Type = TransactionType.Expense, Description = "Điện, nước, internet, điện thoại", IsDefault = true, IsActive = true },
        new Category { Id = 12, Name = "Sức khỏe", Type = TransactionType.Expense, Description = "Thuốc men, khám bệnh, thể thao", IsDefault = true, IsActive = true },
        new Category { Id = 13, Name = "Khác", Type = TransactionType.Expense, Description = "Các khoản chi tiêu khác", IsDefault = true, IsActive = true }
    };
}
