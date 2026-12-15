using Application.Clanovi.Commands;
using Application.Zajednicko;
using Domen.Interfejsi;
using FluentValidation;
using Infrastruktura;
using Infrastruktura.Repozitorijumi;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<FitnesContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Fitnes")));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddValidatorsFromAssemblyContaining<KreirajClanaValidator>();
builder.Services.AddMediatR(conf =>
{
    conf.RegisterServicesFromAssemblyContaining<KreirajClanaCommand>();
    conf.AddOpenBehavior(typeof(ValidationBehavior<,>));
});

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
