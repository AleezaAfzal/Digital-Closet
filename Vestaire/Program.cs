using Microsoft.AspNetCore.Authentication.Cookies;
using MongoDB.Driver;
using Vestaire.Models;
using Vestaire.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();
// Image uploads
builder.Services.AddScoped<Vestaire.Services.ImageService>();

// Serve static files from wwwroot (should already be there)


// Mongo settings
builder.Services.Configure<MongoSettings>(
    builder.Configuration.GetSection("MongoSettings"));

builder.Services.AddSingleton(sp =>
{
    var mongoSettings = sp
        .GetRequiredService<Microsoft.Extensions.Options.IOptions<MongoSettings>>()
        .Value;

    return new MongoClient(mongoSettings.ConnectionString);
});

builder.Services.AddScoped(sp =>
{
    var mongoSettings = sp
        .GetRequiredService<Microsoft.Extensions.Options.IOptions<MongoSettings>>()
        .Value;

    var client = sp.GetRequiredService<MongoClient>();
    return client.GetDatabase(mongoSettings.DatabaseName);
});

// Repositories
builder.Services.AddScoped<IWardrobeRepository, WardrobeRepository>();
builder.Services.AddScoped<ILookRepository, LookRepository>();
builder.Services.AddScoped<IPlanRepository, PlanRepository>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<UserRepository>();

// Cookie authentication for MVC
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
