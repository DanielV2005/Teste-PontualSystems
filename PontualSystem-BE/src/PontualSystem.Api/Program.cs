using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using PontualSystem.Application.FluentValidation;
using PontualSystem.Application.Interfaces;
using PontualSystem.Application.Servicos;
using PontualSystem.Domain.Interfaces;
using PontualSystem.Infrastructure.Context;
using PontualSystem.Infrastructure.Repositorio;

namespace PontualSystem.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        var connectionString = builder.Configuration.GetConnectionString("ConexaoBanco");
        builder.Services.AddDbContext<AppDbContext>(options => 
            options.UseSqlServer(connectionString));
        
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        // FluentValidation para DTOs
        builder.Services.AddValidatorsFromAssemblyContaining<ClienteValidation>();
        builder.Services.AddFluentValidationAutoValidation();

        builder.Services.AddTransient<IClientesServico, ClientesServico>();
        
        builder.Services.AddTransient<IClientesRepositorio, ClientesRepositorio>();
        
        builder.Services.AddCors(options =>
            options.AddPolicy("Default", builder =>
            {
                builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
            }));
        
        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }
        
        app.UseCors("Default");

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}