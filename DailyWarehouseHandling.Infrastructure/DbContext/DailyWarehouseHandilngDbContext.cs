using DailyWarehouseHandling.Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DailyWarehouseHandling.Infrastructure.DbContext;

public partial class DailyWarehouseHandilngDbContext : IdentityDbContext<IdentityUser, IdentityRole, string>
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

    public virtual DbSet<MonthlyWarehouseHandlingPorce> MonthlyWarehouseHandlingPorces { get; set; }

    public virtual DbSet<MonthlyWarehouseHandlingDetail> MonthlyWarehouseHandlingDetails { get; set; }



    protected override void OnModelCreating(ModelBuilder modelBuilder)
	{

        modelBuilder.Entity<IdentityRole>().ToTable("AspNetUserRoles");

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

		modelBuilder.Entity<IdentityUserLogin<string>>(entity =>
		{
			entity.HasNoKey();
		});

		modelBuilder.Entity<IdentityUserRole<string>>(entity =>
		{
			entity.HasNoKey();
		});
		modelBuilder.Entity<IdentityUserToken<string>>(entity =>
		{
			entity.HasNoKey();
		});

		OnModelCreatingPartial(modelBuilder);
        base.OnModelCreating(modelBuilder);

    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
