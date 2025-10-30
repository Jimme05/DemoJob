using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using DemoJob.Areas.Identity.Data;
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("ApplicationDbContextConnection") ?? throw new InvalidOperationException("Connection string 'AppicationDBContextConnection' not found.");;

builder.Services.AddDbContext<AppicationDBContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddDefaultIdentity<DemoJobUser>(options => options.SignIn.RequireConfirmedAccount = false).AddEntityFrameworkStores<AppicationDBContext>();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();
app.MapRazorPages();

app.Run();
