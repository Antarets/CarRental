using WebAppRental.Services;


var builder = WebApplication.CreateBuilder(args);

// Регистрация сервисов
builder.Services.AddScoped<ICarService, CarService>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Настройка конвейера
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Cars}/{action=Index}/{id?}");

app.Run();

