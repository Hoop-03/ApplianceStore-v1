using ApplianceStore.Models.Dto;

namespace ApplianceStore.Models.StaticDataBase
{
    public static class AppliancesDb
    {
        public static List<Appliance> Appliances { get; set; } = new List<Appliance>()
        {
            new Appliance() { Id=Guid.NewGuid(), Model="Gorenje", Year=2020 },
            new Appliance() { Id=Guid.NewGuid(), Model="Bosch", Year=2014 },
            new Appliance() { Id=Guid.NewGuid(), Model="Zanussi", Year=2018 },
        };
    }
}
