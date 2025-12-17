using BaglanCarCare.Domain.Common;
using BaglanCarCare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;
namespace BaglanCarCare.Persistence.Contexts
{
    public class BaglanCarCareDbContext : DbContext
    {
        public BaglanCarCareDbContext(DbContextOptions<BaglanCarCareDbContext> o) : base(o) { }
        public DbSet<User> Users { get; set; }
        public DbSet<Personnel> Personnels { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Material> Materials { get; set; }
        public DbSet<ServiceDefinition> ServiceDefinitions { get; set; }
        public DbSet<ServiceTransaction> ServiceTransactions { get; set; }
        public override Task<int> SaveChangesAsync(CancellationToken c = default) { foreach (var e in ChangeTracker.Entries<BaseEntity>()) if (e.State == EntityState.Added) { e.Entity.CreatedDate = DateTime.UtcNow; e.Entity.IsDeleted = false; } return base.SaveChangesAsync(c); }
        protected override void OnModelCreating(ModelBuilder m) { m.ApplyConfigurationsFromAssembly(typeof(BaglanCarCareDbContext).Assembly); base.OnModelCreating(m); }
        // DbSet listesine şunu ekleyin:
        public DbSet<TransactionDetail> TransactionDetails { get; set; }
        public DbSet<ServiceTransactionItem> ServiceTransactionItems { get; set; }
        // DbSet listesine ekle:
        public DbSet<ExpenseRecord> ExpenseRecords { get; set; }
    }
}