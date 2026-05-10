using Microsoft.EntityFrameworkCore;
using AutoSalon.WebApi.Models;

namespace AutoSalon.WebApi.Data
{
    public class AutoSalonContext : DbContext
    {
        public AutoSalonContext(DbContextOptions<AutoSalonContext> options) : base(options)
        {
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<ServiceAppointment> ServiceAppointments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

          
            modelBuilder.Entity<Client>(entity =>
            {
                entity.ToTable("clients");
                entity.HasIndex(c => c.Phone).IsUnique(); 
            });
            modelBuilder.Entity<Car>(entity =>
            {
                entity.ToTable("cars");
                entity.HasIndex(c => c.VIN).IsUnique();
                entity.HasOne(c => c.Client)
                      .WithMany(cl => cl.Cars)
                      .HasForeignKey(c => c.ClientId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ServiceAppointment>(entity =>
            {
                entity.ToTable("serviceAppointments");
                entity.HasIndex(s => s.Date); 
                entity.HasOne(sa => sa.Car)
                      .WithMany(c => c.ServiceAppointments)
                      .HasForeignKey(sa => sa.CarId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}