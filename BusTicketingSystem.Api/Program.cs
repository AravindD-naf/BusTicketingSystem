using BusTicketingSystem.Api.Configuration;
using BusTicketingSystem.Api.Context;
using BusTicketingSystem.Api.Context.Seed;
using BusTicketingSystem.Api.Interfaces.Auth;
using BusTicketingSystem.Api.Interfaces.Repositories;
using BusTicketingSystem.Api.Middleware;
using BusTicketingSystem.Api.Models.Identity;
using BusTicketingSystem.Api.Repository;
using BusTicketingSystem.Api.Services.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Database (SQL Server)
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer")));

//Testing 
var isTesting = builder.Environment.EnvironmentName.Equals("Testing", StringComparison.OrdinalIgnoreCase);

if (!isTesting)
{
    builder.Services.AddDbContext<AppDbContext>(opt =>
        opt.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer")));
}

// Identity (GUID keys) + Password Policy
builder.Services.AddIdentityCore<ApplicationUser>(opt =>
{
    opt.User.RequireUniqueEmail = true;
    opt.Password.RequiredLength = 8;
    opt.Password.RequireDigit = true;
    opt.Password.RequireLowercase = true;
    opt.Password.RequireUppercase = true;
    opt.Password.RequireNonAlphanumeric = true;
})
.AddRoles<ApplicationRole>()
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// JWT Authentication
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));

var jwtSection = builder.Configuration.GetSection("Jwt");
var signingKey = jwtSection["SigningKey"];
if (string.IsNullOrWhiteSpace(signingKey))
{
    throw new InvalidOperationException("JWT SigningKey is not configured. Set it via User Secrets or appsettings.");
}
var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new()
        {
            ValidIssuer = jwtSection["Issuer"],
            ValidAudience = jwtSection["Audience"],
            IssuerSigningKey = key,
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddAuthorization();

// DI: Repositories & Services
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// Controllers + ProblemDetails
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(opt =>
    {
        opt.InvalidModelStateResponseFactory = ctx =>
        {
            var problem = new ValidationProblemDetails(ctx.ModelState)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation failed",
                Type = "https://httpstatuses.com/400"
            };
            return new BadRequestObjectResult(problem);
        };
    });

// Swagger / OpenAPI (v10+ style)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    // OpenAPI info (types are now in Microsoft.OpenApi)
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Bus Ticketing API",
        Version = "v1",
        Description = "Backend API for Bus Ticketing System (Auth + future modules)"
    });

    // 1) Define the "bearer" security scheme (no Reference property here)
    c.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "JWT Authorization header using the Bearer scheme."
    });

    // 2) Add a security requirement using the new delegate overload
    //    and OpenApiSecuritySchemeReference (new in v10 + Microsoft.OpenApi v2)
    c.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            // Associate our "bearer" scheme with all operations (no scopes)
            [new OpenApiSecuritySchemeReference("bearer", document)] = []
        }
    );
});

var app = builder.Build();

// DB migrate + seed (roles + admin + demo user)
await DataSeeder.SeedAsync(app.Services);

// Middleware pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseGlobalExceptionHandling();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// For integration tests
public partial class Program { }
