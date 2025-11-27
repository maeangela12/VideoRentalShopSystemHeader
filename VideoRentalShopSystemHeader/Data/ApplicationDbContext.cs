using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Build.Tasks;
using Microsoft.EntityFrameworkCore;
using VideoRentalShopSystemHeader.Models;
using VideoRentalShopSystemHeader.Models.VideoRentalShopSystemHeader.Models;

namespace VideoRentalShopSystemHeader.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<Customers> Customers { get; set; }
        public DbSet<Movies> Movies { get; set; }
        public DbSet<RentalHeaders> RentalHeaders { get; set; }
        public DbSet<RentalDetail> RentalDetails { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Customers>(entity =>
            {
                entity.HasKey(e => e.CustomersId);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(200);


            });
            

            builder.Entity<Customers>()
                .HasIndex(e => e.Email)
                .IsUnique();


            builder.Entity<Customers>()
                .Property(e => e.DateOfBirth)
                .IsRequired();

            builder.Entity<Customers>()
             .Property(e => e.PhoneNumber)
               .HasMaxLength(100);



            builder.Entity<Customers>()
                .Property(e => e.IsActivateMember)
                .HasMaxLength(100);

            builder.Entity<Customers>()
               .Property(e => e.MembershipStartDate)
               .HasMaxLength(100);

            builder.Entity<Customers>()
                .ToTable("Customer");


        }
    }

}

