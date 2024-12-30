using DailyWarehouseHandling.Domain.Models;
using DailyWarehouseHandling.Infrastructure.DbContext;
using DailyWarehouseHandling.Infrastructure.Infrastructures.Impelementation;
using DailyWarehouseHandling.Infrastructure.Infrastructures.Interface;
using DailyWarehouseHandling.Services.ApplicationService.Impelementation;
using DailyWarehouseHandling.Services.ApplicationService.interfaces;
using DailyWarehouseHandling.Services.DomainService.Consumtions.Impelementation;
using DailyWarehouseHandling.Services.DomainService.Consumtions.Interface;
using DailyWarehouseHandling.Services.DomainService.Sepidz.Impelementation;
using DailyWarehouseHandling.Services.DomainService.Sepidz.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<DailyWarehouseHandilngDbContext>(options =>
{
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddIdentity<IdentityUser, IdentityRole>(option =>
{
	option.Password.RequireDigit = false;
	option.Password.RequireLowercase = false;
	option.Password.RequireNonAlphanumeric = false;
	option.Password.RequireUppercase = false;
	option.Password.RequireLowercase = false;
	option.User.AllowedUserNameCharacters = String.Empty; ;
}).AddEntityFrameworkStores<DailyWarehouseHandilngDbContext>().AddDefaultTokenProviders();

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IAlertService, AlertService>();
builder.Services.AddScoped<IImageUploadService, ImageUploadService>();
builder.Services.AddScoped<IConsumtionService,ConsumtionService>();
builder.Services.AddScoped<ISepidzHandlerService, SepidzHandlerService>();
builder.Services.AddScoped<IDateTimeConverterService, DateTimeconverterService>();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = false;
    options.LoginPath = "/Login";
    options.LogoutPath = "/SignOut";
});

var app = builder.Build();


app.UseDeveloperExceptionPage();
//if (!app.Environment.IsDevelopment())
//{
//	app.UseExceptionHandler("/Home/Error");
//	app.UseHsts();
//}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.UseEndpoints(endpoints =>
{
	endpoints.MapControllerRoute(
		name: "areas",
		pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
	);
});

app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Home}/{action=Index}/{id?}");




app.Run();
