using Microsoft.EntityFrameworkCore;

namespace Canteen.Models
{
    public class Context:DbContext
    {
        public DbSet<Order> Orders { get; set; }
        public DbSet<FoodItem> FoodItems { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Staff> Staffs { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\ProjectModels;Initial Catalog=\"Canteen Data\";Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<FoodItem>()
                .HasOne(a => a.User)
                .WithMany(a => a.FoodItems);

            modelBuilder.Entity<Staff>()
                .HasOne(a => a.User)
                .WithMany(a => a.Staffs);

            modelBuilder.Entity<Order>()
                .HasOne(a=>a.User)
                .WithMany(a=>a.orders)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Order>()
             .HasOne(a => a.Staff)
             .WithMany(a => a.orderr)
             .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Order>()
             .HasOne(a => a.FoodItem)
             .WithMany(a => a.orderr)
             .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
