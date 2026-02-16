using Ass8.Data;
using Microsoft.EntityFrameworkCore;
using Ass8.Data;
using Ass8.Repositories; // ✅ add this
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Add DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register repository (we'll create it next)
builder.Services.AddScoped<IStudentRepository, StudentRepository>();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.MapDefaultControllerRoute();

app.Run();
