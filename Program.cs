using IFJournal.API.Data;
using IFJournal.API.Infrastructure.Data;
using IFJournal.API.Infrastructure.Pipeline;
using IFJournal.API.Services;
// using IFJournal.API.Services; removed duplicate
using IFJournal.API.Infrastructure.Services;
using IFJournal.API.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Database
builder.Services.AddDbContext<AppDbContext>((sp, options) =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
    options.AddInterceptors(sp.GetRequiredService<AuditingInterceptor>());
});

// use IMemoryCache
builder.Services.AddMemoryCache();

// Infrastructure
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IGoogleAuthService, GoogleAuthService>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<IImageService, ImageService>();

builder.Services.AddScoped<AuditingInterceptor>();
builder.Services.AddHttpContextAccessor();

// Authentication
builder.Services.AddAuthentication()
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                System.Text.Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? "super_secret_key_1234567890123456"))
        };
    });



// Pipeline
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddSingleton<IAuthorizationHandler, PermissionHandler>();

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("News.Create", policy => policy.AddRequirements(new PermissionRequirement("News.Create")))
    .AddPolicy("News.Read", policy => policy.AddRequirements(new PermissionRequirement("News.Read")))
    .AddPolicy("News.Like", policy => policy.AddRequirements(new PermissionRequirement("News.Like")))
    .AddPolicy("News.Comment", policy => policy.AddRequirements(new PermissionRequirement("News.Comment")))
    .AddPolicy("Community.Create", policy => policy.AddRequirements(new PermissionRequirement("Community.Create")))
    .AddPolicy("Community.Read", policy => policy.AddRequirements(new PermissionRequirement("Community.Read")))
    .AddPolicy("Community.Like", policy => policy.AddRequirements(new PermissionRequirement("Community.Like")))
    .AddPolicy("Community.Comment", policy => policy.AddRequirements(new PermissionRequirement("Community.Comment")))
    .AddPolicy("Events.Create", policy => policy.AddRequirements(new PermissionRequirement("Events.Create")))
    .AddPolicy("Events.Read", policy => policy.AddRequirements(new PermissionRequirement("Events.Read")))
    .AddPolicy("Events.Subscribe", policy => policy.AddRequirements(new PermissionRequirement("Events.Subscribe")))
    .AddPolicy("Events.Admin", policy => policy.AddRequirements(new PermissionRequirement("Events.Admin")));

// MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

// OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "IFJournal API v1");
    });
}

app.UseExceptionHandler(); // Uses the registered IExceptionHandler
// app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
public partial class Program { }
