using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using PolyclinicSimple.Data;

var builder = WebApplication.CreateBuilder(args);

// Оптимизация: добавляем пулинг соединений и кэширование
builder.Services.AddControllersWithViews();

// Настройка пула соединений для MySQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"),
    new MySqlServerVersion(new Version(8, 0, 33)),
    mySqlOptions =>
    {
        mySqlOptions.CommandTimeout(15); // Уменьшаем таймаут
        mySqlOptions.EnableRetryOnFailure(2);
        mySqlOptions.MinBatchSize(1);
        mySqlOptions.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
    })
    .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking) // Отключаем отслеживание для чтения
);

// Оптимизация: добавляем кэширование
builder.Services.AddResponseCaching();
builder.Services.AddMemoryCache();

// Оптимизация: сжимаем ответы
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});

// Оптимизация: добавляем пул объектов для частых запросов
builder.Services.AddHttpContextAccessor();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
    });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Кэширование статических файлов
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        ctx.Context.Response.Headers.Append("Cache-Control", "public,max-age=86400");
    }
});

app.UseRouting();

// Оптимизация: добавляем middleware в правильном порядке
app.UseResponseCaching();
app.UseResponseCompression();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Прогрев базы данных при старте
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    try
    {
        // Выполняем простой запрос для прогрева
        await context.Doctors.AnyAsync();
    }
    catch { }
}

app.Run();