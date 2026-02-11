using ApplianceStore.BL.Interfaces;
using ApplianceStore.BL.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ApplianceStore.BL
{
    public static class DependencyInjection
    {
        public static IServiceCollection
            AddBusinessLayer(this IServiceCollection services)
        {
            services.AddScoped<IApplianceCrudService,ApplianceCrudService>();
            services.AddScoped<ISellAppliance,SellAppliance>();
            services.AddScoped<IClientCrudService,ClientCrudService>();

            return services;
        }
    }
}
