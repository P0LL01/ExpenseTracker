using Microsoft.EntityFrameworkCore; // 1. Προσθήκη του Entity Framework
using ExpenseTracker.Data;           

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// --- ΝΕΟΣ ΚΩΔΙΚΑΣ: Σύνδεση με τη βάση MySQL ---
// Διαβάζουμε το connection string από το appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Λέμε στην εφαρμογή να χρησιμοποιήσει MySQL
builder.Services.AddDbContext<ExpenseDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
// ----------------------------------------------

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
