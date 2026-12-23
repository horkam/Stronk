using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WorkoutTracker.Web.Data;
using WorkoutTracker.Web.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services
    .AddDefaultIdentity<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Seed Admin role and user
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        const string adminRoleName = "Admin";
        const string adminEmail = "horkam+workout@gmail.com";
        const string adminPassword = "Admin123!"; // change and then change in DB after login

        // Ensure Admin role exists
        var roleExists = roleManager.RoleExistsAsync(adminRoleName).Result;
        if (!roleExists)
        {
            var roleResult = roleManager.CreateAsync(new IdentityRole(adminRoleName)).Result;
            if (!roleResult.Succeeded)
            {
                throw new Exception("Failed to create Admin role: " +
                    string.Join(", ", roleResult.Errors.Select(e => e.Description)));
            }
        }

        // Ensure Admin user exists
        var adminUser = userManager.FindByEmailAsync(adminEmail).Result;
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                DisplayName = "Administrator"
            };

            var createUserResult = userManager.CreateAsync(adminUser, adminPassword).Result;
            if (!createUserResult.Succeeded)
            {
                throw new Exception("Failed to create Admin user: " +
                    string.Join(", ", createUserResult.Errors.Select(e => e.Description)));
            }
        }

        // Ensure user is in Admin role
        var inRole = userManager.IsInRoleAsync(adminUser, adminRoleName).Result;
        if (!inRole)
        {
            var addToRoleResult = userManager.AddToRoleAsync(adminUser, adminRoleName).Result;
            if (!addToRoleResult.Succeeded)
            {
                throw new Exception("Failed to add Admin user to Admin role: " +
                    string.Join(", ", addToRoleResult.Errors.Select(e => e.Description)));
            }
        }
    }
    catch (Exception ex)
    {
        // You can log this if you like
        Console.WriteLine("Error seeding admin user/role: " + ex.Message);
    }
}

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
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// Area route FIRST
app.MapControllerRoute(
        name: "areas",
        pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}")
    .WithStaticAssets();

// Default route
app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
