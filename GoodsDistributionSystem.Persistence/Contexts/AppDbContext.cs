using GoodsDistributionSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GoodsDistributionSystem.Persistence.Contexts
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<ImportedGood> ImportedGoods { get; set; }
        public DbSet<ExportedGood> ExportedGoods { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // بنضيف الإعدادات لاحقًا لو بدنا Fluent API
        }
    }
}
