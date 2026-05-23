using Microsoft.EntityFrameworkCore;
using APBD5.Entities;

namespace APBD5.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Pc> Pcs { get; set; }
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<PcComponent> PcComponents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pc>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Name).IsRequired().HasMaxLength(50);
        });

        modelBuilder.Entity<ComponentManufacturer>(e =>
        {
            e.HasKey(m => m.Id);
            e.Property(m => m.Abbreviation).IsRequired().HasMaxLength(30);
            e.Property(m => m.FullName).IsRequired().HasMaxLength(300);
            e.Property(m => m.FoundationDate).HasColumnType("date");
        });

        modelBuilder.Entity<ComponentType>(e =>
        {
            e.HasKey(t => t.Id);
            e.Property(t => t.Abbreviation).IsRequired().HasMaxLength(30);
            e.Property(t => t.Name).IsRequired().HasMaxLength(150);
        });

        modelBuilder.Entity<Component>(e =>
        {
            e.HasKey(c => c.Code);
            e.Property(c => c.Code).HasColumnType("char(10)");
            e.Property(c => c.Name).IsRequired().HasMaxLength(300);
            
            e.HasOne(c => c.Manufacturer).WithMany(m => m.Components).HasForeignKey(c => c.ComponentManufacturersId);
            e.HasOne(c => c.Type).WithMany(t => t.Components).HasForeignKey(c => c.ComponentTypesId);
        });

        modelBuilder.Entity<PcComponent>(e =>
        {
            e.HasKey(pc => new { pc.PcId, pc.ComponentCode });
            e.HasOne(pc => pc.Pc).WithMany(p => p.PcComponents).HasForeignKey(pc => pc.PcId);
            e.HasOne(pc => pc.Component).WithMany(c => c.PcComponents).HasForeignKey(pc => pc.ComponentCode);
        });

        // Wypełnianie danymi startowymi (Seed Data)
        modelBuilder.Entity<Pc>().HasData(
            new Pc { Id = 1, Name = "Gaming Beast X", Weight = 12.5, Warranty = 36, CreatedAt = DateTime.Parse("2026-05-08T09:00:00"), Stock = 5 },
            new Pc { Id = 2, Name = "Office Mini Pro", Weight = 4.2, Warranty = 24, CreatedAt = DateTime.Parse("2026-04-15T13:30:00"), Stock = 12 }
        );

        modelBuilder.Entity<ComponentManufacturer>().HasData(
            new ComponentManufacturer { Id = 1, Abbreviation = "AMD", FullName = "Advanced Micro Devices", FoundationDate = DateTime.Parse("1969-05-01") },
            new ComponentManufacturer { Id = 2, Abbreviation = "NV", FullName = "NVIDIA Corporation", FoundationDate = DateTime.Parse("1993-04-05") },
            new ComponentManufacturer { Id = 3, Abbreviation = "COR", FullName = "Corsair Gaming Inc.", FoundationDate = DateTime.Parse("1994-01-01") }
        );

        modelBuilder.Entity<ComponentType>().HasData(
            new ComponentType { Id = 1, Abbreviation = "CPU", Name = "Processor" },
            new ComponentType { Id = 2, Abbreviation = "GPU", Name = "Graphics Card" },
            new ComponentType { Id = 3, Abbreviation = "RAM", Name = "Memory" }
        );

        modelBuilder.Entity<Component>().HasData(
            new Component { Code = "CPU0000001", Name = "Ryzen 7 7800X3D", Description = "8-core gaming processor", ComponentManufacturersId = 1, ComponentTypesId = 1 },
            new Component { Code = "GPU0000001", Name = "RTX 4080 Super", Description = "High-end gaming graphics card", ComponentManufacturersId = 2, ComponentTypesId = 2 },
            new Component { Code = "RAM0000001", Name = "Corsair Vengeance DDR5 16GB", Description = "DDR5 RAM module 16GB", ComponentManufacturersId = 3, ComponentTypesId = 3 }
        );

        modelBuilder.Entity<PcComponent>().HasData(
            new PcComponent { PcId = 1, ComponentCode = "CPU0000001", Amount = 1 },
            new PcComponent { PcId = 1, ComponentCode = "GPU0000001", Amount = 1 },
            new PcComponent { PcId = 1, ComponentCode = "RAM0000001", Amount = 2 }
        );
    }
}