using DailyWarehouseHandling.Domain.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DailyWarehouseHandling.Infrastructure.DbContext;

public partial class DailyWarehouseHandilngDbContext : IdentityDbContext
{
    public DailyWarehouseHandilngDbContext()
    {
    }

    public DailyWarehouseHandilngDbContext(DbContextOptions<DailyWarehouseHandilngDbContext> options)
        : base(options)
    {
    }


    public virtual DbSet<Consumtion> Consumtions { get; set; }

    public virtual DbSet<DailyWarehouseHandlingProce> DailyWarehouseHandlingProces { get; set; }

    public virtual DbSet<DailyWarehouseHandlingProcesDetail> DailyWarehouseHandlingProcesDetails { get; set; }

    public virtual DbSet<Food> Foods { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-HJTTV90;Initial Catalog=DailyWarehouseHandilngDB;Integrated Security = true;TrustServerCertificate=true;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Consumtion>(entity =>
        {
            entity.HasIndex(e => e.FoodId, "IX_Consumtions_FoodId");

            entity.HasIndex(e => e.ProductId, "IX_Consumtions_ProductId");

            entity.HasOne(d => d.Food).WithMany(p => p.Consumtions).HasForeignKey(d => d.FoodId);

            entity.HasOne(d => d.Product).WithMany(p => p.Consumtions).HasForeignKey(d => d.ProductId);
        });

        modelBuilder.Entity<DailyWarehouseHandlingProcesDetail>(entity =>
        {
            entity.HasIndex(e => e.DailyWarehouseHandlingProcesId, "IX_DailyWarehouseHandlingProcesDetails_DailyWarehouseHandlingProcesId");

            entity.HasOne(d => d.DailyWarehouseHandlingProces).WithMany(p => p.DailyWarehouseHandlingProcesDetails).HasForeignKey(d => d.DailyWarehouseHandlingProcesId);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(e => e.Description).HasDefaultValue("");
            entity.Property(e => e.ImageName).HasDefaultValue("");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
