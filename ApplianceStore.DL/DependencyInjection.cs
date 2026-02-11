using ApplianceStore.DL.Interfaces;
using ApplianceStore.DL.Repositories;
using ApplianceStore.Models.Configurations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Bson.Serialization;
using MongoDB.Bson;

namespace ApplianceStore.DL
{
    public static class DependencyInjection
    {
        public static IServiceCollection 
            AddDataLayer(this IServiceCollection services, IConfiguration configs)
        {
            services
                .AddConfigurations(configs)
                .AddScoped<IApplianceRepository, ApplianceMongoRepository>()
                .AddScoped<IClientRepository, ClientMongoRepository>();

            return services;
        }

        private static IServiceCollection
           AddConfigurations(this IServiceCollection services, IConfiguration configs)
        {
            services.Configure<MongoDbConfiguration>(configs.GetSection(nameof(MongoDbConfiguration)));

            return services;
        }
    }
}
