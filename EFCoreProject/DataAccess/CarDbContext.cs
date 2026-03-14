using EFCoreProject.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Drawing;


namespace EFCoreProject.DataAccess
{
    public class CarDbContext : DbContext
    {
        public DbSet<Car> Cars { get; set; }
        public DbSet<CarBrand> CarBrands { get; set; }
        public DbSet<CarModel> CarModels { get; set; }
        public DbSet<CarColor> CarColors { get; set; }
        public DbSet<BanType> BanTypes { get; set; }
        public DbSet<Fuel> Fuels { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CarSale;Trusted_Connection=True")
                .UseLazyLoadingProxies();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CarModel>()
                .HasOne(c => c.Brand)
                .WithMany(c=> c.ModelCars)
                .HasForeignKey(c => c.BrandId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Car>()
                .HasOne(c => c.Brand)
                .WithMany(m => m.Cars)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Car>()
                .HasOne(c => c.Model)
                .WithMany(c => c.Cars)                
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Car>()
                .HasOne(c => c.CarColor)
                .WithMany()
                .HasForeignKey(c => c.CarColorId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            modelBuilder.Entity<Car>()
                .HasOne(c => c.BanType)
                .WithMany()
                .HasForeignKey(c => c.BanTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            modelBuilder.Entity<Car>()
                .HasOne(c => c.BanType)
                .WithMany()
                .HasForeignKey(c => c.BanTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        }
    }
}
