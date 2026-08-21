using BethanysPieShop.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IPieRepository, PieRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

builder.Services.AddScoped<IShoppingCart, ShoppingCart>(sp => ShoppingCart.GetCart(sp));
builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();

//builder.Services.AddScoped<IPieRepository, MockPieRepository>();
//builder.Services.AddScoped<ICategoryRepository, MockCategoryRepository>();
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();


builder.Services.AddDbContext<BethanysPieShopDbContext>(options => { 
    options.UseSqlServer(
        builder.Configuration["ConnectionStrings:BethanysPieShopDbContextConnection"]); 
});



var app = builder.Build();

//app.MapGet("/", () => "Hello World!");
app.UseStaticFiles();
app.UseSession();
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
//This is the default routing template www.{hostname}/{controller}/{action}/{id?}
app.MapDefaultControllerRoute();

//alternative custom routing
//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id:int?}");
app.MapRazorPages();//middleware

//This class checks if any data exists in the DB if not it seeds the DB with initial data
DbInitializer.Seed(app);

app.Run();
