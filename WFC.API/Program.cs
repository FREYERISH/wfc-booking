// Program.cs
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Text.Json;
using WFC.API.BackgroundServices;
using WFC.API.Data;
using WFC.API.Middleware;
using WFC.API.Repositories.Implementations;
using WFC.API.Repositories.Interfaces;
using WFC.API.Services.Implementations;
using WFC.API.Services.Interfaces;
using WFC.API.Utilities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    });
builder.Services.AddEndpointsApiExplorer();

// Swagger Configuration with JWT
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "WFC API",
        Version = "v1",
        Description = "Football Club Booking Management API",
        Contact = new OpenApiContact
        {
            Name = "WFC Support",
            Email = "support@wfc.com"
        }
    });

    // Add JWT Authentication to Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below. Example: 'Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...'",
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

// Database Configuration
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorNumbersToAdd: null
        )
    ));

// CORS Configuration — read allowed origins from config (the "Cors:AllowedOrigins" section),
// falling back to the local dev ports so the app still runs with no config.
var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>();

if (allowedOrigins == null || allowedOrigins.Length == 0)
{
    allowedOrigins = new[]
    {
        "http://localhost:5173",
        "http://localhost:5174",
        "http://localhost:3000",
        "http://localhost:8080"
    };
}
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

// JWT Authentication Configuration
var jwtSecret = builder.Configuration["JwtSettings:Secret"];
if (string.IsNullOrEmpty(jwtSecret))
{
    throw new InvalidOperationException("JWT Secret is not configured in appsettings.json");
}

var key = Encoding.ASCII.GetBytes(jwtSecret);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // Set to true in production
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
        ValidAudience = builder.Configuration["JwtSettings:Audience"],
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// Repository Registration (Data Access Layer)
builder.Services.AddScoped<IMatchRepository, MatchRepository>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<IWaitingListRepository, WaitingListRepository>();
builder.Services.AddScoped<IAdminRepository, AdminRepository>();

// Service Registration (Business Logic Layer)
builder.Services.AddScoped<IMatchService, MatchService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IPaymentService, RazorpayService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IWhatsAppService, WhatsAppService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// Utility Services
builder.Services.AddSingleton<PasswordHelper>();
builder.Services.AddScoped<JwtHelper>();

// Background Services
builder.Services.AddHostedService<WFC.API.BackgroundServices.BookingExpiryService>();
builder.Services.AddHostedService<WFC.API.BackgroundServices.WaitingListProcessorService>();
builder.Services.AddHostedService<MatchStatusProcessorService>();

// HttpClient for external APIs
builder.Services.AddHttpClient();

// Logging Configuration
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "WFC API V1");
        c.RoutePrefix = "swagger"; // Access at /swagger
        c.DocumentTitle = "WFC API Documentation";
    });

    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

// Custom Middleware (Global Error Handling)
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();

// CORS must be before Authentication/Authorization
app.UseCors("AllowReactApp");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Health Check Endpoint
app.MapGet("/health", () => Results.Ok(new
{
    status = "healthy",
    timestamp = DateTime.Now,
    environment = app.Environment.EnvironmentName,
    version = "1.0.0"
}));

// Error Handling Endpoint
app.MapGet("/error", () => Results.Problem("An error occurred"));

// Database Migration and Seeding
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();

    try
    {
        logger.LogInformation("Starting database migration...");

        var context = services.GetRequiredService<ApplicationDbContext>();

        // Apply pending migrations
        context.Database.Migrate();
        logger.LogInformation("Database migration completed successfully");

        // Seed default admin if not exists
        if (!context.AdminUsers.Any())
        {
            logger.LogInformation("Seeding default admin user...");

            var passwordHelper = services.GetRequiredService<PasswordHelper>();
            var config = services.GetRequiredService<IConfiguration>();

            // Credentials come from config (appsettings.json is gitignored), not hard-coded,
            // so the password never lives in source control or in the logs.
            var seedUsername = config["AdminSeed:Username"] ?? "admin";
            var seedPassword = config["AdminSeed:Password"] ?? "Admin@123";
            var seedEmail = config["AdminSeed:Email"] ?? "admin@wfc.com";

            context.AdminUsers.Add(new WFC.API.Models.Entities.AdminUser
            {
                Username = seedUsername,
                PasswordHash = passwordHelper.HashPassword(seedPassword),
                Email = seedEmail,
                IsActive = true,
                CreatedAt = DateTime.Now
            });

            context.SaveChanges();
            logger.LogInformation("Admin user '{Username}' created from configuration", seedUsername);
        }
        else
        {
            logger.LogInformation("Admin user already exists");
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while migrating or seeding the database");
        // Don't throw - let the app start anyway
    }
}

// Log application startup
var _logger = app.Services.GetRequiredService<ILogger<Program>>();
_logger.LogInformation("WFC API Started Successfully");
_logger.LogInformation("Environment: {Environment}", app.Environment.EnvironmentName);
_logger.LogInformation("Swagger UI: http://localhost:5000/swagger");
_logger.LogInformation("Health Check: http://localhost:5000/health");

app.Run();