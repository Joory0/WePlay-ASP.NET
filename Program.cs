using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WePlay.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();

// Nouf: Step 1 - add session services (ASP.NET Part 3 updated, slides 27-31)
builder.Services.AddDistributedMemoryCache(); // gives the app a place in the server's memory to store session data
builder.Services.AddSession(options => { // switches sessions on
    options.IdleTimeout = TimeSpan.FromSeconds(300); // 5 mins
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true; // Required cookie, no user consent needed
    options.Cookie.SameSite = SameSiteMode.Strict;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Nouf: Step 2 - turn on sessions (ASP.NET Part 3 updated, slide 32)
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();