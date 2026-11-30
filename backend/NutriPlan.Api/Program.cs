using System.Text;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NutriPlan.Api.Auth;
using NutriPlan.Api.Data;
using NutriPlan.Api.Models;
using NutriPlan.Api.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("MySql")
    ?? throw new InvalidOperationException("La cadena de conexión 'MySql' no está configurada.");

var jwtOptions = builder.Configuration
    .GetSection(JwtOptions.SectionName)
    .Get<JwtOptions>()
    ?? throw new InvalidOperationException("La configuración 'Jwt' no está disponible.");

var corsOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>()
    ?? [];

if (string.IsNullOrWhiteSpace(jwtOptions.Key) || jwtOptions.Key.Length < 32)
{
    throw new InvalidOperationException(
        "La clave 'Jwt:Key' debe estar configurada y tener al menos 32 caracteres.");
}

var googleAuthenticationOptions = builder.Configuration
    .GetSection(GoogleAuthenticationOptions.SectionName)
    .Get<GoogleAuthenticationOptions>()
    ?? new GoogleAuthenticationOptions();

if (builder.Environment.IsProduction())
{
    builder.Services.Configure<ForwardedHeadersOptions>(options =>
    {
        options.ForwardedHeaders = ForwardedHeaders.XForwardedProto;
        options.ForwardLimit = 1;

        // Render's proxy addresses are not fixed. The service is reached
        // through Render's trusted edge, so accept its forwarded scheme.
        options.KnownIPNetworks.Clear();
        options.KnownProxies.Clear();
    });
}

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendDevelopment", policy =>
    {
        policy
            .WithOrigins(corsOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddDbContext<NutriPlanDbContext>(options =>
    options.UseMySQL(connectionString));

builder.Services
    .AddIdentityCore<Usuario>(options =>
    {
        options.User.RequireUniqueEmail = true;

        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = false;

        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    })
    .AddEntityFrameworkStores<NutriPlanDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection(JwtOptions.SectionName));

builder.Services.Configure<GoogleAuthenticationOptions>(
    builder.Configuration.GetSection(GoogleAuthenticationOptions.SectionName));

var authenticationBuilder = builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtOptions.Key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),
             NameClaimType = System.Security.Claims.ClaimTypes.NameIdentifier
         };
     });

authenticationBuilder.AddCookie(
    GoogleAuthenticationOptions.ExternalCookieScheme,
    options =>
    {
        options.Cookie.Name = "nutriplan.external";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(5);
        options.SlidingExpiration = false;
    });

if (googleAuthenticationOptions.IsConfigured)
{
    authenticationBuilder.AddGoogle(
        GoogleAuthenticationOptions.Scheme,
        options =>
        {
            options.ClientId = googleAuthenticationOptions.ClientId;
            options.ClientSecret = googleAuthenticationOptions.ClientSecret;
            options.SignInScheme = GoogleAuthenticationOptions.ExternalCookieScheme;
            options.SaveTokens = false;
            if (builder.Environment.IsProduction())
            {
                options.CorrelationCookie.SameSite = SameSiteMode.None;
                options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.Always;
            }
            options.Scope.Add("openid");
            options.Scope.Add("profile");
            options.Scope.Add("email");
            options.Events.OnCreatingTicket = context =>
            {
                if (context.User.TryGetProperty(
                        "email_verified",
                        out var emailVerified) &&
                    emailVerified.ValueKind == System.Text.Json.JsonValueKind.True)
                {
                    context.Identity?.AddClaim(new Claim(
                        "urn:google:email_verified",
                        "true"));
                }

                return Task.CompletedTask;
            };
        });
}

builder.Services.AddAuthorization();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<PerfilService>();
builder.Services.AddScoped<AlimentoService>();
builder.Services.AddScoped<RecetaService>();
builder.Services.AddScoped<PreferenciaAlimentariaService>();
builder.Services.AddScoped<AlimentoExcluidoService>();
builder.Services.AddScoped<PreferenciaAlimentoService>();
builder.Services.AddScoped<CompatibilidadRecetaService>();
builder.Services.AddScoped<InformacionNutricionalRecetaService>();
builder.Services.AddSingleton<FechaMenuService>();
builder.Services.AddScoped<MenuConcurrenciaService>();
builder.Services.AddScoped<MenuGeneradorService>();
builder.Services.AddScoped<MenuSemanalService>();
builder.Services.AddSingleton<UnidadMedidaService>();
builder.Services.AddScoped<ListaCompraService>();

var app = builder.Build();

if (app.Environment.IsProduction())
{
    app.UseForwardedHeaders();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("FrontendDevelopment");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
