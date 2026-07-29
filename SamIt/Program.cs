using Microsoft.EntityFrameworkCore;
using SamIt.Data;
using SamIt.Middlewares;
using SamIt.Services.Implementations;
using SamIt.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// MVC
builder.Services.AddControllersWithViews();
// DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});
// Session
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
// Dependency Injection
builder.Services.AddScoped<IServiceSectionService,ServiceSectionService>();
builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddScoped<IWhyChooseUsService, WhyChooseUsService>();
builder.Services.AddScoped<IFooterService, FooterService>();
builder.Services.AddScoped<IVisitorService, VisitorService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseSession();

//app.usemiddleware<visitortrackingmiddleware>();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
