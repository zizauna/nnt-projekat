using Api.ObradaGresaka;
using Api.Seed;
using Application.Clanovi.Commands;
using Application.Zajednicko;
using Domen.Interfejsi;
using FluentValidation;
using Infrastruktura;
using Infrastruktura.Repozitorijumi;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------- Baza i Unit of Work ----------
builder.Services.AddDbContext<FitnesContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Fitnes")));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// ---------- CQRS: MediatR + FluentValidation ----------
builder.Services.AddValidatorsFromAssemblyContaining<KreirajClanaValidator>();
builder.Services.AddMediatR(conf =>
{
    conf.RegisterServicesFromAssemblyContaining<KreirajClanaCommand>();
    conf.AddOpenBehavior(typeof(ValidationBehavior<,>));
});

// ---------- Web API ----------
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// Primeni migracije i napuni bazu početnim podacima (ako je prazna)
await PocetniPodaci.PripremiBazuAsync(app.Services, resetuj: false);

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();

app.Run();