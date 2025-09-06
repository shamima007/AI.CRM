using AI.CRM.Domain.Members;
using AI.CRM.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace AI.CRM.Infrastructure.Persistance.MsSql
{
    public class AppDbContext : DbContext, IAppDbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Order> Orders { get; set; }
        public DbSet<Member> Members { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }

    public interface IAppDbContext
    {
        public DbSet<Order> Orders { get; set; }
        public DbSet<Member> Members { get; set; }
    }
}
