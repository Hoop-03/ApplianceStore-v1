using ApplianceStore.Models.Dto;

namespace ApplianceStore.DL.LocalDb
{
    internal static class AppliancesDb
    {
        public static List<Appliance> Appliances = new List<Appliance>
        {
            new Appliance { Id = Guid.NewGuid(), Model = "Samsung WW11DG5B25AELE", Year = 2022 },
            new Appliance { Id = Guid.NewGuid(), Model = "Gorenje G800", Year = 2018 },
            new Appliance { Id = Guid.NewGuid(), Model = "Zanussi ZRT-23100WA", Year = 2023 }
        };

        public static List<Client> Clients =
            new List<Client>()
            {
                new Client()
                {
                    Id = Guid.NewGuid(),
                    Name = "Veselin Vestnikarski",
                    Email = "vv87@isellcredit.com"
                },
                new Client()
                {
                    Id = Guid.NewGuid(),
                    Name = "Tomislav 'Peralnijata' Zabov",
                    Email = "peralnija@zavinagi.com"
                }
            };
    }
}
