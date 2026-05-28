using Microsoft.EntityFrameworkCore;
using SistemaFacturacionMVC.Data;

var builder = WebApplication.CreateBuilder(args);

var provider = builder.Configuration["DatabaseProvider"] ?? "SqlServer";
var connectionName = provider switch
{
    "Sqlite" => "FacturacionDB_Sqlite",
    "LocalDB" => "FacturacionDB_LocalDB",
    _ => "FacturacionDB"
};

builder.Services.AddDbContext<FacturacionDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString(connectionName);
    if (provider == "Sqlite")
        options.UseSqlite(connectionString);
    else
        options.UseSqlServer(connectionString);
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<FacturacionDbContext>();
    DbInitializer.Seed(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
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

app.Run();
