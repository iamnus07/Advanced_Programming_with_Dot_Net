using System.Runtime.InteropServices;

var builder = WebApplication.CreateBuilder(args);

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
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

//conventional Routing EX:
//constants 

//app.MapControllerRoute(
//    name: "default1",
//    pattern: "{controller=Home}/{action=Index}/{id:int:max(12):min(1)}");

//conventional routing with 4 parameters:
app.MapControllerRoute(
    name: "default2",
    pattern: "{controller=Home}/{action=Index}/{p1?}/{p2?}");


//attribute routing for productList 
app.MapControllerRoute(
    name: "product",
    pattern: "products/{category}/{id:int}",
    defaults: new { controller = "Product", action = "ProductList" });

app.Run();

