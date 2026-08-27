using BethanysPieShop.App;
using BethanysPieShop.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IPieRepository, PieRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

builder.Services.AddScoped<IShoppingCart, ShoppingCart>(sp => ShoppingCart.GetCart(sp));
builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();

//builder.Services.AddScoped<IPieRepository, MockPieRepository>();
//builder.Services.AddScoped<ICategoryRepository, MockCategoryRepository>();
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options => 
                    {options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                    });

builder.Services.AddRazorPages();
builder.Services.AddRazorComponents().AddInteractiveServerComponents(); //Add Blazor Server for server sude rendering


builder.Services.AddDbContext<BethanysPieShopDbContext>(options => { 
    options.UseSqlServer(
        builder.Configuration["ConnectionStrings:BethanysPieShopDbContextConnection"]); 
});

//builder.Services.AddControllers(); use for APi but the Add controllersWithViews covers this



var app = builder.Build();

//app.MapGet("/", () => "Hello World!");
app.UseStaticFiles();
app.UseSession();
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
//This is the default routing template www.{hostname}/{controller}/{action}/{id?}
//app.MapDefaultControllerRoute();

//alternative custom routing
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id:int?}");

app.UseAntiforgery();

app.MapRazorPages();//middleware

app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

//app.MapControllers();

//This class checks if any data exists in the DB if not it seeds the DB with initial data
DbInitializer.Seed(app);

app.Run();
