using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Task3.Data;
using Task3.Entities.Products;
using Task3.Entities.Users;
using Task3.Infrastructure;
using Task3.Infrastructure.Caching;
using Task3.Infrastructure.Logging;
using Task3.Products;
using Task3.Services.Auth;
using Task3.Services.Caching;
using Task3.Services.Logging;
using Task3.Services.Products;
using Task3.Users;
using Task3.Entities.Auth;
using Task3.Auth;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Loglarý AppData altýna yazmak için provider
builder.Logging.ClearProviders();
builder.Logging.AddProvider(new SimpleFileLoggerProvider(builder.Environment.ContentRootPath));

builder.Services.AddOpenApi();

// Global exception için
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    // Eðer veritabaný kullanýlmayacaksa
    // options.UseInMemoryDatabase("InMemoryDb");

    // Seçilebilir veritabaný saðlayýcýsý (SqlServer veya Postgres)
    var provider = builder.Configuration["Database:Provider"]?.ToLowerInvariant() ?? "sqlserver";
    if (provider == "postgres" || provider == "postgresql")
    {
        var cs = builder.Configuration.GetConnectionString("Postgres")
                 ?? builder.Configuration.GetConnectionString("Default");
        options.UseNpgsql(cs);
    }
    else
    {
        var cs = builder.Configuration.GetConnectionString("SqlServer")
                 ?? builder.Configuration.GetConnectionString("Default");
        options.UseSqlServer(cs);
    }
});

// CORS politikasý
builder.Services.AddCors(options =>
{
    options.AddPolicy("Default", policy =>
        policy.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());
});

// Dosyaya log yazan uygulama içi logger kaydý
builder.Services.AddSingleton<IAppFileLogger, AppFileLogger>();

// JWT kimlik doðrulama
var jwtKey = builder.Configuration["Jwt:Key"] ?? "yusupcharyyev-secret-key-for-kayraexport";
var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,
            ClockSkew = TimeSpan.Zero
        };
    });

// Distributed cache
var useRedis = builder.Configuration.GetValue("Cache:UseRedis", false);
if (useRedis)
{
    builder.Services.AddStackExchangeRedisCache(options =>
    {
        options.Configuration = builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379";
        options.InstanceName = "Task3:";
    });
}
else
{
    builder.Services.AddDistributedMemoryCache();
}

builder.Services.AddSingleton<IRobustDistributedCache, RobustDistributedCache>();

// DI: Repository ve Servisler
builder.Services.AddTransient<IProductRepository, ProductRepository>();
builder.Services.AddTransient<ProductService>();
builder.Services.AddTransient<IProductService>(sp =>
    new CachingProductServiceDecorator(
        sp.GetRequiredService<ProductService>(),
        sp.GetRequiredService<IRobustDistributedCache>(),
        sp.GetRequiredService<IAppFileLogger>()));
builder.Services.AddTransient<IUserRepository, UserRepository>();
builder.Services.AddTransient<IAuthService, AuthService>();
// refresh token repo
builder.Services.AddTransient<IRefreshTokenRepository, RefreshTokenRepository>();

var app = builder.Build();
app.UseExceptionHandler();
app.UseCors("Default");
app.UseAuthentication();
app.UseAuthorization();

app.MapOpenApi();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/openapi/v1.json", "Task3 API v1");
});

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
