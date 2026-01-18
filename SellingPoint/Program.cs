using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SellPoint.Infrastructure.Data;
using SellPoint.Core.Entities;
using System.Text;
using SellPoint.Infrastructure.Entities;
using SellPoint.Infrastructure.Seeders;
using Microsoft.OpenApi.Models;
using System.Security.Claims;
using SellPoint.Core.Enums;

var builder = WebApplication.CreateBuilder(args);

// Add DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Repositories
builder.Services.AddScoped(typeof(SellPoint.Core.Interfaces.IRepository<>), typeof(SellPoint.Infrastructure.Repositories.Repository<>));
builder.Services.AddScoped<SellPoint.Core.Interfaces.IProductRepository, SellPoint.Infrastructure.Repositories.ProductRepository>();
builder.Services.AddScoped<SellPoint.Core.Interfaces.ICategoryRepository, SellPoint.Infrastructure.Repositories.CategoryRepository>();
builder.Services.AddScoped<SellPoint.Core.Interfaces.ICartRepository, SellPoint.Infrastructure.Repositories.CartRepository>();
builder.Services.AddScoped<SellPoint.Core.Interfaces.IOrderRepository, SellPoint.Infrastructure.Repositories.OrderRepository>();
builder.Services.AddScoped<SellPoint.Core.Interfaces.ICustomerRepository, SellPoint.Infrastructure.Repositories.CustomerRepository>();
builder.Services.AddScoped<SellPoint.Core.Interfaces.IVendorRepository, SellPoint.Infrastructure.Repositories.VendorRepository>();
builder.Services.AddScoped<SellPoint.Core.Interfaces.IWishlistRepository, SellPoint.Infrastructure.Repositories.WishlistRepository>();

// Register Services
builder.Services.AddScoped<SellPoint.Core.Interfaces.IProductService, SellPoint.Infrastructure.Services.ProductService>();
builder.Services.AddScoped<SellPoint.Core.Interfaces.ICartService, SellPoint.Infrastructure.Services.CartService>();
builder.Services.AddScoped<SellPoint.Core.Interfaces.IOrderService, SellPoint.Infrastructure.Services.OrderService>();
builder.Services.AddScoped<SellPoint.Core.Interfaces.IWishlistService, SellPoint.Infrastructure.Services.WishlistService>();

// Add Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Configure JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"])),
        RoleClaimType = ClaimTypes.Role
    };
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173") // React dev server
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials(); // only if cookies/auth required
    });
});


builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
builder.Services.AddControllers()
    .AddJsonOptions(opts =>
    {
        opts.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "SellPoint API", Version = "v1" });

    // Add JWT Authentication to Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Enter 'Bearer' [space] and your token",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    await RoleSeeder.SeedRoles(roleManager);
}
app.UseCors("AllowReactApp");
app.UseSwagger();
app.UseSwaggerUI();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
