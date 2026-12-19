using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.ML;
using Microsoft.EntityFrameworkCore;
using WebsiteTCMR.Data.Context;
using WebsiteTCMR.Data.Services.AdminUser;
using WebsiteTCMR.Data.Services.Auth;
using WebsiteTCMR.Data.Services.Children;
using WebsiteTCMR.Data.Services.Clinical;
using WebsiteTCMR.Data.Services.Reception;
using WebsiteTCMR.ML;
using WebsiteTCMR.Web.Services.Clinical;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MainDb")));

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAdminUserService, AdminUserService>();
builder.Services.AddScoped<IChildVerificationService, ChildVerificationService>();

// --- [2] Trương Văn Chiến (Catalog, Vaccine, Batch Inventory) ---

// --- [3] Phạm Duy Hưng (Child Profile, Booking, Reception, Billing) ---
builder.Services.AddScoped<IReceptionAppointmentService, ReceptionAppointmentService>();
builder.Services.AddScoped<IReceptionService, ReceptionService>();
builder.Services.AddScoped<IBillingService, BillingService>();
builder.Services.AddScoped<IGuardianService, GuardianService>();
builder.Services.AddScoped<IReceptionReportService, ReceptionReportService>();

// --- [4] Võ Quốc Khánh (Screening, Injection, Post-Vaccination, Certificate) ---
var screeningModelPath = Path.Combine(AppContext.BaseDirectory, "MLModels", "screening-model.zip");
if (File.Exists(screeningModelPath))
{
    builder.Services
        .AddPredictionEnginePool<ScreeningTrainingRow, ScreeningPrediction>()
        .FromFile(
            modelName: "ScreeningModel",
            filePath: screeningModelPath,
            watchForChanges: true);

    builder.Services.AddScoped<ScreeningSuggestionService>();
    builder.Services.AddScoped<IScreeningSuggestionService, MlScreeningSuggestionService>();
}
else
{
    builder.Services.AddScoped<IScreeningSuggestionService, ScreeningSuggestionService>();
}
builder.Services.AddScoped<IScreeningService, ScreeningService>();
builder.Services.AddScoped<IInjectionService, InjectionService>();
builder.Services.AddScoped<IPostVaccinationService, PostVaccinationService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

var app = builder.Build();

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
