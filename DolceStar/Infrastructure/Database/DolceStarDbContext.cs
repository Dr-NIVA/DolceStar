using DolceStar.Domain;
using Microsoft.EntityFrameworkCore;

namespace DolceStar.Infrastructure.Database
{
    public class DolceStarDbContext : DbContext
    {
        public DbSet<Account> Accounts { get; set; }
        public DbSet<AccountProduct> AccountProducts { get; set; }
        public DbSet<AddOn> AddOns { get; set; }
        public DbSet<Configuration> Configuration { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<License> Licenses { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleShift> SaleShifts { get; set; }
        public DbSet<Table> Tables { get; set; }
        public DbSet<TableGroup> TableGroups { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(Environment.GetEnvironmentVariable("DolceStarCnnStr"));
        }
    }
}
