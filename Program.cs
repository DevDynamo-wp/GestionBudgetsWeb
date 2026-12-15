using GestionBudgetsWeb.Data;
using GestionBudgetsWeb.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GestionBudgetsWeb.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddDefaultIdentity<Utilisateur>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.User.RequireUniqueEmail = true;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddErrorDescriber<ErreursIdentityFr>();

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("Admin", policy => policy.RequireRole(AdminSeeder.Role));

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Budgets");
    options.Conventions.AuthorizeFolder("/Admin", "Admin");
});

builder.Services.AddScoped<IBudgetService, BudgetService>();
builder.Services.AddScoped<IOperationService, OperationService>();
builder.Services.AddScoped<IPlafondService, PlafondService>();
builder.Services.AddScoped<IBilanService, BilanService>();
builder.Services.AddScoped<ICompteService, CompteService>();
builder.Services.AddScoped<ICategorieService, CategorieService>();
builder.Services.AddScoped<IObjectifService, ObjectifService>();

// Un compte désactivé est déconnecté en une minute environ
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
    options.ValidationInterval = TimeSpan.FromMinutes(1));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

using (var scope = app.Services.CreateScope())
{
    await AdminSeeder.SeedAsync(scope.ServiceProvider, app.Configuration);
}

app.Run();