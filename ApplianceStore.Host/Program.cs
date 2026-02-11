
using ApplianceStore.BL;
using ApplianceStore.DL;
using ApplianceStore.Host.Healthchecks;
using ApplianceStore.Host.Validators;
using FluentValidation;
using Microsoft.OpenApi.Models;
using Serilog;
using Serilog.Sinks.SystemConsole.Themes;
using ApplianceStore.Models.Configurations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using ApplianceStore.DL.Interfaces;
using ApplianceStore.DL.Repositories;
using ApplianceStore.BL.Services;

namespace ApplianceStore.Host
{
    public class Program
    {
        public static void Main(string[] args)
        {
            MongoDbMappings.Register();

            var builder = WebApplication.CreateBuilder(args);

            Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(builder.Configuration)
            .Enrich.FromLogContext()
            .WriteTo.Console(theme: AnsiConsoleTheme.Code)
            .CreateLogger();

            builder.Services
                .AddDataLayer(builder.Configuration)
                .AddBusinessLayer();

            builder.Services.Configure<MongoDbConfiguration>(
                builder.Configuration.GetSection("MongoDbSettings"));

            builder.Services
                .AddValidatorsFromAssemblyContaining<AddApplianceRequestValidator>();

            builder.Services.AddControllers();

            builder.Services.AddScoped<IClientRepository, ClientMongoRepository>();

            builder.Services.AddScoped<SellAppliance, SellAppliance>();

            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "Appliance Store", Version = "v1" });
            });

            builder.Host.UseSerilog();

            builder.Services
                .AddHealthChecks()
                .AddCheck<Healtcheck>("sample");

            var app = builder.Build();

            app.MapHealthChecks("/healthz");

            if (app.Environment.IsDevelopment())
            {
            }

            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Appliance Store V1");
            });

            app.UseSwagger();


            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
