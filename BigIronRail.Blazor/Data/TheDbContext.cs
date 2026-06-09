using BigIronRail.Blazor.BusinessObjects;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BigIronRail.Blazor.Data
{
    public class TheDbContext : IdentityDbContext<ApplicationUser>
    {
        public TheDbContext(DbContextOptions<TheDbContext> options) : base(options)
        {
        }

        public DbSet<CarType> CarType { get; set; }
        public DbSet<Department> Department { get; set; }

        public DbSet<TransactionMaster> TransactionMaster { get; set; }
        public DbSet<FTPService> FTPService { get; set; }
        public DbSet<UserMaster> UserMaster { get; set; }
        public DbSet<CompanyMaster> CompanyMaster { get; set; }
        public DbSet<CarMaster> CarMaster { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // CompanyMaster configuration
            modelBuilder.Entity<CompanyMaster>(static entity =>
            {
                entity.ToTable("CompanyMaster", "bir");
                entity.HasKey(e => e.CompanyMasterId);
  
                entity.Property(e => e.CompanyMasterId)
                    .ValueGeneratedOnAdd()
                    .UseIdentityColumn(79284,  increment: 1);

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);

                entity.Property(e => e.CompanyName)
                    .HasMaxLength(255);

                entity.Property(e => e.LegalName)
                    .HasMaxLength(255);

                entity.Property(e => e.Website)
                    .HasMaxLength(255);

                entity.Property(e => e.Address1)
                    .HasMaxLength(255);

                entity.Property(e => e.Address2)
                    .HasMaxLength(255);

                entity.Property(e => e.City)
                    .HasMaxLength(100);

                entity.Property(e => e.State)
                    .HasMaxLength(50);

                entity.Property(e => e.ZipCode)
                    .HasMaxLength(20);

                entity.Property(e => e.ContactName)
                    .HasMaxLength(255);

                entity.Property(e => e.Telephone)
                    .HasMaxLength(20);

                entity.Property(e => e.Fax)
                    .HasMaxLength(20);

                entity.Property(e => e.Email)
                    .HasMaxLength(255);
                 
                entity.Property(e => e.DateCreated)
                    .HasDefaultValueSql("SYSDATETIME()");

                entity.Property(e => e.DateUpdated)
                    .HasDefaultValueSql("SYSDATETIME()");
            });

            // UserMaster configuration
            modelBuilder.Entity<UserMaster>(entity =>
            {
                entity.ToTable("UserMaster", "bir");
                entity.HasKey(e => e.UserMasterId);

                entity.Property(e => e.UserMasterId)
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.CompanyMasterId)
                    .IsRequired();

                entity.Property(e => e.AspNetUserID)
                    .IsRequired()
                    .HasMaxLength(450);

                entity.Property(e => e.UserName)
                    .IsRequired()
                    .HasMaxLength(256);

                entity.Property(e => e.IsActive)
                    .IsRequired()
                    .HasDefaultValue(true);

                entity.Property(e => e.DateCreated)
                    .IsRequired()
                    .HasDefaultValueSql("SYSDATETIME()");

                entity.Property(e => e.DateUpdated)
                    .IsRequired()
                    .HasDefaultValueSql("SYSDATETIME()");

                // Foreign key relationship
                entity.HasOne<CompanyMaster>()
                    .WithMany()
                    .HasForeignKey(e => e.CompanyMasterId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Seed data for CompanyMaster
            modelBuilder.Entity<CompanyMaster>().HasData(
                new CompanyMaster
                {
                    CompanyMasterId = 79284,
                    IsActive = true,
                    CompanyName = "Default Company",
                    LegalName = "Default Company LLC",
                    Website = "www.defaultcompany.com",
                    Address1 = "123 Main St",
                    City = "Default City",
                    State = "DC",
                    ZipCode = "12345",
                    ContactName = "John Doe",
                    Telephone = "555-0123",
                    Email = "contact@defaultcompany.com",
                    DateCreated = DateTime.Now,
                    DateUpdated = DateTime.Now
                }
            );

            // Seed data for UserMaster
            modelBuilder.Entity<UserMaster>().HasData(
                new UserMaster
                {
                    UserMasterId = 1,
                    CompanyMasterId = 79284,
                    AspNetUserID = "default-user-id",
                    UserName = "Admin User",
                    IsActive = true,
                    DateCreated = DateTime.Now,
                    DateUpdated = DateTime.Now
                }
            );
        }
    }
}