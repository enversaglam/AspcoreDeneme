var builder = WebApplication.CreateBuilder(args);
// builder.Services.AddMvc();
builder.Services.AddControllersWithViews(); //eger Razor pages destegi olmadan yapmak istiyorsak
// builder.Services.AddRazorPages(); eger daha sonra Razor pages destegini eklemek istersek
var app = builder.Build();

// app.MapGet("/", () =>
// {
//     var num1 = 12;
//     var num2 = 23;
//     var sum = num1 + num2;
//     return "Sum = " + sum;
// });
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
