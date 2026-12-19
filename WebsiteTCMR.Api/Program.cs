using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using WebsiteTCMR.Api.Services;
using WebsiteTCMR.Data.Context;
using WebsiteTCMR.Data.Services.Appointments;
using WebsiteTCMR.Data.Services.Auth;
using WebsiteTCMR.Data.Services.Clinical;
using WebsiteTCMR.Data.Services.Children;
using WebsiteTCMR.Data.Services.Profile;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MainDb")));

// VÙNG ĐĂNG KÍ DI SERVICE
// --- [1] Võ Minh Huy (Auth, Users, Admin Config, ML) ---
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IParentProfileService, ParentProfileService>();

// --- [2] Trương Văn Chiến (Catalog, Vaccine, Batch Inventory) ---

// --- [3] Phạm Duy Hưng (Child Profile, Booking, Reception, Billing) ---
builder.Services.AddScoped<IChildProfileService, ChildProfileService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();

// --- [4] Võ Quốc Khánh (Screening, Injection, Post-Vaccination, Certificate) ---
builder.Services.AddScoped<IImmunizationBookService, ImmunizationBookService>();


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var secretKey = builder.Configuration["Jwt:SecretKey"]
            ?? throw new InvalidOperationException("Chưa cấu hình Jwt:SecretKey trong User Secrets.");

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // UI thử API (tương đương Swagger) — mở /swagger khi chạy Development
    app.MapScalarApiReference("/swagger", options =>
    {
        options.WithTitle("WebsiteTCMR.Api");
    });
}

app.UseHttpsRedirection();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
