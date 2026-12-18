using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.Reflection;

namespace HotelListingApiDomain.Data;

public class HotelListingDbContext : IdentityDbContext<ApplicationUser>
{
    public HotelListingDbContext(DbContextOptions<HotelListingDbContext> options) : base(options)
    {
    }

    public HotelListingDbContext()
    {
    }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)    {
        if (!optionsBuilder.IsConfigured)
        {
            // Replace with your actual connection string
            optionsBuilder.UseSqlServer("Server=localhost,1433;Database=HotelListingDb;User Id=sa;Password=764560ntkO@;TrustServerCertificate=True;");

        }
    }
    
    public DbSet<Hotel> Hotels { get; set; }
    public DbSet<Country> Countries { get; set; }
    public DbSet<ApiKey> ApiKeys { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<HotelAdmin> HotelAdmins { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        modelBuilder.Entity<Country>()
            .HasIndex(c => c.Name)
            .HasDatabaseName("IX_Countries_Name");

        modelBuilder.Entity<Country>()
            .HasIndex(c => c.ShortName)
            .HasDatabaseName("IX_Countries_ShortName");

        modelBuilder.Entity<Hotel>()
            .HasIndex(h => h.Name)
            .HasDatabaseName("IX_Hotels_Name");
        
        modelBuilder.Entity<Hotel>()
            .HasIndex(h => h.CountryId)
            .HasDatabaseName("IX_Hotels_CountryId");

        modelBuilder.Entity<Hotel>()
            .HasIndex(h => new {h.CountryId, h.Rating})
            .HasDatabaseName("IX_Hotels_CountryId_Rating");
                
    }
}