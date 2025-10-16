using BluesoftBankApi.Infrastructure.Data;
using BluesoftBankApi.Application.Services;
using BluesoftBankApi.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using BluesoftBankApi.API.Validators;
using BluesoftBankApi.API.DTOs.Requests;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(connectionString));

builder.Services.AddScoped<ICuentaService, CuentaService>();
builder.Services.AddScoped<IReporteService, ReporteService>();

builder.Services.AddValidatorsFromAssemblyContaining<ConsignarRequestValidator>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbInitializer.Seed(db);
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
