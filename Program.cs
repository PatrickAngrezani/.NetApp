using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using TesteApp.Data;
using TesteApp.Repositories;
using TesteApp.Services;
using TesteApp.Messaging;
using TesteApp.Workers;
using TesteApp.Entities;
using DotNetEnv;

// Load environment variables from .env
DotNetEnv.Env.Load();

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    EnvironmentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development"
});

// Configuration
builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddEnvironmentVariables();
var configuration = builder.Configuration;

// JWT setup
var jwtKey = configuration["JWT__KEY"] 
             ?? configuration["Jwt:Key"] 
             ?? "Y2hhdmUtZGUtc2VndXJhLXN1cGVyLXRvcHMtc2VjcmV0";
var key = Encoding.ASCII.GetBytes(jwtKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

// EF Core - PostgreSQL
var pgHost = configuration["DB_HOST"] ?? "db";
var pgUser = configuration["POSTGRES_USER"] ?? "myuser";
var pgPass = configuration["POSTGRES_PASSWORD"] ?? "postgres";
var pgDb   = configuration["POSTGRES_DB"] ?? "myapp";

var pgConn = $"Host={pgHost};Database={pgDb};Username={pgUser};Password={pgPass}";
builder.Services.AddDbContext<AppDbContext>(opts => opts.UseNpgsql(pgConn));

// Redis cache
var redisHost = configuration["REDIS_HOST"] ?? "localhost";
var redisPort = configuration["REDIS_PORT"] ?? "6379";
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = $"{redisHost}:{redisPort}";
});

// RabbitMQ
builder.Services.AddSingleton<IMessagePublisher, RabbitMqPublisher>();
builder.Services.AddHostedService<RabbitMqConsumerService>();

// DI: repositories & services
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

// Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "TesteApp API", Version = "v1" });

    // JWT Bearer for Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Insira o token JWT: Bearer {token}"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new string[] {}
        }
    });
});

var app = builder.Build();

// Apply migrations and seed DB (dev only)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    if (!db.Users.Any())
    {
        // Password hashing (use BCrypt or similar in production)
        db.Users.Add(new User
        {
            Username = "patrick",
            PasswordHash = Convert.ToBase64String(Encoding.UTF8.GetBytes("123456"))
        });
        db.SaveChanges();
        Console.WriteLine("Default user 'patrick' created.");
    }
}

// HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "TesteApp API V1"));
}

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();
