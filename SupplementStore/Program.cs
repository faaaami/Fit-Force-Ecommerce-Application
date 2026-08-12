using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SupplementStore.API.Extensions;
using SupplementStore.Application.DependencyInjection;
using SupplementStore.Application.DTOs.Email;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Application.Interfaces.Services;
using SupplementStore.Application.Services;
using SupplementStore.Application.Validators;
using SupplementStore.Infrastructure.DependencyInjection;
using SupplementStore.Infrastructure.Repositories;
using SupplementStore.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using SupplementStore.Infrastructure.Persistence;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

#region ================= CORS =================

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5173",
                "https://localhost:5173",
                "http://localhost:8080"
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

#endregion

#region ================= CONTROLLERS =================

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy =
            System.Text.Json.JsonNamingPolicy.CamelCase;
    });

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();

#endregion

#region ================= SWAGGER =================

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition(
        JwtBearerDefaults.AuthenticationScheme,
        new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter JWT Token. Example: Bearer eyJhbGciOi..."
        });

    options.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = JwtBearerDefaults.AuthenticationScheme
                    }
                },
                Array.Empty<string>()
            }
        });
});

#endregion

#region ================= APPLICATION =================

builder.Services.AddApplication();

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

builder.Services.AddScoped<IKnowledgeService, KnowledgeService>();

#endregion

#region ================= INFRASTRUCTURE =================

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddHttpClient<IAiService, OllamaService>(client =>
{
    client.BaseAddress = new Uri("http://host.docker.internal:11434");
});

builder.Services.AddScoped<IKnowledgeArticleRepository, KnowledgeArticleRepository>();

#endregion

#region ================= JWT =================

var jwtKey = builder.Configuration["Jwt:Key"];

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],

            IssuerSigningKey =
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey!)),

            RoleClaimType = ClaimTypes.Role
        };
    });

builder.Services.AddAuthorization();

#endregion

#region ================= EMAIL =================

builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));

builder.Services.AddScoped<IEmailService, EmailService>();

#endregion

var app = builder.Build();

#region ================= AUTO-MIGRATE =================

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

#endregion

#region ================= MIDDLEWARE =================

app.UseGlobalExceptionMiddleware();

// ✅ Always enable Swagger (works in Docker)
app.UseSwagger();
app.UseSwaggerUI();

// ✅ Disable HTTPS redirection inside Docker
// app.UseHttpsRedirection();

app.UseCors("AllowReact");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

#endregion

app.Run();