using Api.BackServisi;
using Api.ObradaGresaka;
using Api.Seed;
using Api.Servisi;
using Application.Auth;
using Application.Clanovi.Commands;
using Application.Interfejsi;
using Application.Zajednicko;
using Domen;
using FluentValidation;
using Infrastruktura;
using Infrastruktura.Autentifikacija;
using Infrastruktura.Interceptori;
using Infrastruktura.Repozitorijumi;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ---------- Podešavanja ----------
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.Sekcija));
var jwt = builder.Configuration.GetSection(JwtOptions.Sekcija).Get<JwtOptions>()
          ?? throw new InvalidOperationException("Nedostaje sekcija Jwt u appsettings.json.");
builder.Services.Configure<SoftDeleteOptions>
    (builder.Configuration.GetSection(SoftDeleteOptions.Sekcija));
// ---------- Baza i Unit of Work ----------
builder.Services.AddScoped<ITokenService, JwtTokenService>();
// ---------- Baza, interceptor i Unit of Work ----------
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<ITrenutniKorisnik, TrenutniKorisnik>();
builder.Services.AddSingleton<SoftDeleteInterceptor>();

builder.Services.AddDbContext<FitnesContext>((sp, options) =>
    options
        .UseSqlServer(builder.Configuration.GetConnectionString("Fitnes"))
        .AddInterceptors(sp.GetRequiredService<SoftDeleteInterceptor>()));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// ---------- CQRS: MediatR + FluentValidation ----------
builder.Services.AddValidatorsFromAssemblyContaining<KreirajClanaValidator>();
builder.Services.AddMediatR(conf =>
{
    conf.RegisterServicesFromAssemblyContaining<KreirajClanaCommand>();
    conf.AddOpenBehavior(typeof(ValidationBehavior<,>));
});

// ---------- Identity + JWT ----------
builder.Services.AddIdentityCore<Zaposleni>(o =>
{
    o.Password.RequireDigit = false;
    o.Password.RequireNonAlphanumeric = false;
    o.Password.RequireUppercase = false;
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<FitnesContext>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new()
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Kljuc)),
            NameClaimType = ClaimTypes.Name,
            RoleClaimType = ClaimTypes.Role
        };
    });
builder.Services.AddAuthorization();


// ---------- Pozadinsko trajno brisanje ----------
builder.Services.AddHostedService<CiscenjeObrisanihClanova>();

// ---------- Web API ----------
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

await PocetniPodaci.PripremiBazuAsync(app.Services, resetuj: false);

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthentication();   // ko si?
app.UseAuthorization();    // smeš li?
app.MapControllers();

app.Run();