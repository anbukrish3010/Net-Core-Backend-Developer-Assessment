using AutoMapper;
using BookStore.Commands;
using BookStore.Data;
using BookStore.Mapping;
using BookStore.Repositories;
using BookStore.Repositories.Interface;
using BookStore.Services;
using BookStore.Services.Interface;
using BookStore.TokenService;
using BookStore.TokenService.Interface;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// AutoMapper
builder.Services.AddAutoMapper(p => { p.AddProfile<MappingProfile>(); });

// Repository DI
builder.Services.AddScoped<IBookRepository, BookRepository>();

// Service DI
builder.Services.AddScoped<IBookService, BookService>();

// Command DI
builder.Services.AddScoped<GetBooksByPublisherCommand>();
builder.Services.AddScoped<GetBooksByAuthorCommand>();
builder.Services.AddScoped<GetTotalBookPriceCommand>();
builder.Services.AddScoped<BulkInsertBooksCommand>();

// Log4Net
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddLog4Net("log4net.config");


// Jwt Authentication
builder.Services.AddScoped<ITokenService, TokenService>();

builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer =
                    builder.Configuration["Jwt:Issuer"],

                ValidAudience =
                    builder.Configuration["Jwt:Audience"],

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(
                            builder.Configuration["Jwt:Key"]!))
            };
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
