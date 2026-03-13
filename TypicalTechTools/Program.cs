using Ganss.Xss;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using TypicalTechTools.DataAccess;
using TypicalTechTools.Models;
using TypicalTechTools.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//Adds the file uploader and encryption services to our services/dependency injection system.
builder.Services.AddScoped<FileUploaderService>();
builder.Services.AddScoped<EncryptionService>();
builder.Services.AddScoped<HtmlSanitizer>();

var connString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<ProductLibraryDbContext>(options =>
{
    options.UseSqlServer(connString);
});

builder.Services.AddSession(c =>
{
    c.IdleTimeout = TimeSpan.FromSeconds(120);
    c.Cookie.HttpOnly = true;
    c.Cookie.IsEssential = true;
    c.Cookie.SameSite = SameSiteMode.Strict;
    c.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(c =>
{
    c.LoginPath = "/Login/Login";
    c.ExpireTimeSpan = TimeSpan.FromMinutes(10);
    c.SlidingExpiration = true;
    c.AccessDeniedPath = "/Login/AccessDenied";
});

builder.Services.AddAuthorization(c =>
{
    c.AddPolicy("Management", c => c.RequireRole("Admin", "User")
                                    .RequireClaim("Department", "Customer"));
});

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSingleton<CsvParser>();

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

//Adds the authentication system to out project middlware.
//This must be above the Authorization middleware.
app.UseAuthentication();
app.UseAuthorization();

app.Use(async (context, next) =>
{
    context.Response.Headers.Add("Content-Security-Policy", "connect-src 'self'; " +
        "style-src 'unsafe-inline' 'self'; " +
        "default-src 'self'; script-src 'self'; " +
        "object-src 'none'; " +
        "frame-ancestors 'none';");
    context.Response.Headers.Add("Referrer-Policy", "no-referrer");
    context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Add("X-Frame-Options", "DENY");
    context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
    context.Response.Headers.Add("Strict-Transport-Security", "max-age=31536000; includeSubDomains; ");

    await next(context);
});

//Tells the application to use our session data and seesion cookies
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Index}/{id?}");

app.Run();
